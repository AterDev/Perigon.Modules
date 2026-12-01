import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { SysDataScopeGroupFilterDto } from '../models/system-mod/sys-data-scope-group-filter-dto.model';
import { PageList } from '../models/perigon/page-list.model';
import { SysDataScopeGroupItemDto } from '../models/system-mod/sys-data-scope-group-item-dto.model';
import { SysDataScopeGroupAddDto } from '../models/system-mod/sys-data-scope-group-add-dto.model';
import { SysDataScopeGroupMutationDto } from '../models/system-mod/sys-data-scope-group-mutation-dto.model';
import { SysDataScopeGroupUpdateDto } from '../models/system-mod/sys-data-scope-group-update-dto.model';
import { SysDataScopeGroupDetailDto } from '../models/system-mod/sys-data-scope-group-detail-dto.model';
import { SysUserDataScopeGroupSetUsersDto } from '../models/system-mod/sys-user-data-scope-group-set-users-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class SysDataScopeGroupService extends BaseService {
  /**
   * 分页查询数据范围组。
   * @param data SysDataScopeGroupFilterDto
   */
  filter(data: SysDataScopeGroupFilterDto): Observable<PageList<SysDataScopeGroupItemDto>> {
    const _url = `/api/SysDataScopeGroup/filter`;
    return this.request<PageList<SysDataScopeGroupItemDto>>('post', _url, data);
  }
  /**
   * 创建数据范围组。
   * @param data SysDataScopeGroupAddDto
   */
  add(data: SysDataScopeGroupAddDto): Observable<SysDataScopeGroupMutationDto> {
    const _url = `/api/SysDataScopeGroup`;
    return this.request<SysDataScopeGroupMutationDto>('post', _url, data);
  }
  /**
   * 更新数据范围组。
   * @param id string
   * @param data SysDataScopeGroupUpdateDto
   */
  update(id: string, data: SysDataScopeGroupUpdateDto): Observable<SysDataScopeGroupMutationDto> {
    const _url = `/api/SysDataScopeGroup/${id}`;
    return this.request<SysDataScopeGroupMutationDto>('patch', _url, data);
  }
  /**
   * 获取数据范围组详情。
   * @param id string
   */
  getDetail(id: string): Observable<SysDataScopeGroupDetailDto> {
    const _url = `/api/SysDataScopeGroup/${id}`;
    return this.request<SysDataScopeGroupDetailDto>('get', _url);
  }
  /**
   * 删除数据范围组。
   * @param id string
   */
  delete(id: string): Observable<void> {
    const _url = `/api/SysDataScopeGroup/${id}`;
    return this.request<void>('delete', _url);
  }
  /**
   * 获取数据范围组关联的用户 ID。
   * @param id string
   */
  getUserIds(id: string): Observable<string[]> {
    const _url = `/api/SysDataScopeGroup/${id}/users`;
    return this.request<string[]>('get', _url);
  }
  /**
   * 设置数据范围组关联用户。
   * @param id string
   * @param data SysUserDataScopeGroupSetUsersDto
   */
  setUsers(id: string, data: SysUserDataScopeGroupSetUsersDto): Observable<void> {
    const _url = `/api/SysDataScopeGroup/${id}/users`;
    return this.request<void>('put', _url, data);
  }
}