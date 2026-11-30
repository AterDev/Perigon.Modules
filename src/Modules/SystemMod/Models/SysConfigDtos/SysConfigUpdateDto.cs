using Entity.SystemMod;

namespace SystemMod.Models.SysConfigDtos;

/// <summary>
/// 系统配置更新时请求结构
/// </summary>
/// <see cref="SysConfig"/>
public class SysConfigUpdateDto
{
    [StringLength(100)]
    public string? Key { get; set; }

    /// <summary>
    /// 以json字符串形式存储
    /// </summary>
    [StringLength(2000)]
    public string? Value { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }
    public bool? Valid { get; set; }

    /// <summary>
    /// 分组
    /// </summary>
    [StringLength(60)]
    public string? GroupName { get; set; }

    /// <summary>
    /// 将已提交的字段应用到系统配置实体。
    /// </summary>
    public void ApplyTo(SysConfig entity)
    {
        if (Key is not null)
        {
            entity.Key = Key;
        }

        if (Value is not null)
        {
            entity.Value = Value;
        }

        if (Description is not null)
        {
            entity.Description = Description;
        }

        if (Valid is bool valid)
        {
            entity.Valid = valid;
        }

        if (GroupName is not null)
        {
            entity.GroupName = GroupName;
        }
    }
}
