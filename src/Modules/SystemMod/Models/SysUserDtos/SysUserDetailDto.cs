using Entity.SystemMod;

namespace SystemMod.Models.SysUserDtos;

/// <summary>
/// 系统用户概要
/// </summary>
/// <inheritdoc cref="SysUser"/>
public class SysUserDetailDto
{
    /// <summary>
    /// 用户名
    /// </summary>
    [StringLength(30)]
    public string UserName { get; set; } = default!;

    /// <summary>
    /// 真实姓名
    /// </summary>
    [StringLength(30)]
    public string? RealName { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }
    public bool EmailConfirmed { get; set; }

    [StringLength(20)]
    public string? PhoneNumber { get; set; }
    public bool PhoneNumberConfirmed { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public bool LockoutEnabled { get; set; }
    public int AccessFailedCount { get; set; }

    /// <summary>
    /// 最后登录时间
    /// </summary>
    public DateTimeOffset? LastLoginTime { get; set; }

    /// <summary>
    /// 密码重试次数
    /// </summary>
    public int RetryCount { get; set; }

    /// <summary>
    /// 头像url
    /// </summary>
    [StringLength(200)]
    public string? Avatar { get; set; }

    /// <summary>
    /// 性别
    /// </summary>
    public GenderType Sex { get; set; } = GenderType.Male;
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedTime { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedTime { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// 从系统用户实体创建详情。
    /// </summary>
    public static SysUserDetailDto FromEntity(SysUser entity)
    {
        return new SysUserDetailDto
        {
            Id = entity.Id,
            UserName = entity.UserName!,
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
            RetryCount = entity.RetryCount,
            Avatar = entity.Avatar,
            Sex = (GenderType)entity.Sex,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime
        };
    }
}
