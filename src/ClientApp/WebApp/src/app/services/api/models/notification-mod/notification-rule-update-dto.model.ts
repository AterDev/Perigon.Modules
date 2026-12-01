export interface NotificationRuleUpdateDto {
  /** name */
  name?: string | null;
  /** sourceId */
  sourceId?: string | null;
  /** receiverIds */
  receiverIds?: string[] | null;
  /** eventTypes */
  eventTypes?: string[] | null;
  /** statuses */
  statuses?: string[] | null;
  /** projectIds */
  projectIds?: any[] | null;
  /** enabled */
  enabled?: boolean | null;
}
