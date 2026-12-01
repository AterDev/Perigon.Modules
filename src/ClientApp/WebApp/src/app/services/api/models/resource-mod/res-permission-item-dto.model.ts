import { ResEnvironmentItemDto } from './res-environment-item-dto.model';
import { ResCategoryItemDto } from './res-category-item-dto.model';

/**
 * 资源环境和分类的角色读取授权响应结构。
 */
export interface ResPermissionItemDto {
  /** id */
  id: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
  /** isDeleted */
  isDeleted: boolean;
  /** roleId */
  roleId: string;
  /** environmentId */
  environmentId: string;
  /** categoryId */
  categoryId: string;
  /** environment */
  environment: any;
  /** category */
  category: any;
}
