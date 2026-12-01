import { ResGroupItemDto } from './res-group-item-dto.model';
import { ResourceItemDto } from './resource-item-dto.model';
import { ResPermissionItemDto } from './res-permission-item-dto.model';

/**
 * 资源分类配置响应结构。
 */
export interface ResCategoryItemDto {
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
  /** catalogCode */
  catalogCode: string;
  /** icon */
  icon?: string | null;
  /** color */
  color: string;
  /** groups */
  groups: ResGroupItemDto[];
  /** resources */
  resources: ResourceItemDto[];
  /** permissions */
  permissions: ResPermissionItemDto[];
}
