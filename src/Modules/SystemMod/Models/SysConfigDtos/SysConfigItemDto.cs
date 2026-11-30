using Entity.SystemMod;

namespace SystemMod.Models.SysConfigDtos;

/// <summary>
/// 系统配置列表元素
/// </summary>
/// <see cref="SysConfig"/>
public class SysConfigItemDto
{
    public Guid Id
    {
        get; set;
    }

    [StringLength(100)]
    public string Key { get; set; } = default!;

    [StringLength(500)]
    public string? Description
    {
        get; set;
    }
    public bool Valid { get; set; } = true;

    /// <summary>
    /// 是否属于系统配置
    /// </summary>
    public bool IsSystem
    {
        get; set;
    }

    /// <summary>
    /// 组
    /// </summary>
    public string? GroupName
    {
        get; set;
    }

    /// <summary>
    /// 以json字符串形式存储
    /// </summary>
    [StringLength(2000)]
    public string? Value
    {
        get; set;
    }

    /// <summary>
    /// 从系统配置实体创建列表项。
    /// </summary>
    public static SysConfigItemDto FromEntity(SysConfig entity)
    {
        return new SysConfigItemDto
        {
            Id = entity.Id,
            Key = entity.Key,
            Value = entity.Value,
            Description = entity.Description,
            Valid = entity.Valid,
            IsSystem = entity.IsSystem,
            GroupName = entity.GroupName
        };
    }
}
