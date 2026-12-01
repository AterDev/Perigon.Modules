import { ResCategoryItemDto } from './res-category-item-dto.model';
import { ResourceItemDto } from './resource-item-dto.model';

/**
 * 资源分组配置响应结构。
 */
export interface ResGroupItemDto {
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
  /** description */
  description?: string | null;
  /** icon */
  icon?: string | null;
  /** color */
  color: string;
  /** categoryId */
  categoryId: string;
  /** category */
  category: any;
  /** resources */
  resources: ResourceItemDto[];
}
