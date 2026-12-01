import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { AuditTaskFilterDto } from '../models/audit-mod/audit-task-filter-dto.model';
import { PageList } from '../models/perigon/page-list.model';
import { AuditTaskItemDto } from '../models/audit-mod/audit-task-item-dto.model';
import { AuditTaskDetailDto } from '../models/audit-mod/audit-task-detail-dto.model';
import { AuditDecisionDto } from '../models/audit-mod/audit-decision-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class AuditTaskService extends BaseService {
  /**
   * 查询当前用户的审核任务。
   * @param data AuditTaskFilterDto
   */
  mine(data: AuditTaskFilterDto): Observable<PageList<AuditTaskItemDto>> {
    const _url = `/api/audit-tasks/mine/filter`;
    return this.request<PageList<AuditTaskItemDto>>('post', _url, data);
  }
  /**
   * 获取审核任务详情。
   * @param id string
   */
  get(id: string): Observable<AuditTaskDetailDto> {
    const _url = `/api/audit-tasks/${id}`;
    return this.request<AuditTaskDetailDto>('get', _url);
  }
  /**
   * 通过审核任务。
   * @param id string
   * @param data AuditDecisionDto
   */
  approve(id: string, data: AuditDecisionDto): Observable<AuditTaskDetailDto> {
    const _url = `/api/audit-tasks/${id}/approve`;
    return this.request<AuditTaskDetailDto>('post', _url, data);
  }
  /**
   * 驳回审核任务。
   * @param id string
   * @param data AuditDecisionDto
   */
  reject(id: string, data: AuditDecisionDto): Observable<AuditTaskDetailDto> {
    const _url = `/api/audit-tasks/${id}/reject`;
    return this.request<AuditTaskDetailDto>('post', _url, data);
  }
}