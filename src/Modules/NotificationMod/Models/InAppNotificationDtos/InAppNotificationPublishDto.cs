using Entity.NotificationMod;

namespace NotificationMod.Models.InAppNotificationDtos;

public sealed record InAppNotificationPublishDto(
    string Type,
    string Title,
    string Content,
    string Link,
    Guid SenderId,
    Guid[] RecipientIds)
{
    /// <summary>创建已发布的站内通知实体。</summary>
    public InAppNotification ToEntity()
    {
        return new InAppNotification
        {
            Type = Type,
            Title = Title,
            Content = Content,
            Link = Link,
            IsPublished = true,
            PublishedTime = DateTimeOffset.UtcNow,
            CreatedBy = SenderId,
            TargetUserIds = RecipientIds
        };
    }
}
