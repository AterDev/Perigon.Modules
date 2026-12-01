import { SysMenuRole } from './sys-menu-role.model';
import { MenuType } from './menu-type.model';

/**
 * 系统菜单
 */
export interface SysMenu {
  /** 菜单名称 */
  name: string;
  /** 菜单路径 */
  path?: string | null;
  /** 图标 */
  icon?: string | null;
  /** parent */
  parent: any;
  /** parentId */
  parentId?: string | null;
  /** 是否有效 */
  isValid: boolean;
  /** 子菜单 */
  children: SysMenu[];
  /** 所属角色关联 */
  sysMenuRoles: SysMenuRole[];
  /** 权限编码 */
  accessCode: string;
  /** 菜单类型 */
  menuType: MenuType;
  /** 排序 */
  sort: any;
  /** 是否显示 */
  hidden: boolean;
  /** id */
  id: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
  /** isDeleted */
  isDeleted: boolean;
}
