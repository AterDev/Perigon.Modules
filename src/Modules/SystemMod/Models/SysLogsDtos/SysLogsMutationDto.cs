using Entity.SystemMod;

namespace SystemMod.Models.SysLogsDtos;

/// <summary>
/// 系统日志关联响应。
/// </summary>
public sealed class SysLogsMutationDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public string ActionUserName { get; set; } = string.Empty;
    public string? TargetName { get; set; }
    public string Route { get; set; } = string.Empty;
    public UserActionType ActionType { get; set; }
    public string? Description { get; set; }
    public Guid SysUserId { get; set; }

    public static SysLogsMutationDto FromEntity(SysLogs entity)
    {
        return new SysLogsMutationDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            ActionUserName = entity.ActionUserName,
            TargetName = entity.TargetName,
            Route = entity.Route,
            ActionType = entity.ActionType,
            Description = entity.Description,
            SysUserId = entity.SysUserId
        };
    }
}
