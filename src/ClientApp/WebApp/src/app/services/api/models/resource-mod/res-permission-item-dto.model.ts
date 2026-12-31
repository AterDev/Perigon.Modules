/**
 * 角色的资源授权范围。
 */
export interface ResPermissionItemDto {
  /** 授权角色。 */
  roleId: string;
  /** 选中的环境。 */
  environmentIds: string[];
  /** 选中的分类。 */
  categoryIds: string[];
  /** 已有授权只覆盖部分环境和分类组合。 */
  hasPartialAccess: boolean;
}
