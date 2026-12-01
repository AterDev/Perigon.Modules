import { SysUser } from './sys-user.model';
import { SysRole } from './sys-role.model';

/**
 * 系统用户角色关联表
 */
export interface SysUserRole {
  /** 用户ID */
  userId: string;
  /** 角色ID */
  roleId: string;
  /** 导航属性 - 用户 */
  user: SysUser;
  /** 导航属性 - 角色 */
  role: SysRole;
  /** id */
  id: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
  /** isDeleted */
  isDeleted: boolean;
}
