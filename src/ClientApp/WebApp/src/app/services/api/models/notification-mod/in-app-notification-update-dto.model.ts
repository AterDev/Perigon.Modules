export interface InAppNotificationUpdateDto {
  /** type */
  type?: string | null;
  /** title */
  title?: string | null;
  /** content */
  content?: string | null;
  /** link */
  link?: string | null;
  /** expiresTime */
  expiresTime?: Date | null;
  /** clearExpiresTime */
  clearExpiresTime?: boolean | null;
  /** targetUserIds */
  targetUserIds?: string[] | null;
}
