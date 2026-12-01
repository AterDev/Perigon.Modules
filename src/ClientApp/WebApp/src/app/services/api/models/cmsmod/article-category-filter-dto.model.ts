/**
 * 目录查询筛选
 */
export interface ArticleCategoryFilterDto {
  /** 目录名称 */
  name?: string | null;
  /** pageIndex */
  pageIndex?: any | null;
  /** pageSize */
  pageSize?: any | null;
}
