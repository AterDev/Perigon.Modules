/**
 * 系统用户查询筛选
 */
export interface SysUserFilterDto {
  /** 用户名 */
  userName?: string | null;
  /** 角色id */
  roleId?: string | null;
  /** pageIndex */
  pageIndex?: any | null;
  /** pageSize */
  pageSize?: any | null;
}
