import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ResourceFilterDto } from '../models/resource-mod/resource-filter-dto.model';
import { PageList } from '../models/perigon/page-list.model';
import { ResourceItemDto } from '../models/resource-mod/resource-item-dto.model';
import { ResourceBrowseFilterDto } from '../models/resource-mod/resource-browse-filter-dto.model';
import { ResourceBrowseItemDto } from '../models/resource-mod/resource-browse-item-dto.model';
import { ResourceBrowseOptionsDto } from '../models/resource-mod/resource-browse-options-dto.model';
import { ResourceDetailDto } from '../models/resource-mod/resource-detail-dto.model';
import { ResourceUpdateDto } from '../models/resource-mod/resource-update-dto.model';
import { ResourceAddDto } from '../models/resource-mod/resource-add-dto.model';
import { ResourceCreatedDto } from '../models/resource-mod/resource-created-dto.model';
import { ResourceBatchUpdateDto } from '../models/resource-mod/resource-batch-update-dto.model';
import { ResourceBatchDeleteDto } from '../models/resource-mod/resource-batch-delete-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class ResourceService extends BaseService {
  /**
   * 分页查询资源。
   * @param data ResourceFilterDto
   */
  list(data: ResourceFilterDto): Observable<PageList<ResourceItemDto>> {
    const _url = `/api/Resource/list`;
    return this.request<PageList<ResourceItemDto>>('post', _url, data);
  }
  /**
   * 按当前用户的数据权限分页浏览资源卡片。
   * @param data ResourceBrowseFilterDto
   */
  browse(data: ResourceBrowseFilterDto): Observable<PageList<ResourceBrowseItemDto>> {
    const _url = `/api/Resource/browse`;
    return this.request<PageList<ResourceBrowseItemDto>>('post', _url, data);
  }
  /**
   * 获取当前用户有权浏览的资源筛选项。
   */
  browseOptions(): Observable<ResourceBrowseOptionsDto> {
    const _url = `/api/Resource/browse-options`;
    return this.request<ResourceBrowseOptionsDto>('get', _url);
  }
  /**
   * 获取资源详情。
   * @param id string
   */
  detail(id: string): Observable<any> {
    const _url = `/api/Resource/${id}`;
    return this.request<any>('get', _url);
  }
  /**
   * 更新资源。
   * @param id string
   * @param data ResourceUpdateDto
   */
  update(id: string, data: ResourceUpdateDto): Observable<boolean> {
    const _url = `/api/Resource/${id}`;
    return this.request<boolean>('patch', _url, data);
  }
  /**
   * 删除资源。
   * @param id string
   */
  delete(id: string): Observable<boolean> {
    const _url = `/api/Resource/${id}`;
    return this.request<boolean>('delete', _url);
  }
  /**
   * 创建资源。
   * @param data ResourceAddDto
   */
  add(data: ResourceAddDto): Observable<ResourceCreatedDto> {
    const _url = `/api/Resource`;
    return this.request<ResourceCreatedDto>('post', _url, data);
  }
  /**
   * 批量设置资源环境、分类或两者，返回处理的资源数。
   * @param data ResourceBatchUpdateDto
   */
  batchUpdate(data: ResourceBatchUpdateDto): Observable<number> {
    const _url = `/api/Resource/batch`;
    return this.request<number>('patch', _url, data);
  }
  /**
   * 批量软删除资源，返回删除的资源数。
   * @param data ResourceBatchDeleteDto
   */
  batchDelete(data: ResourceBatchDeleteDto): Observable<number> {
    const _url = `/api/Resource/batch-delete`;
    return this.request<number>('post', _url, data);
  }
}