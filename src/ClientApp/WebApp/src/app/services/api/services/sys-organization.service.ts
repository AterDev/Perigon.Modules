import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { SysOrganizationItemDto } from '../models/system-mod/sys-organization-item-dto.model';
import { SysOrganizationAddDto } from '../models/system-mod/sys-organization-add-dto.model';
import { SysOrganizationUpdateDto } from '../models/system-mod/sys-organization-update-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class SysOrganizationService extends BaseService {
  /**
   * 获取组织树。
   */
  listTree(): Observable<SysOrganizationItemDto[]> {
    const _url = `/api/SysOrganization`;
    return this.request<SysOrganizationItemDto[]>('get', _url);
  }
  /**
   * 创建组织。
   * @param data SysOrganizationAddDto
   */
  add(data: SysOrganizationAddDto): Observable<SysOrganizationItemDto> {
    const _url = `/api/SysOrganization`;
    return this.request<SysOrganizationItemDto>('post', _url, data);
  }
  /**
   * 更新组织。
   * @param id string
   * @param data SysOrganizationUpdateDto
   */
  update(id: string, data: SysOrganizationUpdateDto): Observable<SysOrganizationItemDto> {
    const _url = `/api/SysOrganization/${id}`;
    return this.request<SysOrganizationItemDto>('patch', _url, data);
  }
  /**
   * 删除组织。
   * @param id string
   */
  delete(id: string): Observable<void> {
    const _url = `/api/SysOrganization/${id}`;
    return this.request<void>('delete', _url);
  }
}