import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';
import { CommonFormModules } from 'src/app/modules/share/shared-modules';
import { I18N_KEYS } from 'src/app/modules/share/i18n-keys';

export interface BulkResourceDialogData {
  action: 'environment' | 'category';
  count: number;
  options: { id: string; name: string }[];
}

@Component({
  selector: 'app-bulk-resource-dialog',
  imports: CommonFormModules,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <h2 mat-dialog-title>
      {{ (isCategory ? keys.bulkCategory : keys.bulkEnvironment) | translate }}
    </h2>
    <mat-dialog-content>
      <p>{{ keys.bulkSelected | translate: { count: data.count } }}</p>
      <mat-form-field
        appearance="outline"
        class="w-100"
        subscriptSizing="dynamic"
      >
        <mat-label>{{
          (isCategory ? keys.category : keys.environment) | translate
        }}</mat-label>
        <mat-select [(ngModel)]="id" required>
          @for (item of data.options; track item.id) {
            <mat-option [value]="item.id">{{ item.name }}</mat-option>
          }
        </mat-select>
      </mat-form-field>
      <p>
        @if (isCategory) {
          {{ keys.bulkCategoryHint | translate }}
        }
        {{ keys.bulkPermissionHint | translate }}
      </p>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button mat-dialog-close>
        {{ keys.common.cancel | translate }}
      </button>
      <button mat-flat-button [disabled]="!id" [mat-dialog-close]="id">
        {{ keys.common.save | translate }}
      </button>
    </mat-dialog-actions>
  `,
})
export class BulkResourceDialogComponent {
  readonly keys = I18N_KEYS.resource;
  readonly data = inject<BulkResourceDialogData>(MAT_DIALOG_DATA);
  readonly isCategory = this.data.action === 'category';
  id = '';
}
