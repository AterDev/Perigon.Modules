using Entity.SystemMod;

namespace SystemMod.Models.SysRoleDtos;

/// <summary>
/// 角色列表元素
/// </summary>
/// <inheritdoc cref="SysRole"/>
public class SysRoleItemDto
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// 角色名称
    /// </summary>
    [StringLength(30)]
    public string Name { get; set; } = default!;

    /// <summary>
    /// 角色标识
    /// </summary>
    public string NameValue { get; set; } = default!;

    /// <summary>
    /// 是否系统内置
    /// </summary>
    public bool IsSystem { get; set; }

    public DateTimeOffset CreatedTime { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// 从系统角色实体创建列表项。
    /// </summary>
    public static SysRoleItemDto FromEntity(SysRole entity)
    {
        return new SysRoleItemDto
        {
            Id = entity.Id,
            Name = entity.Name,
            NameValue = entity.NameValue,
            IsSystem = entity.IsSystem,
            CreatedTime = entity.CreatedTime
        };
    }
}
