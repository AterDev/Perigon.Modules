/**
 * 文章查询筛选。
 */
export interface ArticleFilterDto {
  /** 按文章标题筛选。 */
  title?: string | null;
  /** 按文章描述筛选。 */
  description?: string | null;
  /** 按作者名称筛选。 */
  authors?: string | null;
  /** 按翻译后的文章标题筛选。 */
  translateTitle?: string | null;
  /** 按文章语言类型筛选。 */
  languageType?: number | null;
  /** 按文章内容类型筛选。 */
  blogType?: number | null;
  /** 按是否审核筛选。 */
  isAudit?: boolean | null;
  /** 按是否公开筛选。 */
  isPublic?: boolean | null;
  /** 按是否原创筛选。 */
  isOriginal?: boolean | null;
  /** 按作者用户 ID 筛选。 */
  userId?: string | null;
  /** 按所属目录 ID 筛选。 */
  catalogId?: string | null;
  /** 按浏览量筛选。 */
  viewCount?: any | null;
  /** pageIndex */
  pageIndex?: any | null;
  /** pageSize */
  pageSize?: any | null;
}
