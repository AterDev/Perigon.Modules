namespace CMSMod.Models.ArticleCategoryDtos;

/// <summary>
/// 目录添加时请求结构
/// </summary>
/// <inheritdoc cref="ArticleCategory"/>
public class ArticleCategoryAddDto
{
    /// <summary>
    /// 目录名称
    /// </summary>
    [StringLength(50)]
    public required string Name
    {
        get; set;
    }
    public Guid? ParentId
    {
        get; set;
    }

    /// <summary>创建文章分类实体。</summary>
    public ArticleCategory ToEntity()
    {
        return new ArticleCategory
        {
            Name = Name,
            ParentId = ParentId,
        };
    }
}
