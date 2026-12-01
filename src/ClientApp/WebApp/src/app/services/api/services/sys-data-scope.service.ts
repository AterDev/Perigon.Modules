import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { SysDataScopeFilterDto } from '../models/system-mod/sys-data-scope-filter-dto.model';
import { PageList } from '../models/perigon/page-list.model';
import { SysDataScopeItemDto } from '../models/system-mod/sys-data-scope-item-dto.model';
import { SysDataScopeAddDto } from '../models/system-mod/sys-data-scope-add-dto.model';
import { SysDataScopeMutationDto } from '../models/system-mod/sys-data-scope-mutation-dto.model';
import { SysDataScopeUpdateDto } from '../models/system-mod/sys-data-scope-update-dto.model';
import { SysDataScopeDetailDto } from '../models/system-mod/sys-data-scope-detail-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class SysDataScopeService extends BaseService {
  /**
   * 分页查询数据范围。
   * @param data SysDataScopeFilterDto
   */
  filter(data: SysDataScopeFilterDto): Observable<PageList<SysDataScopeItemDto>> {
    const _url = `/api/SysDataScope/filter`;
    return this.request<PageList<SysDataScopeItemDto>>('post', _url, data);
  }
  /**
   * 创建数据范围。
   * @param data SysDataScopeAddDto
   */
  add(data: SysDataScopeAddDto): Observable<SysDataScopeMutationDto> {
    const _url = `/api/SysDataScope`;
    return this.request<SysDataScopeMutationDto>('post', _url, data);
  }
  /**
   * 更新数据范围。
   * @param id string
   * @param data SysDataScopeUpdateDto
   */
  update(id: string, data: SysDataScopeUpdateDto): Observable<SysDataScopeMutationDto> {
    const _url = `/api/SysDataScope/${id}`;
    return this.request<SysDataScopeMutationDto>('patch', _url, data);
  }
  /**
   * 获取数据范围详情。
   * @param id string
   */
  getDetail(id: string): Observable<SysDataScopeDetailDto> {
    const _url = `/api/SysDataScope/${id}`;
    return this.request<SysDataScopeDetailDto>('get', _url);
  }
  /**
   * 删除数据范围。
   * @param id string
   */
  delete(id: string): Observable<void> {
    const _url = `/api/SysDataScope/${id}`;
    return this.request<void>('delete', _url);
  }
}