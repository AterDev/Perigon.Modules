using Entity.SystemMod;

namespace SystemMod.Models.SysMenuDtos;

/// <summary>
/// 菜单与角色关联响应。
/// </summary>
public sealed class SysMenuRoleMutationDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public Guid MenuId { get; set; }
    public Guid RoleId { get; set; }

    public static SysMenuRoleMutationDto FromEntity(SysMenuRole entity)
    {
        return new SysMenuRoleMutationDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            MenuId = entity.MenuId,
            RoleId = entity.RoleId
        };
    }
}
