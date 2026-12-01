import { ResValueType } from '../entity/res-value-type.model';

/**
 * 资源属性响应结构。
 */
export interface ResDefinitionPropertyItemDto {
  /** 资源属性唯一标识。 */
  id: string;
  /** 创建时间。 */
  createdTime: Date;
  /** 最后更新时间。 */
  updatedTime: Date;
  /** 是否已删除。 */
  isDeleted: boolean;
  /** 属性名称。 */
  name: string;
  /** 属性值类型。 */
  valueType: ResValueType;
  /** 是否必填。 */
  isRequired: boolean;
  /** 属性值最大长度。 */
  maxLength: any;
  /** 属性在资源定义中的显示排序。 */
  sort: any;
}
