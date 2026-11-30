using Entity.SystemMod;

namespace SystemMod.Models.SysMenuDtos;

/// <summary>
/// 系统菜单更新时请求结构
/// </summary>
/// <inheritdoc cref="SysMenu"/>
public class SysMenuUpdateDto
{
    /// <summary>
    /// 菜单名称
    /// </summary>
    [StringLength(60)]
    public string? Name { get; set; }

    /// <summary>
    /// 菜单路径
    /// </summary>
    [StringLength(100)]
    public string? Path { get; set; }

    /// <summary>
    /// 图标
    /// </summary>
    [StringLength(30)]
    public string? Icon { get; set; }

    /// <summary>
    ///  是否有效
    /// </summary>
    public bool? IsValid { get; set; }

    /// <summary>
    /// 权限编码
    /// </summary>
    [StringLength(50)]
    public string AccessCode { get; set; } = default!;

    /// <summary>
    /// 菜单类型
    /// </summary>
    public MenuType? MenuType { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int? Sort { get; set; }

    /// <summary>
    /// 是否显示
    /// </summary>
    public bool? Hidden { get; set; }

    /// <summary>
    /// 将已提交的字段应用到系统菜单实体。
    /// </summary>
    public void ApplyTo(SysMenu entity)
    {
        if (Name is not null)
        {
            entity.Name = Name;
        }

        if (Path is not null)
        {
            entity.Path = Path;
        }

        if (Icon is not null)
        {
            entity.Icon = Icon;
        }

        if (IsValid is bool isValid)
        {
            entity.IsValid = isValid;
        }

        if (AccessCode is not null)
        {
            entity.AccessCode = AccessCode;
        }

        if (MenuType is MenuType menuType)
        {
            entity.MenuType = menuType;
        }

        if (Sort is int sort)
        {
            entity.Sort = sort;
        }

        if (Hidden is bool hidden)
        {
            entity.Hidden = hidden;
        }
    }
}
