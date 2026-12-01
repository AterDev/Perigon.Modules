export interface NotificationSourceAddDto {
  /** name */
  name: string;
  /** type */
  type: string;
  /** enabled */
  enabled: boolean;
  /** secret */
  secret?: string | null;
  /** authType */
  authType: string;
  /** headerKey */
  headerKey: string;
}
