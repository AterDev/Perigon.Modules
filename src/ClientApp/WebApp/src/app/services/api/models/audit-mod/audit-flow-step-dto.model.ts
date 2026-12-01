import { AuditMode } from '../entity/audit-mode.model';

export interface AuditFlowStepDto {
  /** stepNo */
  stepNo: any;
  /** name */
  name: string;
  /** auditorUserIds */
  auditorUserIds: string[];
  /** auditMode */
  auditMode: AuditMode;
}
