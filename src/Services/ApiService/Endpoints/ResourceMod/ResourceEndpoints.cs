using Entity.ResourceMod;
using Perigon.AspNetCore.Models;
using ResourceMod.Managers;
using ResourceMod.Models.ResourceDtos;
using Share.Implement;

namespace ApiService.Endpoints.ResourceMod;

/// <summary>资源 Minimal API endpoints.</summary>
public sealed class ResourceEndpoints : RestEndpointBase
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = MapGroup(endpoints, "/api/Resource", "Resource", WebConst.User);
        group.MapGet("list", ListAsync);
        group.MapGet("{id}", DetailAsync);
        group.MapPost("", AddAsync);
        group.MapPatch("{id}", UpdateAsync);
        group.MapDelete("{id}", DeleteAsync);
    }

    /// <summary>分页查询资源。</summary>
    public static Task<PageList<ResourceItemDto>> ListAsync(
        [AsParameters] ResourceFilterDto filter,
        ResourceManager manager)
    {
        return manager.FilterAsync(filter);
    }

    /// <summary>获取资源详情。</summary>
    public static Task<ResourceDetailDto?> DetailAsync(Guid id, ResourceManager manager)
    {
        return manager.GetAsync(id);
    }

    /// <summary>创建资源。</summary>
    public static async Task<ApiResult<ResourceCreatedDto>> AddAsync(
        ResourceAddDto input,
        ResourceManager manager)
    {
        Resource resource = await manager.AddAsync(input);
        return TypedResults.Created(
            $"/api/Resource/{resource.Id}",
            ResourceCreatedDto.FromEntity(resource));
    }

    /// <summary>更新资源。</summary>
    public static Task<bool> UpdateAsync(
        Guid id,
        ResourceUpdateDto input,
        ResourceManager manager)
    {
        return manager.UpdateAsync(id, input);
    }

    /// <summary>删除资源。</summary>
    public static Task<bool> DeleteAsync(Guid id, ResourceManager manager)
    {
        return manager.DeleteAsync(id);
    }
}
