using Entity.CMSMod;

namespace CMSMod.Models.ArticleDtos;

/// <summary>
/// 文章列表项。
/// </summary>
/// <inheritdoc cref="Article"/>
public class ArticleItemDto
{
    /// <summary>
    /// 文章标题。
    /// </summary>
    [StringLength(100)]
    public string Title { get; set; } = default!;

    /// <summary>
    /// 文章描述。
    /// </summary>
    [StringLength(300)]
    public string? Description
    {
        get; set;
    }

    /// <summary>
    /// 作者名称。
    /// </summary>
    [StringLength(200)]
    public string Authors { get; set; } = default!;

    /// <summary>
    /// 翻译后的文章标题。
    /// </summary>
    [StringLength(200)]
    public string? TranslateTitle
    {
        get; set;
    }

    /// <summary>
    /// 文章语言类型。
    /// </summary>
    public LanguageType LanguageType { get; set; } = LanguageType.CN;

    /// <summary>
    /// 文章内容类型。
    /// </summary>
    public ContentType BlogType
    {
        get; set;
    }

    /// <summary>
    /// 是否已审核。
    /// </summary>
    public bool IsAudit
    {
        get; set;
    }

    /// <summary>
    /// 是否公开文章。
    /// </summary>
    public bool IsPublic { get; set; } = true;

    /// <summary>
    /// 是否为原创文章。
    /// </summary>
    public bool IsOriginal
    {
        get; set;
    }

    /// <summary>
    /// 作者用户 ID。
    /// </summary>
    public Guid UserId
    {
        get; set;
    }

    /// <summary>
    /// 所属目录 ID。
    /// </summary>
    public Guid CatalogId
    {
        get; set;
    }

    /// <summary>
    /// 浏览量。
    /// </summary>
    public int ViewCount
    {
        get; set;
    }

    /// <summary>
    /// 文章唯一标识。
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// 创建时间。
    /// </summary>
    public DateTimeOffset CreatedTime { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// 最后更新时间。
    /// </summary>
    public DateTimeOffset UpdatedTime { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>根据文章实体创建列表项。</summary>
    public static ArticleItemDto FromEntity(Article entity)
    {
        return new ArticleItemDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            Authors = entity.Authors,
            LanguageType = entity.LanguageType,
            BlogType = entity.ContentType,
            IsAudit = entity.IsAudit,
            IsPublic = entity.IsPublic,
            IsOriginal = entity.IsOriginal,
            UserId = entity.UserId,
            CatalogId = entity.CatalogId,
            ViewCount = entity.ViewCount,
            CreatedTime = entity.CreatedTime,
            UpdatedTime = entity.UpdatedTime,
        };
    }
}
