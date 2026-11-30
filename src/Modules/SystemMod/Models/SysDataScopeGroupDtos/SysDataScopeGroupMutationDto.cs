using Entity.SystemMod;
using SystemMod.Models.SysDataScopeDtos;
using SystemMod.Models.SysUserDataScopeGroupDtos;

namespace SystemMod.Models.SysDataScopeGroupDtos;

/// <summary>
/// 数据权限组写操作响应。
/// </summary>
public sealed class SysDataScopeGroupMutationDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsEnabled { get; set; }
    public List<SysDataScopeMutationDto> DataScopes { get; set; } = [];
    public List<SysUserDataScopeGroupMutationDto> Users { get; set; } = [];

    /// <summary>
    /// 从数据权限组实体创建响应。
    /// </summary>
    public static SysDataScopeGroupMutationDto FromEntity(SysDataScopeGroup entity)
    {
        return FromEntity(entity, true);
    }

    internal static SysDataScopeGroupMutationDto FromEntity(
        SysDataScopeGroup entity,
        bool includeRelations)
    {
        return new SysDataScopeGroupMutationDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            Name = entity.Name,
            Description = entity.Description,
            IsEnabled = entity.IsEnabled,
            DataScopes = includeRelations
                ? entity.DataScopes.Select(scope => SysDataScopeMutationDto.FromEntity(scope, includeGroup: false)).ToList()
                : [],
            Users = includeRelations
                ? entity.Users.Select(SysUserDataScopeGroupMutationDto.FromEntity).ToList()
                : []
        };
    }
}
