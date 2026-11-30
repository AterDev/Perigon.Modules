namespace ResourceMod.Models.ResGroupDtos;

/// <summary>资源分组配置响应结构。</summary>
public sealed class ResGroupItemDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public string Color { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public ResCategoryItemDto? Category { get; set; }
    public List<ResourceItemDto> Resources { get; set; } = [];

    public static ResGroupItemDto FromEntity(ResGroup entity)
    {
        return new ResGroupItemDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            Name = entity.Name,
            Description = entity.Description,
            Icon = entity.Icon,
            Color = entity.Color,
            CategoryId = entity.CategoryId
        };
    }
}
