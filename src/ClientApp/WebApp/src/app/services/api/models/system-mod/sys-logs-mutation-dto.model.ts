import { UserActionType } from '../perigon/user-action-type.model';

/**
 * 系统日志关联响应。
 */
export interface SysLogsMutationDto {
  /** id */
  id: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
  /** isDeleted */
  isDeleted: boolean;
  /** actionUserName */
  actionUserName: string;
  /** targetName */
  targetName?: string | null;
  /** route */
  route: string;
  /** actionType */
  actionType: UserActionType;
  /** description */
  description?: string | null;
  /** sysUserId */
  sysUserId: string;
}
