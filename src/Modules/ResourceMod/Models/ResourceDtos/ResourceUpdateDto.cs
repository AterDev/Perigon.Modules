namespace ResourceMod.Models.ResourceDtos;

/// <summary>
/// 资源更新请求结构。
/// </summary>
/// <inheritdoc cref="Resource"/>
public class ResourceUpdateDto
{
    /// <summary>资源名称。</summary>
    [Required, StringLength(200)]
    public required string Name
    {
        get; set;
    }

    /// <summary>
    /// 资源所属环境 ID。
    /// </summary>
    public Guid EnvironmentId
    {
        get; set;
    }

    /// <summary>
    /// 资源所属分类 ID。
    /// </summary>
    public Guid CategoryId
    {
        get; set;
    }

    /// <summary>
    /// 资源所属分组 ID，可选；分组必须属于所选分类。
    /// </summary>
    public Guid? GroupId
    {
        get; set;
    }

    /// <summary>
    /// 资源使用的定义 ID。
    /// </summary>
    public Guid DefinitionId
    {
        get; set;
    }

    /// <summary>
    /// 资源标签名称列表，允许为空。
    /// </summary>
    public List<string> TagNames { get; set; } = [];

    /// <summary>
    /// 按当前资源定义填写的属性值列表。
    /// </summary>
    public List<ResourceValueDto> Values { get; set; } = [];

    public void ApplyTo(Resource entity)
    {
        entity.Name = Name;
        entity.EnvironmentId = EnvironmentId;
        entity.CategoryId = CategoryId;
        entity.GroupId = GroupId;
        entity.DefinitionId = DefinitionId;
        entity.TagNames = [.. TagNames.Distinct(StringComparer.OrdinalIgnoreCase)];
    }
}
