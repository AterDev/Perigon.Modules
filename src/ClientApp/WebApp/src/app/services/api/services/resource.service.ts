import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ResourceFilterDto } from '../models/resource-mod/resource-filter-dto.model';
import { PageList } from '../models/perigon/page-list.model';
import { ResourceItemDto } from '../models/resource-mod/resource-item-dto.model';
import { ResourceDetailDto } from '../models/resource-mod/resource-detail-dto.model';
import { ResourceUpdateDto } from '../models/resource-mod/resource-update-dto.model';
import { ResourceAddDto } from '../models/resource-mod/resource-add-dto.model';
import { ResourceCreatedDto } from '../models/resource-mod/resource-created-dto.model';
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
}