/**
 * 用户资源浏览筛选条件。
 */
export interface ResourceBrowseFilterDto {
  /** 仅返回当前用户已收藏且仍可访问的资源。 */
  favoritesOnly?: boolean | null;
  /** 按环境筛选。 */
  environmentId?: string | null;
  /** 按资源定义筛选。 */
  definitionId?: string | null;
  /** 按分类筛选。 */
  categoryId?: string | null;
  /** 按资源名称、类型名称和描述搜索。 */
  searchKey?: string | null;
  /** pageIndex */
  pageIndex?: any | null;
  /** pageSize */
  pageSize?: any | null;
}
