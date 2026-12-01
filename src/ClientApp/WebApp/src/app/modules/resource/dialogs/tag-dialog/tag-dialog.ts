import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import {
  MAT_DIALOG_DATA,
  MatDialogModule,
  MatDialogRef,
} from '@angular/material/dialog';
import { CommonFormModules } from 'src/app/modules/share/shared-modules';
import { I18N_KEYS } from 'src/app/modules/share/i18n-keys';
import { ResTagItemDto } from 'src/app/services/api/models/resource-mod/res-tag-item-dto.model';
import { ResTagAddDto } from 'src/app/services/api/models/resource-mod/res-tag-add-dto.model';
import { ResourceColorPickerComponent } from 'src/app/modules/resource/shared/color-picker/color-picker';
import { ResourceIconPickerComponent } from 'src/app/modules/resource/shared/icon-picker/icon-picker';

export interface ResourceTagDialogData {
  tag?: ResTagItemDto;
}

@Component({
  selector: 'app-resource-tag-dialog',
  imports: [
    ...CommonFormModules,
    MatDialogModule,
    ResourceColorPickerComponent,
    ResourceIconPickerComponent,
  ],
  templateUrl: './tag-dialog.html',
  styleUrl: './tag-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResourceTagDialogComponent {
  readonly i18nKeys = I18N_KEYS;
  readonly data = inject<ResourceTagDialogData>(MAT_DIALOG_DATA, {
    optional: true,
  });
  private readonly formBuilder = inject(FormBuilder);
  private readonly dialogRef = inject(MatDialogRef<ResourceTagDialogComponent>);
  readonly form = this.formBuilder.nonNullable.group({
    name: ['', Validators.required],
    color: ['#ff9800', Validators.required],
    icon: ['label'],
  });

  constructor() {
    const tag = this.data?.tag;
    this.form.patchValue({
      name: tag?.name ?? '',
      color: tag?.color ?? '#ff9800',
      icon: tag?.icon ?? 'label',
    });
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const result: ResTagAddDto = {
      name: value.name.trim(),
      color: value.color,
      icon: value.icon || null,
    };
    if (!result.name) {
      this.form.controls.name.setErrors({ required: true });
      return;
    }
    this.dialogRef.close(result);
  }
}
