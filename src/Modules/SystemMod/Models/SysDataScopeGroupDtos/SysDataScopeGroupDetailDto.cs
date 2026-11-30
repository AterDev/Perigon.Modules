using Entity.SystemMod;

namespace SystemMod.Models.SysDataScopeGroupDtos;

using SystemMod.Models.SysDataScopeDtos;

/// <see cref="Entity.SystemMod.SysDataScopeGroup"/>
public class SysDataScopeGroupDetailDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsEnabled { get; set; }

    public List<SysDataScopeItemDto> DataScopes { get; set; } = [];

    public List<Guid> UserIds { get; set; } = [];

    /// <summary>
    /// 从数据权限组实体创建详情。
    /// </summary>
    public static SysDataScopeGroupDetailDto FromEntity(SysDataScopeGroup entity, IEnumerable<Guid>? userIds = null)
    {
        return new SysDataScopeGroupDetailDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            IsEnabled = entity.IsEnabled,
            DataScopes = entity.DataScopes.Select(SysDataScopeItemDto.FromEntity).ToList(),
            UserIds = userIds?.ToList() ?? []
        };
    }
}
