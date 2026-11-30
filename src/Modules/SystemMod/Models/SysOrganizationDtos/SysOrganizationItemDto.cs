using Entity.SystemMod;

namespace SystemMod.Models.SysOrganizationDtos;

/// <summary>
/// 组织树节点。
/// </summary>
public sealed class SysOrganizationItemDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? ExternalId { get; set; }

    public Guid? ParentId { get; set; }

    public List<SysOrganizationItemDto> Children { get; set; } = [];

    /// <summary>
    /// 从组织实体创建树节点。
    /// </summary>
    public static SysOrganizationItemDto FromEntity(SysOrganization entity)
    {
        return new SysOrganizationItemDto
        {
            Id = entity.Id,
            Name = entity.Name,
            ExternalId = entity.ExternalId,
            ParentId = entity.ParentId,
            Children = entity.Children.Select(FromEntity).ToList()
        };
    }
}
