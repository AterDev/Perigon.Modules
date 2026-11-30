using Entity.SystemMod;

namespace SystemMod.Models.SysMenuDtos;
/// <summary>
/// <inheritdoc cref="SysMenu"/>
/// </summary>
public class SysMenuSyncDto
{
    public required string Name { get; set; }
    public required string AccessCode { get; set; }
    public int MenuType { get; set; }
    public int? Sort { get; set; }
    public string? Icon { get; set; }
    public List<SysMenuSyncDto> Children { get; set; } = [];

    /// <summary>
    /// 创建菜单同步实体。
    /// </summary>
    public SysMenu ToEntity(SysMenu? parent = null)
    {
        return new SysMenu
        {
            Name = Name,
            AccessCode = AccessCode,
            MenuType = (Entity.SystemMod.MenuType)MenuType,
            Parent = parent,
            Sort = Sort ?? 0,
            Icon = Icon
        };
    }
}
