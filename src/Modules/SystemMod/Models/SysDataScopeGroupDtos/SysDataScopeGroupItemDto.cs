using Entity.SystemMod;

namespace SystemMod.Models.SysDataScopeGroupDtos;

/// <see cref="Entity.SystemMod.SysDataScopeGroup"/>
public class SysDataScopeGroupItemDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsEnabled { get; set; }

    /// <summary>
    /// 从数据权限组实体创建列表项。
    /// </summary>
    public static SysDataScopeGroupItemDto FromEntity(SysDataScopeGroup entity)
    {
        return new SysDataScopeGroupItemDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            IsEnabled = entity.IsEnabled
        };
    }

}
