namespace ResourceMod.Models.ResEnvironmentDtos;

/// <summary>资源环境配置响应结构。</summary>
public sealed class ResEnvironmentItemDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public string Color { get; set; } = string.Empty;
    public List<ResourceItemDto> Resources { get; set; } = [];
    public List<ResPermissionItemDto> Permissions { get; set; } = [];

    public static ResEnvironmentItemDto FromEntity(ResEnvironment entity)
    {
        return new ResEnvironmentItemDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            Name = entity.Name,
            Icon = entity.Icon,
            Color = entity.Color
        };
    }
}
