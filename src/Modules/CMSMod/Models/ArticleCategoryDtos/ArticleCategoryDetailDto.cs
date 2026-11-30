using CMSMod.Models.ArticleDtos;

namespace CMSMod.Models.ArticleCategoryDtos;

/// <summary>
/// 目录概要
/// </summary>
/// <inheritdoc cref="ArticleCategory"/>
public class ArticleCategoryDetailDto
{
    /// <summary>目录唯一标识。</summary>
    public Guid Id { get; set; }

    /// <summary>是否已软删除。</summary>
    public bool IsDeleted { get; set; }

    /// <summary>
    /// 目录名称
    /// </summary>
    [StringLength(50)]
    public string Name { get; set; } = default!;

    /// <summary>
    /// 层级
    /// </summary>
    public short Level { get; set; }

    /// <summary>
    /// 父目录
    /// </summary>
    public List<ArticleCategoryDetailDto> Children { get; set; } = [];
    public ArticleCategoryDetailDto? Parent { get; set; }
    public Guid? ParentId { get; set; }
    public List<ArticleItemDto> Blogs { get; set; } = [];
    public Guid UserId { get; set; }
    public DateTimeOffset CreatedTime { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedTime { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>从文章分类创建详情。</summary>
    public static ArticleCategoryDetailDto FromEntity(ArticleCategory entity, ArticleCategory? parent)
    {
        return new ArticleCategoryDetailDto
        {
            Id = entity.Id,
            IsDeleted = entity.IsDeleted,
            Name = entity.Name,
            Level = entity.Level,
            Children = entity.Children.Select(child => FromEntity(child, null)).ToList(),
            Parent = parent is null ? null : FromEntity(parent, null),
            ParentId = entity.ParentId,
            Blogs = entity.Blogs.Select(ArticleItemDto.FromEntity).ToList(),
            UserId = entity.UserId,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
        };
    }
}
