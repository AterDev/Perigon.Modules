using Entity.SystemMod;

namespace SystemMod.Models.SysDataScopeGroupDtos;

/// <see cref="Entity.SystemMod.SysDataScopeGroup"/>
public class SysDataScopeGroupUpdateDto
{
    [StringLength(30)]
    public string? Name { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    public bool? IsEnabled { get; set; }

    /// <summary>
    /// 将已提交的字段应用到数据权限组实体。
    /// </summary>
    public void ApplyTo(SysDataScopeGroup entity)
    {
        if (Name is not null)
        {
            entity.Name = Name;
        }

        if (Description is not null)
        {
            entity.Description = Description;
        }

        if (IsEnabled is bool isEnabled)
        {
            entity.IsEnabled = isEnabled;
        }
    }
}
