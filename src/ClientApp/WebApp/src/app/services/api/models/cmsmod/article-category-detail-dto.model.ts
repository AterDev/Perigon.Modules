import { ArticleItemDto } from './article-item-dto.model';

/**
 * 目录概要
 */
export interface ArticleCategoryDetailDto {
  /** 目录唯一标识。 */
  id: string;
  /** 是否已软删除。 */
  isDeleted: boolean;
  /** 目录名称 */
  name: string;
  /** 层级 */
  level: any;
  /** 父目录 */
  children: ArticleCategoryDetailDto[];
  /** parent */
  parent: any;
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
