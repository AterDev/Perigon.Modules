using Entity.NotificationMod;

namespace NotificationMod.Models.NotificationRuleDtos;

public class NotificationRuleItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid SourceId { get; set; }
    public Guid[] ReceiverIds { get; set; } = [];
    public string[] EventTypes { get; set; } = [];
    public string[] Statuses { get; set; } = [];
    public long[] ProjectIds { get; set; } = [];
    public bool Enabled { get; set; }

    /// <summary>从通知规则实体创建列表项。</summary>
    public static NotificationRuleItemDto FromEntity(NotificationRule entity, Guid[] receiverIds)
    {
        return new NotificationRuleItemDto
        {
            Id = entity.Id,
            Name = entity.Name,
            SourceId = entity.SourceId,
            ReceiverIds = receiverIds,
            EventTypes = entity.EventTypes,
            Statuses = entity.Statuses,
            ProjectIds = entity.ProjectIds,
            Enabled = entity.Enabled
        };
    }
}

