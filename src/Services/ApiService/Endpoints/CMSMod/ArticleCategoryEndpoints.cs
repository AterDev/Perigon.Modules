using CMSMod.Managers;
using CMSMod.Models.ArticleCategoryDtos;
using Entity.CMSMod;
using Perigon.AspNetCore.Models;
using Share.Implement;

namespace ApiService.Endpoints.CMSMod;

/// <summary>文章分类 Minimal API endpoints.</summary>
public sealed class ArticleCategoryEndpoints : RestEndpointBase
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = MapGroup(endpoints, "/api/ArticleCategory", "ArticleCategory", WebConst.User);
        group.MapGet("list", ListAsync);
        group.MapPost("", AddAsync);
        group.MapPatch("{id}", UpdateAsync);
        group.MapGet("{id}", DetailAsync);
        group.MapDelete("{id}", DeleteAsync);
    }

    /// <summary>分页查询文章分类。</summary>
    public static Task<PageList<ArticleCategoryItemDto>> ListAsync(
        [AsParameters] ArticleCategoryFilterDto filter,
        ArticleCategoryManager manager)
    {
        return manager.FilterAsync(filter);
    }

    /// <summary>创建文章分类。</summary>
    public static async Task<ApiResult<ArticleCategoryDetailDto>> AddAsync(
        ArticleCategoryAddDto dto,
        ArticleCategoryManager manager)
    {
        ArticleCategory entity = await manager.AddAsync(dto);
        return TypedResults.Created($"/api/ArticleCategory/{entity.Id}", ArticleCategoryDetailDto.FromEntity(entity, null));
    }

    /// <summary>更新文章分类。</summary>
    public static async Task<bool> UpdateAsync(
        Guid id,
        ArticleCategoryUpdateDto dto,
        ArticleCategoryManager manager)
    {
        return await manager.EditAsync(id, dto) == 1;
    }

    /// <summary>获取文章分类详情。</summary>
    public static Task<ArticleCategoryDetailDto?> DetailAsync(
        Guid id,
        ArticleCategoryManager manager)
    {
        return manager.GetAsync(id);
    }

    /// <summary>删除文章分类。</summary>
    public static Task<bool> DeleteAsync(Guid id, ArticleCategoryManager manager)
    {
        return manager.DeleteAsync([id], false);
    }
}
