/**
 * 替换单个角色的全部环境与分类授权。
 */
export interface ResPermissionUpdateDto {
  /** 授权角色。 */
  roleId: string;
  /** 选中的环境。 */
  environmentIds: string[];
  /** 选中的分类。 */
  categoryIds: string[];
}
