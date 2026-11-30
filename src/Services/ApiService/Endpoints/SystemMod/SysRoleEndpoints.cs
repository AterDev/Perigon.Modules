using Entity.SystemMod;
using Microsoft.AspNetCore.Http.HttpResults;
using Perigon.AspNetCore.Models;
using SystemMod.Managers;
using SystemMod.Models.SysRoleDtos;

namespace ApiService.Endpoints.SystemMod;

public sealed class SysRoleEndpoints : RestEndpointBase
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = MapGroup(endpoints, "/api/SysRole", "SysRole", WebConst.User)
            .RequireAuthorization(WebConst.SuperAdmin);
        group.MapGet("", ListAsync);
        group.MapPost("", AddAsync);
        group.MapPatch("/{id}", UpdateAsync);
        group.MapPut("/menus", UpdateMenusAsync);
        group.MapGet("/{id}", DetailAsync);
        group.MapDelete("/{id}", DeleteAsync);
    }

    /// <summary>分页查询角色。</summary>
    public static Task<PageList<SysRoleItemDto>> ListAsync(
        [AsParameters] SysRoleFilterDto filter,
        SysRoleManager manager,
        CancellationToken cancellationToken)
    {
        return manager.FilterAsync(filter);
    }

    /// <summary>创建角色。</summary>
    public static async Task<Created<SysRoleMutationDto>> AddAsync(
        SysRoleAddDto dto,
        SysRoleManager manager,
        CancellationToken cancellationToken)
    {
        var entity = await manager.AddAsync(dto);
        return TypedResults.Created($"/api/SysRole/{entity.Id}", SysRoleMutationDto.FromEntity(entity));
    }

    /// <summary>更新角色。</summary>
    public static async Task<Ok<SysRoleMutationDto>> UpdateAsync(
        Guid id,
        SysRoleUpdateDto dto,
        SysRoleManager manager,
        CancellationToken cancellationToken)
    {
        return TypedResults.Ok(SysRoleMutationDto.FromEntity(await manager.UpdateAsync(id, dto)));
    }

    /// <summary>更新角色菜单。</summary>
    public static async Task<Ok<SysRoleMutationDto>> UpdateMenusAsync(
        SysRoleSetMenusDto dto,
        SysRoleManager manager,
        CancellationToken cancellationToken)
    {
        return TypedResults.Ok(SysRoleMutationDto.FromEntity(await manager.SetMenusAsync(dto)));
    }

    /// <summary>获取角色详情。</summary>
    public static async Task<Results<NotFound, Ok<SysRoleDetailDto>>> DetailAsync(
        Guid id,
        SysRoleManager manager,
        CancellationToken cancellationToken)
    {
        var result = await manager.GetAsync(id);
        return result is null ? TypedResults.NotFound() : TypedResults.Ok(result);
    }

    /// <summary>删除角色。</summary>
    public static async Task<NoContent> DeleteAsync(
        Guid id,
        SysRoleManager manager,
        CancellationToken cancellationToken)
    {
        await manager.DeleteAsync(id);
        return TypedResults.NoContent();
    }
}
