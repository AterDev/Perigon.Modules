using Entity.SystemMod;

namespace SystemMod.Models.SysUserDtos;

/// <summary>
/// 用户与组织关联响应。
/// </summary>
public sealed class SysUserOrganizationMutationDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public Guid UserId { get; set; }
    public Guid OrganizationId { get; set; }

    public static SysUserOrganizationMutationDto FromEntity(SysUserOrganization entity)
    {
        return new SysUserOrganizationMutationDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            UserId = entity.UserId,
            OrganizationId = entity.OrganizationId
        };
    }
}
