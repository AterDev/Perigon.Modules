using Entity.SystemMod;

namespace SystemMod.Models.SysMenuDtos;

/// <summary>
/// 系统菜单响应。
/// </summary>
public sealed class SysMenuMutationDto
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedTime { get; set; }
    public DateTimeOffset UpdatedTime { get; set; }
    public bool IsDeleted { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Path { get; set; }
    public string? Icon { get; set; }
    public SysMenuMutationDto? Parent { get; set; }
    public Guid? ParentId { get; set; }
    public bool IsValid { get; set; }
    public List<SysMenuMutationDto> Children { get; set; } = [];
    public List<SysMenuRoleMutationDto> SysMenuRoles { get; set; } = [];
    public string AccessCode { get; set; } = string.Empty;
    public MenuType MenuType { get; set; }
    public int Sort { get; set; }
    public bool Hidden { get; set; }

    /// <summary>
    /// 从系统菜单实体创建响应。
    /// </summary>
    public static SysMenuMutationDto FromEntity(SysMenu entity)
    {
        return FromEntity(entity, includeRelations: true);
    }

    private static SysMenuMutationDto FromEntity(SysMenu entity, bool includeRelations)
    {
        return new SysMenuMutationDto
        {
            Id = entity.Id,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
            IsDeleted = entity.IsDeleted,
            Name = entity.Name,
            Path = entity.Path,
            Icon = entity.Icon,
            Parent = includeRelations && entity.Parent is not null
                ? FromEntity(entity.Parent, false)
                : null,
            ParentId = entity.ParentId,
            IsValid = entity.IsValid,
            Children = includeRelations
                ? entity.Children.Select(child => FromEntity(child, false)).ToList()
                : [],
            SysMenuRoles = includeRelations
                ? entity.SysMenuRoles.Select(SysMenuRoleMutationDto.FromEntity).ToList()
                : [],
            AccessCode = entity.AccessCode,
            MenuType = entity.MenuType,
            Sort = entity.Sort,
            Hidden = entity.Hidden
        };
    }
}
