/**
 * 用户资源查询筛选条件。
 */
export interface UserResourceFilterDto {
  /** 按用户资源状态筛选。 */
  status?: number | null;
  /** 按审核状态筛选。 */
  auditStatus?: number | null;
  /** pageIndex */
  pageIndex?: any | null;
  /** pageSize */
  pageSize?: any | null;
}
