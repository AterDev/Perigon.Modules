namespace ResourceMod.Models.ResourceDtos;

/// <summary>批量删除资源。</summary>
public sealed class ResourceBatchDeleteDto
{
    /// <summary>选中的资源 ID，单次 1 至 100 条。</summary>
    [Required, MinLength(1), MaxLength(100)]
    public required List<Guid> Ids
    {
        get; set;
    }
}
