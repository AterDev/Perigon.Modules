using EntityFramework.AppDbFactory;
using SystemMod.Models.SysDataScopeDtos;
using SystemMod.Models.SysDataScopeGroupDtos;
using SystemMod.Models.SysUserDataScopeGroupDtos;

namespace SystemMod.Managers;

/// <summary>
/// 管理数据权限组及其用户成员。
/// </summary>
public class SysDataScopeGroupManager(
    AppDbFactory dbContextFactory,
    ILogger<SysDataScopeGroupManager> logger,
    IUserContext userContext
) : ManagerBase<DefaultDbContext, SysDataScopeGroup>(dbContextFactory, userContext, logger)
{
    public async Task<PageList<SysDataScopeGroupItemDto>> FilterAsync(
        SysDataScopeGroupFilterDto filter
    )
    {
        Queryable = Queryable
            .WhereNotNull(filter.Name, group => group.Name.Contains(filter.Name!))
            .WhereNotNull(filter.IsEnabled, group => group.IsEnabled == filter.IsEnabled);

        return await PageListAsync<SysDataScopeGroupFilterDto, SysDataScopeGroupItemDto>(filter, MapItem);
    }

    public async Task<SysDataScopeGroupDetailDto?> GetAsync(Guid id)
    {
        SysDataScopeGroup? group = await _dbSet
            .Where(item => item.Id == id)
            .SingleOrDefaultAsync();
        if (group is null)
        {
            return null;
        }

        group.DataScopes = await _dbContext.SysDataScopes
            .Where(scope => scope.GroupId == id)
            .ToListAsync();

        var groupLinks = await _dbContext.SysUserDataScopeGroups
            .Where(link => link.DataScopeGroupId == id)
            .ToListAsync();
        var userIds = await GetAvailableUserIdsAsync(groupLinks.Select(link => link.UserId));
        return MapDetail(group, userIds);
    }

    public async Task<SysDataScopeGroup> AddAsync(SysDataScopeGroupAddDto dto)
    {
        SysDataScopeGroup entity = dto.ToEntity();
        entity.Name = dto.Name.Trim();
        await InsertAsync(entity);
        return entity;
    }

    public async Task<SysDataScopeGroup> UpdateAsync(Guid id, SysDataScopeGroupUpdateDto dto)
    {
        SysDataScopeGroup current = await _dbSet.Where(group => group.Id == id).SingleOrDefaultAsync()
            ?? throw new BusinessException(Localizer.System_NotFoundResource, StatusCodes.Status404NotFound);

        dto.ApplyTo(current);
        if (dto.Name is not null)
        {
            current.Name = current.Name.Trim();
        }

        await _dbSet
            .Where(group => group.Id == id)
            .ExecuteUpdateAsync(update => update
                .Set(group => group.Name, current.Name)
                .Set(group => group.Description, current.Description)
                .Set(group => group.IsEnabled, current.IsEnabled));
        return current;
    }

    public async Task<List<Guid>> GetUserIdsAsync(Guid groupId)
    {
        await EnsureGroupExistsAsync(groupId);
        var links = await _dbContext.SysUserDataScopeGroups
            .Where(link => link.DataScopeGroupId == groupId)
            .ToListAsync();
        return await GetAvailableUserIdsAsync(links.Select(link => link.UserId));
    }

    /// <summary>
    /// 将用户成员整体替换为指定列表，并验证成员存在。
    /// </summary>
    public async Task SetUsersAsync(Guid groupId, SysUserDataScopeGroupSetUsersDto dto)
    {
        await ExecuteInTransactionAsync(async () =>
        {
            await EnsureGroupExistsAsync(groupId);
            Guid[] userIds = dto.UserIds.Distinct().ToArray();
            if (userIds.Length > 0)
            {
                int userCount = await _dbContext.SysUsers
                    .Where(user => userIds.Contains(user.Id))
                    .CountAsync();
                if (userCount != userIds.Length)
                {
                    throw new BusinessException(Localizer.System_DataScopeGroupUsersNotFound,
                        StatusCodes.Status400BadRequest);
                }
            }

            await _dbContext.SysUserDataScopeGroups
                .Where(link => link.DataScopeGroupId == groupId)
                .ExecuteDeleteAsync();

            await _dbContext.SysUserDataScopeGroups.BulkInsertAsync(userIds.Select(userId => new SysUserDataScopeGroup
            {
                UserId = userId,
                DataScopeGroupId = groupId,
            }));
            return true;
        });
    }

    public async Task<List<SysUserDataScopeGroupItemDto>> GetUserDataScopeGroupsAsync(Guid userId)
    {
        var groups = await _dbContext.SysDataScopeGroups
            .Where(group => group.IsEnabled && _dbContext.SysUserDataScopeGroups.Any(link =>
                link.UserId == userId && link.DataScopeGroupId == group.Id))
            .ToListAsync();
        if (groups.Count == 0)
        {
            return [];
        }

        var groupIds = groups.Select(group => group.Id).ToArray();
        var scopes = await _dbContext.SysDataScopes
            .Where(scope => groupIds.Contains(scope.GroupId))
            .ToListAsync();
        var scopesByGroup = scopes.ToLookup(scope => scope.GroupId);
        foreach (var group in groups)
        {
            group.DataScopes = scopesByGroup[group.Id].ToList();
        }

        return groups.Select(SysUserDataScopeGroupItemDto.FromEntity).ToList();
    }

    public async Task<int> DeleteAsync(Guid id)
    {
        await EnsureGroupExistsAsync(id);

        bool hasScopes = await _dbContext.SysDataScopes.Where(scope => scope.GroupId == id).AnyAsync();
        bool hasUsers = await _dbContext.SysUserDataScopeGroups.Where(link => link.DataScopeGroupId == id).AnyAsync();
        if (hasScopes || hasUsers)
        {
            throw new BusinessException(
                Localizer.System_DataScopeGroupDeleteBlocked,
                StatusCodes.Status409Conflict);
        }

        return await DeleteOrUpdateAsync([id], false);
    }

    public override Task<bool> HasPermissionAsync(Guid id)
    {
        return _dbSet.Where(group => group.Id == id).AnyAsync();
    }

    private async Task EnsureGroupExistsAsync(Guid groupId)
    {
        if (!await HasPermissionAsync(groupId))
        {
            throw new BusinessException(Localizer.System_NotFoundResource, StatusCodes.Status404NotFound);
        }
    }

    private static SysDataScopeGroupItemDto MapItem(SysDataScopeGroup group)
    {
        return SysDataScopeGroupItemDto.FromEntity(group);
    }

    private static SysDataScopeGroupDetailDto MapDetail(SysDataScopeGroup group, List<Guid> userIds)
    {
        return SysDataScopeGroupDetailDto.FromEntity(group, userIds);
    }

    private async Task<List<Guid>> GetAvailableUserIdsAsync(IEnumerable<Guid> userIds)
    {
        Guid[] requestedIds = userIds.ToArray();
        if (requestedIds.Length == 0)
        {
            return [];
        }

        var availableIds = (await _dbContext.SysUsers
            .Where(user => requestedIds.Contains(user.Id))
            .ToListAsync())
            .Select(user => user.Id)
            .ToHashSet();
        return requestedIds.Where(availableIds.Contains).ToList();
    }

}
