using ResourceMod.Models.ResourceDtos;
using Entity.ResourceMod;

namespace ResourceMod.Models.UserFavoriteResourceDtos;

/// <summary>
/// 用户收藏资源详情。
/// </summary>
public class UserFavoriteResourceDetailDto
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

    /// <summary>
    /// 收藏时间。
    /// </summary>
    public DateTimeOffset CreatedTime
    {
        get; set;
    }

    /// <summary>
    /// 被收藏资源及其属性值。
    /// </summary>
    public required ResourceDetailDto Resource
    {
        get; set;
    }

    /// <summary>从收藏实体创建详情。</summary>
    public static UserFavoriteResourceDetailDto FromEntity(UserFavoriteResource entity, ResourceDetailDto resource)
    {
        return new UserFavoriteResourceDetailDto
        {
            Id = entity.Id,
            ResourceId = entity.ResourceId,
            CreatedTime = entity.CreatedTime,
            Resource = resource
        };
    }
}
