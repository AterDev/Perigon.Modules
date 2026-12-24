using Share;
using EntityFramework.AppDbFactory;
using Microsoft.AspNetCore.Http;
using Perigon.PostgreSQL;
using ResourceMod.Models.ResourceDtos;
using ResourceMod.Models.UserFavoriteResourceDtos;
using Share.Exceptions;

namespace ResourceMod.Managers;

/// <summary>当前用户的资源收藏管理。</summary>
public class UserFavoriteResourceManager(
    AppDbFactory dbContextFactory,
    ILogger<UserFavoriteResourceManager> logger,
    IUserContext userContext,
    ResourceManager resourceManager
) : ManagerBase<DefaultDbContext, UserFavoriteResource>(dbContextFactory, userContext, logger)
{
    private readonly ResourceManager _resourceManager = resourceManager;

    public async Task<PageList<UserFavoriteResourceItemDto>> MineAsync(UserFavoriteResourceFilterDto filter)
    {
        IQueryable<Resource> visibleResources = _resourceManager.GetVisibleQuery(_dbContext);
        IQueryable<UserFavoriteResource> query = _dbSet
            .Where(favorite => favorite.UserId == _userContext.UserId)
            .Where(favorite => visibleResources.Any(resource => resource.Id == favorite.ResourceId));
        var pageIndex = filter.PageIndex.GetValueOrDefault(1);
        var pageSize = filter.PageSize.GetValueOrDefault(20);
        var page = new PageList<UserFavoriteResourceItemDto>
        {
            Count = await query.CountAsync(),
            PageIndex = pageIndex,
            Data = []
        };
        var favorites = await query
            .OrderByDescending(favorite => favorite.CreatedTime)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        if (favorites.Count == 0)
        {
            return page;
        }

        var resourceIds = favorites.Select(item => item.ResourceId).ToArray();
        var resources = await visibleResources
            .Where(item => resourceIds.Contains(item.Id))
            .ToListAsync();
        var items = await ResourceManager.LoadResourceItemsAsync(_dbContext, resources);
        var itemsById = items.ToDictionary(item => item.Id);
        page.Data = [.. favorites
            .Where(item => itemsById.ContainsKey(item.ResourceId))
            .Select(item => UserFavoriteResourceItemDto.FromEntity(item, itemsById[item.ResourceId]))];
        return page;
    }

    public async Task<UserFavoriteResourceDetailDto> GetAsync(Guid resourceId)
    {
        var favorite = await _dbSet.FirstOrDefaultAsync(item => item.UserId == _userContext.UserId && item.ResourceId == resourceId)
            ?? throw new BusinessException(Localizer.Resource_FavoriteNotFound, StatusCodes.Status404NotFound);
        var resource = await _resourceManager.GetAsync(resourceId)
            ?? throw new BusinessException(Localizer.Resource_AccessDenied, StatusCodes.Status403Forbidden);
        return UserFavoriteResourceDetailDto.FromEntity(favorite, resource);
    }

    public async Task<UserFavoriteResource> AddAsync(UserFavoriteResourceAddDto input)
    {
        if (!await _resourceManager.GetVisibleQuery(_dbContext).AnyAsync(resource => resource.Id == input.ResourceId))
        {
            throw new BusinessException(Localizer.Resource_FavoriteDenied, StatusCodes.Status403Forbidden);
        }

        if (await _dbSet.AnyAsync(favorite => favorite.UserId == _userContext.UserId && favorite.ResourceId == input.ResourceId))
        {
            throw new BusinessException(Localizer.Resource_AlreadyFavorited, StatusCodes.Status409Conflict);
        }

        var favorite = input.ToEntity(_userContext.UserId);
        await _dbSet.InsertAsync(favorite);
        return favorite;
    }

    public async Task<bool> RemoveAsync(Guid resourceId)
    {
        var favorite = await _dbSet.FirstOrDefaultAsync(item => item.UserId == _userContext.UserId && item.ResourceId == resourceId)
            ?? throw new BusinessException(Localizer.Resource_FavoriteNotFound, StatusCodes.Status404NotFound);
        await _dbSet.Where(item => item.Id == favorite.Id)
            .ExecuteUpdateAsync(s => s.Set(item => item.IsDeleted, true));
        return true;
    }

    public override Task<bool> HasPermissionAsync(Guid id)
    {
        return _dbSet.AnyAsync(favorite => favorite.Id == id && favorite.UserId == _userContext.UserId);
    }
}
