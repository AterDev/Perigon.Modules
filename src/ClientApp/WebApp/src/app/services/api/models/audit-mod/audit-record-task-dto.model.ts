import { AuditTaskStatus } from '../entity/audit-task-status.model';

export interface AuditRecordTaskDto {
  /** id */
  id: string;
  /** auditRecordDetailId */
  auditRecordDetailId: string;
  /** assigneeUserId */
  assigneeUserId: string;
  /** assigneeNameSnapshot */
  assigneeNameSnapshot: string;
  /** status */
  status: AuditTaskStatus;
  /** comment */
  comment?: string | null;
  /** actedTime */
  actedTime?: Date | null;
}
