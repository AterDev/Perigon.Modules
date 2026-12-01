import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { SysLoginDto } from '../models/system-mod/sys-login-dto.model';
import { AccessTokenDto } from '../models/share/access-token-dto.model';
import { SysUserInfoDto } from '../models/system-mod/sys-user-info-dto.model';
import { SysUserFilterDto } from '../models/system-mod/sys-user-filter-dto.model';
import { PageList } from '../models/perigon/page-list.model';
import { SysUserItemDto } from '../models/system-mod/sys-user-item-dto.model';
import { SysUserOptionDto } from '../models/system-mod/sys-user-option-dto.model';
import { SysUserAddDto } from '../models/system-mod/sys-user-add-dto.model';
import { SysUserMutationDto } from '../models/system-mod/sys-user-mutation-dto.model';
import { SysUserUpdateDto } from '../models/system-mod/sys-user-update-dto.model';
import { SysUserDetailDto } from '../models/system-mod/sys-user-detail-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class SysUserService extends BaseService {
  /**
   * 发送用户邮箱验证码。
   * @param email string
   */
  sendVerifyCode(email: string): Observable<void> {
    const _url = `/api/SysUser/verifyCode?email=${email ?? ''}`;
    return this.request<void>('post', _url);
  }
  /**
   * 使用账号凭据登录。
   * @param data SysLoginDto
   */
  login(data: SysLoginDto): Observable<AccessTokenDto> {
    const _url = `/api/SysUser/authorize`;
    return this.request<AccessTokenDto>('post', _url, data);
  }
  /**
   * 获取当前用户信息。
   */
  getUserInfo(): Observable<SysUserInfoDto> {
    const _url = `/api/SysUser/userinfo`;
    return this.request<SysUserInfoDto>('get', _url);
  }
  /**
   * 刷新访问令牌。
   * @param refreshToken string
   */
  refreshToken(refreshToken: string): Observable<AccessTokenDto> {
    const _url = `/api/SysUser/refresh_token?refreshToken=${refreshToken ?? ''}`;
    return this.request<AccessTokenDto>('get', _url);
  }
  /**
   * 退出用户登录。
   * @param id string
   */
  logout(id: string): Observable<void> {
    const _url = `/api/SysUser/logout/${id}`;
    return this.request<void>('post', _url);
  }
  /**
   * 分页查询用户。
   * @param data SysUserFilterDto
   */
  filter(data: SysUserFilterDto): Observable<PageList<SysUserItemDto>> {
    const _url = `/api/SysUser/filter`;
    return this.request<PageList<SysUserItemDto>>('post', _url, data);
  }
  /**
   * 查询审核人和通知收件人选项。
   * @param search string
   */
  searchOptions(search: string | null): Observable<SysUserOptionDto[]> {
    const _url = `/api/SysUser/options?search=${search ?? ''}`;
    return this.request<SysUserOptionDto[]>('get', _url);
  }
  /**
   * 创建用户。
   * @param data SysUserAddDto
   */
  add(data: SysUserAddDto): Observable<SysUserMutationDto> {
    const _url = `/api/SysUser`;
    return this.request<SysUserMutationDto>('post', _url, data);
  }
  /**
   * 修改当前用户密码。
   * @param password string
   * @param newPassword string
   */
  changePassword(password: string, newPassword: string): Observable<boolean> {
    const _url = `/api/SysUser/changePassword?password=${password ?? ''}&newPassword=${newPassword ?? ''}`;
    return this.request<boolean>('patch', _url);
  }
  /**
   * 更新用户。
   * @param id string
   * @param data SysUserUpdateDto
   */
  update(id: string, data: SysUserUpdateDto): Observable<SysUserMutationDto> {
    const _url = `/api/SysUser/${id}`;
    return this.request<SysUserMutationDto>('patch', _url, data);
  }
  /**
   * 获取用户详情。
   * @param id string
   */
  getDetail(id: string): Observable<SysUserDetailDto> {
    const _url = `/api/SysUser/${id}`;
    return this.request<SysUserDetailDto>('get', _url);
  }
  /**
   * 删除用户。
   * @param id string
   */
  delete(id: string): Observable<void> {
    const _url = `/api/SysUser/${id}`;
    return this.request<void>('delete', _url);
  }
}