import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  computed,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatDialog } from '@angular/material/dialog';
import { catchError, forkJoin, of, Subject, switchMap, timer } from 'rxjs';
import { ResourceDetailComponent } from 'src/app/modules/resource/resource/detail/detail';
import {
  resourceIconName,
  resourceIconStyle,
} from 'src/app/modules/resource/shared/resource-appearance';
import { I18N_KEYS } from 'src/app/modules/share/i18n-keys';
import { ListPagination } from 'src/app/modules/share/list-pagination';
import { CommonListModules } from 'src/app/modules/share/shared-modules';
import { ApiClient } from 'src/app/services/api/api-client';
import { ResourceBrowseItemDto } from 'src/app/services/api/models/resource-mod/resource-browse-item-dto.model';
import { ResourceBrowseOptionsDto } from 'src/app/services/api/models/resource-mod/resource-browse-options-dto.model';

type Dimension = 'environmentId' | 'definitionId' | 'categoryId';
const all = { environmentId: null, definitionId: null, categoryId: null };

@Component({
  selector: 'app-resource-browse',
  imports: CommonListModules,
  templateUrl: './browse.html',
  styleUrl: './browse.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '(document:keydown)': 'shortcut($event)' },
})
export class ResourceBrowseComponent {
  private readonly api = inject(ApiClient).resource;
  private readonly dialog = inject(MatDialog);
  private readonly search =
    viewChild.required<ElementRef<HTMLInputElement>>('search');
  private readonly requests = new Subject<number>();
  private readonly options = signal<ResourceBrowseOptionsDto | null>(null);
  readonly keys = I18N_KEYS.resource;
  readonly icon = resourceIconName;
  readonly style = resourceIconStyle;
  readonly keyword = signal('');
  readonly filters = signal<Record<Dimension, string | null>>(all);
  readonly filtered = computed(
    () => !!this.keyword() || Object.values(this.filters()).some(Boolean),
  );
  readonly groups = computed(() => {
    const options = this.options();
    return [
      {
        key: 'environmentId',
        label: this.keys.environment,
        items: options?.environments,
      },
      {
        key: 'definitionId',
        label: this.keys.browseType,
        items: options?.definitions,
      },
      {
        key: 'categoryId',
        label: this.keys.category,
        items: options?.categories,
      },
    ] as const;
  });
  readonly cards = signal<ResourceBrowseItemDto[]>([]);
  readonly loading = signal(true);
  readonly failed = signal(false);
  readonly pagination = new ListPagination(() => this.load());

  constructor() {
    this.pagination.pageSize = 12;
    this.requests
      .pipe(
        switchMap((delay) =>
          timer(delay).pipe(
            switchMap(() =>
              forkJoin({
                options: this.options()
                  ? of(this.options())
                  : this.api.browseOptions(),
                page: this.api.browse({
                  ...this.filters(),
                  ...this.pagination.params,
                  searchKey: this.keyword().trim() || null,
                }),
              }),
            ),
            catchError(() => of(null)),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((result) => {
        if (result) {
          this.options.set(result.options);
          if (!this.pagination.accept(result.page.count)) return;
          this.cards.set(result.page.data);
        } else {
          this.cards.set([]);
          this.options.set(null);
          this.failed.set(true);
        }
        this.loading.set(false);
      });
    this.load();
  }

  shortcut(event: KeyboardEvent): void {
    if (
      !(event.ctrlKey || event.metaKey) ||
      event.key.toLowerCase() !== 'k' ||
      event.altKey ||
      event.shiftKey ||
      this.dialog.openDialogs.length
    )
      return;
    event.preventDefault();
    const input = this.search().nativeElement;
    input.focus();
    input.select();
  }

  type(value: string): void {
    this.keyword.set(value);
    this.pagination.pageIndex = 0;
    this.load(250);
  }

  choose(key: Dimension, id: string | null): void {
    this.filters.update((current) => ({ ...current, [key]: id }));
    this.pagination.search();
  }

  reset(): void {
    this.filters.set(all);
    this.keyword.set('');
    this.pagination.search();
  }

  load(delay = 0): void {
    this.loading.set(true);
    this.failed.set(false);
    this.requests.next(delay);
  }

  detail(id: string): void {
    this.dialog.open(ResourceDetailComponent, {
      width: '760px',
      maxWidth: '96vw',
      maxHeight: '96dvh',
      data: { id, readOnly: true },
    });
  }
}
