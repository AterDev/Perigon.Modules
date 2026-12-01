export interface AuditRecordSubmitDto {
  /** sceneCode */
  sceneCode: string;
  /** bizId */
  bizId: string;
  /** applyReason */
  applyReason: string;
  /** formSnapshotJson */
  formSnapshotJson?: string | null;
}
