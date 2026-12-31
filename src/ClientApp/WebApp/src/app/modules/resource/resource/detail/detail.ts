import { I18N_KEYS } from 'src/app/modules/share/i18n-keys';
import {
  ChangeDetectionStrategy,
  Component,
  inject,
  output,
  signal,
} from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { MAT_DIALOG_DATA, MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CommonListModules } from 'src/app/modules/share/shared-modules';
import { ApiClient } from 'src/app/services/api/api-client';
import { ResourceDetailDto } from 'src/app/services/api/models/resource-mod/resource-detail-dto.model';
import { ResourceEditComponent } from 'src/app/modules/resource/resource/edit/edit';
import { TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-resource-detail',
  imports: CommonListModules,
  templateUrl: './detail.html',
  styleUrl: './detail.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResourceDetailComponent {
  readonly i18nKeys = I18N_KEYS;
  private readonly client = inject(ApiClient);
  private readonly route = inject(ActivatedRoute, { optional: true });
  private readonly dialog = inject(MatDialog);
  private readonly data = inject<{ id: string; readOnly?: boolean }>(
    MAT_DIALOG_DATA,
    {
      optional: true,
    },
  );
  readonly id = this.data?.id ?? this.route?.snapshot.paramMap.get('id') ?? '';
  readonly readOnly = this.data?.readOnly ?? false;
  readonly saved = output<void>();
  readonly failed = signal(false);
  readonly resource = signal<ResourceDetailDto | null>(null);
  private readonly snackBar = inject(MatSnackBar);
  private readonly translate = inject(TranslateService);
  constructor() {
    this.load();
  }

  load(): void {
    this.failed.set(false);
    this.resource.set(null);
    this.client.resource.detail(this.id).subscribe({
      next: (value) => this.resource.set(value),
      error: () => this.failed.set(true),
    });
  }

  async copyResource(item: ResourceDetailDto): Promise<void> {
    const properties = Object.fromEntries(
      item.values.map((value) => [value.name, value.value]),
    );
    const content = JSON.stringify(
      {
        name: item.name,
        properties,
      },
      null,
      2,
    );

    try {
      if (!navigator.clipboard) {
        throw new Error('Clipboard API is unavailable.');
      }
      await navigator.clipboard.writeText(content);
      this.snackBar.open(
        this.translate.instant('resource.copySuccess'),
        this.translate.instant('resource.common.close'),
        { duration: 2500 },
      );
    } catch {
      this.snackBar.open(
        this.translate.instant('resource.copyFail'),
        this.translate.instant('resource.common.close'),
        { duration: 3500 },
      );
    }
  }

  edit(): void {
    this.dialog
      .open(ResourceEditComponent, {
        width: '900px',
        maxWidth: '96vw',
        maxHeight: '96vh',
        data: { id: this.id },
      })
      .afterClosed()
      .subscribe((result) => {
        if (result?.saved) {
          this.load();
          this.saved.emit();
        }
      });
  }
}
