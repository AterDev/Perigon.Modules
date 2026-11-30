using Entity.ResourceMod;

namespace ResourceMod.Models.UserFavoriteResourceDtos;

/// <summary>
/// 收藏资源成功后的响应。
/// </summary>
public class UserFavoriteResourceCreatedDto
{
    /// <summary>
    /// 收藏记录 ID。
    /// </summary>
    public Guid Id
    {
        get; set;
    }

    /// <summary>
    /// 被收藏的常规资源 ID。
    /// </summary>
    public Guid ResourceId
    {
        get; set;
    }

    public static UserFavoriteResourceCreatedDto FromEntity(UserFavoriteResource entity)
    {
        return new UserFavoriteResourceCreatedDto
        {
            Id = entity.Id,
            ResourceId = entity.ResourceId,
        };
    }
}
