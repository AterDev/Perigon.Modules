export interface NotificationRuleAddDto {
  /** name */
  name: string;
  /** sourceId */
  sourceId: string;
  /** receiverIds */
  receiverIds: string[];
  /** eventTypes */
  eventTypes: string[];
  /** statuses */
  statuses: string[];
  /** projectIds */
  projectIds: any[];
  /** enabled */
  enabled: boolean;
}
