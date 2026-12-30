namespace ResourceMod.Models.ResourceDtos;

/// <summary>
/// 资源详情响应结构，包含资源的动态属性值。
/// </summary>
/// <inheritdoc cref="Resource"/>
public class ResourceDetailDto : ResourceItemDto
{
    /// <summary>
    /// 资源属性值列表，包含保存时的名称和类型快照。
    /// </summary>
    public List<ResourceValueDetailDto> Values { get; set; } = [];

    /// <summary>从资源实体、关联名称及属性值创建详情。</summary>
    public static ResourceDetailDto FromEntity(
        Resource entity,
        ResEnvironment environment,
        ResCategory category,
        string? groupName,
        string definitionName,
        List<ResourceValueDetailDto> values)
    {
        return new ResourceDetailDto
        {
            Id = entity.Id,
            Name = entity.Name,
            EnvironmentId = entity.EnvironmentId,
            EnvironmentName = environment.Name,
            EnvironmentIcon = environment.Icon,
            CategoryId = entity.CategoryId,
            CategoryName = category.Name,
            CategoryIcon = category.Icon,
            GroupId = entity.GroupId,
            GroupName = groupName,
            DefinitionId = entity.DefinitionId,
            DefinitionName = definitionName,
            TagNames = [.. entity.TagNames],
            UpdatedTime = entity.UpdatedTime,
            Values = values
        };
    }
}
