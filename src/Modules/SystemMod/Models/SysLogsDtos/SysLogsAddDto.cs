using Entity.SystemMod;

namespace SystemMod.Models.SysLogsDtos;

/// <summary>
/// 系统日志添加时请求结构
/// </summary>
/// <see cref="SysLogs"/>
public class SysLogsAddDto
{
    /// <summary>
    /// 操作人名称
    /// </summary>
    [StringLength(100)]
    public required string ActionUserName { get; set; }

    /// <summary>
    /// 操作对象名称
    /// </summary>
    [StringLength(100)]
    public required string TargetName { get; set; }

    /// <summary>
    /// 操作路由
    /// </summary>
    [StringLength(200)]
    public required string Route { get; set; }

    /// <summary>
    /// 操作类型
    /// </summary>
    public required UserActionType ActionType { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    [StringLength(200)]
    public string? Description { get; set; }

    /// <summary>
    /// 创建系统日志实体。
    /// </summary>
    public SysLogs ToEntity()
    {
        return new SysLogs
        {
            ActionUserName = ActionUserName,
            TargetName = TargetName,
            Route = Route,
            ActionType = ActionType,
            Description = Description
        };
    }
}
