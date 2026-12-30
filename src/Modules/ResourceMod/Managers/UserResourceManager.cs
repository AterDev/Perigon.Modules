using Share;
using EntityFramework.AppDbFactory;
using Microsoft.AspNetCore.Http;
using Perigon.PostgreSQL;
using ResourceMod.Models;
using Share.Exceptions;

namespace ResourceMod.Managers;

/// <summary>用户资源提交和公开申请审核。</summary>
public class UserResourceManager(
    AppDbFactory dbContextFactory,
    ILogger<UserResourceManager> logger,
    IUserContext userContext,
    ResourceManager resourceManager
) : ManagerBase<DefaultDbContext, UserResource>(dbContextFactory, userContext, logger)
{
    private readonly ResourceManager _resourceManager = resourceManager;

    public Task<PageList<UserResourceItemDto>> MineAsync(UserResourceFilterDto filter)
    {
        return PageAsync(_dbSet.Where(resource => resource.UserId == _userContext.UserId), filter);
    }

    public Task<PageList<UserResourceItemDto>> ReviewListAsync(UserResourceFilterDto filter)
    {
        EnsureAdmin();
        var query = _dbSet.Where(resource => resource.Status == UserResourceStatus.ApplyPublic
            && resource.AuditStatus == UserResourceAuditStatus.Pending);
        return PageAsync(query, filter);
    }

    public async Task<UserResourceDetailDto?> GetAsync(Guid id)
    {
        var resource = await _dbSet.FirstOrDefaultAsync(item => item.Id == id &&
            (item.UserId == _userContext.UserId || (_userContext.IsAdmin && item.Status == UserResourceStatus.ApplyPublic)))
            ?? throw new BusinessException(Localizer.Resource_UserResourceAccessDenied, StatusCodes.Status403Forbidden);

        var definition = await _dbContext.ResDefinitions.FirstOrDefaultAsync(item => item.Id == resource.DefinitionId)
            ?? throw new BusinessException(Localizer.Resource_DefinitionNotFound, StatusCodes.Status409Conflict);
        var values = await _dbContext.UserResValues.Where(item => item.UserResourceId == id)
            .OrderBy(item => item.CreatedTime).ToListAsync();
        return UserResourceDetailDto.FromEntity(resource, definition.Name, values);
    }

    public async Task<UserResource> AddAsync(UserResourceAddDto input)
    {
        ValidateStatus(input.Status);
        var (values, properties) = await ResourceManager.ValidateValuesAsync(
            _dbContext, input.DefinitionId, input.Values);
        var resource = input.ToEntity(_userContext.UserId);
        resource.Name = ResourceManager.NormalizeName(input.Name);
        resource.AuditStatus = GetAuditStatus(input.Status);
        List<UserResValue> entities = BuildValues(resource.Id, values, properties);
        return await _dbContext.TransactionAsync(async _ =>
        {
            await _dbSet.InsertAsync(resource, cancellationToken: _);
            if (entities.Count != 0)
            {
                await _dbContext.UserResValues.BulkInsertAsync(entities, cancellationToken: _);
            }

            return resource;
        });
    }

    public async Task<bool> UpdateAsync(Guid id, UserResourceUpdateDto input)
    {
        ValidateStatus(input.Status);
        var resource = await GetOwnedEntityAsync(id);
        if (resource.AuditStatus == UserResourceAuditStatus.Approved)
        {
            throw new BusinessException(Localizer.Resource_ApprovedUserResourceCannotUpdate, StatusCodes.Status409Conflict);
        }

        var (values, properties) = await ResourceManager.ValidateValuesAsync(
            _dbContext, input.DefinitionId, input.Values);
        List<UserResValue> entities = BuildValues(id, values, properties);
        var name = ResourceManager.NormalizeName(input.Name);
        UserResourceStatus status = input.Status;
        UserResourceAuditStatus auditStatus = GetAuditStatus(input.Status);
        DateTimeOffset now = DateTimeOffset.UtcNow;
        return await _dbContext.TransactionAsync(async _ =>
        {
            await _dbSet.Where(item => item.Id == id)
                .ExecuteUpdateAsync(s => s.Set(item => item.DefinitionId, input.DefinitionId)
                    .Set(item => item.Name, name)
                    .Set(item => item.Status, status)
                    .Set(item => item.AuditStatus, auditStatus)
                    .Set(item => item.ApprovedResourceId, (Guid?)null)
                    .Set(item => item.ReviewComment, (string?)null)
                    .Set(item => item.UpdatedTime, now), cancellationToken: _);
            await _dbContext.UserResValues.Where(value => value.UserResourceId == id)
                .ExecuteUpdateAsync(s => s.Set(value => value.IsDeleted, true), cancellationToken: _);
            if (entities.Count != 0)
            {
                await _dbContext.UserResValues.BulkInsertAsync(entities, cancellationToken: _);
            }

            return true;
        });
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var resource = await GetOwnedEntityAsync(id);
        if (resource.AuditStatus == UserResourceAuditStatus.Approved)
        {
            throw new BusinessException(Localizer.Resource_ApprovedUserResourceCannotDelete, StatusCodes.Status409Conflict);
        }

        DateTimeOffset now = DateTimeOffset.UtcNow;
        return await _dbContext.TransactionAsync(async _ =>
        {
            await _dbContext.UserResValues.Where(value => value.UserResourceId == id)
                .ExecuteUpdateAsync(s => s.Set(value => value.IsDeleted, true)
                    .Set(value => value.UpdatedTime, now), cancellationToken: _);
            await _dbSet.Where(item => item.Id == id)
                .ExecuteUpdateAsync(s => s.Set(item => item.IsDeleted, true)
                    .Set(item => item.UpdatedTime, now), cancellationToken: _);
            return true;
        });
    }

    public async Task<bool> ApproveAsync(Guid id, UserResourceReviewDto input)
    {
        EnsureAdmin();
        var comment = NormalizeComment(input.ReviewComment);
        return await _dbContext.TransactionAsync(async _ =>
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;
            var claimed = await _dbSet.Where(resource => resource.Id == id
                && resource.Status == UserResourceStatus.ApplyPublic
                && resource.AuditStatus == UserResourceAuditStatus.Pending)
                .ExecuteUpdateAsync(s => s.Set(resource => resource.AuditStatus, UserResourceAuditStatus.Approved)
                    .Set(resource => resource.ReviewComment, comment)
                    .Set(resource => resource.UpdatedTime, now), cancellationToken: _);
            if (claimed == 0)
            {
                var current = await _dbSet.FirstOrDefaultAsync(resource => resource.Id == id, cancellationToken: _)
                    ?? throw new BusinessException(Localizer.Resource_PublicationRequestNotFound, StatusCodes.Status404NotFound);

                if (current.AuditStatus == UserResourceAuditStatus.Approved && current.ApprovedResourceId.HasValue)
                {
                    return true;
                }

                throw new BusinessException(Localizer.Resource_PublicationRequestUnavailable, StatusCodes.Status409Conflict);
            }
            var resource = await _dbSet.FirstOrDefaultAsync(item => item.Id == id, cancellationToken: _)
                ?? throw new BusinessException(Localizer.Resource_PublicationRequestUnavailable, StatusCodes.Status409Conflict);
            var values = await _dbContext.UserResValues.Where(value => value.UserResourceId == id)
                .OrderBy(value => value.CreatedTime)
                .ToListAsync(cancellationToken: _);
            var created = await _resourceManager.AddAsync(_dbContext, new ResourceAddDto
            {
                Name = input.Name,
                EnvironmentId = input.EnvironmentId,
                CategoryId = input.CategoryId,
                GroupId = input.GroupId,
                DefinitionId = resource.DefinitionId,
                TagNames = input.TagNames,
                Values = [.. values.Select(ResourceValueDto.FromEntity)]
            }, saveChanges: false);
            await _dbSet.Where(item => item.Id == id)
                .ExecuteUpdateAsync(s => s.Set(item => item.ApprovedResourceId, created.Id)
                    .Set(item => item.UpdatedTime, now), cancellationToken: _);
            return true;
        });
    }

    public async Task<bool> RejectAsync(Guid id, UserResourceRejectDto input)
    {
        EnsureAdmin();
        _ = await GetPendingAsync(id);
        var comment = NormalizeComment(input.ReviewComment);
        await _dbSet.Where(item => item.Id == id)
            .ExecuteUpdateAsync(s => s.Set(item => item.AuditStatus, UserResourceAuditStatus.Rejected)
                .Set(item => item.ReviewComment, comment)
                .Set(item => item.UpdatedTime, DateTimeOffset.UtcNow));
        return true;
    }

    public override Task<bool> HasPermissionAsync(Guid id)
    {
        return _dbSet.AnyAsync(resource => resource.Id == id &&
            (resource.UserId == _userContext.UserId || (_userContext.IsAdmin && resource.Status == UserResourceStatus.ApplyPublic)));
    }

    private async Task<PageList<UserResourceItemDto>> PageAsync(IQueryable<UserResource> query, UserResourceFilterDto filter)
    {
        query = query
            .WhereNotNull(filter.Status, resource => resource.Status == filter.Status)
            .WhereNotNull(filter.AuditStatus, resource => resource.AuditStatus == filter.AuditStatus);
        var pageIndex = filter.PageIndex.GetValueOrDefault(1);
        var pageSize = filter.PageSize.GetValueOrDefault(20);
        var page = new PageList<UserResourceItemDto>
        {
            Count = await query.CountAsync(),
            PageIndex = pageIndex,
            Data = []
        };
        var resources = await query
            .OrderByDescending(resource => resource.UpdatedTime)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        if (resources.Count == 0)
        {
            return page;
        }

        var definitionIds = resources.Select(item => item.DefinitionId).Distinct().ToArray();
        var definitions = await _dbContext.ResDefinitions
            .Where(item => definitionIds.Contains(item.Id))
            .ToListAsync();
        var names = definitions.ToDictionary(item => item.Id, item => item.Name);
        page.Data = [.. resources.Select(resource => UserResourceItemDto.FromEntity(resource, names[resource.DefinitionId]))];
        return page;
    }

    private async Task<UserResource> GetOwnedEntityAsync(Guid id)
    {
        return await _dbSet.FirstOrDefaultAsync(resource => resource.Id == id && resource.UserId == _userContext.UserId)
            ?? throw new BusinessException(Localizer.Resource_UserResourceNotFound, StatusCodes.Status404NotFound);
    }

    private async Task<UserResource> GetPendingAsync(Guid id)
    {
        return await _dbSet.FirstOrDefaultAsync(resource => resource.Id == id
                && resource.Status == UserResourceStatus.ApplyPublic
                && resource.AuditStatus == UserResourceAuditStatus.Pending)
            ?? throw new BusinessException(Localizer.Resource_PublicationRequestUnavailable, StatusCodes.Status409Conflict);
    }

    private static List<UserResValue> BuildValues(
        Guid userResourceId,
        List<ResourceValueDto> normalizedValues,
        Dictionary<Guid, ResDefinitionProperty> lookup)
    {
        return [.. normalizedValues.Select(value =>
        {
            var property = lookup[value.DefinitionPropertyId];
            return new UserResValue
            {
                UserResourceId = userResourceId,
                DefinitionPropertyId = property.Id,
                Value = value.Value,
                PropertyNameSnapshot = property.Name,
                ValueTypeSnapshot = property.ValueType
            };
        })];
    }

    private static UserResourceAuditStatus GetAuditStatus(UserResourceStatus status)
    {
        return status == UserResourceStatus.ApplyPublic ? UserResourceAuditStatus.Pending : UserResourceAuditStatus.NotRequired;
    }
    private static string? NormalizeComment(string? comment)
    {
        return string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
    }
    private static void ValidateStatus(UserResourceStatus status)
    {
        if (status is not UserResourceStatus.Private and not UserResourceStatus.ApplyPublic)
        {
            throw new BusinessException(Localizer.Resource_UserResourceStatusInvalid, StatusCodes.Status400BadRequest);
        }
    }
    private void EnsureAdmin()
    {
        if (!_userContext.IsAdmin)
        {
            throw new BusinessException(Localizer.Resource_UserResourceReviewDenied, StatusCodes.Status403Forbidden);
        }
    }
}

