import { SysMenu } from './sys-menu.model';
import { SysRole } from './sys-role.model';

/**
 * 系统菜单角色关联表
 */
export interface SysMenuRole {
  /** 菜单ID */
  menuId: string;
  /** 角色ID */
  roleId: string;
  /** 导航属性 - 菜单 */
  sysMenu: SysMenu;
  /** 导航属性 - 角色 */
  sysRole: SysRole;
  /** id */
  id: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
  /** isDeleted */
  isDeleted: boolean;
}
