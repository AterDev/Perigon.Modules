using Entity.ResourceMod;

namespace ResourceMod.Models.UserFavoriteResourceDtos;

/// <summary>
/// 新增用户收藏资源请求。
/// </summary>
public class UserFavoriteResourceAddDto
{
    /// <summary>
    /// 要收藏的常规资源 ID。
    /// </summary>
    public Guid ResourceId
    {
        get; set;
    }

    /// <summary>创建用户收藏实体。</summary>
    public UserFavoriteResource ToEntity(Guid userId)
    {
        return new UserFavoriteResource
        {
            UserId = userId,
            ResourceId = ResourceId
        };
    }
}
