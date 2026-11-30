import { LanguageType } from '../entity/language-type.model';
import { ContentType } from '../entity/content-type.model';
import { ArticleCategoryDetailDto } from './article-category-detail-dto.model';

/**
 * 文章详情。
 */
export interface ArticleDetailDto {
  /** 文章标题。 */
  title: string;
  /** 文章描述。 */
  description?: string | null;
  /** 文章正文内容。 */
  content: string;
  /** 作者名称。 */
  authors: string;
  /** 翻译后的文章标题。 */
  translateTitle?: string | null;
  /** languageType */
  languageType: LanguageType;
  /** blogType */
  blogType: ContentType;
  /** 是否已审核。 */
  isAudit: boolean;
  /** 是否公开文章。 */
  isPublic: boolean;
  /** 是否为原创文章。 */
  isOriginal: boolean;
  /** 作者用户 ID。 */
  userId: string;
  /** 目录 */
  catalog: ArticleCategoryDetailDto | null;
  /** 所属目录 ID。 */
  catalogId: string;
  /** 浏览量。 */
  viewCount: number;
  /** 文章唯一标识。 */
  id: string;
  /** 创建时间。 */
  createdTime: Date;
  /** 最后更新时间。 */
  updatedTime: Date;
  /** 是否已软删除。 */
  isDeleted: boolean;
}
