import { AuditRecordStatus } from '../entity/audit-record-status.model';

export interface AuditRecordItemDto {
  /** id */
  id: string;
  /** flowNameSnapshot */
  flowNameSnapshot: string;
  /** sceneCode */
  sceneCode: string;
  /** bizId */
  bizId: string;
  /** applicantUserId */
  applicantUserId: string;
  /** applicantNameSnapshot */
  applicantNameSnapshot: string;
  /** status */
  status: AuditRecordStatus;
  /** currentStepNo */
  currentStepNo?: any | null;
  /** submittedTime */
  submittedTime: Date;
  /** completedTime */
  completedTime?: Date | null;
  /** withdrawnTime */
  withdrawnTime?: Date | null;
}
