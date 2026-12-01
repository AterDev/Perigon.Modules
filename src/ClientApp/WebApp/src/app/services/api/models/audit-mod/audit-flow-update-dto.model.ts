import { AuditFlowStepDto } from './audit-flow-step-dto.model';

export interface AuditFlowUpdateDto {
  /** flowKey */
  flowKey?: string | null;
  /** sceneCode */
  sceneCode?: string | null;
  /** name */
  name?: string | null;
  /** isEnabled */
  isEnabled?: boolean | null;
  /** steps */
  steps?: AuditFlowStepDto[] | null;
}
