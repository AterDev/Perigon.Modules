using Entity.SystemMod;
using SystemMod.Models.SysLogsDtos;
using SystemMod.Models.SysRoleDtos;
using SystemMod.Models.SysUserDataScopeGroupDtos;

namespace SystemMod.Models.SysUserDtos;

/// <summary>
/// 系统用户响应。
/// </summary>
public sealed class SysUserMutationDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public string? UserName { get; set; }
    public string? RealName { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool EmailConfirmed { get; set; }
    public string? PhoneNumber { get; set; }
    public bool PhoneNumberConfirmed { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public bool LockoutEnabled { get; set; }
    public int AccessFailedCount { get; set; }
    public DateTimeOffset? LastLoginTime { get; set; }
    public DateTimeOffset LastPwdEditTime { get; set; }
    public int RetryCount { get; set; }
    public string? Avatar { get; set; }
    public List<SysUserRoleMutationDto> SysUserRoles { get; set; } = [];
    public List<SysLogsMutationDto> SysLogs { get; set; } = [];
    public List<SysUserOrganizationMutationDto> SysUserOrganizations { get; set; } = [];
    public List<SysUserDataScopeGroupMutationDto> DataScopeGroups { get; set; } = [];
    public Sex Sex { get; set; }

    /// <summary>
    /// 从系统用户实体创建响应。
    /// </summary>
    public static SysUserMutationDto FromEntity(SysUser entity)
    {
        return new SysUserMutationDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            UserName = entity.UserName,
            RealName = entity.RealName,
            Email = entity.Email,
            EmailConfirmed = entity.EmailConfirmed,
            PhoneNumber = entity.PhoneNumber,
            PhoneNumberConfirmed = entity.PhoneNumberConfirmed,
            TwoFactorEnabled = entity.TwoFactorEnabled,
            LockoutEnd = entity.LockoutEnd,
            LockoutEnabled = entity.LockoutEnabled,
            AccessFailedCount = entity.AccessFailedCount,
            LastLoginTime = entity.LastLoginTime,
            LastPwdEditTime = entity.LastPwdEditTime,
            RetryCount = entity.RetryCount,
            Avatar = entity.Avatar,
            SysUserRoles = entity.SysUserRoles.Select(SysUserRoleMutationDto.FromEntity).ToList(),
            SysLogs = entity.SysLogs.Select(SysLogsMutationDto.FromEntity).ToList(),
            SysUserOrganizations = entity.SysUserOrganizations
                .Select(SysUserOrganizationMutationDto.FromEntity)
                .ToList(),
            DataScopeGroups = entity.DataScopeGroups
                .Select(SysUserDataScopeGroupMutationDto.FromEntity)
                .ToList(),
            Sex = entity.Sex
        };
    }
}
