export interface NotificationSourceUpdateDto {
  /** name */
  name?: string | null;
  /** type */
  type?: string | null;
  /** enabled */
  enabled?: boolean | null;
  /** secret */
  secret?: string | null;
  /** authType */
  authType?: string | null;
  /** headerKey */
  headerKey?: string | null;
}
