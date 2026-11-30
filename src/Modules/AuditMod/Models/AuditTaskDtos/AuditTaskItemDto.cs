namespace AuditMod.Models.AuditTaskDtos;
public class AuditTaskItemDto
{
    public Guid Id { get; set; }
    public Guid AuditRecordId { get; set; }
    public Guid AuditRecordDetailId { get; set; }
    public Guid AssigneeUserId { get; set; }
    public string AssigneeNameSnapshot { get; set; } = string.Empty;
    public AuditTaskStatus Status { get; set; }
    public int StepNo { get; set; }
    public string StepName { get; set; } = string.Empty;
    public string BizId { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public DateTimeOffset? ActedTime { get; set; }

    public static AuditTaskItemDto FromEntity(AuditTask entity, AuditRecord record, AuditRecordDetail detail)
    {
        return new AuditTaskItemDto
        {
            Id = entity.Id,
            AuditRecordId = record.Id,
            AuditRecordDetailId = detail.Id,
            AssigneeUserId = entity.AssigneeUserId,
            AssigneeNameSnapshot = entity.AssigneeNameSnapshot,
            Status = entity.Status,
            StepNo = detail.StepNoSnapshot,
            StepName = detail.StepNameSnapshot,
            BizId = record.BizId,
            Comment = entity.Comment,
            ActedTime = entity.ActedTime
        };
    }
}
