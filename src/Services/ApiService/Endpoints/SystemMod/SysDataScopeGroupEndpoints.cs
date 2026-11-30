using Perigon.AspNetCore.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Entity.SystemMod;
using SystemMod.Managers;
using SystemMod.Models.SysDataScopeGroupDtos;
using SystemMod.Models.SysUserDataScopeGroupDtos;

namespace ApiService.Endpoints.SystemMod;

public sealed class SysDataScopeGroupEndpoints : RestEndpointBase
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = MapGroup(endpoints, "/api/SysDataScopeGroup", "SysDataScopeGroup", WebConst.User)
            .RequireAuthorization(WebConst.SuperAdmin);
        group.MapPost("/filter", FilterAsync);
        group.MapPost("", AddAsync);
        group.MapPatch("/{id}", UpdateAsync);
        group.MapGet("/{id}", GetDetailAsync);
        group.MapGet("/{id}/users", GetUserIdsAsync);
        group.MapPut("/{id}/users", SetUsersAsync);
        group.MapDelete("/{id}", DeleteAsync);
    }

    /// <summary>分页查询数据范围组。</summary>
    public static Task<PageList<SysDataScopeGroupItemDto>> FilterAsync(
        SysDataScopeGroupFilterDto filter,
        SysDataScopeGroupManager manager,
        CancellationToken cancellationToken)
    {
        return manager.FilterAsync(filter);
    }

    /// <summary>创建数据范围组。</summary>
    public static async Task<Created<SysDataScopeGroupMutationDto>> AddAsync(
        SysDataScopeGroupAddDto dto,
        SysDataScopeGroupManager manager,
        CancellationToken cancellationToken)
    {
        var entity = await manager.AddAsync(dto);
        return TypedResults.Created($"/api/SysDataScopeGroup/{entity.Id}", SysDataScopeGroupMutationDto.FromEntity(entity));
    }

    /// <summary>更新数据范围组。</summary>
    public static async Task<Ok<SysDataScopeGroupMutationDto>> UpdateAsync(
        Guid id,
        SysDataScopeGroupUpdateDto dto,
        SysDataScopeGroupManager manager,
        CancellationToken cancellationToken)
    {
        return TypedResults.Ok(SysDataScopeGroupMutationDto.FromEntity(await manager.UpdateAsync(id, dto)));
    }

    /// <summary>获取数据范围组详情。</summary>
    public static async Task<Results<NotFound, Ok<SysDataScopeGroupDetailDto>>> GetDetailAsync(
        Guid id,
        SysDataScopeGroupManager manager,
        CancellationToken cancellationToken)
    {
        var result = await manager.GetAsync(id);
        return result is null ? TypedResults.NotFound() : TypedResults.Ok(result);
    }

    /// <summary>获取数据范围组关联的用户 ID。</summary>
    public static async Task<Ok<List<Guid>>> GetUserIdsAsync(
        Guid id,
        SysDataScopeGroupManager manager,
        CancellationToken cancellationToken)
    {
        return TypedResults.Ok(await manager.GetUserIdsAsync(id));
    }

    /// <summary>设置数据范围组关联用户。</summary>
    public static async Task<NoContent> SetUsersAsync(
        Guid id,
        SysUserDataScopeGroupSetUsersDto dto,
        SysDataScopeGroupManager manager,
        CancellationToken cancellationToken)
    {
        await manager.SetUsersAsync(id, dto);
        return TypedResults.NoContent();
    }

    /// <summary>删除数据范围组。</summary>
    public static async Task<NoContent> DeleteAsync(
        Guid id,
        SysDataScopeGroupManager manager,
        CancellationToken cancellationToken)
    {
        await manager.DeleteAsync(id);
        return TypedResults.NoContent();
    }
}
