import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ArticleCategoryFilterDto } from '../models/cmsmod/article-category-filter-dto.model';
import { PageList } from '../models/perigon/page-list.model';
import { ArticleCategoryItemDto } from '../models/cmsmod/article-category-item-dto.model';
import { ArticleCategoryAddDto } from '../models/cmsmod/article-category-add-dto.model';
import { ArticleCategoryDetailDto } from '../models/cmsmod/article-category-detail-dto.model';
import { ArticleCategoryUpdateDto } from '../models/cmsmod/article-category-update-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class ArticleCategoryService extends BaseService {
  /**
   * 分页查询文章分类。
   * @param data ArticleCategoryFilterDto
   */
  list(data: ArticleCategoryFilterDto): Observable<PageList<ArticleCategoryItemDto>> {
    const _url = `/api/ArticleCategory/list`;
    return this.request<PageList<ArticleCategoryItemDto>>('post', _url, data);
  }
  /**
   * 创建文章分类。
   * @param data ArticleCategoryAddDto
   */
  add(data: ArticleCategoryAddDto): Observable<ArticleCategoryDetailDto> {
    const _url = `/api/ArticleCategory`;
    return this.request<ArticleCategoryDetailDto>('post', _url, data);
  }
  /**
   * 更新文章分类。
   * @param id string
   * @param data ArticleCategoryUpdateDto
   */
  update(id: string, data: ArticleCategoryUpdateDto): Observable<boolean> {
    const _url = `/api/ArticleCategory/${id}`;
    return this.request<boolean>('patch', _url, data);
  }
  /**
   * 获取文章分类详情。
   * @param id string
   */
  detail(id: string): Observable<any> {
    const _url = `/api/ArticleCategory/${id}`;
    return this.request<any>('get', _url);
  }
  /**
   * 删除文章分类。
   * @param id string
   */
  delete(id: string): Observable<boolean> {
    const _url = `/api/ArticleCategory/${id}`;
    return this.request<boolean>('delete', _url);
  }
}