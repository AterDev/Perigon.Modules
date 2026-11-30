using Entity.SystemMod;

namespace SystemMod.Models.SysUserDataScopeGroupDtos;

/// <summary>
/// 用户与数据权限组关联响应。
/// </summary>
public sealed class SysUserDataScopeGroupMutationDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public Guid UserId { get; set; }
    public Guid DataScopeGroupId { get; set; }

    /// <summary>
    /// 从关联实体创建响应。
    /// </summary>
    public static SysUserDataScopeGroupMutationDto FromEntity(SysUserDataScopeGroup entity)
    {
        return new SysUserDataScopeGroupMutationDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            UserId = entity.UserId,
            DataScopeGroupId = entity.DataScopeGroupId
        };
    }
}
