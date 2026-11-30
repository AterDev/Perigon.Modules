using Entity.SystemMod;
using SystemMod.Models.SysMenuDtos;

namespace SystemMod.Models.SysRoleDtos;

/// <summary>
/// 系统角色响应。
/// </summary>
public sealed class SysRoleMutationDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameValue { get; set; } = string.Empty;
    public bool IsSystem { get; set; }
    public string? Icon { get; set; }
    public List<SysUserRoleMutationDto> SysUserRoles { get; set; } = [];
    public List<SysMenuRoleMutationDto> SysMenuRoles { get; set; } = [];

    /// <summary>
    /// 从系统角色实体创建响应。
    /// </summary>
    public static SysRoleMutationDto FromEntity(SysRole entity)
    {
        return new SysRoleMutationDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            Name = entity.Name,
            NameValue = entity.NameValue,
            IsSystem = entity.IsSystem,
            Icon = entity.Icon,
            SysUserRoles = entity.SysUserRoles.Select(SysUserRoleMutationDto.FromEntity).ToList(),
            SysMenuRoles = entity.SysMenuRoles.Select(SysMenuRoleMutationDto.FromEntity).ToList()
        };
    }
}
