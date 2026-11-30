using Entity.SystemMod;

namespace SystemMod.Models.SysUserDtos;

/// <summary>
/// 系统用户列表元素
/// </summary>
/// <inheritdoc cref="SysUser"/>
public class SysUserItemDto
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

    /// <summary>
    /// 最后登录时间
    /// </summary>
    public DateTimeOffset? LastLoginTime { get; set; }

    /// <summary>
    /// 性别
    /// </summary>
    public GenderType Sex { get; set; } = GenderType.Male;
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedTime { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// 从系统用户实体创建列表项。
    /// </summary>
    public static SysUserItemDto FromEntity(SysUser entity)
    {
        return new SysUserItemDto
        {
            Id = entity.Id,
            UserName = entity.UserName!,
            RealName = entity.RealName,
            Email = entity.Email,
            LastLoginTime = entity.LastLoginTime,
            Sex = (GenderType)entity.Sex,
            CreatedTime = entity.CreatedTime
        };
    }
}
