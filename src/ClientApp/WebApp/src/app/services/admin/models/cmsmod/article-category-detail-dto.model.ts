import { ArticleItemDto } from './article-item-dto.model';

/**
 * 目录概要
 */
export interface ArticleCategoryDetailDto {
  /** id */
  id: string;
  /** isDeleted */
  isDeleted: boolean;
  /** 目录名称 */
  name: string;
  /** 层级 */
  level: number;
  /** 目录 */
  children: ArticleCategoryDetailDto[];
  parent: ArticleCategoryDetailDto | null;
  /** parentId */
  parentId?: string | null;
  /** blogs */
  blogs: ArticleItemDto[];
  /** userId */
  userId: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
}
