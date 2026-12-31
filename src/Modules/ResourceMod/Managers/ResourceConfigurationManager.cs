using Share;
using Perigon.PostgreSQL.RawSql;
using EntityFramework.AppDbFactory;
using Microsoft.AspNetCore.Http;
using Perigon.PostgreSQL;
using ResourceMod.Models;
using Share.Exceptions;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace ResourceMod.Managers;

public partial class ResourceConfigurationManager(
    AppDbFactory dbContextFactory,
    ILogger<ResourceConfigurationManager> logger,
    IUserContext userContext
) : ManagerBase<DefaultDbContext, ResEnvironment>(dbContextFactory, userContext, logger)
{
    [GeneratedRegex("^[\\p{L}\\p{N}_-]+(?: [\\p{L}\\p{N}_-]+)*$", RegexOptions.Compiled | RegexOptions.CultureInvariant)]
    private static partial Regex ResourceNameRegex
    {
        get;
    }

    public async Task<List<ResEnvironment>> EnvironmentsAsync()
    {
        return await _dbContext.ResEnvironments
            .OrderBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<List<ResCategory>> CategoriesAsync()
    {
        return await _dbContext.ResCategories
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<List<ResGroup>> GroupsAsync(Guid? categoryId)
    {
        IQueryable<ResGroup> query = _dbContext.ResGroups;
        if (categoryId.HasValue)
        {
            query = query.Where(g => g.CategoryId == categoryId.Value);
        }

        return await query
            .OrderBy(g => g.Name)
            .ToListAsync();
    }

    public async Task<List<ResTag>> TagsAsync()
    {
        return await _dbContext.ResTags
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<List<ResDefinitionItemDto>> DefinitionsAsync(string? name = null)
    {
        IQueryable<ResDefinition> query = _dbContext.ResDefinitions;
        if (!string.IsNullOrWhiteSpace(name))
        {
            var searchName = name.Trim();
            query = query.Where(d => d.Name.Contains(searchName));
        }

        var definitions = await query.OrderBy(d => d.Name).ToListAsync();
        await LoadDefinitionPropertiesAsync(definitions);
        return [.. definitions.Select(ToDefinitionItemDto)];
    }

    public async Task<List<ResDefinitionPropertyItemDto>> PropertiesAsync(string? name = null)
    {
        IQueryable<ResDefinitionProperty> query = _dbContext.ResDefinitionProperties
            .OrderBy(p => p.Name);
        if (!string.IsNullOrWhiteSpace(name))
        {
            var searchName = name.Trim();
            query = query.Where(p => p.Name.Contains(searchName));
        }

        var properties = await query.ToListAsync();
        return [.. properties.Select(property => ResDefinitionPropertyItemDto.FromEntity(property))];
    }

    public async Task<ResDefinitionPropertyItemDto> AddPropertyAsync(ResDefinitionPropertyAddDto input)
    {
        EnsureAdmin();
        ValidateProperty(input.Name, input.MaxLength);
        var name = input.Name.Trim();
        await EnsurePropertyNameAvailableAsync(name, null);

        var entity = input.ToEntity();
        entity.Name = name;

        await _dbContext.ResDefinitionProperties.InsertAsync(entity);
        return ResDefinitionPropertyItemDto.FromEntity(entity);
    }

    public async Task<ResDefinitionPropertyItemDto> UpdatePropertyAsync(
        Guid id,
        ResDefinitionPropertyUpdateDto input)
    {
        EnsureAdmin();
        ValidateProperty(input.Name, input.MaxLength);

        var entity = await GetEntityAsync(
            _dbContext.ResDefinitionProperties,
            id,
            Localizer.Resource_PropertyNotFound);
        var name = input.Name.Trim();
        ResValueType valueType = input.ValueType;
        await EnsurePropertyNameAvailableAsync(name, id);
        await _dbContext.ResDefinitionProperties.Where(item => item.Id == id)
            .ExecuteUpdateAsync(s => s
                .Set(item => item.Name, name)
                .Set(item => item.ValueType, valueType)
                .Set(item => item.IsRequired, input.IsRequired)
                .Set(item => item.MaxLength, input.MaxLength));
        input.ApplyTo(entity);
        entity.Name = name;
        return ResDefinitionPropertyItemDto.FromEntity(entity);
    }

    public async Task DeletePropertyAsync(Guid id)
    {
        EnsureAdmin();

        var entity = await GetEntityAsync(
            _dbContext.ResDefinitionProperties,
            id,
            Localizer.Resource_PropertyNotFound);
        var isReferenced = await _dbContext.ResDefinitionPropertyMaps.AnyAsync(map =>
            map.PropertyId == id);
        var hasValues = await _dbContext.ResValues.AnyAsync(value =>
            value.DefinitionPropertyId == id);
        var hasUserValues = await _dbContext.UserResValues.AnyAsync(value =>
            value.DefinitionPropertyId == id);
        if (isReferenced || hasValues || hasUserValues)
        {
            throw new BusinessException(Localizer.Resource_PropertyInUse, StatusCodes.Status409Conflict);
        }

        await _dbContext.ResDefinitionProperties.Where(item => item.Id == id).ExecuteDeleteAsync();
    }

    public async Task<ResEnvironment> AddEnvironmentAsync(ResEnvironmentAddDto input)
    {
        EnsureAdmin();

        var entity = input.ToEntity();

        await _dbContext.ResEnvironments.InsertAsync(entity);

        return entity;
    }

    public async Task<ResEnvironment> UpdateEnvironmentAsync(Guid id, ResEnvironmentUpdateDto input)
    {
        EnsureAdmin();

        var entity = await GetEntityAsync(_dbContext.ResEnvironments, id, Localizer.Resource_EnvironmentNotFound);
        await _dbContext.ResEnvironments.Where(item => item.Id == id)
            .ExecuteUpdateAsync(s => s
                .Set(item => item.Name, input.Name)
                .Set(item => item.Icon, input.Icon)
                .Set(item => item.Color, input.Color));
        input.ApplyTo(entity);

        return entity;
    }

    public async Task DeleteEnvironmentAsync(Guid id)
    {
        EnsureAdmin();

        var entity = await GetEntityAsync(_dbContext.ResEnvironments, id, Localizer.Resource_EnvironmentNotFound);
        var isReferenced = await _dbContext.Resources.AnyAsync(r =>
            r.EnvironmentId == id);
        var hasPermissions = await _dbContext.ResPermissions.AnyAsync(p =>
            p.EnvironmentId == id);
        if (isReferenced || hasPermissions)
        {
            throw new BusinessException(Localizer.Resource_EnvironmentInUse, StatusCodes.Status409Conflict);
        }

        await _dbContext.ResEnvironments.Where(item => item.Id == id).ExecuteDeleteAsync();
    }

    public async Task<ResCategory> AddCategoryAsync(ResCategoryAddDto input)
    {
        EnsureAdmin();

        var codeExists = await _dbContext.ResCategories.AnyAsync(c =>
            c.CatalogCode == input.CatalogCode);
        if (codeExists)
        {
            throw new BusinessException(Localizer.Resource_CategoryCodeExists, StatusCodes.Status409Conflict);
        }

        var entity = input.ToEntity();

        await _dbContext.ResCategories.InsertAsync(entity);

        return entity;
    }

    public async Task<ResCategory> UpdateCategoryAsync(Guid id, ResCategoryUpdateDto input)
    {
        EnsureAdmin();

        var entity = await GetEntityAsync(_dbContext.ResCategories, id, Localizer.Resource_CategoryNotFound);
        var codeExists = await _dbContext.ResCategories.AnyAsync(c =>
            c.Id != id &&
            c.CatalogCode == input.CatalogCode);
        if (codeExists)
        {
            throw new BusinessException(Localizer.Resource_CategoryCodeExists, StatusCodes.Status409Conflict);
        }

        await _dbContext.ResCategories.Where(item => item.Id == id)
            .ExecuteUpdateAsync(s => s
                .Set(item => item.Name, input.Name)
                .Set(item => item.CatalogCode, input.CatalogCode)
                .Set(item => item.Icon, input.Icon)
                .Set(item => item.Color, input.Color));
        input.ApplyTo(entity);

        return entity;
    }

    public async Task DeleteCategoryAsync(Guid id)
    {
        EnsureAdmin();

        var entity = await GetEntityAsync(_dbContext.ResCategories, id, Localizer.Resource_CategoryNotFound);
        var isReferenced = await _dbContext.Resources.AnyAsync(r =>
            r.CategoryId == id);
        var hasGroups = await _dbContext.ResGroups.AnyAsync(g =>
            g.CategoryId == id);
        var hasPermissions = await _dbContext.ResPermissions.AnyAsync(p =>
            p.CategoryId == id);
        if (isReferenced || hasGroups || hasPermissions)
        {
            throw new BusinessException(Localizer.Resource_CategoryInUse, StatusCodes.Status409Conflict);
        }

        await _dbContext.ResCategories.Where(item => item.Id == id).ExecuteDeleteAsync();
    }

    public async Task<ResGroup> AddGroupAsync(ResGroupAddDto input)
    {
        EnsureAdmin();
        await EnsureCategoryAsync(input.CategoryId);

        var entity = input.ToEntity();

        await _dbContext.ResGroups.InsertAsync(entity);

        return entity;
    }

    public async Task<ResGroup> UpdateGroupAsync(Guid id, ResGroupUpdateDto input)
    {
        EnsureAdmin();
        await EnsureCategoryAsync(input.CategoryId);

        var entity = await GetEntityAsync(_dbContext.ResGroups, id, Localizer.Resource_GroupNotFound);
        await _dbContext.ResGroups.Where(item => item.Id == id)
            .ExecuteUpdateAsync(s => s
                .Set(item => item.Name, input.Name)
                .Set(item => item.Description, input.Description)
                .Set(item => item.Icon, input.Icon)
                .Set(item => item.Color, input.Color)
                .Set(item => item.CategoryId, input.CategoryId));
        input.ApplyTo(entity);

        return entity;
    }

    public async Task DeleteGroupAsync(Guid id)
    {
        EnsureAdmin();

        var entity = await GetEntityAsync(_dbContext.ResGroups, id, Localizer.Resource_GroupNotFound);
        var isReferenced = await _dbContext.Resources.AnyAsync(r =>
            r.GroupId == id);
        if (isReferenced)
        {
            throw new BusinessException(Localizer.Resource_GroupInUse, StatusCodes.Status409Conflict);
        }

        await _dbContext.ResGroups.Where(item => item.Id == id).ExecuteDeleteAsync();
    }

    public async Task<ResTag> AddTagAsync(ResTagAddDto input)
    {
        EnsureAdmin();

        var entity = input.ToEntity();

        await _dbContext.ResTags.InsertAsync(entity);

        return entity;
    }

    public async Task<ResTag> UpdateTagAsync(Guid id, ResTagUpdateDto input)
    {
        EnsureAdmin();

        var entity = await GetEntityAsync(_dbContext.ResTags, id, Localizer.Resource_TagNotFound);
        await _dbContext.ResTags.Where(item => item.Id == id)
            .ExecuteUpdateAsync(s => s
                .Set(item => item.Name, input.Name)
                .Set(item => item.Color, input.Color)
                .Set(item => item.Icon, input.Icon));
        input.ApplyTo(entity);

        return entity;
    }

    public async Task DeleteTagAsync(Guid id)
    {
        EnsureAdmin();

        var entity = await GetEntityAsync(_dbContext.ResTags, id, Localizer.Resource_TagNotFound);
        await _dbContext.ResTags.Where(item => item.Id == id).ExecuteDeleteAsync();
    }

    public Task<ResDefinitionItemDto> AddDefinitionAsync(ResDefinitionAddDto input)
    {
        return _dbContext.TransactionAsync(_ => AddDefinitionCoreAsync(input));
    }

    private async Task<ResDefinitionItemDto> AddDefinitionCoreAsync(ResDefinitionAddDto input)
    {
        EnsureAdmin();
        ValidateResourceName(input.Name);
        List<DefinitionPropertySelection> selections =
            await ResolveDefinitionPropertiesAsync(input.Properties, null);

        ResDefinition entity = new()
        {
            Name = input.Name.Trim(),
            Icon = input.Icon,
            Color = input.Color ?? "#3f51b5",
        };

        foreach (DefinitionPropertySelection selection in selections)
        {
            entity.PropertyMaps.Add(new ResDefinitionPropertyMap
            {
                DefinitionId = entity.Id,
                PropertyId = selection.Property.Id,
                Sort = selection.Sort,
            });
        }

        await _dbContext.ResDefinitions.InsertAsync(entity);
        if (entity.PropertyMaps.Count != 0)
        {
            await _dbContext.ResDefinitionPropertyMaps.BulkInsertAsync(entity.PropertyMaps);
        }

        return ToDefinitionItemDto(await GetDefinitionAsync(entity.Id));
    }

    public Task<ResDefinitionItemDto> UpdateDefinitionAsync(Guid id, ResDefinitionUpdateDto input)
    {
        return _dbContext.TransactionAsync(_ => UpdateDefinitionCoreAsync(id, input));
    }

    private async Task<ResDefinitionItemDto> UpdateDefinitionCoreAsync(Guid id, ResDefinitionUpdateDto input)
    {
        EnsureAdmin();
        ValidateResourceName(input.Name);
        var entity = await _dbContext.ResDefinitions
            .FirstOrDefaultAsync(d => d.Id == id)
            ?? throw new BusinessException(Localizer.Resource_DefinitionNotFound, StatusCodes.Status404NotFound);
        entity.PropertyMaps = await _dbContext.ResDefinitionPropertyMaps
            .Where(map => map.DefinitionId == id).OrderBy(map => map.Sort).ToListAsync();
        List<DefinitionPropertySelection> selections =
            await ResolveDefinitionPropertiesAsync(input.Properties, entity);

        entity.Name = input.Name.Trim();
        entity.Icon = input.Icon;
        var color = input.Color ?? entity.Color;

        HashSet<Guid> retainedIds = [.. selections.Select(selection => selection.Property.Id)];
        List<ResDefinitionPropertyMap> removed = [.. entity.PropertyMaps.Where(map => !retainedIds.Contains(map.PropertyId))];
        var removedPropertyIds = removed.Select(map => map.PropertyId).ToArray();
        var hasRemovedValues = removed.Count != 0 && await _dbContext.ResValues.AnyAsync(value =>
            removedPropertyIds.Contains(value.DefinitionPropertyId));
        var hasRemovedUserValues = removed.Count != 0 && await _dbContext.UserResValues.AnyAsync(value =>
            removedPropertyIds.Contains(value.DefinitionPropertyId));
        if (hasRemovedValues || hasRemovedUserValues)
        {
            throw new BusinessException(Localizer.Resource_DefinitionPropertyInUse, StatusCodes.Status409Conflict);
        }

        if (removed.Count != 0)
        {
            await _dbContext.ResDefinitionPropertyMaps
                .Where(map => map.DefinitionId == entity.Id && removedPropertyIds.Contains(map.PropertyId))
                .ExecuteDeleteAsync();
        }

        List<ResDefinitionPropertyMap> addedMaps = [];
        foreach (DefinitionPropertySelection selection in selections)
        {
            ResDefinitionPropertyMap? target = entity.PropertyMaps.FirstOrDefault(map =>
                map.PropertyId == selection.Property.Id);
            if (target is null)
            {
                addedMaps.Add(new ResDefinitionPropertyMap
                {
                    DefinitionId = entity.Id,
                    PropertyId = selection.Property.Id,
                    Sort = selection.Sort,
                });
            }
            else if (target.Sort != selection.Sort)
            {
                await _dbContext.ResDefinitionPropertyMaps.Where(map => map.Id == target.Id)
                    .ExecuteUpdateAsync(s => s.Set(map => map.Sort, selection.Sort));
                target.Sort = selection.Sort;
            }
        }

        if (addedMaps.Count != 0)
        {
            await _dbContext.ResDefinitionPropertyMaps.BulkInsertAsync(addedMaps);
        }

        var name = input.Name.Trim();
        await _dbContext.ResDefinitions.Where(item => item.Id == id)
            .ExecuteUpdateAsync(s => s
                .Set(item => item.Name, name)
                .Set(item => item.Icon, input.Icon)
                .Set(item => item.Color, color));

        return ToDefinitionItemDto(await GetDefinitionAsync(entity.Id));
    }

    public async Task DeleteDefinitionAsync(Guid id)
    {
        EnsureAdmin();

        await GetEntityAsync(_dbContext.ResDefinitions, id, Localizer.Resource_DefinitionNotFound);
        var isReferenced = await _dbContext.Resources.AnyAsync(r =>
            r.DefinitionId == id);
        var hasUserResources = await _dbContext.UserResources.AnyAsync(resource =>
            resource.DefinitionId == id);
        if (isReferenced || hasUserResources)
        {
            throw new BusinessException(Localizer.Resource_DefinitionInUse, StatusCodes.Status409Conflict);
        }

        await _dbContext.TransactionAsync(async cancellationToken =>
        {
            await _dbContext.ResDefinitionPropertyMaps
                .Where(map => map.DefinitionId == id)
                .ExecuteDeleteAsync(cancellationToken: cancellationToken);

            // 已软删除的资源仍通过外键引用定义。
            await _dbContext.ResDefinitions
                .Where(item => item.Id == id)
                .ExecuteUpdateAsync(setter => setter.Set(item => item.IsDeleted, true),
                    cancellationToken: cancellationToken);
        });
    }

    private async Task<ResDefinition> GetDefinitionAsync(Guid id)
    {
        var entity = await _dbContext.ResDefinitions
            .FirstOrDefaultAsync(d => d.Id == id)
            ?? throw new BusinessException(Localizer.Resource_DefinitionNotFound, StatusCodes.Status404NotFound);
        await LoadDefinitionPropertiesAsync([entity]);
        return entity;
    }

    private async Task LoadDefinitionPropertiesAsync(List<ResDefinition> definitions)
    {
        if (definitions.Count == 0)
        {
            return;
        }

        var definitionIds = definitions.Select(item => item.Id).ToArray();
        var maps = await _dbContext.ResDefinitionPropertyMaps
            .Where(map => definitionIds.Contains(map.DefinitionId))
            .OrderBy(map => map.Sort)
            .ToListAsync();
        var propertyIds = maps.Select(map => map.PropertyId).Distinct().ToArray();
        List<ResDefinitionProperty> properties = propertyIds.Length == 0
            ? []
            : await _dbContext.ResDefinitionProperties
                .Where(property => propertyIds.Contains(property.Id))
                .ToListAsync();

        var propertiesById = properties.ToDictionary(property => property.Id);
        ILookup<Guid, ResDefinitionPropertyMap> mapsByDefinition = maps.ToLookup(map => map.DefinitionId);
        foreach (ResDefinition definition in definitions)
        {
            definition.PropertyMaps = [.. mapsByDefinition[definition.Id]];
            foreach (ResDefinitionPropertyMap map in definition.PropertyMaps)
            {
                if (propertiesById.TryGetValue(map.PropertyId, out ResDefinitionProperty? property))
                {
                    map.Property = property;
                }
            }
        }
    }

    private async Task<List<DefinitionPropertySelection>> ResolveDefinitionPropertiesAsync(
        List<ResDefinitionPropertyDto> inputs,
        ResDefinition? definition)
    {
        HashSet<Guid> requestedIds = [.. inputs
            .Where(input => input.Id.HasValue)
            .Select(input => input.Id!.Value)];
        var requestedIdValues = requestedIds.ToArray();
        if (requestedIds.Count != inputs.Count(input => input.Id.HasValue))
        {
            throw new BusinessException(Localizer.Resource_DefinitionPropertyDuplicate, StatusCodes.Status400BadRequest);
        }

        var requestedNames = inputs
            .Select(input => NormalizeName(input.Name))
            .Where(name => name.Length != 0)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        var properties = await _dbContext.ResDefinitionProperties
            .Where(property => requestedIdValues.Contains(property.Id) || requestedNames.Contains(property.Name))
            .ToListAsync();
        var propertiesById = properties.ToDictionary(property => property.Id);
        var propertiesByName = properties.ToDictionary(property => property.Name, StringComparer.Ordinal);
        HashSet<Guid> currentPropertyIds = definition?.PropertyMaps
            .Select(map => map.PropertyId)
            .ToHashSet() ?? [];

        HashSet<Guid> sharedPropertyIds = [];
        if (definition != null && currentPropertyIds.Overlaps(requestedIds))
        {
            Guid definitionId = definition.Id;
            var sharedMaps = await _dbContext.ResDefinitionPropertyMaps
                .Where(map => requestedIdValues.Contains(map.PropertyId) && map.DefinitionId != definitionId)
                .ToListAsync();
            sharedPropertyIds = [.. sharedMaps.Select(map => map.PropertyId)];
        }

        List<DefinitionPropertySelection> selections = [];
        foreach (ResDefinitionPropertyDto input in inputs)
        {
            ValidateProperty(input.Name, input.MaxLength);
            ResDefinitionProperty property;
            if (input.Id.HasValue)
            {
                if (!propertiesById.TryGetValue(input.Id.Value, out property!))
                {
                    throw new BusinessException(Localizer.Resource_PropertyUnavailable, StatusCodes.Status400BadRequest);
                }

                if (currentPropertyIds.Contains(property.Id) && HasPropertyChanges(property, input))
                {
                    var name = NormalizeName(input.Name);
                    if (propertiesByName.TryGetValue(name, out ResDefinitionProperty? conflict) && conflict.Id != property.Id)
                    {
                        throw new BusinessException(Localizer.Resource_PropertyNameExists, StatusCodes.Status409Conflict);
                    }

                    if (sharedPropertyIds.Contains(property.Id))
                    {
                        throw new BusinessException(
                            Localizer.Resource_SharedPropertyCannotUpdate,
                            StatusCodes.Status409Conflict);
                    }

                    propertiesByName.Remove(property.Name);
                    property.Name = name;
                    propertiesByName[name] = property;
                    property.ValueType = input.ValueType;
                    property.IsRequired = input.IsRequired;
                    property.MaxLength = input.MaxLength;
                    await _dbContext.ResDefinitionProperties.Where(item => item.Id == property.Id)
                        .ExecuteUpdateAsync(s => s.Set(item => item.Name, property.Name)
                            .Set(item => item.ValueType, property.ValueType)
                            .Set(item => item.IsRequired, property.IsRequired)
                            .Set(item => item.MaxLength, property.MaxLength));
                }
            }
            else if (propertiesByName.TryGetValue(NormalizeName(input.Name), out ResDefinitionProperty? existing))
            {
                if (!MatchesProperty(existing, input))
                {
                    throw new BusinessException(
                        Localizer.Resource_PropertyNameConflict,
                        StatusCodes.Status409Conflict);
                }

                property = existing;
            }
            else
            {
                property = new ResDefinitionProperty
                {
                    Name = input.Name.Trim(),
                    ValueType = input.ValueType,
                    IsRequired = input.IsRequired,
                    MaxLength = input.MaxLength,
                };
                await _dbContext.ResDefinitionProperties.InsertAsync(property);
                propertiesByName[NormalizeName(property.Name)] = property;
            }

            selections.Add(new DefinitionPropertySelection(property, input.Sort));
        }

        var hasDuplicateName = selections
            .GroupBy(selection => selection.Property.Name, StringComparer.Ordinal)
            .Any(group => group.Count() > 1);
        if (hasDuplicateName)
        {
            throw new BusinessException(Localizer.Resource_DefinitionPropertyDuplicate, StatusCodes.Status400BadRequest);
        }

        return selections;
    }

    private async Task EnsurePropertyNameAvailableAsync(string name, Guid? exceptId)
    {
        var normalizedName = NormalizeName(name);
        var exists = exceptId is Guid excludedId
            ? await _dbContext.ResDefinitionProperties.AnyAsync(property =>
                property.Id != excludedId && property.Name == normalizedName)
            : await _dbContext.ResDefinitionProperties.AnyAsync(property =>
                property.Name == normalizedName);
        if (exists)
        {
            throw new BusinessException(Localizer.Resource_PropertyNameExists, StatusCodes.Status409Conflict);
        }
    }

    private static ResDefinitionItemDto ToDefinitionItemDto(ResDefinition definition)
    {
        List<ResDefinitionPropertyItemDto> properties = [.. definition.PropertyMaps
            .OrderBy(map => map.Sort)
            .Where(map => map.Property is not null)
            .Select(map => ResDefinitionPropertyItemDto.FromEntity(map.Property, map.Sort))];
        return ResDefinitionItemDto.FromEntity(definition, properties);
    }

    private static bool HasPropertyChanges(ResDefinitionProperty property, ResDefinitionPropertyDto input)
    {
        return !string.Equals(property.Name, input.Name.Trim(), StringComparison.Ordinal) ||
            property.ValueType != input.ValueType ||
            property.IsRequired != input.IsRequired ||
            property.MaxLength != input.MaxLength;
    }

    private static bool MatchesProperty(ResDefinitionProperty property, ResDefinitionPropertyDto input)
    {
        return string.Equals(property.Name, input.Name.Trim(), StringComparison.Ordinal) &&
            property.ValueType == input.ValueType &&
            property.IsRequired == input.IsRequired &&
            property.MaxLength == input.MaxLength;
    }

    private static void ValidateProperty(string name, int maxLength)
    {
        ValidateResourceName(name);
        if (maxLength is < 1 or > 1000)
        {
            throw new BusinessException(Localizer.Resource_PropertyInvalid, StatusCodes.Status400BadRequest);
        }
    }

    private static void ValidateResourceName(string? name)
    {
        var value = name?.Trim() ?? string.Empty;
        if (value.Length == 0 || value.Length > 60 || !ResourceNameRegex.IsMatch(value))
        {
            throw new BusinessException(Localizer.Resource_NameInvalid, StatusCodes.Status400BadRequest);
        }
    }

    private static string NormalizeName(string? name)
    {
        return name?.Trim() ?? string.Empty;
    }

    private sealed record DefinitionPropertySelection(ResDefinitionProperty Property, int Sort);

    public async Task<ResPermissionItemDto> GetPermissionsAsync(Guid roleId)
    {
        EnsurePermissionAdmin(roleId);
        var grants = await _dbContext.ResPermissions.Where(p => p.RoleId == roleId).ToListAsync();
        var environments = grants.Select(p => p.EnvironmentId).Distinct().ToList();
        var categories = grants.Select(p => p.CategoryId).Distinct().ToList();
        return new ResPermissionItemDto
        {
            RoleId = roleId,
            EnvironmentIds = environments,
            CategoryIds = categories,
            HasPartialAccess = grants.DistinctBy(p => (p.EnvironmentId, p.CategoryId)).Count()
                < (long)environments.Count * categories.Count
        };
    }

    public Task<bool> SetPermissionsAsync(ResPermissionUpdateDto input)
    {
        EnsurePermissionAdmin(input.RoleId);
        Guid[] environments = [.. input.EnvironmentIds.Distinct()];
        Guid[] categories = [.. input.CategoryIds.Distinct()];
        return _dbContext.TransactionAsync(async ct =>
        {
            // 串行化同一角色的替换，即使该角色尚无授权记录。
            await _dbContext.SqlCommand(
                $"SELECT pg_advisory_xact_lock(hashtextextended({input.RoleId}::text, 17))").ExecuteAsync();
            if (await _dbContext.ResEnvironments.Where(e => environments.Contains(e.Id)).CountAsync() != environments.Length
                || await _dbContext.ResCategories.Where(c => categories.Contains(c.Id)).CountAsync() != categories.Length)
            {
                throw new BusinessException(Localizer.Resource_EnvironmentOrCategoryNotFound, StatusCodes.Status400BadRequest);
            }

            await _dbContext.ResPermissions.Where(p => p.RoleId == input.RoleId)
                .ExecuteDeleteAsync(cancellationToken: ct);
            if (environments.Length > 0 && categories.Length > 0)
            {
                var grants = environments.SelectMany(environmentId => categories.Select(categoryId => new ResPermission
                {
                    RoleId = input.RoleId,
                    EnvironmentId = environmentId,
                    CategoryId = categoryId
                }));
                await _dbContext.ResPermissions.BulkInsertAsync(grants.ToList(), cancellationToken: ct);
            }

            return true;
        });
    }

    private void EnsurePermissionAdmin(Guid roleId)
    {
        EnsureAdmin();
        // 角色由宿主提供，模块仅依赖其标识。
        if (roleId == Guid.Empty)
        {
            throw new BusinessException(Localizer.Resource_RoleRequired, StatusCodes.Status400BadRequest);
        }
    }

    public override Task<bool> HasPermissionAsync(Guid id)
    {
        return Task.FromResult(_userContext.IsAdmin);
    }

    private async Task EnsureCategoryAsync(Guid id)
    {
        var categoryExists = await _dbContext.ResCategories.AnyAsync(c =>
            c.Id == id);
        if (!categoryExists)
        {
            throw new BusinessException(Localizer.Resource_CategoryNotFound, StatusCodes.Status400BadRequest);
        }
    }

    private void EnsureAdmin()
    {
        if (!_userContext.IsAdmin)
        {
            throw new BusinessException(Localizer.Resource_ManagementDenied, StatusCodes.Status403Forbidden);
        }
    }

    private static async Task<T> GetEntityAsync<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(
        DbSet<T> set, Guid id, string message)
        where T : EntityBase, new()
    {
        return await set.FirstOrDefaultAsync(e => e.Id == id)
            ?? throw new BusinessException(message, StatusCodes.Status404NotFound);
    }
}
