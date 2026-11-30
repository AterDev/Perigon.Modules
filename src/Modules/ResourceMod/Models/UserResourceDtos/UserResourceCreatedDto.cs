using Entity.ResourceMod;

namespace ResourceMod.Models.UserResourceDtos;

/// <summary>
/// 用户资源创建成功结构。
/// </summary>
public class UserResourceCreatedDto
{
    /// <summary>
    /// 新创建用户资源的唯一标识。
    /// </summary>
    public Guid Id
    {
        get; set;
    }

    public static UserResourceCreatedDto FromEntity(UserResource entity)
    {
        return new UserResourceCreatedDto
        {
            Id = entity.Id,
        };
    }
}
