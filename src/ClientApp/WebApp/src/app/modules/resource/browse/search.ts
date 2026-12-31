import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  computed,
  input,
  output,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatDialog } from '@angular/material/dialog';
import { catchError, of, Subject, switchMap, timer } from 'rxjs';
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
  selector: 'app-resource-search',
  imports: CommonListModules,
  templateUrl: './search.html',
  styleUrl: './search.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    '(document:keydown)': 'shortcut($event)',
    '(document:pointerdown)': 'closeOutside($event)',
    '(document:focusin)': 'closeOutside($event)',
  },
})
export class ResourceSearchComponent {
  private readonly api = inject(ApiClient).resource;
  private readonly dialog = inject(MatDialog);
  private readonly search =
    viewChild.required<ElementRef<HTMLInputElement>>('search');
  private readonly searchForm =
    viewChild.required<ElementRef<HTMLFormElement>>('searchForm');
  private readonly searches = new Subject<number>();
  readonly expanded = signal(false);
  readonly canSearch = computed(
    () => Array.from(this.keyword().trim()).length >= 2,
  );
  readonly searching = signal(false);
  readonly searchFailed = signal(false);
  readonly matches = signal<ResourceBrowseItemDto[]>([]);
  readonly resultsPager = new ListPagination(() => this.runSearch());
  readonly options = input<ResourceBrowseOptionsDto | null>(null);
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
  readonly selected = output<string>();

  constructor() {
    this.resultsPager.pageSize = 10;
    this.searches
      .pipe(
        switchMap((delay) => {
          if (!this.canSearch()) return of(null);
          const params = {
            ...this.filters(),
            ...this.resultsPager.params,
            searchKey: this.keyword().trim(),
          };
          return timer(delay).pipe(
            switchMap(() => this.api.browse(params)),
            catchError(() => of(null)),
          );
        }),
        takeUntilDestroyed(),
      )
      .subscribe((page) => {
        if (page && !this.resultsPager.accept(page.count)) return;
        this.matches.set(page?.data ?? []);
        this.searchFailed.set(!page && this.canSearch());
        this.searching.set(false);
      });
  }

  closeOutside(event: Event): void {
    if (
      this.expanded() &&
      !this.searchForm().nativeElement.contains(event.target as Node)
    ) {
      this.expanded.set(false);
    }
  }

  runSearch(delay = 0): void {
    this.searching.set(this.canSearch());
    this.searchFailed.set(false);
    this.searches.next(delay);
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
    this.expanded.set(true);
    const input = this.search().nativeElement;
    input.focus();
    input.select();
  }

  type(value: string): void {
    this.keyword.set(value);
    this.expanded.set(true);
    this.resultsPager.pageIndex = 0;
    this.runSearch(250);
  }

  choose(key: Dimension, id: string | null): void {
    this.filters.update((current) => ({ ...current, [key]: id }));
    this.resultsPager.search();
  }

  reset(): void {
    this.filters.set(all);
    this.type('');
    this.search().nativeElement.focus();
  }
}
