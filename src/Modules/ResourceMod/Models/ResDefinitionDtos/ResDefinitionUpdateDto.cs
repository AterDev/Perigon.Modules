namespace ResourceMod.Models.ResDefinitionDtos;

/// <summary>
/// 资源定义更新请求结构。
/// </summary>
/// <inheritdoc cref="ResDefinition"/>
public class ResDefinitionUpdateDto
{
    /// <summary>
    /// 资源定义名称。
    /// </summary>
    [StringLength(60)]
    public required string Name
    {
        get; set;
    }

    /// <summary>
    /// Material Icons 图标名称，可选。
    /// </summary>
    [StringLength(60)]
    public string? Icon
    {
        get; set;
    }

    /// <summary>图标颜色，使用六位十六进制色值。</summary>
    [RegularExpression("^#[0-9a-fA-F]{6}$")]
    [StringLength(20, MinimumLength = 7)]
    public string? Color
    {
        get; set;
    }

    /// <summary>
    /// 资源定义包含的属性配置，按 Sort 排序。
    /// </summary>
    public List<ResDefinitionPropertyDto> Properties { get; set; } = [];
}

