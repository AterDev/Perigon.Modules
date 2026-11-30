using Entity.SystemMod;

namespace SystemMod.Models.SysDataScopeDtos;

/// <summary>
/// 更新数据权限范围。
/// </summary>
public class SysDataScopeUpdateDto
{
    [StringLength(60)]
    public string? Name { get; set; }

    [StringLength(30)]
    public string? ResourceCode { get; set; }

    public List<Guid>? TargetIds { get; set; }

    public DataScopeType? ScopeType { get; set; }

    public Guid? GroupId { get; set; }

    /// <summary>
    /// 将已提交的字段应用到数据权限范围实体。
    /// </summary>
    public void ApplyTo(SysDataScope entity)
    {
        if (Name is not null)
        {
            entity.Name = Name;
        }

        if (ResourceCode is not null)
        {
            entity.ResourceCode = ResourceCode;
        }

        if (TargetIds is not null)
        {
            entity.TargetIds = [.. TargetIds];
        }

        if (ScopeType is DataScopeType scopeType)
        {
            entity.ScopeType = scopeType;
        }

        if (GroupId is Guid groupId)
        {
            entity.GroupId = groupId;
        }
    }
}
