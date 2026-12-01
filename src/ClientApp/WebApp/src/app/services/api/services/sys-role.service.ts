import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { SysRoleFilterDto } from '../models/system-mod/sys-role-filter-dto.model';
import { PageList } from '../models/perigon/page-list.model';
import { SysRoleItemDto } from '../models/system-mod/sys-role-item-dto.model';
import { SysRoleAddDto } from '../models/system-mod/sys-role-add-dto.model';
import { SysRoleMutationDto } from '../models/system-mod/sys-role-mutation-dto.model';
import { SysRoleUpdateDto } from '../models/system-mod/sys-role-update-dto.model';
import { SysRoleDetailDto } from '../models/system-mod/sys-role-detail-dto.model';
import { SysRoleSetMenusDto } from '../models/system-mod/sys-role-set-menus-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class SysRoleService extends BaseService {
  /**
   * 分页查询角色。
   * @param data SysRoleFilterDto
   */
  list(data: SysRoleFilterDto): Observable<PageList<SysRoleItemDto>> {
    const _url = `/api/SysRole/filter`;
    return this.request<PageList<SysRoleItemDto>>('post', _url, data);
  }
  /**
   * 创建角色。
   * @param data SysRoleAddDto
   */
  add(data: SysRoleAddDto): Observable<SysRoleMutationDto> {
    const _url = `/api/SysRole`;
    return this.request<SysRoleMutationDto>('post', _url, data);
  }
  /**
   * 更新角色。
   * @param id string
   * @param data SysRoleUpdateDto
   */
  update(id: string, data: SysRoleUpdateDto): Observable<SysRoleMutationDto> {
    const _url = `/api/SysRole/${id}`;
    return this.request<SysRoleMutationDto>('patch', _url, data);
  }
  /**
   * 获取角色详情。
   * @param id string
   */
  detail(id: string): Observable<SysRoleDetailDto> {
    const _url = `/api/SysRole/${id}`;
    return this.request<SysRoleDetailDto>('get', _url);
  }
  /**
   * 删除角色。
   * @param id string
   */
  delete(id: string): Observable<void> {
    const _url = `/api/SysRole/${id}`;
    return this.request<void>('delete', _url);
  }
  /**
   * 更新角色菜单。
   * @param data SysRoleSetMenusDto
   */
  updateMenus(data: SysRoleSetMenusDto): Observable<SysRoleMutationDto> {
    const _url = `/api/SysRole/menus`;
    return this.request<SysRoleMutationDto>('put', _url, data);
  }
}