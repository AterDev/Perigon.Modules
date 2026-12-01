import { SysUserRole } from './sys-user-role.model';

/**
 * 系统角色
 */
export interface SysRole {
  /** 角色名称 */
  name: string;
  /** 角色标识 */
  nameValue: string;
  /** 是否系统内置 */
  isSystem: boolean;
  /** 图标 */
  icon?: string | null;
  /** sysUserRoles */
  sysUserRoles: SysUserRole[];
  /** 菜单权限关联 */
  sysMenuRoles: any;
  /** id */
  id: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
  /** isDeleted */
  isDeleted: boolean;
}
