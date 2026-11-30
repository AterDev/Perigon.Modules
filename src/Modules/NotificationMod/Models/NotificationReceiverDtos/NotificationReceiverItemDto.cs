using Entity.NotificationMod;

namespace NotificationMod.Models.NotificationReceiverDtos;

public class NotificationReceiverItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool Enabled { get; set; }
    public bool HasSecret { get; set; }
    public string Endpoint { get; set; } = string.Empty;
    public string HttpMethod { get; set; } = string.Empty;
    public string AuthType { get; set; } = string.Empty;
    public string AuthName { get; set; } = string.Empty;
    public string AuthScheme { get; set; } = string.Empty;
    public string BodyTemplate { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; }
    public int RateLimitPerMinute { get; set; }
    public string SuccessField { get; set; } = string.Empty;
    public string SuccessValue { get; set; } = string.Empty;

    /// <summary>从通知接收器实体创建列表项。</summary>
    public static NotificationReceiverItemDto FromEntity(NotificationReceiver entity)
    {
        return new NotificationReceiverItemDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Type = entity.Type,
            Enabled = entity.Enabled,
            HasSecret = !string.IsNullOrWhiteSpace(entity.ProtectedSecret),
            Endpoint = entity.Endpoint,
            HttpMethod = entity.HttpMethod,
            AuthType = entity.AuthType,
            AuthName = entity.AuthName,
            AuthScheme = entity.AuthScheme,
            BodyTemplate = entity.BodyTemplate,
            TimeoutSeconds = entity.TimeoutSeconds,
            RateLimitPerMinute = entity.RateLimitPerMinute,
            SuccessField = entity.SuccessField,
            SuccessValue = entity.SuccessValue
        };
    }
}

