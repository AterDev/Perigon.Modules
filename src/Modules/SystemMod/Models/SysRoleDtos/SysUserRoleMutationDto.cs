using Entity.SystemMod;

namespace SystemMod.Models.SysRoleDtos;

/// <summary>
/// 用户与角色关联响应。
/// </summary>
public sealed class SysUserRoleMutationDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }

    public static SysUserRoleMutationDto FromEntity(SysUserRole entity)
    {
        return new SysUserRoleMutationDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            UserId = entity.UserId,
            RoleId = entity.RoleId
        };
    }
}
