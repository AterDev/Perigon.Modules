using Entity.SystemMod;

namespace SystemMod.Models.SysConfigDtos;

/// <summary>
/// 系统配置概要
/// </summary>
/// <see cref="SysConfig"/>
public class SysConfigDetailDto
{
    [StringLength(100)]
    public string Key { get; set; } = default!;

    [StringLength(500)]
    public string? Description { get; set; }
    public bool Valid { get; set; } = true;

    /// <summary>
    /// 是否属于系统配置
    /// </summary>
    public bool IsSystem { get; set; }

    /// <summary>
    /// 组
    /// </summary>
    public string? GroupName { get; set; }

    /// <summary>
    /// 从系统配置实体创建详情。
    /// </summary>
    public static SysConfigDetailDto FromEntity(SysConfig entity)
    {
        return new SysConfigDetailDto
        {
            Key = entity.Key,
            Description = entity.Description,
            Valid = entity.Valid,
            IsSystem = entity.IsSystem,
            GroupName = entity.GroupName
        };
    }
}
