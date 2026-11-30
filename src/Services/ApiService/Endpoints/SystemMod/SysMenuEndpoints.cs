using Entity.SystemMod;
using Microsoft.AspNetCore.Http.HttpResults;
using Perigon.AspNetCore.Models;
using Share;
using SystemMod.Managers;
using SystemMod.Models.SysMenuDtos;

namespace ApiService.Endpoints.SystemMod;

public sealed class SysMenuEndpoints : RestEndpointBase
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = MapGroup(endpoints, "/api/SysMenu", "SysMenu", WebConst.User)
            .RequireAuthorization(WebConst.SuperAdmin);
        group.MapPost("/filter", FilterAsync);
        group.MapPost("/sync/{token}", SyncSysMenusAsync)
            .AllowAnonymous()
            .ExcludeFromDescription();
        group.MapPost("", AddAsync);
        group.MapPatch("/{id}", UpdateAsync);
        group.MapGet("/{id}", GetDetailAsync);
    }

    /// <summary>分页查询系统菜单。</summary>
    public static async Task<PageList<SysMenuMutationDto>> FilterAsync(
        SysMenuFilterDto filter,
        SysMenuManager manager,
        CancellationToken cancellationToken)
    {
        PageList<SysMenu> result = await manager.FilterAsync(filter);
        return new PageList<SysMenuMutationDto>
        {
            Count = result.Count,
            PageIndex = result.PageIndex,
            Data = result.Data.Select(SysMenuMutationDto.FromEntity).ToList()
        };
    }

    /// <summary>同步系统菜单。</summary>
    public static async Task<Results<ForbidHttpResult, Ok<bool>>> SyncSysMenusAsync(
        string token,
        List<SysMenuSyncDto> menus,
        SysMenuManager manager,
        IWebHostEnvironment environment,
        CancellationToken cancellationToken)
    {
        if (environment.IsProduction() || token != "Perigon.ModulesDefaultKey")
        {
            return TypedResults.Forbid();
        }

        return menus.Count == 0
            ? TypedResults.Ok(false)
            : TypedResults.Ok(await manager.SyncSysMenusAsync(menus));
    }

    /// <summary>创建系统菜单。</summary>
    public static async Task<Results<NotFound<string>, Created<SysMenuMutationDto>>> AddAsync(
        SysMenuAddDto dto,
        SysMenuManager manager,
        Localizer localizer,
        CancellationToken cancellationToken)
    {
        if (dto.ParentId is not null && !await manager.ExistAsync(dto.ParentId.Value))
        {
            return TypedResults.NotFound(localizer.Get(Localizer.System_NotFoundResource));
        }

        var entity = await manager.AddAsync(dto);
        return TypedResults.Created($"/api/SysMenu/{entity.Id}", SysMenuMutationDto.FromEntity(entity));
    }

    /// <summary>更新系统菜单。</summary>
    public static async Task<Results<NotFound<string>, Ok<bool>>> UpdateAsync(
        Guid id,
        SysMenuUpdateDto dto,
        SysMenuManager manager,
        Localizer localizer,
        CancellationToken cancellationToken)
    {
        if (await manager.FindAsync(id) is null)
        {
            return TypedResults.NotFound(localizer.Get(Localizer.System_NotFoundResource));
        }

        await manager.EditAsync(id, dto);
        return TypedResults.Ok(true);
    }

    /// <summary>获取系统菜单详情。</summary>
    public static async Task<Results<NotFound, Ok<SysMenuMutationDto>>> GetDetailAsync(
        Guid id,
        SysMenuManager manager,
        CancellationToken cancellationToken)
    {
        var entity = await manager.FindAsync(id);
        return entity is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(SysMenuMutationDto.FromEntity(entity));
    }
}
