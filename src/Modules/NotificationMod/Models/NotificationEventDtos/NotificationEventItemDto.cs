using Entity.NotificationMod;

namespace NotificationMod.Models.NotificationEventDtos;

public class NotificationEventItemDto
{
    public Guid Id { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public DateTimeOffset? OccurredAt { get; set; }
    public string ProcessingStatus { get; set; } = string.Empty;

    /// <summary>从通知事件实体创建列表项。</summary>
    public static NotificationEventItemDto FromEntity(NotificationEvent entity)
    {
        return new NotificationEventItemDto
        {
            Id = entity.Id,
            EventType = entity.EventType,
            Title = entity.Title,
            Content = entity.Content,
            Status = entity.Status,
            Url = entity.Url,
            OccurredAt = entity.OccurredAt,
            ProcessingStatus = entity.ProcessingStatus
        };
    }
}

