namespace AuditMod.Models.AuditTaskDtos;
public sealed class AuditTaskDetailDto : AuditTaskItemDto
{
    public AuditRecordDetailDto Record { get; set; } = new();

    public static AuditTaskDetailDto FromEntity(AuditTask entity, AuditRecord record, AuditRecordDetail detail, AuditRecordDetailDto recordDto)
    {
        return new AuditTaskDetailDto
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
            ActedTime = entity.ActedTime,
            Record = recordDto
        };
    }
}
