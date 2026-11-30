using Entity.NotificationMod;

namespace NotificationMod.Models.InAppNotificationDtos;

public class InAppNotificationItemDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Link { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
    public DateTimeOffset? PublishedTime { get; set; }
    public DateTimeOffset? ExpiresTime { get; set; }
    public bool IsRead { get; set; }
    public DateTimeOffset CreatedTime { get; set; }

    /// <summary>从站内通知实体创建列表项。</summary>
    public static InAppNotificationItemDto FromEntity(InAppNotification entity, bool isRead = false)
    {
        return new InAppNotificationItemDto
        {
            Id = entity.Id,
            Type = entity.Type,
            Title = entity.Title,
            Content = entity.Content,
            Link = entity.Link,
            IsPublished = entity.IsPublished,
            PublishedTime = entity.PublishedTime,
            ExpiresTime = entity.ExpiresTime,
            IsRead = isRead,
            CreatedTime = entity.CreatedTime
        };
    }
}
