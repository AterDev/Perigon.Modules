using Entity.NotificationMod;

namespace NotificationMod.Models.NotificationSourceDtos;

public class NotificationSourceItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool Enabled { get; set; }
    public bool HasSecret { get; set; }
    public string AuthType { get; set; } = string.Empty;
    public string HeaderKey { get; set; } = string.Empty;

    /// <summary>从通知来源实体创建列表项。</summary>
    public static NotificationSourceItemDto FromEntity(NotificationSource entity)
    {
        return new NotificationSourceItemDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Type = entity.Type,
            Enabled = entity.Enabled,
            HasSecret = !string.IsNullOrWhiteSpace(entity.ProtectedSecret),
            AuthType = entity.AuthType,
            HeaderKey = entity.HeaderKey
        };
    }
}

