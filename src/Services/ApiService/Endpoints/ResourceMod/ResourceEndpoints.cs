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
        group.MapPost("list", ListAsync);
        group.MapPost("browse", BrowseAsync);
        group.MapGet("browse-options", BrowseOptionsAsync);
        group.MapGet("{id}", DetailAsync);
        group.MapPost("", AddAsync);
        group.MapPatch("batch", BatchUpdateAsync).RequireAuthorization(WebConst.AdminUser);
        group.MapPost("batch-delete", BatchDeleteAsync).RequireAuthorization(WebConst.AdminUser);
        group.MapPatch("{id}", UpdateAsync);
        group.MapDelete("{id}", DeleteAsync);
    }

    /// <summary>分页查询资源。</summary>
    public static Task<PageList<ResourceItemDto>> ListAsync(
        ResourceFilterDto filter,
        ResourceManager manager)
    {
        return manager.FilterAsync(filter);
    }

    /// <summary>按当前用户的数据权限分页浏览资源卡片。</summary>
    public static Task<PageList<ResourceBrowseItemDto>> BrowseAsync(
        ResourceBrowseFilterDto filter,
        ResourceManager manager)
    {
        return manager.BrowseAsync(filter);
    }

    /// <summary>获取当前用户有权浏览的资源筛选项。</summary>
    public static Task<ResourceBrowseOptionsDto> BrowseOptionsAsync(ResourceManager manager)
    {
        return manager.BrowseOptionsAsync();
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

    /// <summary>批量设置资源环境、分类或两者，返回处理的资源数。</summary>
    public static Task<int> BatchUpdateAsync(ResourceBatchUpdateDto input, ResourceManager manager)
    {
        return manager.BatchUpdateAsync(input);
    }

    /// <summary>批量软删除资源，返回删除的资源数。</summary>
    public static Task<int> BatchDeleteAsync(ResourceBatchDeleteDto input, ResourceManager manager)
    {
        return manager.BatchDeleteAsync(input);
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
