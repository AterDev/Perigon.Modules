using CMSMod.Models.ArticleDtos;
using EntityFramework.AppDbContext;
using EntityFramework.AppDbFactory;
using Perigon.AspNetCore.Abstraction;
using Perigon.PostgreSQL.Update;
using Microsoft.AspNetCore.Http;
using Share;
using Share.Exceptions;

namespace CMSMod.Managers;

/// <summary>
/// 博客
/// </summary>
public class ArticleManager(
    AppDbFactory dbContextFactory,
    ILogger<ArticleManager> logger,
    IUserContext userContext
) : ManagerBase<DefaultDbContext, Article>(dbContextFactory, userContext, logger)
{
    public async Task<PageList<ArticleItemDto>> ToPageAsync(ArticleFilterDto filter)
    {
        Queryable = Queryable
            .WhereNotNull(filter.Title, q => q.Title == filter.Title)
            .WhereNotNull(filter.LanguageType, q => q.LanguageType == filter.LanguageType)
            .WhereNotNull(filter.BlogType, q => q.ContentType == filter.BlogType)
            .WhereNotNull(filter.IsAudit, q => q.IsAudit == filter.IsAudit)
            .WhereNotNull(filter.IsPublic, q => q.IsPublic == filter.IsPublic)
            .WhereNotNull(filter.IsOriginal, q => q.IsOriginal == filter.IsOriginal)
            .WhereNotNull(filter.UserId, q => q.UserId == filter.UserId)
            .WhereNotNull(filter.CatalogId, q => q.CatalogId == filter.CatalogId);


        return await PageListAsync<ArticleFilterDto, ArticleItemDto>(filter, ArticleItemDto.FromEntity);
    }

    public async Task<Article> AddAsync(ArticleAddDto dto)
    {
        await EnsureCategoryAsync(dto.CatalogId);
        Article entity = dto.ToEntity();
        entity.Authors = GetCurrentAuthorName();
        entity.IsAudit = false;
        entity.UserId = _userContext.UserId;
        entity.ViewCount = 0;
        await InsertAsync(entity);
        return entity;
    }

    public async Task<ArticleDetailDto?> GetAsync(Guid id)
    {
        if (!await HasPermissionAsync(id))
        {
            throw new BusinessException(Localizer.CMS_ArticleViewDenied, StatusCodes.Status403Forbidden);
        }

        Article? entity = await _dbSet
            .Where(a => a.Id == id)
            .FirstOrDefaultAsync();
        if (entity is null)
        {
            return null;
        }

        ArticleCategory? catalog = await _dbContext.ArticleCategories
            .Where(c => c.Id == entity.CatalogId)
            .FirstOrDefaultAsync();
        return ArticleDetailDto.FromEntity(entity, catalog);
    }

    public async Task<Article> EditAsync(Guid id, ArticleUpdateDto dto)
    {
        Article entity = await GetOwnedAsync(id);
        Guid catalogId = dto.CatalogId ?? entity.CatalogId;
        await EnsureCategoryAsync(catalogId);
        dto.ApplyTo(entity);
        entity.UpdatedTime = DateTimeOffset.UtcNow;
        await _dbSet
            .Where(a => a.Id == id)
            .ExecuteUpdateAsync(update => update
                .Set(a => a.Title, entity.Title)
                .Set(a => a.Description, entity.Description)
                .Set(a => a.Content, entity.Content)
                .Set(a => a.LanguageType, entity.LanguageType)
                .Set(a => a.ContentType, entity.ContentType)
                .Set(a => a.IsPublic, entity.IsPublic)
                .Set(a => a.IsOriginal, entity.IsOriginal)
                .Set(a => a.CatalogId, entity.CatalogId)
                .Set(a => a.UpdatedTime, entity.UpdatedTime));
        return entity;
    }

    public async Task DeleteAsync(Guid id)
    {
        await GetOwnedAsync(id);
        await DeleteOrUpdateAsync([id], true);
    }

    public override async Task<bool> HasPermissionAsync(Guid id)
    {
        var query = _dbSet.Where(q => q.Id == id);
        if (!_userContext.IsAdmin)
        {
            query = query.Where(q => q.UserId == _userContext.UserId);
        }

        return await query.AnyAsync();
    }

    private async Task<Article> GetOwnedAsync(Guid id)
    {
        if (!await HasPermissionAsync(id))
        {
            throw new BusinessException(Localizer.CMS_ArticleEditDenied, StatusCodes.Status403Forbidden);
        }

        Article? entity = await _dbSet
            .Where(a => a.Id == id)
            .FirstOrDefaultAsync();
        return entity ?? throw new BusinessException(Localizer.CMS_ArticleNotFound, StatusCodes.Status404NotFound);
    }

    private async Task EnsureCategoryAsync(Guid id)
    {
        bool exists = await _dbContext.ArticleCategories
            .Where(c => c.Id == id
                && (_userContext.IsAdmin || c.UserId == _userContext.UserId))
            .AnyAsync();
        if (!exists)
        {
            throw new BusinessException(Localizer.CMS_ArticleCategoryNotFound, StatusCodes.Status400BadRequest);
        }
    }

    private string GetCurrentAuthorName()
    {
        if (!string.IsNullOrWhiteSpace(_userContext.UserName))
        {
            return _userContext.UserName!;
        }

        if (!string.IsNullOrWhiteSpace(_userContext.Email))
        {
            return _userContext.Email!;
        }

        return _userContext.UserId.ToString();
    }
}
