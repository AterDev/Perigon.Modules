import { ResDefinitionPropertyItemDto } from '../resource-mod/res-definition-property-item-dto.model';
import { ResourceItemDto } from '../resource-mod/resource-item-dto.model';

/**
 * 资源定义响应结构。
 */
export interface ResDefinitionItemDto {
  /** 资源定义唯一标识。 */
  id: string;
  /** 创建时间。 */
  createdTime: Date;
  /** 最后更新时间。 */
  updatedTime: Date;
  /** 是否已删除。 */
  isDeleted: boolean;
  /** 资源定义名称。 */
  name: string;
  /** Material Icons 图标名称，以字符串形式持久化。 */
  icon?: string | null;
  /** 资源定义图标颜色。 */
  color: string;
  /** 定义包含的属性，按关联排序。 */
  properties: ResDefinitionPropertyItemDto[];
  /** 使用此定义的资源。配置接口当前不填充此集合。 */
  resources: ResourceItemDto[];
}
