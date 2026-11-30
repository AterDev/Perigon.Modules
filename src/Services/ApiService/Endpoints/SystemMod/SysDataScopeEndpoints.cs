using Perigon.AspNetCore.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Entity.SystemMod;
using SystemMod.Managers;
using SystemMod.Models.SysDataScopeDtos;

namespace ApiService.Endpoints.SystemMod;

public sealed class SysDataScopeEndpoints : RestEndpointBase
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = MapGroup(endpoints, "/api/SysDataScope", "SysDataScope", WebConst.User)
            .RequireAuthorization(WebConst.SuperAdmin);
        group.MapPost("/filter", FilterAsync);
        group.MapPost("", AddAsync);
        group.MapPatch("/{id}", UpdateAsync);
        group.MapGet("/{id}", GetDetailAsync);
        group.MapDelete("/{id}", DeleteAsync);
    }

    /// <summary>分页查询数据范围。</summary>
    public static Task<PageList<SysDataScopeItemDto>> FilterAsync(
        SysDataScopeFilterDto filter,
        SysDataScopeManager manager,
        CancellationToken cancellationToken)
    {
        return manager.FilterAsync(filter);
    }

    /// <summary>创建数据范围。</summary>
    public static async Task<Created<SysDataScopeMutationDto>> AddAsync(
        SysDataScopeAddDto dto,
        SysDataScopeManager manager,
        CancellationToken cancellationToken)
    {
        var entity = await manager.AddAsync(dto);
        return TypedResults.Created($"/api/SysDataScope/{entity.Id}", SysDataScopeMutationDto.FromEntity(entity));
    }

    /// <summary>更新数据范围。</summary>
    public static async Task<Ok<SysDataScopeMutationDto>> UpdateAsync(
        Guid id,
        SysDataScopeUpdateDto dto,
        SysDataScopeManager manager,
        CancellationToken cancellationToken)
    {
        return TypedResults.Ok(SysDataScopeMutationDto.FromEntity(await manager.UpdateAsync(id, dto)));
    }

    /// <summary>获取数据范围详情。</summary>
    public static async Task<Results<NotFound, Ok<SysDataScopeDetailDto>>> GetDetailAsync(
        Guid id,
        SysDataScopeManager manager,
        CancellationToken cancellationToken)
    {
        var result = await manager.GetAsync(id);
        return result is null ? TypedResults.NotFound() : TypedResults.Ok(result);
    }

    /// <summary>删除数据范围。</summary>
    public static async Task<NoContent> DeleteAsync(
        Guid id,
        SysDataScopeManager manager,
        CancellationToken cancellationToken)
    {
        await manager.DeleteAsync(id);
        return TypedResults.NoContent();
    }
}
