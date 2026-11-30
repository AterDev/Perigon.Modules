using Entity.SystemMod;

namespace SystemMod.Models.SysRoleDtos;

/// <summary>
/// 角色添加时请求结构
/// </summary>
/// <inheritdoc cref="SysRole"/>
public class SysRoleAddDto
{
    /// <summary>
    /// 角色名称
    /// </summary>
    [StringLength(30)]
    public required string Name { get; set; }

    /// <summary>
    /// 角色标识
    /// </summary>
    [StringLength(60)]
    public required string NameValue { get; set; } = string.Empty;

    /// <summary>
    /// 是否系统内置
    /// </summary>
    public bool IsSystem { get; set; }

    /// <summary>
    /// 创建系统角色实体。
    /// </summary>
    public SysRole ToEntity()
    {
        return new SysRole
        {
            Name = Name,
            NameValue = NameValue,
            IsSystem = IsSystem
        };
    }
}
