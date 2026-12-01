import { SysUserRoleMutationDto } from './sys-user-role-mutation-dto.model';
import { SysMenuRoleMutationDto } from './sys-menu-role-mutation-dto.model';

/**
 * 系统角色响应。
 */
export interface SysRoleMutationDto {
  /** id */
  id: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
  /** isDeleted */
  isDeleted: boolean;
  /** name */
  name: string;
  /** nameValue */
  nameValue: string;
  /** isSystem */
  isSystem: boolean;
  /** icon */
  icon?: string | null;
  /** sysUserRoles */
  sysUserRoles: SysUserRoleMutationDto[];
  /** sysMenuRoles */
  sysMenuRoles: SysMenuRoleMutationDto[];
}
