using Entity.NotificationMod;

namespace NotificationMod.Models.InAppNotificationDtos;

public class InAppNotificationDetailDto : InAppNotificationItemDto
{
    public DateTimeOffset UpdatedTime { get; set; }
    public Guid[] TargetUserIds { get; set; } = [];

    /// <summary>从站内通知实体创建详情。</summary>
    public new static InAppNotificationDetailDto FromEntity(InAppNotification entity, bool isRead = false)
    {
        InAppNotificationItemDto item = InAppNotificationItemDto.FromEntity(entity, isRead);
        return new InAppNotificationDetailDto
        {
            Id = item.Id,
            Type = item.Type,
            Title = item.Title,
            Content = item.Content,
            Link = item.Link,
            IsPublished = item.IsPublished,
            PublishedTime = item.PublishedTime,
            ExpiresTime = item.ExpiresTime,
            IsRead = item.IsRead,
            CreatedTime = item.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            TargetUserIds = entity.TargetUserIds
        };
    }
}
