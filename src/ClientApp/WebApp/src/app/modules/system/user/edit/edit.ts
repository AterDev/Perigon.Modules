import {
  ChangeDetectionStrategy,
  Component,
  inject,
  signal,
} from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { TranslateService } from '@ngx-translate/core';
import { I18N_KEYS } from 'src/app/modules/share/i18n-keys';
import { CommonFormModules } from 'src/app/modules/share/shared-modules';
import { ApiClient } from 'src/app/services/api/api-client';
import { GenderType } from 'src/app/services/api/models/perigon/gender-type.model';
import { SysRoleItemDto } from 'src/app/services/api/models/system-mod/sys-role-item-dto.model';
import { SysRoleFilterDto } from 'src/app/services/api/models/system-mod/sys-role-filter-dto.model';

@Component({
  selector: 'app-sys-user-edit',
  imports: CommonFormModules,
  templateUrl: './edit.html',
  styleUrl: './edit.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SysUserEditComponent {
  readonly i18nKeys = I18N_KEYS;
  private readonly fb = inject(FormBuilder);
  private readonly client = inject(ApiClient);
  private readonly dialogRef = inject(MatDialogRef<SysUserEditComponent>);
  private readonly data = inject<{ id: string }>(MAT_DIALOG_DATA);
  private readonly snackBar = inject(MatSnackBar);
  private readonly translate = inject(TranslateService);
  readonly id = this.data.id;
  readonly roles = signal<SysRoleItemDto[]>([]);
  readonly genders = [
    { value: GenderType.Male, labelKey: I18N_KEYS.system.user.genderTypes.male },
    {
      value: GenderType.Female,
      labelKey: I18N_KEYS.system.user.genderTypes.female,
    },
    { value: GenderType.Else, labelKey: I18N_KEYS.system.user.genderTypes.else },
  ] as const;
  saving = false;
  readonly form = this.fb.nonNullable.group({
    userName: ['', Validators.required],
    password: [''],
    roleIds: [[] as string[]],
    realName: [''],
    email: ['', Validators.email],
    phoneNumber: [''],
    avatar: [''],
    sex: GenderType.Else,
  });

  constructor() {
    const filter: SysRoleFilterDto = {
      pageIndex: 1,
      pageSize: 100,
    };
    this.client.sysRole
      .list(filter)
      .subscribe((page) => this.roles.set(page.data));
    this.client.sysUser.getDetail(this.id).subscribe((value) =>
      this.form.patchValue({
        userName: value.userName,
        realName: value.realName ?? '',
        email: value.email ?? '',
        phoneNumber: value.phoneNumber ?? '',
        avatar: value.avatar ?? '',
        sex: value.sex,
      }),
    );
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const value = this.form.getRawValue();
    this.saving = true;
    this.client.sysUser
      .update(this.id, { ...value, password: value.password || null })
      .subscribe({
        next: () => {
          this.snackBar.open(
            this.translate.instant(this.i18nKeys.system.user.updateSuccess),
            this.translate.instant(this.i18nKeys.system.common.close),
            { duration: 2500 },
          );
          this.dialogRef.close({ saved: true });
        },
        error: () => (this.saving = false),
      });
  }
}
