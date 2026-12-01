/**
 * 系统配置写操作响应。
 */
export interface SysConfigMutationDto {
  /** id */
  id: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
  /** isDeleted */
  isDeleted: boolean;
  /** key */
  key: string;
  /** value */
  value: string;
  /** description */
  description?: string | null;
  /** valid */
  valid: boolean;
  /** isSystem */
  isSystem: boolean;
  /** groupName */
  groupName: string;
}
