namespace ResourceMod.Models.ResCategoryDtos;

/// <summary>
/// 资源分类新增请求结构。
/// </summary>
/// <inheritdoc cref="ResCategory"/>
public class ResCategoryAddDto
{
    /// <summary>
    /// 分类名称。
    /// </summary>
    [StringLength(60)]
    public required string Name
    {
        get; set;
    }

    /// <summary>
    /// 分类编码，在当前租户内必须唯一。
    /// </summary>
    [StringLength(60)]
    public required string CatalogCode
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

    public ResCategory ToEntity()
    {
        return new ResCategory
        {
            Name = Name,
            CatalogCode = CatalogCode,
            Icon = Icon,
            Color = Color
        };
    }
}

