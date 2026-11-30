namespace NotificationMod.Models.InAppNotificationDtos;

public class InAppNotificationReadDto
{
    public Guid Id
    {
        get; set;
    }
    public bool IsRead
    {
        get; set;
    }
    public DateTimeOffset? ReadTime
    {
        get; set;
    }

    /// <summary>从收件记录创建已读结果。</summary>
    public static InAppNotificationReadDto FromEntity(InAppNotificationRecipient recipient)
    {
        return new InAppNotificationReadDto
        {
            Id = recipient.NotificationId,
            IsRead = true,
            ReadTime = recipient.ReadTime,
        };
    }
}
