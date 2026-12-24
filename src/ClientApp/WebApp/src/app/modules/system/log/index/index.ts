import { ListPagination } from 'src/app/modules/share/list-pagination';
import {
  ChangeDetectionStrategy,
  Component,
  inject,
  signal,
} from '@angular/core';
import { I18N_KEYS } from 'src/app/modules/share/i18n-keys';
import { CommonListModules } from 'src/app/modules/share/shared-modules';
import { ApiClient } from 'src/app/services/api/api-client';
import { SysLogsItemDto } from 'src/app/services/api/models/system-mod/sys-logs-item-dto.model';

@Component({
  selector: 'app-system-log-index',
  imports: CommonListModules,
  templateUrl: './index.html',
  styleUrl: './index.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SystemLogIndexComponent {
  readonly pagination = new ListPagination(() => this.load());
  readonly i18nKeys = I18N_KEYS;
  private readonly client = inject(ApiClient);
  readonly logs = signal<SysLogsItemDto[]>([]);
  readonly loading = signal(false);
  actionUserName = '';
  targetName = '';

  constructor() {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.client.sysLogs
      .filter({
        actionUserName: this.actionUserName || null,
        targetName: this.targetName || null,
        ...this.pagination.params,
      })
      .subscribe({
        next: (page) => {
          if (!this.pagination.accept(page.count)) return;
          this.logs.set(page.data);
          this.loading.set(false);
        },
        error: () => this.loading.set(false),
      });
  }
}
