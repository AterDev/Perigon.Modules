namespace ResourceMod.Models.ResourceDtos;

/// <summary>用户资源浏览可用筛选项。</summary>
public sealed class ResourceBrowseOptionsDto
{
    public List<ResourceBrowseOptionDto> Environments { get; set; } = [];
    public List<ResourceBrowseOptionDto> Definitions { get; set; } = [];
    public List<ResourceBrowseOptionDto> Categories { get; set; } = [];
}
