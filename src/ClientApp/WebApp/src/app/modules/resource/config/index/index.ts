import { localPagination } from 'src/app/modules/share/list-pagination';
import { I18N_KEYS } from 'src/app/modules/share/i18n-keys';
import {
  ChangeDetectionStrategy,
  Component,
  inject,
  signal,
} from '@angular/core';
import { CommonListModules } from 'src/app/modules/share/shared-modules';
import { ApiClient } from 'src/app/services/api/api-client';
import { ResEnvironmentItemDto } from 'src/app/services/api/models/resource-mod/res-environment-item-dto.model';
import { ResCategoryItemDto } from 'src/app/services/api/models/resource-mod/res-category-item-dto.model';
import { ResTagItemDto } from 'src/app/services/api/models/resource-mod/res-tag-item-dto.model';
import { ResTagAddDto } from 'src/app/services/api/models/resource-mod/res-tag-add-dto.model';
import { ResTagUpdateDto } from 'src/app/services/api/models/resource-mod/res-tag-update-dto.model';
import { SysRole } from 'src/app/services/api/models/entity/sys-role.model';
import { MatSnackBar } from '@angular/material/snack-bar';
import { TranslateService } from '@ngx-translate/core';
import { MatDialog } from '@angular/material/dialog';
import { ConfirmDialogComponent } from 'src/app/modules/share/components/confirm-dialog/confirm-dialog.component';
import {
  ResourceInputDialogComponent,
  ResourceInputDialogData,
} from 'src/app/modules/resource/dialogs/input-dialog/input-dialog';
import { SysRoleItemDto } from 'src/app/services/api/models/system-mod/sys-role-item-dto.model';
import { SysRoleFilterDto } from 'src/app/services/api/models/system-mod/sys-role-filter-dto.model';
import {
  resourceIconName,
  resourceIconStyle,
} from 'src/app/modules/resource/shared/resource-appearance';
import {
  ResourceTagDialogComponent,
  ResourceTagDialogData,
} from 'src/app/modules/resource/dialogs/tag-dialog/tag-dialog';
import {
  EMPTY,
  Observable,
  finalize,
  forkJoin,
  expand,
  map,
  reduce,
} from 'rxjs';

@Component({
  selector: 'app-resource-config-index',
  imports: CommonListModules,
  templateUrl: './index.html',
  styleUrl: './index.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResourceConfigIndexComponent {
  readonly i18nKeys = I18N_KEYS;
  readonly iconName = resourceIconName;
  readonly iconStyle = resourceIconStyle;
  private readonly client = inject(ApiClient);
  private readonly snackBar = inject(MatSnackBar);
  private readonly translate = inject(TranslateService);
  private readonly dialog = inject(MatDialog);
  readonly environments = signal<ResEnvironmentItemDto[]>([]);
  readonly environmentsPage = localPagination(this.environments);
  readonly tags = signal<ResTagItemDto[]>([]);
  readonly tagsPage = localPagination(this.tags);
  readonly categories = signal<ResCategoryItemDto[]>([]);
  readonly categoriesPage = localPagination(this.categories);
  readonly roles = signal<SysRoleItemDto[]>([]);
  readonly selectedRoleId = signal<string | null>(null);
  readonly permissionEnvironmentIds = signal<Set<string>>(new Set());
  readonly permissionCategoryIds = signal<Set<string>>(new Set());
  readonly permissionLoading = signal(false);
  readonly permissionSaving = signal(false);
  readonly permissionHasPartialAccess = signal(false);
  private permissionRequest = 0;
  constructor() {
    this.load();
  }

  load(): void {
    forkJoin({
      environments: this.client.resourceConfiguration.environments(),
      tags: this.client.resourceConfiguration.tags(),
      categories: this.client.resourceConfiguration.categories(),
      roles: this.loadAllRoles(),
    }).subscribe((result) => {
      this.environments.set(result.environments);
      this.tags.set(result.tags);
      this.categories.set(result.categories);
      this.roles.set(result.roles);
      if (
        this.selectedRoleId() &&
        !result.roles.some((role) => role.id === this.selectedRoleId())
      ) {
        this.selectedRoleId.set(null);
        this.clearPermissionState();
      }
    });
  }
  createEnvironment(): void {
    this.openInputDialog(
      {
        title: this.translate.instant('resource.environmentNamePrompt'),
        fields: [
          {
            key: 'name',
            label: this.translate.instant('resource.environment'),
            required: true,
          },
          {
            key: 'color',
            label: this.translate.instant('common.color'),
            type: 'color',
            value: '#3f51b5',
            required: true,
          },
          {
            key: 'icon',
            label: this.translate.instant('common.icon'),
            type: 'icon',
            value: 'cloud',
          },
        ],
      },
      ({ name, color, icon }) =>
        this.client.resourceConfiguration
          .addEnvironment({ name, icon: icon || null, color })
          .subscribe(() => this.load()),
    );
  }
  editEnvironment(item: ResEnvironmentItemDto): void {
    this.openInputDialog(
      {
        title: this.translate.instant('resource.environmentNamePrompt'),
        fields: [
          {
            key: 'name',
            label: this.translate.instant('resource.environment'),
            value: item.name,
            required: true,
          },
          {
            key: 'color',
            label: this.translate.instant('common.color'),
            type: 'color',
            value: item.color,
            required: true,
          },
          {
            key: 'icon',
            label: this.translate.instant('common.icon'),
            type: 'icon',
            value: item.icon ?? '',
          },
        ],
      },
      ({ name, color, icon }) =>
        this.client.resourceConfiguration
          .updateEnvironment(item.id, { name, icon: icon || null, color })
          .subscribe(() => this.load()),
    );
  }
  deleteEnvironment(item: ResEnvironmentItemDto): void {
    this.confirmDelete(
      this.translate.instant('resource.deleteEnvironmentConfirm', {
        name: item.name,
      }),
      () =>
        this.client.resourceConfiguration
          .deleteEnvironment(item.id)
          .subscribe(() => this.load()),
    );
  }
  createTag(): void {
    this.dialog
      .open(ResourceTagDialogComponent)
      .afterClosed()
      .subscribe((value: ResTagAddDto | undefined) => {
        if (value) {
          this.client.resourceConfiguration.addTag(value).subscribe(() => this.load());
        }
      });
  }
  editTag(item: ResTagItemDto): void {
    this.dialog
      .open(ResourceTagDialogComponent, { data: { tag: item } satisfies ResourceTagDialogData })
      .afterClosed()
      .subscribe((value: ResTagUpdateDto | undefined) => {
        if (value) {
          this.client.resourceConfiguration.updateTag(item.id, value).subscribe(() => this.load());
        }
      });
  }
  deleteTag(item: ResTagItemDto): void {
    this.confirmDelete(
      this.translate.instant('resource.deleteTagConfirm', { name: item.name }),
      () => this.client.resourceConfiguration.deleteTag(item.id).subscribe(() => this.load()),
    );
  }
  createCategory(): void {
    this.openInputDialog(
      {
        title: this.translate.instant('resource.addCategory'),
        fields: [
          {
            key: 'name',
            label: this.translate.instant('resource.category'),
            required: true,
          },
          {
            key: 'catalogCode',
            label: this.translate.instant('resource.categoryCodePrompt'),
            required: true,
          },
          {
            key: 'color',
            label: this.translate.instant('common.color'),
            type: 'color',
            value: '#009688',
            required: true,
          },
          {
            key: 'icon',
            label: this.translate.instant('common.icon'),
            type: 'icon',
            value: 'category',
          },
        ],
      },
      ({ name, catalogCode, color, icon }) =>
        this.client.resourceConfiguration
          .addCategory({ name, catalogCode, icon: icon || null, color })
          .subscribe(() => this.load()),
    );
  }
  editCategory(item: ResCategoryItemDto): void {
    this.openInputDialog(
      {
        title: this.translate.instant('resource.categoryNamePrompt'),
        fields: [
          {
            key: 'name',
            label: this.translate.instant('resource.category'),
            value: item.name,
            required: true,
          },
          {
            key: 'catalogCode',
            label: this.translate.instant('resource.categoryCodePrompt'),
            value: item.catalogCode,
            required: true,
          },
          {
            key: 'color',
            label: this.translate.instant('common.color'),
            type: 'color',
            value: item.color,
            required: true,
          },
          {
            key: 'icon',
            label: this.translate.instant('common.icon'),
            type: 'icon',
            value: item.icon ?? '',
          },
        ],
      },
      ({ name, catalogCode, color, icon }) =>
        this.client.resourceConfiguration
          .updateCategory(item.id, {
            name,
            catalogCode,
            icon: icon || null,
            color,
          })
          .subscribe(() => this.load()),
    );
  }
  deleteCategory(item: ResCategoryItemDto): void {
    this.confirmDelete(
      this.translate.instant('resource.deleteCategoryConfirm', {
        name: item.name,
      }),
      () =>
        this.client.resourceConfiguration
          .deleteCategory(item.id)
          .subscribe(() => this.load()),
    );
  }
  loadPermissions(): void {
    const roleId = this.selectedRoleId();
    if (!roleId) {
      ++this.permissionRequest;
      this.clearPermissionState();
      return;
    }
    const request = ++this.permissionRequest;
    this.permissionLoading.set(true);
    this.client.resourceConfiguration
      .permissions(roleId)
      .pipe(
        finalize(() => {
          if (request === this.permissionRequest) {
            this.permissionLoading.set(false);
          }
        }),
      )
      .subscribe({
        next: (value) => {
          if (request !== this.permissionRequest) return;
          this.permissionEnvironmentIds.set(new Set(value.environmentIds));
          this.permissionCategoryIds.set(new Set(value.categoryIds));
          this.permissionHasPartialAccess.set(value.hasPartialAccess);
        },
        error: () => {
          if (request !== this.permissionRequest) return;
          this.selectedRoleId.set(null);
          this.clearPermissionState();
          this.snackBar.open(
            this.translate.instant('resource.permissionLoadFailed'),
            this.translate.instant('common.close'),
            { duration: 3500 },
          );
        },
      });
  }

  selectRole(role: SysRoleItemDto): void {
    if (this.permissionSaving() || this.selectedRoleId() === role.id) return;
    this.selectedRoleId.set(role.id);
    ++this.permissionRequest;
    this.clearPermissionState();
    this.loadPermissions();
  }

  isEnvironmentSelected(id: string): boolean {
    return this.permissionEnvironmentIds().has(id);
  }

  isCategorySelected(id: string): boolean {
    return this.permissionCategoryIds().has(id);
  }

  toggleEnvironment(id: string): void {
    this.permissionEnvironmentIds.update((current) => this.toggleId(current, id));
  }

  toggleCategory(id: string): void {
    this.permissionCategoryIds.update((current) => this.toggleId(current, id));
  }

  savePermissions(): void {
    const roleId = this.selectedRoleId();
    if (!roleId || this.permissionLoading() || this.permissionSaving()) return;
    const save = () => {
      this.permissionSaving.set(true);
      this.client.resourceConfiguration
        .setPermissions({
          roleId,
          environmentIds: [...this.permissionEnvironmentIds()],
          categoryIds: [...this.permissionCategoryIds()],
        })
        .pipe(finalize(() => this.permissionSaving.set(false)))
        .subscribe({
          next: (saved) => {
            if (!saved) {
              this.snackBar.open(
                this.translate.instant('resource.permissionSaveFailed'),
                this.translate.instant('common.close'),
                { duration: 3500 },
              );
              return;
            }
            if (isClearing) this.clearPermissionState();
            this.permissionHasPartialAccess.set(false);
            this.snackBar.open(
              this.translate.instant('resource.permissionSaveSuccess'),
              this.translate.instant('common.close'),
              { duration: 2500 },
            );
          },
          error: () => {
            this.snackBar.open(
              this.translate.instant('resource.permissionSaveFailed'),
              this.translate.instant('common.close'),
              { duration: 3500 },
            );
          },
        });
    };

    const isClearing =
      this.permissionEnvironmentIds().size === 0 ||
      this.permissionCategoryIds().size === 0;
    if (this.permissionHasPartialAccess() || isClearing) {
      const hasPartial = this.permissionHasPartialAccess();
      this.dialog
        .open(ConfirmDialogComponent, {
          data: {
            title: this.translate.instant(
              hasPartial && isClearing
                ? 'resource.permissionPartialClearTitle'
                : hasPartial
                  ? 'resource.permissionPartialTitle'
                  : 'resource.permissionClearTitle',
            ),
            content: this.translate.instant(
              hasPartial && isClearing
                ? 'resource.permissionPartialClearWarning'
                : hasPartial
                  ? 'resource.permissionPartialWarning'
                  : 'resource.permissionClearWarning',
            ),
          },
        })
        .afterClosed()
        .subscribe((confirmed) => {
          if (confirmed) save();
        });
      return;
    }
    save();
  }

  selectedRoleName(): string {
    const roleId = this.selectedRoleId();
    return this.roles().find((role) => role.id === roleId)?.name ?? '';
  }

  private toggleId(current: Set<string>, id: string): Set<string> {
    const next = new Set(current);
    if (next.has(id)) {
      next.delete(id);
    } else {
      next.add(id);
    }
    return next;
  }

  private clearPermissionState(): void {
    this.permissionEnvironmentIds.set(new Set());
    this.permissionCategoryIds.set(new Set());
    this.permissionHasPartialAccess.set(false);
  }

  private loadAllRoles(): Observable<SysRoleItemDto[]> {
    const pageSize = 100;
    return this.client.sysRole
      .list({ pageIndex: 1, pageSize } satisfies SysRoleFilterDto)
      .pipe(
        expand((page) => {
          const pageIndex = Number(page.pageIndex) || 1;
          const count = Number(page.count) || 0;
          if (pageIndex * pageSize >= count) return EMPTY;
          return this.client.sysRole.list({
            pageIndex: pageIndex + 1,
            pageSize,
          } satisfies SysRoleFilterDto);
        }),
        map((page) => page.data),
        reduce((roles, page) => roles.concat(page), [] as SysRoleItemDto[]),
      );
  }

  private confirmDelete(content: string, onConfirm: () => void): void {
    this.dialog
      .open(ConfirmDialogComponent, {
        data: {
          title: this.translate.instant('common.confirmDelete'),
          content,
        },
      })
      .afterClosed()
      .subscribe((confirmed) => {
        if (confirmed) onConfirm();
      });
  }

  private openInputDialog(
    data: ResourceInputDialogData,
    onSubmit: (value: Record<string, string>) => void,
  ): void {
    this.dialog
      .open(ResourceInputDialogComponent, { data })
      .afterClosed()
      .subscribe((value: Record<string, string> | undefined) => {
        if (value) onSubmit(value);
      });
  }
}
