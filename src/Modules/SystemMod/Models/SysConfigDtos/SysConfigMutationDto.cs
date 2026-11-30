using Entity.SystemMod;

namespace SystemMod.Models.SysConfigDtos;

/// <summary>
/// 系统配置写操作响应。
/// </summary>
public sealed class SysConfigMutationDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Valid { get; set; }
    public bool IsSystem { get; set; }
    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// 从系统配置实体创建响应。
    /// </summary>
    public static SysConfigMutationDto FromEntity(SysConfig entity)
    {
        return new SysConfigMutationDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            Key = entity.Key,
            Value = entity.Value,
            Description = entity.Description,
            Valid = entity.Valid,
            IsSystem = entity.IsSystem,
            GroupName = entity.GroupName
        };
    }
}
