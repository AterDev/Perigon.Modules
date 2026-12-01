/**
 * 菜单与角色关联响应。
 */
export interface SysMenuRoleMutationDto {
  /** id */
  id: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
  /** isDeleted */
  isDeleted: boolean;
  /** menuId */
  menuId: string;
  /** roleId */
  roleId: string;
}
