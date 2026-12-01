import { SysUserRoleMutationDto } from './sys-user-role-mutation-dto.model';
import { SysLogsMutationDto } from './sys-logs-mutation-dto.model';
import { SysUserOrganizationMutationDto } from './sys-user-organization-mutation-dto.model';
import { SysUserDataScopeGroupMutationDto } from './sys-user-data-scope-group-mutation-dto.model';
import { Sex } from '../entity/sex.model';

/**
 * 系统用户响应。
 */
export interface SysUserMutationDto {
  /** id */
  id: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
  /** isDeleted */
  isDeleted: boolean;
  /** userName */
  userName?: string | null;
  /** realName */
  realName?: string | null;
  /** email */
  email: string;
  /** emailConfirmed */
  emailConfirmed: boolean;
  /** phoneNumber */
  phoneNumber?: string | null;
  /** phoneNumberConfirmed */
  phoneNumberConfirmed: boolean;
  /** twoFactorEnabled */
  twoFactorEnabled: boolean;
  /** lockoutEnd */
  lockoutEnd?: Date | null;
  /** lockoutEnabled */
  lockoutEnabled: boolean;
  /** accessFailedCount */
  accessFailedCount: any;
  /** lastLoginTime */
  lastLoginTime?: Date | null;
  /** lastPwdEditTime */
  lastPwdEditTime: Date;
  /** retryCount */
  retryCount: any;
  /** avatar */
  avatar?: string | null;
  /** sysUserRoles */
  sysUserRoles: SysUserRoleMutationDto[];
  /** sysLogs */
  sysLogs: SysLogsMutationDto[];
  /** sysUserOrganizations */
  sysUserOrganizations: SysUserOrganizationMutationDto[];
  /** dataScopeGroups */
  dataScopeGroups: SysUserDataScopeGroupMutationDto[];
  /** 性别 */
  sex: Sex;
}
