import { SysUserRole } from './sys-user-role.model';
import { SysLogs } from './sys-logs.model';
import { Sex } from './sex.model';

/**
 * 系统用户
 */
export interface SysUser {
  /** 用户名 */
  userName?: string | null;
  /** 真实姓名 */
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
  /** 最后登录时间 */
  lastLoginTime?: Date | null;
  /** 最后密码修改时间 */
  lastPwdEditTime: Date;
  /** 密码重试次数 */
  retryCount: any;
  /** 头像url */
  avatar?: string | null;
  /** sysUserRoles */
  sysUserRoles: SysUserRole[];
  /** sysLogs */
  sysLogs: SysLogs[];
  /** sysUserOrganizations */
  sysUserOrganizations: any;
  /** 数据权限关联表 */
  dataScopeGroups: any;
  /** 性别 */
  sex: Sex;
  /** id */
  id: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
  /** isDeleted */
  isDeleted: boolean;
}
