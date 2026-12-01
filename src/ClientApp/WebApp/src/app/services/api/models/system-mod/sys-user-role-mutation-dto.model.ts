/**
 * 用户与角色关联响应。
 */
export interface SysUserRoleMutationDto {
  /** id */
  id: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
  /** isDeleted */
  isDeleted: boolean;
  /** userId */
  userId: string;
  /** roleId */
  roleId: string;
}
