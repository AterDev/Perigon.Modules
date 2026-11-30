using ResourceMod.Models.ResourceDtos;
using Entity.ResourceMod;

namespace ResourceMod.Models.UserFavoriteResourceDtos;

/// <summary>
/// 我的收藏资源列表项。
/// </summary>
public class UserFavoriteResourceItemDto
{
    /// <summary>
    /// 收藏记录 ID。
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 被收藏的常规资源 ID。
    /// </summary>
    public Guid ResourceId { get; set; }

    /// <summary>
    /// 收藏时间。
    /// </summary>
    public DateTimeOffset CreatedTime { get; set; }

    /// <summary>
    /// 被收藏资源摘要。
    /// </summary>
    public required ResourceItemDto Resource { get; set; }

    /// <summary>从收藏实体创建列表项。</summary>
    public static UserFavoriteResourceItemDto FromEntity(UserFavoriteResource entity, ResourceItemDto resource)
    {
        return new UserFavoriteResourceItemDto
        {
            Id = entity.Id,
            ResourceId = entity.ResourceId,
            CreatedTime = entity.CreatedTime,
            Resource = resource
        };
    }
}
