namespace ResourceMod.Models.ResourceDtos;

/// <summary>用户资源浏览筛选条件。</summary>
public sealed class ResourceBrowseFilterDto : FilterBase
{
    /// <summary>仅返回当前用户已收藏且仍可访问的资源。</summary>
    public bool FavoritesOnly
    {
        get; set;
    }

    /// <summary>按环境筛选。</summary>
    public Guid? EnvironmentId
    {
        get; set;
    }

    /// <summary>按资源定义筛选。</summary>
    public Guid? DefinitionId
    {
        get; set;
    }

    /// <summary>按分类筛选。</summary>
    public Guid? CategoryId
    {
        get; set;
    }

    /// <summary>按资源名称、类型名称和描述搜索。</summary>
    public string? SearchKey
    {
        get; set;
    }
}
