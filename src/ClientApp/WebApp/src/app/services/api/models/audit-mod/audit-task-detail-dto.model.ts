import { AuditRecordDetailDto } from './audit-record-detail-dto.model';
import { AuditTaskStatus } from '../entity/audit-task-status.model';

export interface AuditTaskDetailDto {
  /** record */
  record: AuditRecordDetailDto;
  /** id */
  id: string;
  /** auditRecordId */
  auditRecordId: string;
  /** auditRecordDetailId */
  auditRecordDetailId: string;
  /** assigneeUserId */
  assigneeUserId: string;
  /** assigneeNameSnapshot */
  assigneeNameSnapshot: string;
  /** status */
  status: AuditTaskStatus;
  /** stepNo */
  stepNo: any;
  /** stepName */
  stepName: string;
  /** bizId */
  bizId: string;
  /** comment */
  comment?: string | null;
  /** actedTime */
  actedTime?: Date | null;
}
