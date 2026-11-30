using Entity.SystemMod;

namespace SystemMod.Models.SysDataScopeDtos;

/// <summary>
/// 新增数据权限范围。
/// </summary>
public class SysDataScopeAddDto
{
    [StringLength(60)]
    public required string Name { get; set; }

    [StringLength(30)]
    public required string ResourceCode { get; set; }

    public List<Guid> TargetIds { get; set; } = [];

    public DataScopeType ScopeType { get; set; }

    public required Guid GroupId { get; set; }

    /// <summary>
    /// 创建数据权限范围实体。
    /// </summary>
    public SysDataScope ToEntity()
    {
        return new SysDataScope
        {
            Name = Name,
            ResourceCode = ResourceCode,
            TargetIds = [.. TargetIds],
            ScopeType = ScopeType,
            GroupId = GroupId
        };
    }
}
