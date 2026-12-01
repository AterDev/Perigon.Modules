/**
 * 系统配置查询筛选
 */
export interface SysConfigFilterDto {
  /** key */
  key?: string | null;
  /** 组 */
  groupName?: string | null;
  /** pageIndex */
  pageIndex?: any | null;
  /** pageSize */
  pageSize?: any | null;
}
