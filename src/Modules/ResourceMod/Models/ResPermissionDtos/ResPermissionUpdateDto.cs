namespace ResourceMod.Models.ResPermissionDtos;

/// <summary>替换单个角色的全部环境与分类授权。</summary>
public sealed class ResPermissionUpdateDto
{
    /// <summary>授权角色。</summary>
    public required Guid RoleId
    {
        get; set;
    }

    /// <summary>选中的环境。</summary>
    [Required]
    public required List<Guid> EnvironmentIds
    {
        get; set;
    }

    /// <summary>选中的分类。</summary>
    [Required]
    public required List<Guid> CategoryIds
    {
        get; set;
    }
}
