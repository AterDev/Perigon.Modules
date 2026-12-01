import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ArticleFilterDto } from '../models/cmsmod/article-filter-dto.model';
import { PageList } from '../models/perigon/page-list.model';
import { ArticleItemDto } from '../models/cmsmod/article-item-dto.model';
import { ArticleAddDto } from '../models/cmsmod/article-add-dto.model';
import { ArticleDetailDto } from '../models/cmsmod/article-detail-dto.model';
import { ArticleImageUploadDto } from '../models/cmsmod/article-image-upload-dto.model';
import { ArticleUpdateDto } from '../models/cmsmod/article-update-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class ArticleService extends BaseService {
  /**
   * 分页查询文章。
   * @param data ArticleFilterDto
   */
  list(data: ArticleFilterDto): Observable<PageList<ArticleItemDto>> {
    const _url = `/api/Article/list`;
    return this.request<PageList<ArticleItemDto>>('post', _url, data);
  }
  /**
   * 创建文章。
   * @param data ArticleAddDto
   */
  add(data: ArticleAddDto): Observable<ArticleDetailDto> {
    const _url = `/api/Article`;
    return this.request<ArticleDetailDto>('post', _url, data);
  }
  /**
   * 上传文章图片。
   * @param file IFile
   */
  uploadImage(file: File): Observable<ArticleImageUploadDto> {
    const formData = new FormData();
    if (file !== null && file !== undefined) formData.append('file', file, file.name);
    const _url = `/api/Article/images`;
    return this.request<ArticleImageUploadDto>('post', _url, formData);
  }
  /**
   * 获取文章详情。
   * @param id string
   */
  detail(id: string): Observable<ArticleDetailDto> {
    const _url = `/api/Article/${id}`;
    return this.request<ArticleDetailDto>('get', _url);
  }
  /**
   * 更新文章。
   * @param id string
   * @param data ArticleUpdateDto
   */
  update(id: string, data: ArticleUpdateDto): Observable<ArticleDetailDto> {
    const _url = `/api/Article/${id}`;
    return this.request<ArticleDetailDto>('patch', _url, data);
  }
  /**
   * 删除文章。
   * @param id string
   */
  delete(id: string): Observable<void> {
    const _url = `/api/Article/${id}`;
    return this.request<void>('delete', _url);
  }
}