import {
  ChangeDetectionStrategy,
  Component,
  inject,
  signal,
} from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { I18N_KEYS } from 'src/app/modules/share/i18n-keys';
import { CommonFormModules } from 'src/app/modules/share/shared-modules';
import { ApiClient } from 'src/app/services/api/api-client';
import { GenderType } from 'src/app/services/api/models/perigon/gender-type.model';
import { SysRoleItemDto } from 'src/app/services/api/models/system-mod/sys-role-item-dto.model';
import { SysRoleFilterDto } from 'src/app/services/api/models/system-mod/sys-role-filter-dto.model';

@Component({
  selector: 'app-sys-user-add',
  imports: CommonFormModules,
  templateUrl: './add.html',
  styleUrl: './add.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SysUserAddComponent {
  readonly i18nKeys = I18N_KEYS;
  private readonly fb = inject(FormBuilder);
  private readonly client = inject(ApiClient);
  private readonly dialogRef = inject(MatDialogRef<SysUserAddComponent>);
  private readonly snackBar = inject(MatSnackBar);
  private readonly translate = inject(TranslateService);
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
    password: ['', [Validators.required, Validators.minLength(6)]],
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
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.saving = true;
    this.client.sysUser.add(this.form.getRawValue()).subscribe({
      next: () => {
        this.snackBar.open(
          this.translate.instant(this.i18nKeys.system.user.createSuccess),
          this.translate.instant(this.i18nKeys.system.common.close),
          { duration: 2500 },
        );
        this.dialogRef.close({ saved: true });
      },
      error: () => (this.saving = false),
    });
  }
}
