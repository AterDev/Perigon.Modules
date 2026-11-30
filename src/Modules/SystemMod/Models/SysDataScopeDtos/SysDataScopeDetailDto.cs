using Entity.SystemMod;

namespace SystemMod.Models.SysDataScopeDtos;

/// <summary>
/// 数据权限范围详情。
/// </summary>
public class SysDataScopeDetailDto : SysDataScopeItemDto
{
    /// <summary>
    /// 从数据权限范围实体创建详情。
    /// </summary>
    public new static SysDataScopeDetailDto FromEntity(SysDataScope entity)
    {
        return new SysDataScopeDetailDto
        {
            Id = entity.Id,
            Name = entity.Name,
            ResourceCode = entity.ResourceCode,
            TargetIds = [.. entity.TargetIds],
            ScopeType = entity.ScopeType,
            GroupId = entity.GroupId
        };
    }
}
