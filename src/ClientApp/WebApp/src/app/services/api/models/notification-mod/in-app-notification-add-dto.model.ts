export interface InAppNotificationAddDto {
  /** type */
  type: string;
  /** title */
  title: string;
  /** content */
  content: string;
  /** link */
  link: string;
  /** expiresTime */
  expiresTime?: Date | null;
  /** targetUserIds */
  targetUserIds: string[];
  /** publish */
  publish: boolean;
}
