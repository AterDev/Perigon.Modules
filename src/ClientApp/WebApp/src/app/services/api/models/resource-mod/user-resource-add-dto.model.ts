import { UserResourceStatus } from '../entity/user-resource-status.model';
import { ResourceValueDto } from './resource-value-dto.model';

/**
 * 用户资源新增结构。
 */
export interface UserResourceAddDto {
  /** 资源名称。 */
  name: string;
  /** 资源定义 ID。 */
  definitionId: string;
  /** 资源可见性。Private 表示仅自己可见，ApplyPublic 表示申请公开。 */
  status: UserResourceStatus;
  /** 按资源定义填写的属性值。 */
  values: ResourceValueDto[];
}
