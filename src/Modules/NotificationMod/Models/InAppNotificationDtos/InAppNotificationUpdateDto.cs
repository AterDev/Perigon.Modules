using Entity.NotificationMod;
using Microsoft.Extensions.Validation;

namespace NotificationMod.Models.InAppNotificationDtos;

#pragma warning disable ASP0029 // This request root lives in a cross-assembly module.
[ValidatableType]
#pragma warning restore ASP0029
public class InAppNotificationUpdateDto
{
    [StringLength(40)]
    public string? Type
    {
        get; set;
    }
    [StringLength(200)]
    public string? Title
    {
        get; set;
    }
    [StringLength(20000)]
    public string? Content
    {
        get; set;
    }
    [StringLength(1200)]
    public string? Link
    {
        get; set;
    }
    public DateTimeOffset? ExpiresTime
    {
        get; set;
    }
    public bool ClearExpiresTime
    {
        get; set;
    }
    public Guid[]? TargetUserIds
    {
        get; set;
    }

    /// <summary>将修改内容应用到站内通知实体。</summary>
    public InAppNotification ToEntity(InAppNotification entity)
    {
        entity.Type = Type?.Trim().ToLowerInvariant() ?? entity.Type;
        entity.Title = Title?.Trim() ?? entity.Title;
        entity.Content = Content ?? entity.Content;
        entity.Link = Link?.Trim() ?? entity.Link;
        entity.ExpiresTime = ClearExpiresTime ? null : ExpiresTime ?? entity.ExpiresTime;
        entity.TargetUserIds = TargetUserIds?.Distinct().ToArray() ?? entity.TargetUserIds;
        return entity;
    }
}
