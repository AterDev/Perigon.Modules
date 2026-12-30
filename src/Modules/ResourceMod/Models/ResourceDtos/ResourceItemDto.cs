namespace ResourceMod.Models.ResourceDtos;

/// <summary>
/// 资源列表项响应结构。
/// </summary>
/// <inheritdoc cref="Resource"/>
public class ResourceItemDto
{
    /// <summary>资源名称。</summary>
    public required string Name { get; set; }

    /// <summary>
    /// 资源唯一标识。
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 资源所属环境 ID。
    /// </summary>
    public Guid EnvironmentId { get; set; }

    /// <summary>
    /// 资源所属环境名称。
    /// </summary>
    public required string EnvironmentName { get; set; }

    /// <summary>环境图标。</summary>
    public string? EnvironmentIcon { get; set; }

    /// <summary>
    /// 资源所属分类 ID。
    /// </summary>
    public Guid CategoryId { get; set; }

    /// <summary>
    /// 资源所属分类名称。
    /// </summary>
    public required string CategoryName { get; set; }

    /// <summary>分类图标。</summary>
    public string? CategoryIcon { get; set; }

    /// <summary>
    /// 资源所属分组 ID，可为空。
    /// </summary>
    public Guid? GroupId { get; set; }

    /// <summary>
    /// 资源所属分组名称，可为空。
    /// </summary>
    public string? GroupName { get; set; }

    /// <summary>
    /// 资源使用的定义 ID。
    /// </summary>
    public Guid DefinitionId { get; set; }

    /// <summary>
    /// 资源定义名称。
    /// </summary>
    public required string DefinitionName { get; set; }

    /// <summary>
    /// 资源标签名称列表。
    /// </summary>
    public List<string> TagNames { get; set; } = [];

    /// <summary>
    /// 最后更新时间。
    /// </summary>
    public DateTimeOffset UpdatedTime { get; set; }

    /// <summary>从资源实体及其关联名称创建列表项。</summary>
    public static ResourceItemDto FromEntity(
        Resource entity,
        ResEnvironment environment,
        ResCategory category,
        string? groupName,
        string definitionName)
    {
        return new ResourceItemDto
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
            UpdatedTime = entity.UpdatedTime
        };
    }
}
