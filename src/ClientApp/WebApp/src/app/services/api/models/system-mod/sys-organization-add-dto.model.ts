/**
 * 创建组织。
 */
export interface SysOrganizationAddDto {
  /** 组织名称。 */
  name: string;
  /** 外部系统中的组织标识。 */
  externalId?: string | null;
  /** 父组织。为空时创建根组织。 */
  parentId?: string | null;
}
