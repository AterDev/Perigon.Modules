export interface InAppNotificationReadDto {
  /** id */
  id: string;
  /** isRead */
  isRead: boolean;
  /** readTime */
  readTime?: Date | null;
}
