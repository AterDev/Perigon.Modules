using Entity.SystemMod;

namespace SystemMod.Models.SysRoleDtos;

/// <summary>
/// 角色更新时请求结构
/// </summary>
/// <inheritdoc cref="SysRole"/>
public class SysRoleUpdateDto
{
    /// <summary>
    /// 角色名称
    /// </summary>
    [StringLength(30)]
    public string? Name { get; set; }

    /// <summary>
    /// 角色标识
    /// </summary>
    [StringLength(60)]
    public string? NameValue { get; set; }

    /// <summary>
    /// 是否系统内置
    /// </summary>
    public bool? IsSystem { get; set; }

    /// <summary>
    /// 将已提交的字段应用到系统角色实体。
    /// </summary>
    public void ApplyTo(SysRole entity)
    {
        if (Name is not null)
        {
            entity.Name = Name;
        }

        if (NameValue is not null)
        {
            entity.NameValue = NameValue;
        }

        if (IsSystem is bool isSystem)
        {
            entity.IsSystem = isSystem;
        }
    }
}
