import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { JsonElement } from '../models/system/json-element.model';
import { WebhookResultDto } from '../models/notification-mod/webhook-result-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class NotificationWebhookService extends BaseService {
  /**
   * 接收并处理业务通知 Webhook。
   * @param sourceId string
   * @param data JsonElement
   */
  receive(sourceId: string, data: JsonElement): Observable<WebhookResultDto> {
    const _url = `/api/webhooks/${sourceId}`;
    return this.request<WebhookResultDto>('post', _url, data);
  }
}