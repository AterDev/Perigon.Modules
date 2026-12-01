/**
 * 更新数据权限范围。
 */
export interface SysDataScopeUpdateDto {
  /** name */
  name?: string | null;
  /** resourceCode */
  resourceCode?: string | null;
  /** targetIds */
  targetIds?: string[] | null;
  /** scopeType */
  scopeType?: number | null;
  /** groupId */
  groupId?: string | null;
}
