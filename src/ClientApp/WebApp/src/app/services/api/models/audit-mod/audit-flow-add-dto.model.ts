import { AuditFlowStepDto } from './audit-flow-step-dto.model';

export interface AuditFlowAddDto {
  /** flowKey */
  flowKey: string;
  /** sceneCode */
  sceneCode: string;
  /** name */
  name: string;
  /** isEnabled */
  isEnabled: boolean;
  /** steps */
  steps: AuditFlowStepDto[];
}
