namespace ResourceMod.Models.ResCategoryDtos;

/// <summary>资源分类配置响应结构。</summary>
public sealed class ResCategoryItemDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CatalogCode { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public string Color { get; set; } = string.Empty;
    public List<ResGroupItemDto> Groups { get; set; } = [];
    public List<ResourceItemDto> Resources { get; set; } = [];
    public List<ResPermissionItemDto> Permissions { get; set; } = [];

    public static ResCategoryItemDto FromEntity(ResCategory entity)
    {
        return new ResCategoryItemDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            Name = entity.Name,
            CatalogCode = entity.CatalogCode,
            Icon = entity.Icon,
            Color = entity.Color
        };
    }
}
