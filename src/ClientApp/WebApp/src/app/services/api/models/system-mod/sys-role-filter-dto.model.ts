/**
 * 角色查询筛选
 */
export interface SysRoleFilterDto {
  /** 角色显示名称 */
  name?: string | null;
  /** 角色名，系统标识 */
  nameValue?: string | null;
  /** pageIndex */
  pageIndex?: any | null;
  /** pageSize */
  pageSize?: any | null;
}
