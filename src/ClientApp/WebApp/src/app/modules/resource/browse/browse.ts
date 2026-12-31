import {
  ChangeDetectionStrategy,
  Component,
  inject,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { TranslateService } from '@ngx-translate/core';
import {
  catchError,
  finalize,
  map,
  forkJoin,
  of,
  Subject,
  switchMap,
} from 'rxjs';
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

import { ResourceSearchComponent } from './search';

@Component({
  selector: 'app-resource-browse',
  imports: [...CommonListModules, ResourceSearchComponent],
  templateUrl: './browse.html',
  styleUrl: './browse.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResourceBrowseComponent {
  private readonly api = inject(ApiClient).resource;
  private readonly favoritesApi = inject(ApiClient).userFavoriteResource;
  private readonly snackBar = inject(MatSnackBar);
  private readonly translate = inject(TranslateService);
  private readonly dialog = inject(MatDialog);
  private readonly requests = new Subject<void>();
  readonly options = signal<ResourceBrowseOptionsDto | null>(null);
  readonly keys = I18N_KEYS.resource;
  readonly icon = resourceIconName;
  readonly style = resourceIconStyle;
  readonly cards = signal<ResourceBrowseItemDto[]>([]);
  readonly favorites = signal<ResourceBrowseItemDto[]>([]);
  readonly pending = signal(new Set<string>());
  readonly loading = signal(true);
  readonly failed = signal(false);
  readonly pagination = new ListPagination(() => this.load());

  readonly favoritesPagination = new ListPagination(() => this.load());
  readonly sections = [
    {
      title: this.keys.myFavorites,
      cards: this.favorites,
      pager: this.favoritesPagination,
    },
    { title: this.keys.browseTitle, cards: this.cards, pager: this.pagination },
  ];

  constructor() {
    this.favoritesPagination.pageSize = 6;
    this.pagination.pageSize = 12;
    this.requests
      .pipe(
        switchMap(() =>
          forkJoin({
            options: this.options()
              ? of(this.options())
              : this.api.browseOptions(),
            favorites: this.api.browse({
              ...this.favoritesPagination.params,
              favoritesOnly: true,
            }),
            page: this.api.browse(this.pagination.params),
          }).pipe(catchError(() => of(null))),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((result) => {
        if (result) {
          this.options.set(result.options);
          if (!this.favoritesPagination.accept(result.favorites.count)) return;
          this.favorites.set(result.favorites.data);
          if (!this.pagination.accept(result.page.count)) return;
          this.cards.set(result.page.data);
        } else {
          this.favorites.set([]);
          this.cards.set([]);
          this.options.set(null);
          this.failed.set(true);
        }
        this.loading.set(false);
      });
    this.load();
  }

  toggleFavorite(card: ResourceBrowseItemDto): void {
    if (this.pending().has(card.id)) return;
    this.pending.update((ids) => new Set(ids).add(card.id));
    const request = card.isFavorite
      ? this.favoritesApi.remove(card.id)
      : this.favoritesApi.add({ resourceId: card.id }).pipe(map(() => true));
    request
      .pipe(
        finalize(() =>
          this.pending.update((ids) => {
            const next = new Set(ids);
            next.delete(card.id);
            return next;
          }),
        ),
      )
      .subscribe({
        next: () => this.load(),
        error: () => {
          this.snackBar.open(
            this.translate.instant(this.keys.favoriteFailed),
            undefined,
            { duration: 3000 },
          );
          this.load();
        },
      });
  }

  load(): void {
    this.loading.set(true);
    this.failed.set(false);
    this.requests.next();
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
