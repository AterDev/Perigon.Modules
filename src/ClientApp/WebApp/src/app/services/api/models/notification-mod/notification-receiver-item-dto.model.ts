export interface NotificationReceiverItemDto {
  /** id */
  id: string;
  /** name */
  name: string;
  /** type */
  type: string;
  /** enabled */
  enabled: boolean;
  /** hasSecret */
  hasSecret: boolean;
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
