namespace ResourceMod.Models.ResourceDtos;

/// <summary>用户资源浏览筛选项。</summary>
public sealed class ResourceBrowseOptionDto
{
    public Guid Id
    {
        get; set;
    }
    public required string Name
    {
        get; set;
    }
    public string? Icon
    {
        get; set;
    }
    public required string Color
    {
        get; set;
    }
}
