using Entity.SystemMod;

namespace SystemMod.Models.SysMenuDtos;

/// <summary>
/// 系统菜单概要
/// </summary>
/// <inheritdoc cref="SysMenu"/>
public class SysMenuDetailDto
{
    /// <summary>
    /// 菜单名称
    /// </summary>
    [StringLength(60)]
    public string Name { get; set; } = default!;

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
    /// 父菜单
    /// </summary>
    public SysMenu? Parent { get; set; }
    public Guid? ParentId { get; set; }

    /// <summary>
    ///  是否有效
    /// </summary>
    public bool IsValid { get; set; } = true;

    /// <summary>
    /// 权限编码
    /// </summary>
    [StringLength(50)]
    public string AccessCode { get; set; } = default!;

    /// <summary>
    /// 菜单类型
    /// </summary>
    public MenuType MenuType { get; set; } = MenuType.Page;

    /// <summary>
    /// 排序
    /// </summary>
    public int Sort { get; set; }

    /// <summary>
    /// 是否显示
    /// </summary>
    public bool Hidden { get; set; } = true;

    /// <summary>
    /// 从系统菜单实体创建详情。
    /// </summary>
    public static SysMenuDetailDto FromEntity(SysMenu entity)
    {
        return new SysMenuDetailDto
        {
            Name = entity.Name,
            Path = entity.Path,
            Icon = entity.Icon,
            Parent = entity.Parent,
            ParentId = entity.ParentId,
            IsValid = entity.IsValid,
            AccessCode = entity.AccessCode,
            MenuType = entity.MenuType,
            Sort = entity.Sort,
            Hidden = entity.Hidden
        };
    }
}
