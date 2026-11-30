namespace AuditMod.Models.AuditRecordDtos;
public sealed class AuditRecordDetailDto : AuditRecordItemDto
{
    public string ApplyReason { get; set; } = string.Empty;
    public string? FormSnapshotJson { get; set; }
    public string? WithdrawReason { get; set; }
    public List<AuditRecordStepDto> Steps { get; set; } = [];

    public static AuditRecordDetailDto FromEntity(AuditRecord entity, List<AuditRecordStepDto> steps)
    {
        return new AuditRecordDetailDto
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
            WithdrawnTime = entity.WithdrawnTime,
            ApplyReason = entity.ApplyReason,
            FormSnapshotJson = entity.FormSnapshotJson,
            WithdrawReason = entity.WithdrawReason,
            Steps = steps
        };
    }
}
