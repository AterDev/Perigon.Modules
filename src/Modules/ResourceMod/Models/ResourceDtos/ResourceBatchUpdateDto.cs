namespace ResourceMod.Models.ResourceDtos;

/// <summary>批量修改环境或分类。</summary>
public sealed class ResourceBatchUpdateDto
{
    /// <summary>选中的资源 ID，单次 1 至 100 条。</summary>
    [Required, MinLength(1), MaxLength(100)]
    public required List<Guid> Ids
    {
        get; set;
    }

    /// <summary>目标环境 ID，省略时保留原环境。</summary>
    public Guid? EnvironmentId
    {
        get; set;
    }

    /// <summary>目标分类 ID，设置后清除不属于目标分类的分组。</summary>
    public Guid? CategoryId
    {
        get; set;
    }
}
