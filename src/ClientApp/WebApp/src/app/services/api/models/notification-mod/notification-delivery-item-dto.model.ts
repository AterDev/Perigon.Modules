export interface NotificationDeliveryItemDto {
  /** id */
  id: string;
  /** eventId */
  eventId: string;
  /** eventType */
  eventType: string;
  /** projectName */
  projectName: string;
  /** objectId */
  objectId: string;
  /** receiverName */
  receiverName: string;
  /** status */
  status: string;
  /** error */
  error?: string | null;
  /** sentAt */
  sentAt?: Date | null;
}
