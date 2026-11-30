export interface SysRoleMutationDto {
  id: string;
  createdTime: Date;
  updatedTime: Date;
  isDeleted: boolean;
  name: string;
  nameValue: string;
  isSystem: boolean;
  icon?: string | null;
  sysUserRoles: { id: string; userId: string; roleId: string }[];
  sysMenuRoles: { id: string; menuId: string; roleId: string }[];
}
