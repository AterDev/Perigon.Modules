using Entity.SystemMod;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.RateLimiting;
using Perigon.AspNetCore.Models;
using Perigon.AspNetCore.Options;
using Perigon.AspNetCore.Services;
using Perigon.AspNetCore.Utils;
using Share;
using Share.Models.Auth;
using SystemMod.Models;
using SystemMod.Managers;
using SystemMod.Models.SysUserDtos;

namespace ApiService.Endpoints.SystemMod;

public sealed class SysUserEndpoints : RestEndpointBase
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = MapGroup(endpoints, "/api/SysUser", "SysUser", WebConst.User);
        group.MapPost("/verifyCode", SendVerifyCodeAsync).AllowAnonymous().RequireRateLimiting(WebConst.Limited);
        group.MapPost("/authorize", LoginAsync).AllowAnonymous().RequireRateLimiting(WebConst.Limited);
        group.MapGet("/userinfo", GetUserInfoAsync);
        group.MapGet("/refresh_token", RefreshTokenAsync).AllowAnonymous().RequireRateLimiting(WebConst.Limited);
        group.MapPost("/logout/{id}", LogoutAsync);
        group.MapGet("", FilterAsync).RequireAuthorization(WebConst.SuperAdmin);
        group.MapGet("/options", SearchOptionsAsync).RequireAuthorization(WebConst.AdminUser);
        group.MapPost("", AddAsync).RequireAuthorization(WebConst.SuperAdmin);
        group.MapPatch("/changePassword", ChangePasswordAsync);
        group.MapPatch("/{id}", UpdateAsync).RequireAuthorization(WebConst.SuperAdmin);
        group.MapGet("/{id}", GetDetailAsync);
        group.MapDelete("/{id}", DeleteAsync).RequireAuthorization(WebConst.SuperAdmin);
    }

    /// <summary>发送用户邮箱验证码。</summary>
    public static async Task<Results<BadRequest<string>, Conflict<string>, Ok>> SendVerifyCodeAsync(
        string email,
        SysUserManager manager,
        CacheService cache,
        CancellationToken cancellationToken)
    {
        if (!await manager.IsExistAsync(email))
        {
            return TypedResults.BadRequest(Localizer.System_UserNotFound);
        }

        var key = WebConst.VerifyCodeCachePrefix + email;
        if (await cache.GetValueAsync<string>(key) is not null)
        {
            return TypedResults.Conflict(Localizer.System_VerifyCodeAlreadySent);
        }

        await cache.SetValueAsync(key, SysUserManager.GetCaptcha(), 60 * 5);
        return TypedResults.Ok();
    }

    /// <summary>使用账号凭据登录。</summary>
    public static async Task<AccessTokenDto> LoginAsync(
        SysLoginDto dto,
        SysUserManager manager,
        HttpRequest request,
        CancellationToken cancellationToken)
    {
        var client = request.Headers[WebConst.ClientHeader].FirstOrDefault() ?? WebConst.Web;
        return await manager.LoginAsync(dto, client);
    }

    /// <summary>获取当前用户信息。</summary>
    public static async Task<Results<NotFound<string>, Ok<SysUserInfoDto>>> GetUserInfoAsync(
        SysUserManager manager,
        SysRoleManager roleManager,
        SysDataScopeGroupManager dataScopeGroupManager,
        IUserContext user,
        CancellationToken cancellationToken)
    {
        var entity = await manager.GetSysUserAsync(user.UserId);
        if (entity is null)
        {
            return TypedResults.NotFound(Localizer.System_NotFoundUser);
        }

        var menus = entity.SysUserRoles is null
            ? []
            : await roleManager.GetSysMenusAsync([.. entity.SysUserRoles.Select(ur => ur.Role)]);
        var dataScopeGroups = await dataScopeGroupManager.GetUserDataScopeGroupsAsync(entity.Id);

        return TypedResults.Ok(new SysUserInfoDto
        {
            Id = entity.Id,
            Username = entity.UserName ?? string.Empty,
            Roles = entity.SysUserRoles?.Select(ur => ur.Role.NameValue).ToArray() ?? [],
            Menus = menus,
            DataScopeGroups = dataScopeGroups,
        });
    }

    /// <summary>刷新访问令牌。</summary>
    public static async Task<Results<ForbidHttpResult, Ok<AccessTokenDto>>> RefreshTokenAsync(
        string refreshToken,
        SysUserManager manager,
        SysConfigManager configManager,
        CacheService cache,
        IUserContext user,
        HttpRequest request,
        CancellationToken cancellationToken)
    {
        var userId = await cache.GetValueAsync<string>(refreshToken);
        if (userId is null || userId != user.UserId.ToString())
        {
            return TypedResults.Forbid();
        }

        var entity = await manager.FindAsync(Guid.Parse(userId));
        if (entity is null)
        {
            return TypedResults.Forbid();
        }

        var token = await manager.GenerateJwtTokenAsync(entity);
        var policy = await configManager.GetLoginSecurityPolicyAsync();
        var client = request.Headers[WebConst.ClientHeader].FirstOrDefault() ?? WebConst.Web;
        if (policy.SessionLevel == SessionLevel.OnlyOne)
        {
            client = WebConst.AllPlatform;
        }

        var key = entity.GetUniqueKey(WebConst.LoginCachePrefix, client);
        await cache.SetValueAsync(token.RefreshToken, entity.Id.ToString(), token.RefreshExpiresIn);
        await cache.RemoveAsync(refreshToken);
        await cache.SetValueAsync(key, token.AccessToken, token.ExpiresIn);
        return TypedResults.Ok(token);
    }

    /// <summary>退出用户登录。</summary>
    public static async Task<Results<NotFound, Ok>> LogoutAsync(
        Guid id,
        SysUserManager manager,
        CacheService cache,
        CancellationToken cancellationToken)
    {
        if (!await manager.ExistAsync(id))
        {
            return TypedResults.NotFound();
        }

        await cache.RemoveAsync(WebConst.LoginCachePrefix + id.ToString());
        return TypedResults.Ok();
    }

    /// <summary>分页查询用户。</summary>
    public static Task<PageList<SysUserItemDto>> FilterAsync(
        [AsParameters] SysUserFilterDto filter,
        SysUserManager manager,
        CancellationToken cancellationToken)
    {
        return manager.ToPageAsync(filter);
    }

    /// <summary>查询审核人和通知收件人选项。</summary>
    public static Task<SysUserOptionDto[]> SearchOptionsAsync(
        string? search,
        SysUserManager manager,
        CancellationToken cancellationToken)
    {
        return manager.SearchOptionsAsync(search, cancellationToken);
    }

    /// <summary>创建用户。</summary>
    public static async Task<Created<SysUserMutationDto>> AddAsync(
        SysUserAddDto dto,
        SysUserManager manager,
        SysRoleManager roleManager,
        CancellationToken cancellationToken)
    {
        Guid[]? roleIds = dto.RoleIds?.ToArray();
        List<SysRole>? roles = roleIds is { Length: > 0 }
            ? await roleManager.ListAsync(r => roleIds.Contains(r.Id))
            : null;
        var entity = await manager.AddAsync(dto, roles);
        return TypedResults.Created($"/api/SysUser/{entity.Id}", SysUserMutationDto.FromEntity(entity));
    }

    /// <summary>更新用户。</summary>
    public static async Task<Ok<SysUserMutationDto>> UpdateAsync(
        Guid id,
        SysUserUpdateDto dto,
        SysUserManager manager,
        SysRoleManager roleManager,
        CancellationToken cancellationToken)
    {
        Guid[]? roleIds = dto.RoleIds?.ToArray();
        List<SysRole>? roles = roleIds switch
        {
            null => null,
            [] => [],
            _ => await roleManager.ListAsync(r => roleIds.Contains(r.Id))
        };
        return TypedResults.Ok(SysUserMutationDto.FromEntity(await manager.UpdateAsync(id, dto, roles)));
    }

    /// <summary>修改当前用户密码。</summary>
    public static async Task<Results<NotFound<string>, ProblemHttpResult, Ok<bool>>> ChangePasswordAsync(
        string password,
        string newPassword,
        SysUserManager manager,
        IUserContext user,
        Localizer localizer,
        CancellationToken cancellationToken)
    {
        if (!await manager.ExistAsync(user.UserId))
        {
            return TypedResults.NotFound(string.Empty);
        }

        var entity = await manager.FindAsync(user.UserId);
        if (entity is null || !HashCrypto.Validate(password, entity.PasswordSalt, entity.PasswordHash))
        {
            return TypedResults.Problem(localizer.Get(Localizer.System_InvalidUserOrPassword));
        }

        return TypedResults.Ok(await manager.ChangePasswordAsync(entity, newPassword));
    }

    /// <summary>获取用户详情。</summary>
    public static async Task<Results<NotFound, Ok<SysUserDetailDto>>> GetDetailAsync(
        Guid id,
        SysUserManager manager,
        CancellationToken cancellationToken)
    {
        var result = await manager.GetAsync(id);
        return result is null ? TypedResults.NotFound() : TypedResults.Ok(result);
    }

    /// <summary>删除用户。</summary>
    public static async Task<NoContent> DeleteAsync(
        Guid id,
        SysUserManager manager,
        CancellationToken cancellationToken)
    {
        await manager.DeleteAsync([id], false);
        return TypedResults.NoContent();
    }
}
