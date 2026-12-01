export interface NotificationReceiverAddDto {
  /** name */
  name: string;
  /** type */
  type: string;
  /** enabled */
  enabled: boolean;
  /** secret */
  secret?: string | null;
  /** endpoint */
  endpoint: string;
  /** httpMethod */
  httpMethod: string;
  /** authType */
  authType: string;
  /** authName */
  authName: string;
  /** authScheme */
  authScheme: string;
  /** bodyTemplate */
  bodyTemplate: string;
  /** timeoutSeconds */
  timeoutSeconds: any;
  /** rateLimitPerMinute */
  rateLimitPerMinute: any;
  /** successField */
  successField: string;
  /** successValue */
  successValue: string;
}
