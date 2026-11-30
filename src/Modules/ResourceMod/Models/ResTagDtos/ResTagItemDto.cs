namespace ResourceMod.Models.ResTagDtos;

/// <summary>资源标签配置响应结构。</summary>
public sealed class ResTagItemDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string? Icon { get; set; }

    public static ResTagItemDto FromEntity(ResTag entity)
    {
        return new ResTagItemDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            Name = entity.Name,
            Color = entity.Color,
            Icon = entity.Icon
        };
    }
}
