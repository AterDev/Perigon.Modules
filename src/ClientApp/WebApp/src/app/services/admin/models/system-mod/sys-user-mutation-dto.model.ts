import { Sex } from '../entity/sex.model';

export interface SysUserMutationDto {
  id: string;
  createdTime: Date;
  updatedTime: Date;
  isDeleted: boolean;
  userName?: string | null;
  realName?: string | null;
  email: string;
  emailConfirmed: boolean;
  phoneNumber?: string | null;
  phoneNumberConfirmed: boolean;
  twoFactorEnabled: boolean;
  lockoutEnd?: Date | null;
  lockoutEnabled: boolean;
  accessFailedCount: number;
  lastLoginTime?: Date | null;
  lastPwdEditTime: Date;
  retryCount: number;
  avatar?: string | null;
  sysUserRoles: { id: string; userId: string; roleId: string }[];
  sysLogs: { id: string; sysUserId: string }[];
  sysUserOrganizations: { id: string; userId: string; organizationId: string }[];
  dataScopeGroups: { id: string; userId: string; dataScopeGroupId: string }[];
  sex: Sex;
}
