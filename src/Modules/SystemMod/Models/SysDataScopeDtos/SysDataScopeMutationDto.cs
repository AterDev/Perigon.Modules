using Entity.SystemMod;
using SystemMod.Models.SysDataScopeGroupDtos;

namespace SystemMod.Models.SysDataScopeDtos;

/// <summary>
/// 数据权限范围写操作响应。
/// </summary>
public sealed class SysDataScopeMutationDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ResourceCode { get; set; } = string.Empty;
    public List<Guid> TargetIds { get; set; } = [];
    public DataScopeType ScopeType { get; set; }
    public SysDataScopeGroupMutationDto? Group { get; set; }
    public Guid GroupId { get; set; }

    /// <summary>
    /// 从数据权限范围实体创建响应。
    /// </summary>
    public static SysDataScopeMutationDto FromEntity(SysDataScope entity)
    {
        return FromEntity(entity, includeGroup: true);
    }

    internal static SysDataScopeMutationDto FromEntity(SysDataScope entity, bool includeGroup)
    {
        return new SysDataScopeMutationDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            Name = entity.Name,
            ResourceCode = entity.ResourceCode,
            TargetIds = [.. entity.TargetIds],
            ScopeType = entity.ScopeType,
            Group = includeGroup && entity.Group is not null
                ? SysDataScopeGroupMutationDto.FromEntity(entity.Group, includeRelations: false)
                : null,
            GroupId = entity.GroupId
        };
    }
}
