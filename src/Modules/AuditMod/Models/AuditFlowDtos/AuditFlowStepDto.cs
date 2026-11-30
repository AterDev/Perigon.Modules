namespace AuditMod.Models.AuditFlowDtos;
public sealed class AuditFlowStepDto
{
    public int StepNo { get; set; }
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;
    public List<Guid> AuditorUserIds { get; set; } = [];
    public AuditMode AuditMode { get; set; }

    public AuditStepDefinition ToEntity(Guid flowId)
    {
        return new AuditStepDefinition
        {
            FlowId = flowId,
            StepNo = StepNo,
            Name = Name,
            AuditorUserIds = [.. AuditorUserIds],
            AuditMode = AuditMode
        };
    }

    public static AuditFlowStepDto FromEntity(AuditStepDefinition entity)
    {
        return new AuditFlowStepDto
        {
            StepNo = entity.StepNo,
            Name = entity.Name,
            AuditorUserIds = entity.AuditorUserIds.ToList(),
            AuditMode = entity.AuditMode
        };
    }
}
