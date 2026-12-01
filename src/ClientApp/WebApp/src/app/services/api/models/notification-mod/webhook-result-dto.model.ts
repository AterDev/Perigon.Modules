export interface WebhookResultDto {
  /** eventId */
  eventId: string;
  /** duplicate */
  duplicate: boolean;
  /** deliveryCount */
  deliveryCount: any;
  /** failedCount */
  failedCount: any;
}
