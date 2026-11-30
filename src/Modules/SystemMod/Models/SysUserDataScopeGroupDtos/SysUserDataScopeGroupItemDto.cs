using Entity.SystemMod;
using SystemMod.Models.SysDataScopeDtos;

namespace SystemMod.Models.SysUserDataScopeGroupDtos;

/// <summary>
/// 当前用户的数据权限组及其范围。
/// </summary>
public class SysUserDataScopeGroupItemDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<SysDataScopeItemDto> DataScopes { get; set; } = [];

    /// <summary>
    /// 从数据权限组实体创建当前用户的权限组项。
    /// </summary>
    public static SysUserDataScopeGroupItemDto FromEntity(SysDataScopeGroup entity)
    {
        return new SysUserDataScopeGroupItemDto
        {
            Id = entity.Id,
            Name = entity.Name,
            DataScopes = entity.DataScopes.Select(SysDataScopeItemDto.FromEntity).ToList()
        };
    }
}
