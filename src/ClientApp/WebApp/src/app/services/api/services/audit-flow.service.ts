import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { AuditFlowFilterDto } from '../models/audit-mod/audit-flow-filter-dto.model';
import { PageList } from '../models/perigon/page-list.model';
import { AuditFlowItemDto } from '../models/audit-mod/audit-flow-item-dto.model';
import { AuditFlowDetailDto } from '../models/audit-mod/audit-flow-detail-dto.model';
import { AuditFlowUpdateDto } from '../models/audit-mod/audit-flow-update-dto.model';
import { AuditFlowAddDto } from '../models/audit-mod/audit-flow-add-dto.model';
import { AuditFlowEnabledUpdateDto } from '../models/audit-mod/audit-flow-enabled-update-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class AuditFlowService extends BaseService {
  /**
   * 分页查询审核流程。
   * @param data AuditFlowFilterDto
   */
  filter(data: AuditFlowFilterDto): Observable<PageList<AuditFlowItemDto>> {
    const _url = `/api/admin/audit-flows/filter`;
    return this.request<PageList<AuditFlowItemDto>>('post', _url, data);
  }
  /**
   * 获取审核流程详情。
   * @param id string
   */
  get(id: string): Observable<AuditFlowDetailDto> {
    const _url = `/api/admin/audit-flows/${id}`;
    return this.request<AuditFlowDetailDto>('get', _url);
  }
  /**
   * 更新审核流程。
   * @param id string
   * @param data AuditFlowUpdateDto
   */
  update(id: string, data: AuditFlowUpdateDto): Observable<AuditFlowDetailDto> {
    const _url = `/api/admin/audit-flows/${id}`;
    return this.request<AuditFlowDetailDto>('put', _url, data);
  }
  /**
   * 删除审核流程。
   * @param id string
   */
  delete(id: string): Observable<boolean> {
    const _url = `/api/admin/audit-flows/${id}`;
    return this.request<boolean>('delete', _url);
  }
  /**
   * 创建审核流程。
   * @param data AuditFlowAddDto
   */
  add(data: AuditFlowAddDto): Observable<AuditFlowDetailDto> {
    const _url = `/api/admin/audit-flows`;
    return this.request<AuditFlowDetailDto>('post', _url, data);
  }
  /**
   * 启用或停用审核流程。
   * @param id string
   * @param data AuditFlowEnabledUpdateDto
   */
  setEnabled(id: string, data: AuditFlowEnabledUpdateDto): Observable<boolean> {
    const _url = `/api/admin/audit-flows/${id}/enabled`;
    return this.request<boolean>('patch', _url, data);
  }
}