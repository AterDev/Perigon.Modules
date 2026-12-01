import { SysMenuRoleMutationDto } from './sys-menu-role-mutation-dto.model';
import { MenuType } from '../entity/menu-type.model';

/**
 * 系统菜单响应。
 */
export interface SysMenuMutationDto {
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
  /** path */
  path?: string | null;
  /** icon */
  icon?: string | null;
  /** parent */
  parent: any;
  /** parentId */
  parentId?: string | null;
  /** isValid */
  isValid: boolean;
  /** children */
  children: SysMenuMutationDto[];
  /** sysMenuRoles */
  sysMenuRoles: SysMenuRoleMutationDto[];
  /** accessCode */
  accessCode: string;
  /** menuType */
  menuType: MenuType;
  /** sort */
  sort: any;
  /** hidden */
  hidden: boolean;
}
