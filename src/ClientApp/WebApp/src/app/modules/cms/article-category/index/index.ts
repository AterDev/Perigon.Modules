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
import { ArticleCategoryItemDto } from 'src/app/services/api/models/cmsmod/article-category-item-dto.model';
import { TranslateService } from '@ngx-translate/core';
import { MatDialog } from '@angular/material/dialog';
import { ConfirmDialogComponent } from 'src/app/modules/share/components/confirm-dialog/confirm-dialog.component';
import { ArticleCategoryAddComponent } from 'src/app/modules/cms/article-category/add/add';
import { ArticleCategoryEditComponent } from 'src/app/modules/cms/article-category/edit/edit';

@Component({
  selector: 'app-article-category-index',
  imports: CommonListModules,
  templateUrl: './index.html',
  styleUrl: './index.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ArticleCategoryIndexComponent {
  readonly pagination = new ListPagination(() => this.load());
  readonly i18nKeys = I18N_KEYS;
  private readonly client = inject(ApiClient);
  private readonly snackBar = inject(MatSnackBar);
  private readonly translate = inject(TranslateService);
  private readonly dialog = inject(MatDialog);
  readonly categories = signal<ArticleCategoryItemDto[]>([]);
  name = '';
  constructor() {
    this.load();
  }
  load(): void {
    this.client.articleCategory
      .list({
        name: this.name || null,
        ...this.pagination.params,
      })
      .subscribe((page) => {
        if (this.pagination.accept(page.count)) this.categories.set(page.data);
      });
  }

  add(): void {
    this.dialog
      .open(ArticleCategoryAddComponent, {
        width: '520px',
        maxWidth: '96vw',
        maxHeight: '96vh',
      })
      .afterClosed()
      .subscribe((result) => {
        if (result?.saved) this.load();
      });
  }

  edit(category: ArticleCategoryItemDto): void {
    this.dialog
      .open(ArticleCategoryEditComponent, {
        width: '520px',
        maxWidth: '96vw',
        maxHeight: '96vh',
        data: { id: category.id },
      })
      .afterClosed()
      .subscribe((result) => {
        if (result?.saved) this.load();
      });
  }
  remove(item: ArticleCategoryItemDto): void {
    this.dialog
      .open(ConfirmDialogComponent, {
        data: {
          title: this.translate.instant(this.i18nKeys.cms.common.confirmDelete),
          content: this.translate.instant(
            this.i18nKeys.cms.category.deleteConfirm,
            {
              name: item.name,
            },
          ),
        },
      })
      .afterClosed()
      .subscribe((confirmed) => {
        if (!confirmed) return;
        this.client.articleCategory.delete(item.id).subscribe(() => {
          this.snackBar.open(
            this.translate.instant(this.i18nKeys.cms.category.deleteSuccess),
            this.translate.instant(this.i18nKeys.cms.common.close),
            { duration: 2500 },
          );
          this.load();
        });
      });
  }
}
