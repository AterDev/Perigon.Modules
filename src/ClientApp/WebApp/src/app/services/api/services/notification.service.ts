import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { InAppNotificationFilterDto } from '../models/notification-mod/in-app-notification-filter-dto.model';
import { PageList } from '../models/perigon/page-list.model';
import { InAppNotificationItemDto } from '../models/notification-mod/in-app-notification-item-dto.model';
import { InAppNotificationDetailDto } from '../models/notification-mod/in-app-notification-detail-dto.model';
import { InAppNotificationUpdateDto } from '../models/notification-mod/in-app-notification-update-dto.model';
import { InAppNotificationAddDto } from '../models/notification-mod/in-app-notification-add-dto.model';
import { FilterBase } from '../models/perigon/filter-base.model';
import { NotificationSourceItemDto } from '../models/notification-mod/notification-source-item-dto.model';
import { NotificationSourceAddDto } from '../models/notification-mod/notification-source-add-dto.model';
import { NotificationSourceUpdateDto } from '../models/notification-mod/notification-source-update-dto.model';
import { NotificationReceiverItemDto } from '../models/notification-mod/notification-receiver-item-dto.model';
import { NotificationReceiverAddDto } from '../models/notification-mod/notification-receiver-add-dto.model';
import { NotificationReceiverUpdateDto } from '../models/notification-mod/notification-receiver-update-dto.model';
import { NotificationRuleItemDto } from '../models/notification-mod/notification-rule-item-dto.model';
import { NotificationRuleAddDto } from '../models/notification-mod/notification-rule-add-dto.model';
import { NotificationRuleUpdateDto } from '../models/notification-mod/notification-rule-update-dto.model';
import { NotificationEventItemDto } from '../models/notification-mod/notification-event-item-dto.model';
import { NotificationDeliveryItemDto } from '../models/notification-mod/notification-delivery-item-dto.model';
import { NotificationRecoveryDto } from '../models/notification-mod/notification-recovery-dto.model';
import { NotificationRecoveryResultDto } from '../models/notification-mod/notification-recovery-result-dto.model';
import { InAppNotificationReadDto } from '../models/notification-mod/in-app-notification-read-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class NotificationService extends BaseService {
  /**
   * 分页查询通知。
   * @param data InAppNotificationFilterDto
   */
  filter(data: InAppNotificationFilterDto): Observable<PageList<InAppNotificationItemDto>> {
    const _url = `/api/Notification/filter`;
    return this.request<PageList<InAppNotificationItemDto>>('post', _url, data);
  }
  /**
   * 获取通知详情。
   * @param id string
   */
  detail(id: string): Observable<any> {
    const _url = `/api/Notification/${id}`;
    return this.request<any>('get', _url);
  }
  /**
   * 更新通知。
   * @param id string
   * @param data InAppNotificationUpdateDto
   */
  update(id: string, data: InAppNotificationUpdateDto): Observable<boolean> {
    const _url = `/api/Notification/${id}`;
    return this.request<boolean>('patch', _url, data);
  }
  /**
   * 删除通知。
   * @param id string
   */
  delete(id: string): Observable<boolean> {
    const _url = `/api/Notification/${id}`;
    return this.request<boolean>('delete', _url);
  }
  /**
   * 创建通知。
   * @param data InAppNotificationAddDto
   */
  add(data: InAppNotificationAddDto): Observable<InAppNotificationDetailDto> {
    const _url = `/api/Notification`;
    return this.request<InAppNotificationDetailDto>('post', _url, data);
  }
  /**
   * 发布通知。
   * @param id string
   */
  publish(id: string): Observable<boolean> {
    const _url = `/api/Notification/${id}/publish`;
    return this.request<boolean>('post', _url);
  }
  /**
   * 查询通知来源。
   * @param data FilterBase
   */
  sources(data: FilterBase): Observable<PageList<NotificationSourceItemDto>> {
    const _url = `/api/Notification/sources/filter`;
    return this.request<PageList<NotificationSourceItemDto>>('post', _url, data);
  }
  /**
   * 创建通知来源。
   * @param data NotificationSourceAddDto
   */
  addSource(data: NotificationSourceAddDto): Observable<NotificationSourceItemDto> {
    const _url = `/api/Notification/sources`;
    return this.request<NotificationSourceItemDto>('post', _url, data);
  }
  /**
   * 更新通知来源。
   * @param id string
   * @param data NotificationSourceUpdateDto
   */
  updateSource(id: string, data: NotificationSourceUpdateDto): Observable<NotificationSourceItemDto> {
    const _url = `/api/Notification/sources/${id}`;
    return this.request<NotificationSourceItemDto>('patch', _url, data);
  }
  /**
   * 删除通知来源。
   * @param id string
   */
  deleteSource(id: string): Observable<boolean> {
    const _url = `/api/Notification/sources/${id}`;
    return this.request<boolean>('delete', _url);
  }
  /**
   * 查询通知接收器。
   * @param data FilterBase
   */
  receivers(data: FilterBase): Observable<PageList<NotificationReceiverItemDto>> {
    const _url = `/api/Notification/receivers/filter`;
    return this.request<PageList<NotificationReceiverItemDto>>('post', _url, data);
  }
  /**
   * 创建通知接收器。
   * @param data NotificationReceiverAddDto
   */
  addReceiver(data: NotificationReceiverAddDto): Observable<NotificationReceiverItemDto> {
    const _url = `/api/Notification/receivers`;
    return this.request<NotificationReceiverItemDto>('post', _url, data);
  }
  /**
   * 更新通知接收器。
   * @param id string
   * @param data NotificationReceiverUpdateDto
   */
  updateReceiver(id: string, data: NotificationReceiverUpdateDto): Observable<NotificationReceiverItemDto> {
    const _url = `/api/Notification/receivers/${id}`;
    return this.request<NotificationReceiverItemDto>('patch', _url, data);
  }
  /**
   * 删除通知接收器。
   * @param id string
   */
  deleteReceiver(id: string): Observable<boolean> {
    const _url = `/api/Notification/receivers/${id}`;
    return this.request<boolean>('delete', _url);
  }
  /**
   * 查询通知规则。
   * @param data FilterBase
   */
  rules(data: FilterBase): Observable<PageList<NotificationRuleItemDto>> {
    const _url = `/api/Notification/rules/filter`;
    return this.request<PageList<NotificationRuleItemDto>>('post', _url, data);
  }
  /**
   * 创建通知规则。
   * @param data NotificationRuleAddDto
   */
  addRule(data: NotificationRuleAddDto): Observable<NotificationRuleItemDto> {
    const _url = `/api/Notification/rules`;
    return this.request<NotificationRuleItemDto>('post', _url, data);
  }
  /**
   * 更新通知规则。
   * @param id string
   * @param data NotificationRuleUpdateDto
   */
  updateRule(id: string, data: NotificationRuleUpdateDto): Observable<NotificationRuleItemDto> {
    const _url = `/api/Notification/rules/${id}`;
    return this.request<NotificationRuleItemDto>('patch', _url, data);
  }
  /**
   * 删除通知规则。
   * @param id string
   */
  deleteRule(id: string): Observable<boolean> {
    const _url = `/api/Notification/rules/${id}`;
    return this.request<boolean>('delete', _url);
  }
  /**
   * 查询通知事件。
   * @param data FilterBase
   */
  events(data: FilterBase): Observable<PageList<NotificationEventItemDto>> {
    const _url = `/api/Notification/events/filter`;
    return this.request<PageList<NotificationEventItemDto>>('post', _url, data);
  }
  /**
   * 查询通知投递记录。
   * @param data FilterBase
   */
  deliveries(data: FilterBase): Observable<PageList<NotificationDeliveryItemDto>> {
    const _url = `/api/Notification/deliveries/filter`;
    return this.request<PageList<NotificationDeliveryItemDto>>('post', _url, data);
  }
  /**
   * 恢复待处理的通知投递。
   * @param data NotificationRecoveryDto
   */
  recover(data: NotificationRecoveryDto): Observable<NotificationRecoveryResultDto> {
    const _url = `/api/Notification/recovery`;
    return this.request<NotificationRecoveryResultDto>('post', _url, data);
  }
  /**
   * 查询当前用户的通知。
   * @param data InAppNotificationFilterDto
   */
  mine(data: InAppNotificationFilterDto): Observable<PageList<InAppNotificationItemDto>> {
    const _url = `/api/Notification/mine`;
    return this.request<PageList<InAppNotificationItemDto>>('post', _url, data);
  }
  /**
   * 获取当前用户的通知详情。
   * @param id string
   */
  mineDetail(id: string): Observable<InAppNotificationDetailDto> {
    const _url = `/api/Notification/mine/${id}`;
    return this.request<InAppNotificationDetailDto>('get', _url);
  }
  /**
   * 获取当前用户的未读通知数量。
   */
  unreadCount(): Observable<any> {
    const _url = `/api/Notification/mine/unread-count`;
    return this.request<any>('get', _url);
  }
  /**
   * 标记通知为已读。
   * @param id string
   */
  read(id: string): Observable<InAppNotificationReadDto> {
    const _url = `/api/Notification/${id}/read`;
    return this.request<InAppNotificationReadDto>('post', _url);
  }
}