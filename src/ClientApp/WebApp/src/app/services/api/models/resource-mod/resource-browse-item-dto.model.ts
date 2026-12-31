/**
 * 用户资源浏览卡片。
 */
export interface ResourceBrowseItemDto {
  /** 当前用户是否已收藏。 */
  isFavorite: boolean;
  /** id */
  id: string;
  /** name */
  name: string;
  /** description */
  description?: string | null;
  /** environmentId */
  environmentId: string;
  /** environmentName */
  environmentName: string;
  /** environmentIcon */
  environmentIcon?: string | null;
  /** environmentColor */
  environmentColor: string;
  /** categoryId */
  categoryId: string;
  /** categoryName */
  categoryName: string;
  /** categoryIcon */
  categoryIcon?: string | null;
  /** categoryColor */
  categoryColor: string;
  /** definitionId */
  definitionId: string;
  /** definitionName */
  definitionName: string;
  /** definitionIcon */
  definitionIcon?: string | null;
  /** definitionColor */
  definitionColor: string;
  /** updatedTime */
  updatedTime: Date;
}
