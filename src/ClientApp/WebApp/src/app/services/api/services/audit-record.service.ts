import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { AuditRecordFilterDto } from '../models/audit-mod/audit-record-filter-dto.model';
import { PageList } from '../models/perigon/page-list.model';
import { AuditRecordItemDto } from '../models/audit-mod/audit-record-item-dto.model';
import { AuditRecordSubmitDto } from '../models/audit-mod/audit-record-submit-dto.model';
import { AuditRecordDetailDto } from '../models/audit-mod/audit-record-detail-dto.model';
import { AuditRecordWithdrawDto } from '../models/audit-mod/audit-record-withdraw-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class AuditRecordService extends BaseService {
  /**
   * 查询全部审核记录。
   * @param data AuditRecordFilterDto
   */
  all(data: AuditRecordFilterDto): Observable<PageList<AuditRecordItemDto>> {
    const _url = `/api/admin/audit-records/filter`;
    return this.request<PageList<AuditRecordItemDto>>('post', _url, data);
  }
  /**
   * 提交审核记录。
   * @param data AuditRecordSubmitDto
   */
  submit(data: AuditRecordSubmitDto): Observable<AuditRecordDetailDto> {
    const _url = `/api/audit-records`;
    return this.request<AuditRecordDetailDto>('post', _url, data);
  }
  /**
   * 查询当前用户的审核记录。
   * @param data AuditRecordFilterDto
   */
  mine(data: AuditRecordFilterDto): Observable<PageList<AuditRecordItemDto>> {
    const _url = `/api/audit-records/mine/filter`;
    return this.request<PageList<AuditRecordItemDto>>('post', _url, data);
  }
  /**
   * 获取审核记录详情。
   * @param id string
   */
  get(id: string): Observable<AuditRecordDetailDto> {
    const _url = `/api/audit-records/${id}`;
    return this.request<AuditRecordDetailDto>('get', _url);
  }
  /**
   * 撤回审核记录。
   * @param id string
   * @param data AuditRecordWithdrawDto
   */
  withdraw(id: string, data: AuditRecordWithdrawDto): Observable<AuditRecordDetailDto> {
    const _url = `/api/audit-records/${id}/withdraw`;
    return this.request<AuditRecordDetailDto>('post', _url, data);
  }
}