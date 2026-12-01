import { AuditMode } from '../entity/audit-mode.model';
import { AuditStepStatus } from '../entity/audit-step-status.model';
import { AuditRecordTaskDto } from './audit-record-task-dto.model';

export interface AuditRecordStepDto {
  /** id */
  id: string;
  /** stepNoSnapshot */
  stepNoSnapshot: any;
  /** stepNameSnapshot */
  stepNameSnapshot: string;
  /** auditModeSnapshot */
  auditModeSnapshot: AuditMode;
  /** status */
  status: AuditStepStatus;
  /** startedTime */
  startedTime?: Date | null;
  /** completedTime */
  completedTime?: Date | null;
  /** tasks */
  tasks: AuditRecordTaskDto[];
}
