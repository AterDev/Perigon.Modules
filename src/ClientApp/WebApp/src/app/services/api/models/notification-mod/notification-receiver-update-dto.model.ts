export interface NotificationReceiverUpdateDto {
  /** name */
  name?: string | null;
  /** type */
  type?: string | null;
  /** enabled */
  enabled?: boolean | null;
  /** secret */
  secret?: string | null;
  /** endpoint */
  endpoint?: string | null;
  /** httpMethod */
  httpMethod?: string | null;
  /** authType */
  authType?: string | null;
  /** authName */
  authName?: string | null;
  /** authScheme */
  authScheme?: string | null;
  /** bodyTemplate */
  bodyTemplate?: string | null;
  /** timeoutSeconds */
  timeoutSeconds?: any | null;
  /** rateLimitPerMinute */
  rateLimitPerMinute?: any | null;
  /** successField */
  successField?: string | null;
  /** successValue */
  successValue?: string | null;
}
