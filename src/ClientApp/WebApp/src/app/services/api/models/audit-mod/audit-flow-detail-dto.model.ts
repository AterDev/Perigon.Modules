import { AuditFlowStepDto } from './audit-flow-step-dto.model';

export interface AuditFlowDetailDto {
  /** steps */
  steps: AuditFlowStepDto[];
  /** id */
  id: string;
  /** flowKey */
  flowKey: string;
  /** sceneCode */
  sceneCode: string;
  /** name */
  name: string;
  /** isEnabled */
  isEnabled: boolean;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
}
