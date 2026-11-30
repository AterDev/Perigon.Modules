using Entity.NotificationMod;

namespace NotificationMod.Models.NotificationDeliveryDtos;

public sealed class NotificationDeliveryItemDto
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string ObjectId { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Error { get; set; }
    public DateTimeOffset? SentAt { get; set; }

    /// <summary>从通知投递实体及关联事件创建列表项。</summary>
    public static NotificationDeliveryItemDto FromEntity(NotificationDelivery entity, NotificationEvent? notificationEvent)
    {
        return new NotificationDeliveryItemDto
        {
            Id = entity.Id,
            EventId = entity.EventId,
            EventType = notificationEvent?.EventType ?? string.Empty,
            ProjectName = notificationEvent?.ProjectName ?? string.Empty,
            ObjectId = notificationEvent?.ObjectId ?? string.Empty,
            ReceiverName = entity.ReceiverName,
            Status = entity.Status,
            Error = entity.Error,
            SentAt = entity.SentAt
        };
    }
}
