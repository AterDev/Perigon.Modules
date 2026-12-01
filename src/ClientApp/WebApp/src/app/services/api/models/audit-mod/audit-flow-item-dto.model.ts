export interface AuditFlowItemDto {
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
