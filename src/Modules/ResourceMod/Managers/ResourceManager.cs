using Share;
using EntityFramework.AppDbFactory;
using Microsoft.AspNetCore.Http;
using Perigon.PostgreSQL;
using ResourceMod.Models;
using Share.Exceptions;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;

namespace ResourceMod.Managers;

/// <summary>常规资源查询及管理。所有关系数据均通过显式查询加载。</summary>
public partial class ResourceManager(
    AppDbFactory dbContextFactory,
    ILogger<ResourceManager> logger,
    IUserContext userContext
) : ManagerBase<DefaultDbContext, Resource>(dbContextFactory, userContext, logger)
{
    private const string DescriptionPropertyName = "描述";
    private const string DescriptionPropertyNameEnglish = "Description";
    private const string DescriptionPropertyNameLowercase = "description";
    [GeneratedRegex(@"^[+-]?(?:\d+(?:\.\d*)?|\.\d+)$", RegexOptions.Compiled | RegexOptions.CultureInvariant)]
    private static partial Regex NumberRegex
    {
        get;
    }

    public async Task<PageList<ResourceItemDto>> FilterAsync(ResourceFilterDto filter)
    {
        IQueryable<Resource> query = GetVisibleQuery(_dbContext);
        var searchKey = filter.SearchKey?.Trim() ?? string.Empty;
        query = query
            .WhereNotNull(filter.EnvironmentId, r => r.EnvironmentId == filter.EnvironmentId)
            .WhereNotNull(filter.CategoryId, r => r.CategoryId == filter.CategoryId)
            .WhereNotNull(filter.GroupId, r => r.GroupId == filter.GroupId)
            .WhereNotNull(filter.DefinitionId, r => r.DefinitionId == filter.DefinitionId)
            .WhereNotNull(filter.TagName, r => r.TagNames.Contains(filter.TagName!));

        if (searchKey.Length >= 2)
        {
            query = query.Where(resource =>
                resource.Name.Contains(searchKey)
                || _dbContext.ResDefinitions.Any(definition =>
                    definition.Id == resource.DefinitionId && definition.Name.Contains(searchKey))
                || _dbContext.ResValues.Any(value =>
                    value.ResourceId == resource.Id && value.Value.Contains(searchKey))
                || resource.TagNames.Any(tag => tag.Contains(searchKey)));
        }

        var pageIndex = filter.PageIndex.GetValueOrDefault(1);
        var pageSize = filter.PageSize.GetValueOrDefault(20);
        var count = await query.CountAsync();
        var resources = await query
            .OrderByDescending(r => r.UpdatedTime)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PageList<ResourceItemDto>
        {
            Count = count,
            PageIndex = pageIndex,
            Data = await LoadResourceItemsAsync(_dbContext, resources)
        };
    }

    /// <summary>按当前用户的数据权限浏览资源卡片。</summary>
    public async Task<PageList<ResourceBrowseItemDto>> BrowseAsync(ResourceBrowseFilterDto filter)
    {
        IQueryable<Resource> query = GetVisibleQuery(_dbContext)
            .WhereNotNull(filter.EnvironmentId, resource => resource.EnvironmentId == filter.EnvironmentId)
            .WhereNotNull(filter.DefinitionId, resource => resource.DefinitionId == filter.DefinitionId)
            .WhereNotNull(filter.CategoryId, resource => resource.CategoryId == filter.CategoryId);
        var userId = _userContext.UserId;
        if (filter.FavoritesOnly)
        {
            query = query.Where(resource => _dbContext.UserFavoriteResources.Any(favorite =>
                favorite.UserId == userId && favorite.ResourceId == resource.Id));
        }

        var searchKey = filter.SearchKey?.Trim() ?? string.Empty;

        if (searchKey.Length != 0)
        {
            query = query.Where(resource =>
                resource.Name.Contains(searchKey)
                || _dbContext.ResDefinitions.Any(definition =>
                    definition.Id == resource.DefinitionId && definition.Name.Contains(searchKey))
                || _dbContext.ResValues.Any(value =>
                    value.ResourceId == resource.Id
                    && (value.PropertyNameSnapshot == DescriptionPropertyName
                        || value.PropertyNameSnapshot == DescriptionPropertyNameEnglish
                        || value.PropertyNameSnapshot == DescriptionPropertyNameLowercase)
                    && value.Value.Contains(searchKey)));
        }

        var pageIndex = filter.PageIndex.GetValueOrDefault(1);
        var pageSize = Math.Clamp(filter.PageSize.GetValueOrDefault(20), 1, 100);
        var count = await query.CountAsync();
        var resources = await query
            .OrderByDescending(resource => resource.UpdatedTime)
            .ThenBy(resource => resource.Id)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var cards = await LoadResourceBrowseItemsAsync(_dbContext, resources);
        if (cards.Count > 0)
        {
            var ids = cards.Select(card => card.Id).ToArray();
            var favoriteIds = filter.FavoritesOnly
                ? ids.ToHashSet()
                : (await _dbContext.UserFavoriteResources
                    .Where(favorite => favorite.UserId == userId && ids.Contains(favorite.ResourceId))
                    .ToListAsync()).Select(favorite => favorite.ResourceId).ToHashSet();
            foreach (var card in cards)
            {
                card.IsFavorite = favoriteIds.Contains(card.Id);
            }
        }

        return new PageList<ResourceBrowseItemDto>
        {
            Count = count,
            PageIndex = pageIndex,
            Data = cards,
        };
    }

    /// <summary>获取当前用户有权浏览的资源筛选项。</summary>
    public async Task<ResourceBrowseOptionsDto> BrowseOptionsAsync()
    {
        IQueryable<Resource> query = GetVisibleQuery(_dbContext);
        var relationIds = await query
            .Select(resource => new ResourceBrowseRelationIds
            {
                EnvironmentId = resource.EnvironmentId,
                DefinitionId = resource.DefinitionId,
                CategoryId = resource.CategoryId,
            })
            .Distinct()
            .ToListAsync();
        Guid[] environmentIds = [.. relationIds.Select(item => item.EnvironmentId).Distinct()];
        Guid[] definitionIds = [.. relationIds.Select(item => item.DefinitionId).Distinct()];
        Guid[] categoryIds = [.. relationIds.Select(item => item.CategoryId).Distinct()];

        var environments = await _dbContext.ResEnvironments
            .Where(environment => environmentIds.Contains(environment.Id))
            .OrderBy(environment => environment.Name)
            .ToListAsync();
        var definitions = await _dbContext.ResDefinitions
            .Where(definition => definitionIds.Contains(definition.Id))
            .OrderBy(definition => definition.Name)
            .ToListAsync();
        var categories = await _dbContext.ResCategories
            .Where(category => categoryIds.Contains(category.Id))
            .OrderBy(category => category.Name)
            .ToListAsync();

        return new ResourceBrowseOptionsDto
        {
            Environments = [.. environments.Select(ToBrowseOption)],
            Definitions = [.. definitions.Select(ToBrowseOption)],
            Categories = [.. categories.Select(ToBrowseOption)],
        };
    }

    private static async Task<List<ResourceBrowseItemDto>> LoadResourceBrowseItemsAsync(
        DefaultDbContext dbContext,
        List<Resource> resources)
    {
        if (resources.Count == 0)
        {
            return [];
        }

        var environmentIds = resources.Select(resource => resource.EnvironmentId).Distinct().ToArray();
        var categoryIds = resources.Select(resource => resource.CategoryId).Distinct().ToArray();
        var definitionIds = resources.Select(resource => resource.DefinitionId).Distinct().ToArray();
        var resourceIds = resources.Select(resource => resource.Id).ToArray();
        var environments = (await dbContext.ResEnvironments
            .Where(environment => environmentIds.Contains(environment.Id))
            .ToListAsync()).ToDictionary(environment => environment.Id);
        var categories = (await dbContext.ResCategories
            .Where(category => categoryIds.Contains(category.Id))
            .ToListAsync()).ToDictionary(category => category.Id);
        var definitions = (await dbContext.ResDefinitions
            .Where(definition => definitionIds.Contains(definition.Id))
            .ToListAsync()).ToDictionary(definition => definition.Id);
        var descriptions = await dbContext.ResValues
            .Where(value => resourceIds.Contains(value.ResourceId)
                && (value.PropertyNameSnapshot == DescriptionPropertyName
                    || value.PropertyNameSnapshot == DescriptionPropertyNameEnglish
                    || value.PropertyNameSnapshot == DescriptionPropertyNameLowercase))
            .OrderByDescending(value => value.UpdatedTime)
            .ToListAsync();
        var descriptionByResourceId = descriptions
            .GroupBy(value => value.ResourceId)
            .ToDictionary(group => group.Key, group => group.First().Value);

        return [.. resources.Select(resource => ResourceBrowseItemDto.FromEntity(
            resource,
            environments[resource.EnvironmentId],
            categories[resource.CategoryId],
            definitions[resource.DefinitionId],
            descriptionByResourceId.GetValueOrDefault(resource.Id)))];
    }

    private static ResourceBrowseOptionDto ToBrowseOption(ResEnvironment entity)
    {
        return new ResourceBrowseOptionDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Icon = entity.Icon,
            Color = entity.Color,
        };
    }

    private static ResourceBrowseOptionDto ToBrowseOption(ResDefinition entity)
    {
        return new ResourceBrowseOptionDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Icon = entity.Icon,
            Color = entity.Color,
        };
    }

    private static ResourceBrowseOptionDto ToBrowseOption(ResCategory entity)
    {
        return new ResourceBrowseOptionDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Icon = entity.Icon,
            Color = entity.Color,
        };
    }

    internal static async Task<List<ResourceItemDto>> LoadResourceItemsAsync(
        DefaultDbContext dbContext,
        List<Resource> resources)
    {
        if (resources.Count == 0)
        {
            return [];
        }

        var environmentIds = resources.Select(item => item.EnvironmentId).Distinct().ToArray();
        var categoryIds = resources.Select(item => item.CategoryId).Distinct().ToArray();
        var definitionIds = resources.Select(item => item.DefinitionId).Distinct().ToArray();
        Guid[] groupIds = resources
            .Select(item => item.GroupId)
            .OfType<Guid>()
            .Distinct()
            .ToArray();

        var environments = await dbContext.ResEnvironments
            .Where(item => environmentIds.Contains(item.Id))
            .ToListAsync();
        var categories = await dbContext.ResCategories
            .Where(item => categoryIds.Contains(item.Id))
            .ToListAsync();
        var definitions = await dbContext.ResDefinitions
            .Where(item => definitionIds.Contains(item.Id))
            .ToListAsync();
        List<ResGroup> groups = groupIds.Length == 0
            ? []
            : await dbContext.ResGroups
                .Where(item => groupIds.Contains(item.Id))
                .ToListAsync();

        return ToItems(resources, environments, categories, groups, definitions);
    }

    public async Task<ResourceDetailDto?> GetAsync(Guid id)
    {
        var resource = await GetVisibleQuery(_dbContext).FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new BusinessException(Localizer.Resource_AccessDenied, StatusCodes.Status403Forbidden);

        var environment = await _dbContext.ResEnvironments.FirstOrDefaultAsync(item => item.Id == resource.EnvironmentId)
            ?? throw new BusinessException(Localizer.Resource_EnvironmentNotFound, StatusCodes.Status409Conflict);
        var category = await _dbContext.ResCategories.FirstOrDefaultAsync(item => item.Id == resource.CategoryId)
            ?? throw new BusinessException(Localizer.Resource_CategoryNotFound, StatusCodes.Status409Conflict);
        ResGroup? group = resource.GroupId.HasValue
            ? await _dbContext.ResGroups.FirstOrDefaultAsync(item => item.Id == resource.GroupId.Value)
            : null;
        var definition = await _dbContext.ResDefinitions.FirstOrDefaultAsync(item => item.Id == resource.DefinitionId)
            ?? throw new BusinessException(Localizer.Resource_DefinitionNotFound, StatusCodes.Status409Conflict);
        var values = await _dbContext.ResValues.Where(value => value.ResourceId == resource.Id)
            .OrderBy(value => value.PropertyNameSnapshot)
            .ToListAsync();

        return ResourceDetailDto.FromEntity(
            resource,
            environment,
            category,
            group?.Name,
            definition.Name,
            [.. values.Select(ResourceValueDetailDto.FromEntity)]);
    }

    public Task<Resource> AddAsync(ResourceAddDto input)
    {
        return _dbContext.TransactionAsync(_ => AddAsync(_dbContext, input, saveChanges: false));
    }

    /// <summary>在指定上下文中创建资源；调用方可将它放入同一事务。</summary>
    internal async Task<Resource> AddAsync(DefaultDbContext dbContext, ResourceAddDto input, bool saveChanges)
    {
        EnsureAdmin();
        var resource = input.ToEntity();
        var values = await BuildAndValidateValuesAsync(dbContext, resource, input.Values);
        await dbContext.Resources.InsertAsync(resource);
        if (values.Count != 0)
        {
            await dbContext.ResValues.BulkInsertAsync(values);
        }

        return resource;
    }

    public async Task<bool> UpdateAsync(Guid id, ResourceUpdateDto input)
    {
        EnsureAdmin();
        var resource = await FindOwnedAsync(id)
            ?? throw new BusinessException(Localizer.Resource_NotFound, StatusCodes.Status404NotFound);
        input.ApplyTo(resource);
        var tagNames = resource.TagNames;
        return await _dbContext.TransactionAsync(async _ =>
        {
            var values = await BuildAndValidateValuesAsync(_dbContext, resource, input.Values);
            await _dbContext.Resources.Where(item => item.Id == id)
                .ExecuteUpdateAsync(setter => setter
                    .Set(item => item.Name, resource.Name)
                    .Set(item => item.EnvironmentId, input.EnvironmentId)
                    .Set(item => item.CategoryId, input.CategoryId)
                    .Set(item => item.GroupId, input.GroupId)
                    .Set(item => item.DefinitionId, input.DefinitionId)
                    .Set(item => item.TagNames, tagNames)
                    .Set(item => item.UpdatedTime, DateTimeOffset.UtcNow), cancellationToken: _);
            await _dbContext.ResValues.Where(value => value.ResourceId == id)
                .ExecuteUpdateAsync(s => s.Set(value => value.IsDeleted, true), cancellationToken: _);
            if (values.Count != 0)
            {
                await _dbContext.ResValues.BulkInsertAsync(values, cancellationToken: _);
            }

            return true;
        });
    }

    public Task<int> BatchUpdateAsync(ResourceBatchUpdateDto input)
    {
        return ExecuteBatchAsync(input.Ids, async (resources, ct) =>
        {
            if (input.EnvironmentId is null && input.CategoryId is null)
            {
                throw new BusinessException(Localizer.Resource_BatchTargetRequired, StatusCodes.Status400BadRequest);
            }

            var now = DateTimeOffset.UtcNow;
            var affected = 0;
            if (input.EnvironmentId is Guid environmentId)
            {
                if (!await _dbContext.ResEnvironments.AnyAsync(e => e.Id == environmentId, cancellationToken: ct))
                {
                    throw new BusinessException(Localizer.Resource_EnvironmentNotFound, StatusCodes.Status400BadRequest);
                }

                affected = await resources.ExecuteUpdateAsync(setter => setter
                    .Set(r => r.EnvironmentId, environmentId)
                    .Set(r => r.UpdatedTime, now), cancellationToken: ct);
            }

            if (input.CategoryId is Guid categoryId)
            {
                if (!await _dbContext.ResCategories.AnyAsync(c => c.Id == categoryId, cancellationToken: ct))
                {
                    throw new BusinessException(Localizer.Resource_CategoryNotFound, StatusCodes.Status400BadRequest);
                }

                affected = await resources.ExecuteUpdateAsync(setter => setter
                    .Set(r => r.CategoryId, categoryId)
                    .Set(r => r.UpdatedTime, now), cancellationToken: ct);

                // 只移除与目标分类不匹配的分组，保留同分类内的原分组。
                await resources.Where(r => r.GroupId != null && !_dbContext.ResGroups.Any(
                        group => group.Id == r.GroupId && group.CategoryId == categoryId))
                    .ExecuteUpdateAsync(setter => setter.Set(r => r.GroupId, (Guid?)null), cancellationToken: ct);
            }

            return affected;
        });
    }

    public Task<int> BatchDeleteAsync(ResourceBatchDeleteDto input)
    {
        return ExecuteBatchAsync(input.Ids, (resources, ct) =>
            resources.ExecuteUpdateAsync(setter => setter
                .Set(r => r.IsDeleted, true)
                .Set(r => r.UpdatedTime, DateTimeOffset.UtcNow), cancellationToken: ct));
    }

    private Task<int> ExecuteBatchAsync(
        List<Guid> ids,
        Func<IQueryable<Resource>, CancellationToken, Task<int>> execute)
    {
        EnsureAdmin();
        if (ids is not { Count: >= 1 and <= 100 } || ids.Contains(Guid.Empty))
        {
            throw new BusinessException(Localizer.Resource_BatchIdsInvalid, StatusCodes.Status400BadRequest);
        }

        Guid[] selected = [.. ids.Distinct()];
        return _dbContext.TransactionAsync(async ct =>
        {
            var resources = _dbContext.Resources.Where(r => selected.Contains(r.Id) && !r.IsDeleted);
            var affected = await execute(resources, ct);
            if (affected != selected.Length)
            {
                // 选中的资源可能已被其他管理员删除，回滚整批变更。
                throw new BusinessException(Localizer.Resource_NotFound, StatusCodes.Status404NotFound);
            }

            return affected;
        });
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        EnsureAdmin();
        _ = await FindOwnedAsync(id)
            ?? throw new BusinessException(Localizer.Resource_NotFound, StatusCodes.Status404NotFound);
        await _dbContext.Resources.Where(item => item.Id == id)
            .ExecuteUpdateAsync(setter => setter.Set(item => item.IsDeleted, true));
        return true;
    }

    public override Task<bool> HasPermissionAsync(Guid id)
    {
        return GetVisibleQuery(_dbContext).AnyAsync(r => r.Id == id);
    }

    internal IQueryable<Resource> GetVisibleQuery(DefaultDbContext dbContext)
    {
        IQueryable<Resource> query = dbContext.Resources;
        if (_userContext.IsAdmin)
        {
            return query;
        }

        var roleIds = _userContext.RoleIds.ToArray();
        return query.Where(resource => dbContext.ResPermissions.Any(permission =>
            roleIds.Contains(permission.RoleId) &&
            permission.EnvironmentId == resource.EnvironmentId && permission.CategoryId == resource.CategoryId));
    }

    private Task<Resource?> FindOwnedAsync(Guid id)
    {
        return _dbContext.Resources.FirstOrDefaultAsync(item => item.Id == id);
    }

    private static List<ResourceItemDto> ToItems(
        List<Resource> resources,
        List<ResEnvironment> environments,
        List<ResCategory> categories,
        List<ResGroup> groups,
        List<ResDefinition> definitions)
    {
        var environmentsById = environments.ToDictionary(item => item.Id);
        var categoriesById = categories.ToDictionary(item => item.Id);
        var groupNames = groups.ToDictionary(item => item.Id, item => item.Name);
        var definitionNames = definitions.ToDictionary(item => item.Id, item => item.Name);

        return [.. resources.Select(resource => ResourceItemDto.FromEntity(
            resource,
            environmentsById[resource.EnvironmentId],
            categoriesById[resource.CategoryId],
            resource.GroupId is Guid groupId ? groupNames.GetValueOrDefault(groupId) : null,
            definitionNames[resource.DefinitionId]))];
    }

    private async Task<List<ResValue>> BuildAndValidateValuesAsync(
        DefaultDbContext dbContext,
        Resource resource,
        List<ResourceValueDto> inputs)
    {
        resource.Name = NormalizeName(resource.Name);
        var environmentExists = await dbContext.ResEnvironments.AnyAsync(e => e.Id == resource.EnvironmentId);
        var categoryExists = await dbContext.ResCategories.AnyAsync(c => c.Id == resource.CategoryId);
        if (!environmentExists || !categoryExists)
        {
            throw new BusinessException(Localizer.Resource_EnvironmentOrCategoryNotFound, StatusCodes.Status400BadRequest);
        }

        var groupIsInvalid = resource.GroupId != null
            && !await dbContext.ResGroups.AnyAsync(g => g.Id == resource.GroupId && g.CategoryId == resource.CategoryId);
        if (groupIsInvalid)
        {
            throw new BusinessException(Localizer.Resource_GroupCategoryMismatch, StatusCodes.Status400BadRequest);
        }

        var (normalizedValues, propertiesById) = await ValidateValuesAsync(
            dbContext, resource.DefinitionId, inputs);

        return [.. normalizedValues.Select(input =>
        {
            var property = propertiesById[input.DefinitionPropertyId];
            return new ResValue
            {
                ResourceId = resource.Id,
                DefinitionPropertyId = property.Id,
                Value = input.Value,
                PropertyNameSnapshot = property.Name,
                ValueTypeSnapshot = property.ValueType
            };
        })];
    }

    public async Task<List<ResourceValueDto>> ValidateAndNormalizeValuesAsync(
        Guid definitionId,
        List<ResourceValueDto> inputs)
    {
        var (values, _) = await ValidateValuesAsync(_dbContext, definitionId, inputs);
        return values;
    }

    internal static async Task<(
        List<ResourceValueDto> Values,
        Dictionary<Guid, ResDefinitionProperty> Properties)> ValidateValuesAsync(
        DefaultDbContext dbContext,
        Guid definitionId,
        List<ResourceValueDto> inputs)
    {
        var maps = await dbContext.ResDefinitionPropertyMaps
            .Where(map => map.DefinitionId == definitionId)
            .OrderBy(map => map.Sort)
            .ToListAsync();
        var propertyIds = maps.Select(map => map.PropertyId).ToArray();
        var propertiesById = (await dbContext.ResDefinitionProperties
            .Where(property => propertyIds.Contains(property.Id))
            .ToListAsync())
            .ToDictionary(property => property.Id);
        var properties = maps.Select(map => propertiesById[map.PropertyId]).ToList();
        var definitionDoesNotExist = properties.Count == 0
            && !await dbContext.ResDefinitions.AnyAsync(d => d.Id == definitionId);
        if (definitionDoesNotExist)
        {
            throw new BusinessException(Localizer.Resource_DefinitionNotFound, StatusCodes.Status400BadRequest);
        }

        if (inputs.Select(v => v.DefinitionPropertyId).Distinct().Count() != inputs.Count
            || inputs.Any(v => !propertiesById.ContainsKey(v.DefinitionPropertyId)))
        {
            throw new BusinessException(Localizer.Resource_PropertyDuplicateOrUnknown, StatusCodes.Status400BadRequest);
        }

        ResDefinitionProperty? missing = properties.FirstOrDefault(p => p.IsRequired
            && inputs.All(v => v.DefinitionPropertyId != p.Id || string.IsNullOrWhiteSpace(v.Value)));
        if (missing != null)
        {
            throw new BusinessException(Localizer.Resource_PropertyRequired, StatusCodes.Status400BadRequest, missing.Name);
        }

        List<ResourceValueDto> normalized = [];
        foreach (ResourceValueDto input in inputs)
        {
            var property = propertiesById[input.DefinitionPropertyId];
            if (string.IsNullOrWhiteSpace(input.Value))
            {
                continue;
            }

            if (input.Value.Length > Math.Min(property.MaxLength, 1000))
            {
                throw new BusinessException(Localizer.Resource_PropertyTooLong, StatusCodes.Status400BadRequest, property.Name);
            }

            normalized.Add(new ResourceValueDto
            {
                DefinitionPropertyId = property.Id,
                Value = NormalizeValue(input.Value, property.ValueType, property.Name)
            });
        }

        return (normalized, propertiesById);
    }

    internal static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 200)
        {
            throw new BusinessException(Localizer.Resource_NameLengthInvalid, StatusCodes.Status400BadRequest);
        }

        return name.Trim();
    }

    private static string NormalizeValue(string value, ResValueType type, string propertyName)
    {
        var trimmed = value.Trim();
        return type switch
        {
            ResValueType.String => value,
            ResValueType.Number when NumberRegex.IsMatch(trimmed)
                && decimal.TryParse(
                    trimmed,
                    NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out var number) => number.ToString(CultureInfo.InvariantCulture),
            ResValueType.Boolean when bool.TryParse(trimmed, out var boolean) => boolean.ToString().ToLowerInvariant(),
            ResValueType.Date when DateOnly.TryParseExact(
                trimmed,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ResValueType.Uri when Uri.TryCreate(trimmed, UriKind.Absolute, out Uri? uri) => uri.AbsoluteUri,
            ResValueType.IPAddress when IPAddress.TryParse(trimmed, out IPAddress? address) => address.ToString(),
            _ => throw new BusinessException(Localizer.Resource_PropertyValueInvalid, StatusCodes.Status400BadRequest, propertyName)
        };
    }

    private void EnsureAdmin()
    {
        if (!_userContext.IsAdmin)
        {
            throw new BusinessException(Localizer.Resource_ManagementDenied, StatusCodes.Status403Forbidden);
        }
    }
}

