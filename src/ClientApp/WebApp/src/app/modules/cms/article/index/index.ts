import { ListPagination } from 'src/app/modules/share/list-pagination';
import { I18N_KEYS } from 'src/app/modules/share/i18n-keys';
import {
  ChangeDetectionStrategy,
  Component,
  inject,
  signal,
} from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CommonListModules } from 'src/app/modules/share/shared-modules';
import { ApiClient } from 'src/app/services/api/api-client';
import { ArticleItemDto } from 'src/app/services/api/models/cmsmod/article-item-dto.model';
import { ArticleCategoryItemDto } from 'src/app/services/api/models/cmsmod/article-category-item-dto.model';
import { TranslateService } from '@ngx-translate/core';
import { MatDialog } from '@angular/material/dialog';
import { ConfirmDialogComponent } from 'src/app/modules/share/components/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-article-index',
  imports: CommonListModules,
  templateUrl: './index.html',
  styleUrl: './index.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ArticleIndexComponent {
  readonly pagination = new ListPagination(() => this.load());
  readonly i18nKeys = I18N_KEYS;
  private readonly client = inject(ApiClient);
  private readonly snackBar = inject(MatSnackBar);
  private readonly translate = inject(TranslateService);
  private readonly dialog = inject(MatDialog);
  readonly articles = signal<ArticleItemDto[]>([]);
  readonly categories = signal<ArticleCategoryItemDto[]>([]);
  readonly loading = signal(false);
  title = '';
  catalogId = '';
  constructor() {
    this.client.articleCategory
      .list({ pageIndex: 1, pageSize: 100 })
      .subscribe((page) => this.categories.set(page.data));
    this.load();
  }
  load(): void {
    this.loading.set(true);
    this.client.article
      .list({
        title: this.title || null,
        catalogId: this.catalogId || null,
        ...this.pagination.params,
      })
      .subscribe({
        next: (page) => {
          if (!this.pagination.accept(page.count)) return;
          this.articles.set(page.data);
          this.loading.set(false);
        },
        error: () => this.loading.set(false),
      });
  }
  remove(item: ArticleItemDto): void {
    this.dialog
      .open(ConfirmDialogComponent, {
        data: {
          title: this.translate.instant(this.i18nKeys.cms.common.confirmDelete),
          content: this.translate.instant(
            this.i18nKeys.cms.article.deleteConfirm,
            {
              title: item.title,
            },
          ),
        },
      })
      .afterClosed()
      .subscribe((confirmed) => {
        if (!confirmed) return;
        this.client.article.delete(item.id).subscribe(() => {
          this.snackBar.open(
            this.translate.instant(this.i18nKeys.cms.article.deleteSuccess),
            this.translate.instant(this.i18nKeys.cms.common.close),
            { duration: 2500 },
          );
          this.load();
        });
      });
  }
}
