namespace ResourceMod.Models.UserResourceDtos;

/// <summary>
/// 用户资源列表项结构。
/// </summary>
public class UserResourceItemDto
{
    /// <summary>资源名称。</summary>
    public required string Name { get; set; }

    /// <summary>
    /// 用户资源唯一标识。
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 资源所有者用户 ID。
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// 资源定义 ID。
    /// </summary>
    public Guid DefinitionId { get; set; }

    /// <summary>
    /// 资源定义名称。
    /// </summary>
    public required string DefinitionName { get; set; }

    /// <summary>
    /// 用户资源可见性。
    /// </summary>
    public UserResourceStatus Status { get; set; }

    /// <summary>
    /// 公开申请审核状态。
    /// </summary>
    public UserResourceAuditStatus AuditStatus { get; set; }

    /// <summary>
    /// 审核通过后创建的常规资源 ID。
    /// </summary>
    public Guid? ApprovedResourceId { get; set; }

    /// <summary>
    /// 审核意见或驳回原因。
    /// </summary>
    public string? ReviewComment { get; set; }

    /// <summary>
    /// 最后更新时间。
    /// </summary>
    public DateTimeOffset UpdatedTime { get; set; }

    /// <summary>从用户资源创建列表项。</summary>
    public static UserResourceItemDto FromEntity(UserResource resource, string definitionName)
    {
        return new UserResourceItemDto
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
        };
    }
}
