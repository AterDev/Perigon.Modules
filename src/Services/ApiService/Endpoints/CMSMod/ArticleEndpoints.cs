using CMSMod.Managers;
using CMSMod.Models.ArticleDtos;
using CMSMod.Services;
using Entity.CMSMod;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Perigon.AspNetCore.Models;
using Share.Implement;

namespace ApiService.Endpoints.CMSMod;

/// <summary>文章管理 Minimal API endpoints.</summary>
public sealed class ArticleEndpoints : RestEndpointBase
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = MapGroup(endpoints, "/api/Article", "Article", WebConst.User);
        group.MapGet("list", ListAsync);
        group.MapPost("", AddAsync);
        group.MapPost("images", UploadImageAsync)
            .Accepts<IFormFile>("multipart/form-data")
            .DisableAntiforgery();
        group.MapGet("{id:guid}", DetailAsync);
        group.MapPatch("{id:guid}", UpdateAsync);
        group.MapDelete("{id:guid}", DeleteAsync);
    }

    /// <summary>分页查询文章。</summary>
    public static Task<PageList<ArticleItemDto>> ListAsync(
        [AsParameters] ArticleFilterDto filter,
        ArticleManager manager)
    {
        return manager.ToPageAsync(filter);
    }

    /// <summary>创建文章。</summary>
    public static async Task<ApiResult<ArticleDetailDto>> AddAsync(
        ArticleAddDto dto,
        ArticleManager manager)
    {
        Article entity = await manager.AddAsync(dto);
        return TypedResults.Created($"/api/Article/{entity.Id}", ArticleDetailDto.FromEntity(entity, null));
    }

    /// <summary>上传文章图片。</summary>
    public static Task<ArticleImageUploadDto> UploadImageAsync(
        IFormFile file,
        ArticleImageStorageService imageStorage,
        CancellationToken cancellationToken)
    {
        return imageStorage.SaveAsync(file, cancellationToken);
    }

    /// <summary>获取文章详情。</summary>
    public static async Task<ApiResult<ArticleDetailDto>> DetailAsync(
        Guid id,
        ArticleManager manager)
    {
        ArticleDetailDto? entity = await manager.GetAsync(id);
        return ApiResult<ArticleDetailDto>.FromResult(
            entity is null ? NotFound() : TypedResults.Ok(entity));
    }

    /// <summary>更新文章。</summary>
    public static async Task<ArticleDetailDto> UpdateAsync(
        Guid id,
        ArticleUpdateDto dto,
        ArticleManager manager)
    {
        Article entity = await manager.EditAsync(id, dto);
        return ArticleDetailDto.FromEntity(entity, null);
    }

    /// <summary>删除文章。</summary>
    public static async Task<NoContent> DeleteAsync(Guid id, ArticleManager manager)
    {
        await manager.DeleteAsync(id);
        return TypedResults.NoContent();
    }
}
