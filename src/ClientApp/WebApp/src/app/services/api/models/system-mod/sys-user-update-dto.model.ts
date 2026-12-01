/**
 * 系统用户更新时请求结构
 */
export interface SysUserUpdateDto {
  /** 用户名 */
  userName?: string | null;
  /** 密码 */
  password?: string | null;
  /** 真实姓名 */
  realName?: string | null;
  /** email */
  email?: string | null;
  /** phoneNumber */
  phoneNumber?: string | null;
  /** 头像url */
  avatar?: string | null;
  /** 性别 */
  sex?: number | null;
  /** 角色Id */
  roleIds?: string[] | null;
}
