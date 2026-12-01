import { ResourceItemDto } from './resource-item-dto.model';
import { ResPermissionItemDto } from './res-permission-item-dto.model';

/**
 * 资源环境配置响应结构。
 */
export interface ResEnvironmentItemDto {
  /** id */
  id: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
  /** isDeleted */
  isDeleted: boolean;
  /** name */
  name: string;
  /** icon */
  icon?: string | null;
  /** color */
  color: string;
  /** resources */
  resources: ResourceItemDto[];
  /** permissions */
  permissions: ResPermissionItemDto[];
}
