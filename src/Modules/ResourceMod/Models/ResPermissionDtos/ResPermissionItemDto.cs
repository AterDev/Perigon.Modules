namespace ResourceMod.Models.ResPermissionDtos;

/// <summary>资源环境和分类的角色读取授权响应结构。</summary>
public sealed class ResPermissionItemDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public Guid RoleId { get; set; }
    public Guid EnvironmentId { get; set; }
    public Guid CategoryId { get; set; }
    public ResEnvironmentItemDto? Environment { get; set; }
    public ResCategoryItemDto? Category { get; set; }

    public static ResPermissionItemDto FromEntity(ResPermission entity)
    {
        return new ResPermissionItemDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            RoleId = entity.RoleId,
            EnvironmentId = entity.EnvironmentId,
            CategoryId = entity.CategoryId
        };
    }
}
