import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { UserFavoriteResourceFilterDto } from '../models/resource-mod/user-favorite-resource-filter-dto.model';
import { PageList } from '../models/perigon/page-list.model';
import { UserFavoriteResourceItemDto } from '../models/resource-mod/user-favorite-resource-item-dto.model';
import { UserFavoriteResourceDetailDto } from '../models/resource-mod/user-favorite-resource-detail-dto.model';
import { UserFavoriteResourceAddDto } from '../models/resource-mod/user-favorite-resource-add-dto.model';
import { UserFavoriteResourceCreatedDto } from '../models/resource-mod/user-favorite-resource-created-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class UserFavoriteResourceService extends BaseService {
  /**
   * 查询当前用户收藏的资源。
   * @param data UserFavoriteResourceFilterDto
   */
  mine(data: UserFavoriteResourceFilterDto): Observable<PageList<UserFavoriteResourceItemDto>> {
    const _url = `/api/UserFavoriteResource/mine`;
    return this.request<PageList<UserFavoriteResourceItemDto>>('post', _url, data);
  }
  /**
   * 获取当前用户对资源的收藏详情。
   * @param resourceId string
   */
  detail(resourceId: string): Observable<UserFavoriteResourceDetailDto> {
    const _url = `/api/UserFavoriteResource/${resourceId}`;
    return this.request<UserFavoriteResourceDetailDto>('get', _url);
  }
  /**
   * 取消收藏资源。
   * @param resourceId string
   */
  remove(resourceId: string): Observable<boolean> {
    const _url = `/api/UserFavoriteResource/${resourceId}`;
    return this.request<boolean>('delete', _url);
  }
  /**
   * 收藏资源。
   * @param data UserFavoriteResourceAddDto
   */
  add(data: UserFavoriteResourceAddDto): Observable<UserFavoriteResourceCreatedDto> {
    const _url = `/api/UserFavoriteResource`;
    return this.request<UserFavoriteResourceCreatedDto>('post', _url, data);
  }
}