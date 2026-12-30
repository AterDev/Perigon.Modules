namespace ResourceMod.Models.UserResourceDtos;

/// <summary>
/// 用户资源新增结构。
/// </summary>
public class UserResourceAddDto
{
    /// <summary>资源名称。</summary>
    [Required, StringLength(200)]
    public required string Name
    {
        get; set;
    }

    /// <summary>
    /// 资源定义 ID。
    /// </summary>
    public Guid DefinitionId
    {
        get; set;
    }

    /// <summary>
    /// 资源可见性。Private 表示仅自己可见，ApplyPublic 表示申请公开。
    /// </summary>
    public UserResourceStatus Status
    {
        get; set;
    }

    /// <summary>
    /// 按资源定义填写的属性值。
    /// </summary>
    public List<ResourceValueDto> Values { get; set; } = [];

    /// <summary>创建用户资源实体。</summary>
    public UserResource ToEntity(Guid userId)
    {
        return new UserResource
        {
            UserId = userId,
            Name = Name,
            DefinitionId = DefinitionId,
            Status = Status,
        };
    }
}
