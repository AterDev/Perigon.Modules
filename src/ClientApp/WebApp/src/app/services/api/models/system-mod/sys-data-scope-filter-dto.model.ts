/**
 * 数据权限范围查询条件。
 */
export interface SysDataScopeFilterDto {
  /** name */
  name?: string | null;
  /** resourceCode */
  resourceCode?: string | null;
  /** scopeType */
  scopeType?: number | null;
  /** groupId */
  groupId?: string | null;
  /** pageIndex */
  pageIndex?: any | null;
  /** pageSize */
  pageSize?: any | null;
}
