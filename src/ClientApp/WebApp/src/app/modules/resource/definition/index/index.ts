import { localPagination } from 'src/app/modules/share/list-pagination';
import {
  ChangeDetectionStrategy,
  Component,
  inject,
  signal,
} from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { HttpErrorResponse } from '@angular/common/http';
import { TranslateService } from '@ngx-translate/core';
import { ApiClient } from 'src/app/services/api/api-client';
import { ResDefinitionItemDto } from 'src/app/services/api/models/resource-mod/res-definition-item-dto.model';
import { ResValueType } from 'src/app/services/api/models/entity/res-value-type.model';
import { CommonListModules } from 'src/app/modules/share/shared-modules';
import { ConfirmDialogComponent } from 'src/app/modules/share/components/confirm-dialog/confirm-dialog.component';
import { I18N_KEYS } from 'src/app/modules/share/i18n-keys';
import { ResourceDefinitionDialogComponent } from 'src/app/modules/resource/definition/index/definition-dialog/definition-dialog';
import { ResourceDefinitionPropertiesDialogComponent } from 'src/app/modules/resource/definition/index/definition-properties-dialog/definition-properties-dialog';
import {
  ResourcePropertyDialogComponent,
  ResourcePropertyDialogData,
} from 'src/app/modules/resource/definition/index/property-dialog/property-dialog';
import { ResDefinitionPropertyItemDto } from 'src/app/services/api/models/resource-mod/res-definition-property-item-dto.model';
import { ResDefinitionPropertyAddDto } from 'src/app/services/api/models/resource-mod/res-definition-property-add-dto.model';
import { ResDefinitionPropertyUpdateDto } from 'src/app/services/api/models/resource-mod/res-definition-property-update-dto.model';
import {
  resourceIconName,
  resourceIconStyle,
} from 'src/app/modules/resource/shared/resource-appearance';
import { sortResourceProperties } from 'src/app/modules/resource/shared/resource-property-order';

@Component({
  selector: 'app-resource-definition-index',
  imports: CommonListModules,
  templateUrl: './index.html',
  styleUrl: './index.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResourceDefinitionIndexComponent {
  readonly i18nKeys = I18N_KEYS;
  readonly iconName = resourceIconName;
  readonly iconStyle = resourceIconStyle;
  readonly definitions = signal<ResDefinitionItemDto[]>([]);
  readonly definitionsPage = localPagination(this.definitions);
  readonly properties = signal<ResDefinitionPropertyItemDto[]>([]);
  readonly propertiesPage = localPagination(this.properties);
  readonly valueTypeLabels = {
    [ResValueType.String]: I18N_KEYS.resource.propertyTypes.string,
    [ResValueType.Number]: I18N_KEYS.resource.propertyTypes.number,
    [ResValueType.Boolean]: I18N_KEYS.resource.propertyTypes.boolean,
    [ResValueType.Date]: I18N_KEYS.resource.propertyTypes.date,
    [ResValueType.Uri]: I18N_KEYS.resource.propertyTypes.uri,
    [ResValueType.IPAddress]: I18N_KEYS.resource.propertyTypes.ipAddress,
  };
  name = '';
  propertyName = '';
  private readonly client = inject(ApiClient);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);
  private readonly translate = inject(TranslateService);

  constructor() {
    this.load();
  }

  load(): void {
    this.client.resourceConfiguration
      .definitions(this.name || null)
      .subscribe((value) => this.definitions.set(value));
    this.client.resourceConfiguration
      .properties(this.propertyName || null)
      .subscribe((value) => this.properties.set(sortResourceProperties(value)));
  }

  createDefinition(): void {
    this.dialog
      .open(ResourceDefinitionDialogComponent, {
        width: '900px',
        maxWidth: '96vw',
        maxHeight: '96vh',
      })
      .afterClosed()
      .subscribe((value) => {
        if (!value) return;
        this.client.resourceConfiguration.addDefinition(value).subscribe(() => {
          this.showSuccess('resource.createSuccess');
          this.load();
        });
      });
  }

  editDefinition(item: ResDefinitionItemDto): void {
    this.dialog
      .open(ResourceDefinitionDialogComponent, {
        width: '900px',
        maxWidth: '96vw',
        maxHeight: '96vh',
        data: { definition: item },
      })
      .afterClosed()
      .subscribe((value) => {
        if (!value) return;
        this.client.resourceConfiguration
          .updateDefinition(item.id, value)
          .subscribe(() => {
            this.showSuccess('resource.updateSuccess');
            this.load();
          });
      });
  }

  viewDefinitionProperties(item: ResDefinitionItemDto): void {
    this.dialog.open(ResourceDefinitionPropertiesDialogComponent, {
      width: '700px',
      maxWidth: '96vw',
      maxHeight: '96vh',
      data: { definition: item },
    });
  }

  deleteDefinition(item: ResDefinitionItemDto): void {
    this.dialog
      .open(ConfirmDialogComponent, {
        data: {
          title: this.translate.instant('common.confirmDelete'),
          content: this.translate.instant('resource.deleteDefinitionConfirm', {
            name: item.name,
          }),
        },
      })
      .afterClosed()
      .subscribe((confirmed) => {
        if (!confirmed) return;
        this.client.resourceConfiguration
          .deleteDefinition(item.id)
          .subscribe(() => {
            this.snackBar.open(
              this.translate.instant('resource.deleteSuccess'),
              this.translate.instant('common.close'),
              { duration: 2500 },
            );
            this.load();
          });
      });
  }

  createProperty(): void {
    this.dialog
      .open(ResourcePropertyDialogComponent, {
        width: '520px',
        maxWidth: '96vw',
        data: {} satisfies ResourcePropertyDialogData,
      })
      .afterClosed()
      .subscribe((value: ResDefinitionPropertyAddDto | undefined) => {
        if (!value) return;
        this.client.resourceConfiguration.addProperty(value).subscribe({
          next: () => {
            this.showSuccess('resource.createSuccess');
            this.load();
          },
          error: () => this.showError('resource.propertySaveFailed'),
        });
      });
  }

  editProperty(item: ResDefinitionPropertyItemDto): void {
    this.dialog
      .open(ResourcePropertyDialogComponent, {
        width: '520px',
        maxWidth: '96vw',
        data: { property: item } satisfies ResourcePropertyDialogData,
      })
      .afterClosed()
      .subscribe((value: ResDefinitionPropertyUpdateDto | undefined) => {
        if (!value) return;
        this.client.resourceConfiguration
          .updateProperty(item.id, value)
          .subscribe({
            next: () => {
              this.showSuccess('resource.updateSuccess');
              this.load();
            },
            error: () => this.showError('resource.propertySaveFailed'),
          });
      });
  }

  deleteProperty(item: ResDefinitionPropertyItemDto): void {
    this.dialog
      .open(ConfirmDialogComponent, {
        data: {
          title: this.translate.instant('common.confirmDelete'),
          content: this.translate.instant('resource.deletePropertyConfirm', {
            name: item.name,
          }),
        },
      })
      .afterClosed()
      .subscribe((confirmed) => {
        if (!confirmed) return;
        this.client.resourceConfiguration.deleteProperty(item.id).subscribe({
          next: () => {
            this.showSuccess('resource.deleteSuccess');
            this.load();
          },
          error: (error: HttpErrorResponse) => {
            this.showError(
              error.status === 409
                ? 'resource.propertyInUse'
                : 'resource.propertyDeleteFailed',
            );
          },
        });
      });
  }

  private showSuccess(key: string): void {
    this.snackBar.open(
      this.translate.instant(key),
      this.translate.instant('common.close'),
      { duration: 2500 },
    );
  }

  private showError(key: string): void {
    this.snackBar.open(
      this.translate.instant(key),
      this.translate.instant('common.close'),
      { duration: 3500 },
    );
  }
}
