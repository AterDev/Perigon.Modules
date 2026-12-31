namespace ResourceMod.Models.ResPermissionDtos;

/// <summary>角色的资源授权范围。</summary>
public sealed class ResPermissionItemDto
{
    /// <summary>授权角色。</summary>
    public required Guid RoleId { get; set; }

    /// <summary>选中的环境。</summary>
    [Required]
    public required List<Guid> EnvironmentIds { get; set; }

    /// <summary>选中的分类。</summary>
    [Required]
    public required List<Guid> CategoryIds { get; set; }

    /// <summary>已有授权只覆盖部分环境和分类组合。</summary>
    public bool HasPartialAccess { get; set; }
}
