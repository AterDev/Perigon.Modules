using Entity.ResourceMod;

namespace ResourceMod.Models.ResourceDtos;

/// <summary>用户资源浏览卡片。</summary>
public sealed class ResourceBrowseItemDto
{
    /// <summary>当前用户是否已收藏。</summary>
    public bool IsFavorite
    {
        get; set;
    }

    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public Guid EnvironmentId { get; set; }
    public required string EnvironmentName { get; set; }
    public string? EnvironmentIcon { get; set; }
    public required string EnvironmentColor { get; set; }
    public Guid CategoryId { get; set; }
    public required string CategoryName { get; set; }
    public string? CategoryIcon { get; set; }
    public required string CategoryColor { get; set; }
    public Guid DefinitionId { get; set; }
    public required string DefinitionName { get; set; }
    public string? DefinitionIcon { get; set; }
    public required string DefinitionColor { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }

    public static ResourceBrowseItemDto FromEntity(
        Resource resource,
        ResEnvironment environment,
        ResCategory category,
        ResDefinition definition,
        string? description)
    {
        return new ResourceBrowseItemDto
        {
            Id = resource.Id,
            Name = resource.Name,
            Description = description,
            EnvironmentId = environment.Id,
            EnvironmentName = environment.Name,
            EnvironmentIcon = environment.Icon,
            EnvironmentColor = environment.Color,
            CategoryId = category.Id,
            CategoryName = category.Name,
            CategoryIcon = category.Icon,
            CategoryColor = category.Color,
            DefinitionId = definition.Id,
            DefinitionName = definition.Name,
            DefinitionIcon = definition.Icon,
            DefinitionColor = definition.Color,
            UpdatedTime = resource.UpdatedTime,
        };
    }
}
