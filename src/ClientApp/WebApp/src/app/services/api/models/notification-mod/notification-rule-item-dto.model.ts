export interface NotificationRuleItemDto {
  /** id */
  id: string;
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
