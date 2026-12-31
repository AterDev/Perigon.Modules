import { ListPagination } from 'src/app/modules/share/list-pagination';
import { I18N_KEYS } from 'src/app/modules/share/i18n-keys';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  signal,
} from '@angular/core';
import { CommonListModules } from 'src/app/modules/share/shared-modules';
import { ApiClient } from 'src/app/services/api/api-client';
import { ResourceItemDto } from 'src/app/services/api/models/resource-mod/resource-item-dto.model';
import { ResourceFilterDto } from 'src/app/services/api/models/resource-mod/resource-filter-dto.model';
import { ResEnvironmentItemDto } from 'src/app/services/api/models/resource-mod/res-environment-item-dto.model';
import { ResCategoryItemDto } from 'src/app/services/api/models/resource-mod/res-category-item-dto.model';
import { ResDefinitionItemDto } from 'src/app/services/api/models/resource-mod/res-definition-item-dto.model';
import { ResGroupItemDto } from 'src/app/services/api/models/resource-mod/res-group-item-dto.model';
import { ResTagItemDto } from 'src/app/services/api/models/resource-mod/res-tag-item-dto.model';
import { MatSnackBar } from '@angular/material/snack-bar';
import { TranslateService } from '@ngx-translate/core';
import { MatDialog } from '@angular/material/dialog';
import { ConfirmDialogComponent } from 'src/app/modules/share/components/confirm-dialog/confirm-dialog.component';
import { ResourceAddComponent } from 'src/app/modules/resource/resource/add/add';
import { ResourceDetailComponent } from 'src/app/modules/resource/resource/detail/detail';
import { ResourceEditComponent } from 'src/app/modules/resource/resource/edit/edit';
import {
  resourceIconName,
  resourceIconStyle,
} from 'src/app/modules/resource/shared/resource-appearance';
import { forkJoin, Observable } from 'rxjs';
import { AuthService } from 'src/app/services/auth.service';
import {
  BulkResourceDialogComponent,
  BulkResourceDialogData,
} from './bulk-dialog';

@Component({
  selector: 'app-resource-index',
  imports: CommonListModules,
  templateUrl: './index.html',
  styleUrl: './index.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResourceIndexComponent {
  readonly pagination = new ListPagination(() => this.load());
  readonly i18nKeys = I18N_KEYS;
  readonly iconName = resourceIconName;
  readonly iconStyle = resourceIconStyle;
  private readonly client = inject(ApiClient);
  private readonly snackBar = inject(MatSnackBar);
  private readonly translate = inject(TranslateService);
  private readonly dialog = inject(MatDialog);
  readonly resources = signal<ResourceItemDto[]>([]);
  readonly environments = signal<ResEnvironmentItemDto[]>([]);
  readonly categories = signal<ResCategoryItemDto[]>([]);
  readonly definitions = signal<ResDefinitionItemDto[]>([]);
  readonly groups = signal<ResGroupItemDto[]>([]);
  readonly tags = signal<ResTagItemDto[]>([]);
  readonly environmentsById = computed(
    () => new Map(this.environments().map((item) => [item.id, item])),
  );
  readonly categoriesById = computed(
    () => new Map(this.categories().map((item) => [item.id, item])),
  );
  readonly groupsById = computed(
    () => new Map(this.groups().map((item) => [item.id, item])),
  );
  readonly definitionsById = computed(
    () => new Map(this.definitions().map((item) => [item.id, item])),
  );
  readonly tagsByName = computed(
    () => new Map(this.tags().map((item) => [item.name, item])),
  );
  readonly loading = signal(false);
  readonly isAdmin = inject(AuthService).isAdmin;
  readonly saving = signal(false);
  readonly selectedIds = signal<Set<string>>(new Set());
  environmentId = '';
  categoryId = '';
  definitionId = '';
  tagName = '';
  searchKey = '';

  readonly allSelected = computed(
    () =>
      this.resources().length > 0 &&
      this.resources().every((item) => this.selectedIds().has(item.id)),
  );

  constructor() {
    this.loading.set(true);
    forkJoin({
      environments: this.client.resourceConfiguration.environments(),
      categories: this.client.resourceConfiguration.categories(),
      definitions: this.client.resourceConfiguration.definitions(null),
      groups: this.client.resourceConfiguration.groups(null),
      tags: this.client.resourceConfiguration.tags(),
      resources: this.resourceList(),
    }).subscribe({
      next: (result) => {
        this.environments.set(result.environments);
        this.categories.set(result.categories);
        this.definitions.set(result.definitions);
        this.groups.set(result.groups);
        this.tags.set(result.tags);
        this.pagination.total.set(result.resources.count);
        this.resources.set(result.resources.data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }

  load(): void {
    this.clearSelection();

    this.loading.set(true);
    this.resourceList().subscribe({
      next: (page) => {
        if (!this.pagination.accept(page.count)) return;
        this.resources.set(page.data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }

  private resourceList() {
    const filter: ResourceFilterDto = {
      environmentId: this.environmentId || null,
      categoryId: this.categoryId || null,
      groupId: null,
      definitionId: this.definitionId || null,
      tagName: this.tagName || null,
      searchKey:
        this.searchKey.trim().length > 1 ? this.searchKey.trim() : null,
      ...this.pagination.params,
    };
    return this.client.resource.list(filter);
  }

  add(): void {
    this.dialog
      .open(ResourceAddComponent, {
        width: '900px',
        maxWidth: '96vw',
        maxHeight: '96vh',
      })
      .afterClosed()
      .subscribe((result) => {
        if (result?.saved) this.load();
      });
  }

  detail(resource: ResourceItemDto): void {
    const ref = this.dialog.open(ResourceDetailComponent, {
      width: '760px',
      maxWidth: '96vw',
      maxHeight: '96vh',
      data: { id: resource.id },
    });
    ref.componentInstance.saved.subscribe(() => this.load());
  }

  edit(resource: ResourceItemDto): void {
    this.dialog
      .open(ResourceEditComponent, {
        width: '900px',
        maxWidth: '96vw',
        maxHeight: '96vh',
        data: { id: resource.id },
      })
      .afterClosed()
      .subscribe((result) => {
        if (result?.saved) this.load();
      });
  }

  remove(resource: ResourceItemDto): void {
    this.dialog
      .open(ConfirmDialogComponent, {
        data: {
          title: this.translate.instant('common.confirmDelete'),
          content: this.translate.instant('resource.deleteResourceConfirm', {
            name: resource.name,
          }),
        },
      })
      .afterClosed()
      .subscribe((confirmed) => {
        if (!confirmed) return;
        this.client.resource.delete(resource.id).subscribe(() => {
          this.snackBar.open(
            this.translate.instant('resource.deleteSuccess'),
            this.translate.instant('common.close'),
            { duration: 2500 },
          );
          this.load();
        });
      });
  }

  toggle(resource: ResourceItemDto): void {
    this.selectedIds.update((current) => {
      const next = new Set(current);
      if (next.has(resource.id)) next.delete(resource.id);
      else next.add(resource.id);
      return next;
    });
  }

  toggleAll(): void {
    if (this.allSelected()) {
      this.selectedIds.set(new Set());
      return;
    }
    this.selectedIds.set(new Set(this.resources().map((item) => item.id)));
  }

  clearSelection(): void {
    this.selectedIds.set(new Set());
  }

  bulk(action: BulkResourceDialogData['action'] | 'delete'): void {
    const ids = [...this.selectedIds()];
    if (!ids.length || this.saving() || !this.isAdmin) return;
    const keys = this.i18nKeys.resource;
    if (action === 'delete') {
      this.dialog
        .open(ConfirmDialogComponent, {
          data: {
            title: this.translate.instant(keys.bulkDelete),
            content: this.translate.instant(keys.bulkDeleteConfirm, {
              count: ids.length,
            }),
          },
        })
        .afterClosed()
        .subscribe((confirmed) => {
          if (!confirmed) return;
          this.executeBulk(
            this.client.resource.batchDelete({ ids }),
            keys.bulkDeleteSuccess,
          );
        });
      return;
    }

    this.dialog
      .open<BulkResourceDialogComponent, BulkResourceDialogData, string>(
        BulkResourceDialogComponent,
        {
          width: '420px',
          data: {
            action,
            count: ids.length,
            options:
              action === 'environment'
                ? this.environments()
                : this.categories(),
          },
        },
      )
      .afterClosed()
      .subscribe((id) => {
        if (!id) return;
        const payload =
          action === 'environment'
            ? { ids, environmentId: id }
            : { ids, categoryId: id };
        this.executeBulk(
          this.client.resource.batchUpdate(payload),
          keys.bulkUpdateSuccess,
        );
      });
  }

  private executeBulk(request: Observable<number>, message: string): void {
    this.saving.set(true);
    request.subscribe({
      next: (count) => {
        this.saving.set(false);
        this.snackBar.open(
          this.translate.instant(message, { count }),
          this.translate.instant(this.i18nKeys.resource.common.close),
          { duration: 2500 },
        );
        this.load();
      },
      error: () => this.saving.set(false),
    });
  }
}
