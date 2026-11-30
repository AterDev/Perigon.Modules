namespace SystemMod.Models.SysUserDtos;

/// <summary>审核人与收件人选择项。</summary>
public sealed record SysUserOptionDto(Guid Id, string Name)
{
    /// <summary>从用户创建选择项。</summary>
    public static SysUserOptionDto FromEntity(SysUser user)
    {
        return new SysUserOptionDto(
            user.Id,
            string.IsNullOrWhiteSpace(user.RealName)
                ? user.UserName ?? user.Id.ToString()
                : $"{user.RealName} ({user.UserName})");
    }
}
