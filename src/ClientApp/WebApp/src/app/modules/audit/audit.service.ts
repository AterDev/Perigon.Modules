import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiClient } from 'src/app/services/api/api-client';
import { PageList } from 'src/app/services/api/models/perigon/page-list.model';
import { AuditDecisionDto } from 'src/app/services/api/models/audit-mod/audit-decision-dto.model';
import { AuditFlowAddDto } from 'src/app/services/api/models/audit-mod/audit-flow-add-dto.model';
import { AuditFlowDetailDto } from 'src/app/services/api/models/audit-mod/audit-flow-detail-dto.model';
import { AuditFlowFilterDto } from 'src/app/services/api/models/audit-mod/audit-flow-filter-dto.model';
import { AuditFlowItemDto } from 'src/app/services/api/models/audit-mod/audit-flow-item-dto.model';
import { AuditRecordDetailDto } from 'src/app/services/api/models/audit-mod/audit-record-detail-dto.model';
import { AuditRecordFilterDto } from 'src/app/services/api/models/audit-mod/audit-record-filter-dto.model';
import { AuditRecordItemDto } from 'src/app/services/api/models/audit-mod/audit-record-item-dto.model';
import { AuditRecordWithdrawDto } from 'src/app/services/api/models/audit-mod/audit-record-withdraw-dto.model';
import { AuditTaskDetailDto } from 'src/app/services/api/models/audit-mod/audit-task-detail-dto.model';
import { AuditTaskFilterDto } from 'src/app/services/api/models/audit-mod/audit-task-filter-dto.model';
import { AuditTaskItemDto } from 'src/app/services/api/models/audit-mod/audit-task-item-dto.model';
import { AuditRecordStatus } from 'src/app/services/api/models/entity/audit-record-status.model';
import { AuditTaskStatus } from 'src/app/services/api/models/entity/audit-task-status.model';

@Injectable({ providedIn: 'root' })
export class AuditService {
  constructor(private readonly client: ApiClient) {}

  flows(
    sceneCode?: string | null,
    keyword?: string | null,
    isEnabled?: boolean | null,
    pageIndex = 1,
    pageSize = 20,
  ): Observable<PageList<AuditFlowItemDto>> {
    const data: AuditFlowFilterDto = {
      sceneCode: sceneCode ?? null,
      keyword: keyword ?? null,
      isEnabled: isEnabled ?? null,
      pageIndex,
      pageSize,
    };
    return this.client.auditFlow.filter(data);
  }

  flow(id: string): Observable<AuditFlowDetailDto> {
    return this.client.auditFlow.get(id);
  }

  addFlow(data: AuditFlowAddDto): Observable<AuditFlowDetailDto> {
    return this.client.auditFlow.add(data);
  }

  updateFlow(
    id: string,
    data: AuditFlowAddDto,
  ): Observable<AuditFlowDetailDto> {
    return this.client.auditFlow.update(id, data);
  }

  setFlowEnabled(id: string, enabled: boolean): Observable<boolean> {
    return this.client.auditFlow.setEnabled(id, { enabled });
  }

  deleteFlow(id: string): Observable<boolean> {
    return this.client.auditFlow.delete(id);
  }

  records(
    status?: AuditRecordStatus | null,
    sceneCode?: string | null,
    bizId?: string | null,
    pageIndex = 1,
    pageSize = 20,
  ): Observable<PageList<AuditRecordItemDto>> {
    const data: AuditRecordFilterDto = {
      status: status ?? null,
      sceneCode: sceneCode ?? null,
      bizId: bizId ?? null,
      pageIndex,
      pageSize,
    };
    return this.client.auditRecord.all(data);
  }

  myRecords(
    status?: AuditRecordStatus | null,
    sceneCode?: string | null,
    bizId?: string | null,
    pageIndex = 1,
    pageSize = 20,
  ): Observable<PageList<AuditRecordItemDto>> {
    const data: AuditRecordFilterDto = {
      status: status ?? null,
      sceneCode: sceneCode ?? null,
      bizId: bizId ?? null,
      pageIndex,
      pageSize,
    };
    return this.client.auditRecord.mine(data);
  }

  record(id: string): Observable<AuditRecordDetailDto> {
    return this.client.auditRecord.get(id);
  }

  withdrawRecord(
    id: string,
    reason?: string | null,
  ): Observable<AuditRecordDetailDto> {
    const data: AuditRecordWithdrawDto = { reason: reason ?? null };
    return this.client.auditRecord.withdraw(id, data);
  }

  tasks(
    status?: AuditTaskStatus | null,
    pageIndex = 1,
    pageSize = 20,
    recordStatus?: number | null,
  ): Observable<PageList<AuditTaskItemDto>> {
    const data: AuditTaskFilterDto = {
      status: status ?? null,
      recordStatus: recordStatus ?? null,
      pageIndex,
      pageSize,
    };
    return this.client.auditTask.mine(data);
  }

  task(id: string): Observable<AuditTaskDetailDto> {
    return this.client.auditTask.get(id);
  }

  approveTask(
    id: string,
    data: AuditDecisionDto,
  ): Observable<AuditTaskDetailDto> {
    return this.client.auditTask.approve(id, data);
  }

  rejectTask(
    id: string,
    data: AuditDecisionDto,
  ): Observable<AuditTaskDetailDto> {
    return this.client.auditTask.reject(id, data);
  }
}
