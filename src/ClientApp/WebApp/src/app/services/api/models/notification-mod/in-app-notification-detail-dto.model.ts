export interface InAppNotificationDetailDto {
  /** updatedTime */
  updatedTime: Date;
  /** targetUserIds */
  targetUserIds: string[];
  /** id */
  id: string;
  /** type */
  type: string;
  /** title */
  title: string;
  /** content */
  content: string;
  /** link */
  link: string;
  /** isPublished */
  isPublished: boolean;
  /** publishedTime */
  publishedTime?: Date | null;
  /** expiresTime */
  expiresTime?: Date | null;
  /** isRead */
  isRead: boolean;
  /** createdTime */
  createdTime: Date;
}
