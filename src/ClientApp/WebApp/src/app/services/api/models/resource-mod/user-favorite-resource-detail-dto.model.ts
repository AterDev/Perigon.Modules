import { ResourceDetailDto } from './resource-detail-dto.model';

/**
 * 用户收藏资源详情。
 */
export interface UserFavoriteResourceDetailDto {
  /** 收藏记录 ID。 */
  id: string;
  /** 被收藏的常规资源 ID。 */
  resourceId: string;
  /** 收藏时间。 */
  createdTime: Date;
  /** 被收藏资源及其属性值。 */
  resource: ResourceDetailDto;
}
