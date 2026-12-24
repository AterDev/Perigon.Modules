namespace ResourceMod.Models.ResEnvironmentDtos;

/// <summary>
/// 资源环境新增请求结构。
/// </summary>
/// <inheritdoc cref="ResEnvironment"/>
public class ResEnvironmentAddDto
{
    /// <summary>
    /// 环境名称。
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

    /// <summary>
    /// 显示颜色，例如 CSS 十六进制颜色值。
    /// </summary>
    [StringLength(20)]
    public required string Color
    {
        get; set;
    }

    public ResEnvironment ToEntity()
    {
        return new ResEnvironment
        {
            Name = Name,
            Icon = Icon,
            Color = Color
        };
    }
}

