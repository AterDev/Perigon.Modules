using Entity.NotificationMod;

namespace NotificationMod.Models.WebhookDtos;

public sealed class NormalizedEventDto
{
    public string EventKey { get; set; } = string.Empty;
    public string EventType { get; set; } = "event";
    public long ProjectId { get; set; }
    public string ObjectId { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string Namespace { get; set; } = string.Empty;
    public string ActorName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Ref { get; set; } = string.Empty;
    public bool Tag { get; set; }
    public string Sha { get; set; } = string.Empty;
    public DateTimeOffset? OccurredAt { get; set; }
    public DateTimeOffset? FinishedAt { get; set; }
    public double? Duration { get; set; }
    public string Url { get; set; } = string.Empty;

    /// <summary>从标准化 Webhook 事件创建通知事件实体。</summary>
    public NotificationEvent ToEntity(Guid sourceId)
    {
        return new NotificationEvent
        {
            SourceId = sourceId,
            EventKey = EventKey,
            EventType = EventType,
            ProjectId = ProjectId,
            ObjectId = ObjectId,
            ProjectName = ProjectName,
            Namespace = Namespace,
            ActorName = ActorName,
            Title = Title,
            Content = Content,
            Status = Status,
            Action = Action,
            Ref = Ref,
            Tag = Tag,
            Sha = Sha,
            OccurredAt = OccurredAt,
            FinishedAt = FinishedAt,
            Duration = Duration,
            Url = Url,
            ProcessingStatus = "processing"
        };
    }
}
