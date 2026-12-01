import { inject, Injectable } from '@angular/core';
import { NotificationWebhookService } from './services/notification-webhook.service';
import { AuditRecordService } from './services/audit-record.service';
import { AuditFlowService } from './services/audit-flow.service';
import { AuditTaskService } from './services/audit-task.service';
import { ArticleCategoryService } from './services/article-category.service';
import { ArticleService } from './services/article.service';
import { ExternalAuthService } from './services/external-auth.service';
import { NotificationService } from './services/notification.service';
import { ResourceConfigurationService } from './services/resource-configuration.service';
import { ResourceService } from './services/resource.service';
import { UserFavoriteResourceService } from './services/user-favorite-resource.service';
import { UserResourceService } from './services/user-resource.service';
import { SysConfigService } from './services/sys-config.service';
import { SysDataScopeService } from './services/sys-data-scope.service';
import { SysDataScopeGroupService } from './services/sys-data-scope-group.service';
import { SysLogsService } from './services/sys-logs.service';
import { SysMenuService } from './services/sys-menu.service';
import { SysOrganizationService } from './services/sys-organization.service';
import { SysRoleService } from './services/sys-role.service';
import { SysUserService } from './services/sys-user.service';
@Injectable({
  providedIn: 'root'
})
export class ApiClient {
  /** NotificationWebhook */
  public notificationWebhook = inject(NotificationWebhookService);
  /** AuditRecord */
  public auditRecord = inject(AuditRecordService);
  /** AuditFlow */
  public auditFlow = inject(AuditFlowService);
  /** AuditTask */
  public auditTask = inject(AuditTaskService);
  /** ArticleCategory */
  public articleCategory = inject(ArticleCategoryService);
  /** Article */
  public article = inject(ArticleService);
  /** ExternalAuth */
  public externalAuth = inject(ExternalAuthService);
  /** Notification */
  public notification = inject(NotificationService);
  /** ResourceConfiguration */
  public resourceConfiguration = inject(ResourceConfigurationService);
  /** Resource */
  public resource = inject(ResourceService);
  /** UserFavoriteResource */
  public userFavoriteResource = inject(UserFavoriteResourceService);
  /** UserResource */
  public userResource = inject(UserResourceService);
  /** SysConfig */
  public sysConfig = inject(SysConfigService);
  /** SysDataScope */
  public sysDataScope = inject(SysDataScopeService);
  /** SysDataScopeGroup */
  public sysDataScopeGroup = inject(SysDataScopeGroupService);
  /** SysLogs */
  public sysLogs = inject(SysLogsService);
  /** SysMenu */
  public sysMenu = inject(SysMenuService);
  /** SysOrganization */
  public sysOrganization = inject(SysOrganizationService);
  /** SysRole */
  public sysRole = inject(SysRoleService);
  /** SysUser */
  public sysUser = inject(SysUserService);
}
