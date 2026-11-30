namespace AuditMod.Models.AuditRecordDtos;
public class AuditRecordItemDto
{
    public Guid Id { get; set; }
    public string FlowNameSnapshot { get; set; } = string.Empty;
    public string SceneCode { get; set; } = string.Empty;
    public string BizId { get; set; } = string.Empty;
    public Guid ApplicantUserId { get; set; }
    public string ApplicantNameSnapshot { get; set; } = string.Empty;
    public AuditRecordStatus Status { get; set; }
    public int? CurrentStepNo { get; set; }
    public DateTimeOffset SubmittedTime { get; set; }
    public DateTimeOffset? CompletedTime { get; set; }
    public DateTimeOffset? WithdrawnTime { get; set; }

    public static AuditRecordItemDto FromEntity(AuditRecord entity)
    {
        return new AuditRecordItemDto
        {
            Id = entity.Id,
            FlowNameSnapshot = entity.FlowNameSnapshot,
            SceneCode = entity.SceneCode,
            BizId = entity.BizId,
            ApplicantUserId = entity.ApplicantUserId,
            ApplicantNameSnapshot = entity.ApplicantNameSnapshot,
            Status = entity.Status,
            CurrentStepNo = entity.CurrentStepNo,
            SubmittedTime = entity.SubmittedTime,
            CompletedTime = entity.CompletedTime,
            WithdrawnTime = entity.WithdrawnTime
        };
    }
}
