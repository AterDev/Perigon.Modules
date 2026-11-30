namespace AuditMod.Models.AuditFlowDtos;
public sealed class AuditFlowDetailDto : AuditFlowItemDto
{
    public List<AuditFlowStepDto> Steps { get; set; } = [];

    public static AuditFlowDetailDto FromEntity(AuditFlow entity, List<AuditFlowStepDto> steps)
    {
        var result = new AuditFlowDetailDto
        {
            Id = entity.Id,
            FlowKey = entity.FlowKey,
            SceneCode = entity.SceneCode,
            Name = entity.Name,
            IsEnabled = entity.IsEnabled,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            Steps = steps
        };
        return result;
    }
}
