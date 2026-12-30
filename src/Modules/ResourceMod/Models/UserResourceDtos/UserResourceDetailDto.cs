namespace ResourceMod.Models.UserResourceDtos;

/// <summary>
/// 用户资源详情结构。
/// </summary>
public class UserResourceDetailDto : UserResourceItemDto
{
    /// <summary>
    /// 用户资源属性值列表。
    /// </summary>
    public List<ResourceValueDetailDto> Values { get; set; } = [];

    /// <summary>从用户资源和属性值创建详情。</summary>
    public static UserResourceDetailDto FromEntity(UserResource resource, string definitionName, IEnumerable<UserResValue> values)
    {
        return new UserResourceDetailDto
        {
            Id = resource.Id,
            Name = resource.Name,
            UserId = resource.UserId,
            DefinitionId = resource.DefinitionId,
            DefinitionName = definitionName,
            Status = resource.Status,
            AuditStatus = resource.AuditStatus,
            ApprovedResourceId = resource.ApprovedResourceId,
            ReviewComment = resource.ReviewComment,
            UpdatedTime = resource.UpdatedTime,
            Values = [.. values.Select(ResourceValueDetailDto.FromEntity)],
        };
    }
}
