/**
 * 修改组织。
 */
export interface SysOrganizationUpdateDto {
  /** 组织名称。 */
  name?: string | null;
  /** 外部系统中的组织标识。传 null 可清空。 */
  externalId?: string | null;
  /** 新的父组织。传 null 可移动到根组织。 */
  parentId?: string | null;
}
