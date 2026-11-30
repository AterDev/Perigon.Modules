using ResourceMod.Managers;
using ResourceMod.Models.ResCategoryDtos;
using ResourceMod.Models.ResDefinitionDtos;
using ResourceMod.Models.ResDefinitionPropertyDtos;
using ResourceMod.Models.ResEnvironmentDtos;
using ResourceMod.Models.ResGroupDtos;
using ResourceMod.Models.ResPermissionDtos;
using ResourceMod.Models.ResTagDtos;
using Share.Implement;

namespace ApiService.Endpoints.ResourceMod;

/// <summary>资源基础配置 Minimal API endpoints.</summary>
public sealed class ResourceConfigurationEndpoints : RestEndpointBase
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = MapGroup(endpoints, "/api/ResourceConfiguration", "ResourceConfiguration", WebConst.User);
        group.MapGet("environments", EnvironmentsAsync);
        group.MapPost("environments", AddEnvironmentAsync);
        group.MapPut("environments/{id:guid}", UpdateEnvironmentAsync);
        group.MapDelete("environments/{id:guid}", DeleteEnvironmentAsync);
        group.MapGet("categories", CategoriesAsync);
        group.MapPost("categories", AddCategoryAsync);
        group.MapPut("categories/{id:guid}", UpdateCategoryAsync);
        group.MapDelete("categories/{id:guid}", DeleteCategoryAsync);
        group.MapGet("groups", GroupsAsync);
        group.MapPost("groups", AddGroupAsync);
        group.MapPut("groups/{id:guid}", UpdateGroupAsync);
        group.MapDelete("groups/{id:guid}", DeleteGroupAsync);
        group.MapGet("tags", TagsAsync);
        group.MapPost("tags", AddTagAsync);
        group.MapPut("tags/{id:guid}", UpdateTagAsync);
        group.MapDelete("tags/{id:guid}", DeleteTagAsync);
        group.MapGet("properties", PropertiesAsync);
        group.MapPost("properties", AddPropertyAsync);
        group.MapPut("properties/{id:guid}", UpdatePropertyAsync);
        group.MapDelete("properties/{id:guid}", DeletePropertyAsync);
        group.MapGet("definitions", DefinitionsAsync);
        group.MapPost("definitions", AddDefinitionAsync);
        group.MapPut("definitions/{id:guid}", UpdateDefinitionAsync);
        group.MapDelete("definitions/{id:guid}", DeleteDefinitionAsync);
        group.MapGet("permissions", PermissionsAsync);
        group.MapPut("permissions", SetPermissionsAsync);
    }

    /// <summary>查询资源环境。</summary>
    public static async Task<List<ResEnvironmentItemDto>> EnvironmentsAsync(ResourceConfigurationManager manager)
    {
        var entities = await manager.EnvironmentsAsync();
        return entities.Select(ResEnvironmentItemDto.FromEntity).ToList();
    }
    /// <summary>创建资源环境。</summary>
    public static async Task<ResEnvironmentItemDto> AddEnvironmentAsync(ResEnvironmentAddDto input, ResourceConfigurationManager manager)
    {
        return ResEnvironmentItemDto.FromEntity(await manager.AddEnvironmentAsync(input));
    }
    /// <summary>更新资源环境。</summary>
    public static async Task<ResEnvironmentItemDto> UpdateEnvironmentAsync(Guid id, ResEnvironmentUpdateDto input, ResourceConfigurationManager manager)
    {
        return ResEnvironmentItemDto.FromEntity(await manager.UpdateEnvironmentAsync(id, input));
    }
    /// <summary>删除资源环境。</summary>
    public static Task DeleteEnvironmentAsync(Guid id, ResourceConfigurationManager manager)
    {
        return manager.DeleteEnvironmentAsync(id);
    }

    /// <summary>查询资源分类。</summary>
    public static async Task<List<ResCategoryItemDto>> CategoriesAsync(ResourceConfigurationManager manager)
    {
        var entities = await manager.CategoriesAsync();
        return entities.Select(ResCategoryItemDto.FromEntity).ToList();
    }
    /// <summary>创建资源分类。</summary>
    public static async Task<ResCategoryItemDto> AddCategoryAsync(ResCategoryAddDto input, ResourceConfigurationManager manager)
    {
        return ResCategoryItemDto.FromEntity(await manager.AddCategoryAsync(input));
    }
    /// <summary>更新资源分类。</summary>
    public static async Task<ResCategoryItemDto> UpdateCategoryAsync(Guid id, ResCategoryUpdateDto input, ResourceConfigurationManager manager)
    {
        return ResCategoryItemDto.FromEntity(await manager.UpdateCategoryAsync(id, input));
    }
    /// <summary>删除资源分类。</summary>
    public static Task DeleteCategoryAsync(Guid id, ResourceConfigurationManager manager)
    {
        return manager.DeleteCategoryAsync(id);
    }

    /// <summary>查询资源分组。</summary>
    public static async Task<List<ResGroupItemDto>> GroupsAsync(Guid? categoryId, ResourceConfigurationManager manager)
    {
        var entities = await manager.GroupsAsync(categoryId);
        return entities.Select(ResGroupItemDto.FromEntity).ToList();
    }
    /// <summary>创建资源分组。</summary>
    public static async Task<ResGroupItemDto> AddGroupAsync(ResGroupAddDto input, ResourceConfigurationManager manager)
    {
        return ResGroupItemDto.FromEntity(await manager.AddGroupAsync(input));
    }
    /// <summary>更新资源分组。</summary>
    public static async Task<ResGroupItemDto> UpdateGroupAsync(Guid id, ResGroupUpdateDto input, ResourceConfigurationManager manager)
    {
        return ResGroupItemDto.FromEntity(await manager.UpdateGroupAsync(id, input));
    }
    /// <summary>删除资源分组。</summary>
    public static Task DeleteGroupAsync(Guid id, ResourceConfigurationManager manager)
    {
        return manager.DeleteGroupAsync(id);
    }

    /// <summary>查询资源标签。</summary>
    public static async Task<List<ResTagItemDto>> TagsAsync(ResourceConfigurationManager manager)
    {
        var entities = await manager.TagsAsync();
        return entities.Select(ResTagItemDto.FromEntity).ToList();
    }
    /// <summary>创建资源标签。</summary>
    public static async Task<ResTagItemDto> AddTagAsync(ResTagAddDto input, ResourceConfigurationManager manager)
    {
        return ResTagItemDto.FromEntity(await manager.AddTagAsync(input));
    }
    /// <summary>更新资源标签。</summary>
    public static async Task<ResTagItemDto> UpdateTagAsync(Guid id, ResTagUpdateDto input, ResourceConfigurationManager manager)
    {
        return ResTagItemDto.FromEntity(await manager.UpdateTagAsync(id, input));
    }
    /// <summary>删除资源标签。</summary>
    public static Task DeleteTagAsync(Guid id, ResourceConfigurationManager manager)
    {
        return manager.DeleteTagAsync(id);
    }

    /// <summary>查询资源定义属性。</summary>
    public static Task<List<ResDefinitionPropertyItemDto>> PropertiesAsync(string? name, ResourceConfigurationManager manager)
    {
        return manager.PropertiesAsync(name);
    }
    /// <summary>创建资源定义属性。</summary>
    public static Task<ResDefinitionPropertyItemDto> AddPropertyAsync(ResDefinitionPropertyAddDto input, ResourceConfigurationManager manager)
    {
        return manager.AddPropertyAsync(input);
    }
    /// <summary>更新资源定义属性。</summary>
    public static Task<ResDefinitionPropertyItemDto> UpdatePropertyAsync(Guid id, ResDefinitionPropertyUpdateDto input, ResourceConfigurationManager manager)
    {
        return manager.UpdatePropertyAsync(id, input);
    }
    /// <summary>删除资源定义属性。</summary>
    public static Task DeletePropertyAsync(Guid id, ResourceConfigurationManager manager)
    {
        return manager.DeletePropertyAsync(id);
    }

    /// <summary>查询资源定义。</summary>
    public static Task<List<ResDefinitionItemDto>> DefinitionsAsync(string? name, ResourceConfigurationManager manager)
    {
        return manager.DefinitionsAsync(name);
    }
    /// <summary>创建资源定义。</summary>
    public static Task<ResDefinitionItemDto> AddDefinitionAsync(ResDefinitionAddDto input, ResourceConfigurationManager manager)
    {
        return manager.AddDefinitionAsync(input);
    }
    /// <summary>更新资源定义。</summary>
    public static Task<ResDefinitionItemDto> UpdateDefinitionAsync(Guid id, ResDefinitionUpdateDto input, ResourceConfigurationManager manager)
    {
        return manager.UpdateDefinitionAsync(id, input);
    }
    /// <summary>删除资源定义。</summary>
    public static Task DeleteDefinitionAsync(Guid id, ResourceConfigurationManager manager)
    {
        return manager.DeleteDefinitionAsync(id);
    }

    /// <summary>查询资源分类权限。</summary>
    public static async Task<List<ResPermissionItemDto>> PermissionsAsync(Guid environmentId, Guid categoryId, ResourceConfigurationManager manager)
    {
        var entities = await manager.GetPermissionsAsync(environmentId, categoryId);
        return entities.Select(ResPermissionItemDto.FromEntity).ToList();
    }
    /// <summary>设置资源分类权限。</summary>
    public static Task SetPermissionsAsync(ResPermissionUpdateDto input, ResourceConfigurationManager manager)
    {
        return manager.SetPermissionsAsync(input);
    }
}
