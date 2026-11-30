using Entity.SystemMod;

namespace SystemMod.Models.SysLogsDtos;

/// <summary>
/// 系统日志更新时请求结构
/// </summary>
/// <see cref="SysLogs"/>
public class SysLogsUpdateDto
{
    /// <summary>
    /// 操作人名称
    /// </summary>
    [StringLength(100)]
    public string? ActionUserName { get; set; }

    /// <summary>
    /// 操作对象名称
    /// </summary>
    [StringLength(100)]
    public string? TargetName { get; set; }

    /// <summary>
    /// 操作路由
    /// </summary>
    [StringLength(200)]
    public string? Route { get; set; }

    /// <summary>
    /// 操作类型
    /// </summary>
    public UserActionType? ActionType { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    [StringLength(200)]
    public string? Description { get; set; }

    /// <summary>
    /// 将已提交的字段应用到系统日志实体。
    /// </summary>
    public void ApplyTo(SysLogs entity)
    {
        if (ActionUserName is not null)
        {
            entity.ActionUserName = ActionUserName;
        }

        if (TargetName is not null)
        {
            entity.TargetName = TargetName;
        }

        if (Route is not null)
        {
            entity.Route = Route;
        }

        if (ActionType is UserActionType actionType)
        {
            entity.ActionType = actionType;
        }

        if (Description is not null)
        {
            entity.Description = Description;
        }
    }
}
