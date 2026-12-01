/**
 * 组织树节点。
 */
export interface SysOrganizationItemDto {
  /** id */
  id: string;
  /** name */
  name: string;
  /** externalId */
  externalId?: string | null;
  /** parentId */
  parentId?: string | null;
  /** children */
  children: SysOrganizationItemDto[];
}
