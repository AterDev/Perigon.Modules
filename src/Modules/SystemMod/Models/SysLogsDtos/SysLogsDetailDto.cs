using Entity.SystemMod;

namespace SystemMod.Models.SysLogsDtos;

/// <summary>
/// 系统日志概要
/// </summary>
/// <see cref="SysLogs"/>
public class SysLogsDetailDto
{
    /// <summary>
    /// 操作人名称
    /// </summary>
    [StringLength(100)]
    public string ActionUserName { get; set; } = default!;

    /// <summary>
    /// 操作对象名称
    /// </summary>
    [StringLength(100)]
    public string TargetName { get; set; } = default!;

    /// <summary>
    /// 操作路由
    /// </summary>
    [StringLength(200)]
    public string Route { get; set; } = default!;

    /// <summary>
    /// 操作类型
    /// </summary>
    public UserActionType ActionType { get; set; } = default!;

    /// <summary>
    /// 描述
    /// </summary>
    [StringLength(200)]
    public string? Description { get; set; }
    public SysUser SysUser { get; set; } = default!;
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// 从系统日志实体创建详情。
    /// </summary>
    public static SysLogsDetailDto FromEntity(SysLogs entity)
    {
        return new SysLogsDetailDto
        {
            Id = entity.Id,
            ActionUserName = entity.ActionUserName,
            TargetName = entity.TargetName!,
            Route = entity.Route,
            ActionType = entity.ActionType,
            Description = entity.Description,
            SysUser = entity.SysUser,
        };
    }
}
