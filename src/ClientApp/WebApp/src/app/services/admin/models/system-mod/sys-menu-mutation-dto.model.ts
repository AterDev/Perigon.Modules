import { MenuType } from '../entity/menu-type.model';

export interface SysMenuMutationDto {
  id: string;
  createdTime: Date;
  updatedTime: Date;
  isDeleted: boolean;
  name: string;
  path?: string | null;
  icon?: string | null;
  parent?: SysMenuMutationDto | null;
  parentId?: string | null;
  isValid: boolean;
  children: SysMenuMutationDto[];
  sysMenuRoles: { id: string; menuId: string; roleId: string }[];
  accessCode: string;
  menuType: MenuType;
  sort: number;
  hidden: boolean;
}
