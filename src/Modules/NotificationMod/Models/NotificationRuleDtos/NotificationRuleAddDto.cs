using Entity.NotificationMod;
using Microsoft.Extensions.Validation;

namespace NotificationMod.Models.NotificationRuleDtos;

#pragma warning disable ASP0029 // This request root lives in a cross-assembly module.
[ValidatableType]
#pragma warning restore ASP0029
public class NotificationRuleAddDto
{
    [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
    public Guid SourceId { get; set; }
    public Guid[] ReceiverIds { get; set; } = [];
    public string[] EventTypes { get; set; } = [];
    public string[] Statuses { get; set; } = [];
    public long[] ProjectIds { get; set; } = [];
    public bool Enabled { get; set; } = true;

    /// <summary>创建通知规则实体。</summary>
    public NotificationRule ToEntity(NotificationRule? entity = null)
    {
        entity ??= new NotificationRule();
        entity.Name = Name.Trim();
        entity.SourceId = SourceId;
        entity.Enabled = Enabled;
        entity.EventTypes = EventTypes.Distinct().ToArray();
        entity.Statuses = Statuses.Distinct().ToArray();
        entity.ProjectIds = ProjectIds.Distinct().ToArray();
        return entity;
    }
}

