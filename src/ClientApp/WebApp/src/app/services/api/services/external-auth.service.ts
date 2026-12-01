import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ExternalUserInfoDto } from '../models/share/external-user-info-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class ExternalAuthService extends BaseService {
  /**
   * 使用 Microsoft 账号登录。
   * @param returnUrl string
   */
  signInMicrosoft(returnUrl: string | null): Observable<void> {
    const _url = `/api/ExternalAuth/signin-microsoft?returnUrl=${returnUrl ?? ''}`;
    return this.request<void>('get', _url);
  }
  /**
   * 使用 Google 账号登录。
   * @param returnUrl string
   */
  signInGoogle(returnUrl: string | null): Observable<void> {
    const _url = `/api/ExternalAuth/signin-google?returnUrl=${returnUrl ?? ''}`;
    return this.request<void>('get', _url);
  }
  /**
   * 获取外部登录用户信息。
   * @param type string
   * @param returnUrl string
   */
  getToken(type: string, returnUrl: string | null): Observable<ExternalUserInfoDto> {
    const _url = `/api/ExternalAuth/getToken?type=${type ?? ''}&returnUrl=${returnUrl ?? ''}`;
    return this.request<ExternalUserInfoDto>('get', _url);
  }
}