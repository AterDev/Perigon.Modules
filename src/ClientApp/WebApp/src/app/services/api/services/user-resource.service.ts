import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UserResourceFilterDto } from '../models/resource-mod/user-resource-filter-dto.model';
import { PageList } from '../models/perigon/page-list.model';
import { UserResourceItemDto } from '../models/resource-mod/user-resource-item-dto.model';
import { UserResourceDetailDto } from '../models/resource-mod/user-resource-detail-dto.model';
import { UserResourceUpdateDto } from '../models/resource-mod/user-resource-update-dto.model';
import { UserResourceAddDto } from '../models/resource-mod/user-resource-add-dto.model';
import { UserResourceCreatedDto } from '../models/resource-mod/user-resource-created-dto.model';
import { UserResourceReviewDto } from '../models/resource-mod/user-resource-review-dto.model';
import { UserResourceRejectDto } from '../models/resource-mod/user-resource-reject-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class UserResourceService extends BaseService {
  /**
   * 查询当前用户提交的资源。
   * @param data UserResourceFilterDto
   */
  mine(data: UserResourceFilterDto): Observable<PageList<UserResourceItemDto>> {
    const _url = `/api/UserResource/mine`;
    return this.request<PageList<UserResourceItemDto>>('post', _url, data);
  }
  /**
   * 查询待审核的用户资源。
   * @param data UserResourceFilterDto
   */
  review(data: UserResourceFilterDto): Observable<PageList<UserResourceItemDto>> {
    const _url = `/api/UserResource/review`;
    return this.request<PageList<UserResourceItemDto>>('post', _url, data);
  }
  /**
   * 获取用户资源详情。
   * @param id string
   */
  detail(id: string): Observable<any> {
    const _url = `/api/UserResource/${id}`;
    return this.request<any>('get', _url);
  }
  /**
   * 更新用户资源。
   * @param id string
   * @param data UserResourceUpdateDto
   */
  update(id: string, data: UserResourceUpdateDto): Observable<boolean> {
    const _url = `/api/UserResource/${id}`;
    return this.request<boolean>('patch', _url, data);
  }
  /**
   * 删除用户资源。
   * @param id string
   */
  delete(id: string): Observable<boolean> {
    const _url = `/api/UserResource/${id}`;
    return this.request<boolean>('delete', _url);
  }
  /**
   * 提交用户资源。
   * @param data UserResourceAddDto
   */
  add(data: UserResourceAddDto): Observable<UserResourceCreatedDto> {
    const _url = `/api/UserResource`;
    return this.request<UserResourceCreatedDto>('post', _url, data);
  }
  /**
   * 审核通过用户资源。
   * @param id string
   * @param data UserResourceReviewDto
   */
  approve(id: string, data: UserResourceReviewDto): Observable<boolean> {
    const _url = `/api/UserResource/${id}/approve`;
    return this.request<boolean>('post', _url, data);
  }
  /**
   * 驳回用户资源。
   * @param id string
   * @param data UserResourceRejectDto
   */
  reject(id: string, data: UserResourceRejectDto): Observable<boolean> {
    const _url = `/api/UserResource/${id}/reject`;
    return this.request<boolean>('post', _url, data);
  }
}