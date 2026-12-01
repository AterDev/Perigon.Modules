export interface NotificationEventItemDto {
  /** id */
  id: string;
  /** eventType */
  eventType: string;
  /** title */
  title: string;
  /** content */
  content: string;
  /** status */
  status: string;
  /** url */
  url: string;
  /** occurredAt */
  occurredAt?: Date | null;
  /** processingStatus */
  processingStatus: string;
}
