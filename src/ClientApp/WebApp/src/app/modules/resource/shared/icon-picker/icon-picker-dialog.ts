import { CommonModule } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  signal,
} from '@angular/core';
import {
  MAT_DIALOG_DATA,
  MatDialogModule,
  MatDialogRef,
} from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatTabsModule } from '@angular/material/tabs';
import { MatTooltipModule } from '@angular/material/tooltip';
import { TranslateModule } from '@ngx-translate/core';
import { I18N_KEYS } from 'src/app/modules/share/i18n-keys';
import {
  RESOURCE_ICON_OPTIONS,
  resourceIconName,
  resourceIconStyle,
  resourceIconValue,
  ResourceIconStyle,
} from 'src/app/modules/resource/shared/resource-appearance';

import { MATERIAL_SYMBOL_NAMES } from './material-symbols';

const iconNames = [
  ...new Set([...RESOURCE_ICON_OPTIONS, ...MATERIAL_SYMBOL_NAMES]),
];
const batchSize = 204;

function normalize(value: string): string {
  return value.toLowerCase().replace(/[\s_-]+/g, '');
}

const catalog = iconNames.map((name) => ({ name, key: normalize(name) }));

// Prefer exact matches and prefixes, then substrings and abbreviated names.
function matchRank(key: string, query: string): number {
  if (key === query) return 0;
  if (key.startsWith(query)) return 1;
  if (key.includes(query)) return 2;
  if (query.length < 3) return -1;
  let offset = 0;
  for (const char of query) {
    offset = key.indexOf(char, offset);
    if (offset < 0) return -1;
    offset++;
  }
  return 3;
}

export interface ResourceIconPickerDialogData {
  value?: string;
}

@Component({
  selector: 'app-resource-icon-picker-dialog',
  imports: [
    MatButtonModule,
    CommonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatTabsModule,
    MatTooltipModule,
    TranslateModule,
  ],
  templateUrl: './icon-picker-dialog.html',
  styleUrl: './icon-picker-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResourceIconPickerDialogComponent {
  readonly i18nKeys = I18N_KEYS;
  readonly limit = signal(batchSize);
  readonly query = signal('');
  private readonly data = inject<ResourceIconPickerDialogData>(MAT_DIALOG_DATA);
  readonly currentName = resourceIconName(this.data.value);
  readonly activeStyle = signal<ResourceIconStyle>(
    resourceIconStyle(this.data.value),
  );
  readonly filteredIcons = computed(() => {
    const query = normalize(this.query());
    if (!query) {
      return this.currentName
        ? [
            this.currentName,
            ...iconNames.filter((name) => name !== this.currentName),
          ]
        : iconNames;
    }
    const matches: string[][] = [[], [], [], []];
    for (const { name, key } of catalog) {
      const rank = matchRank(key, query);
      if (rank >= 0) matches[rank].push(name);
    }
    return matches.flat();
  });
  readonly visibleIcons = computed(() =>
    this.filteredIcons().slice(0, this.limit()),
  );

  showMore(): void {
    this.limit.update((limit) => limit + batchSize);
  }

  private readonly dialogRef = inject(
    MatDialogRef<ResourceIconPickerDialogComponent>,
  );

  searchChanged(value: string): void {
    this.limit.set(batchSize);
    this.query.set(value);
  }

  select(icon: string): void {
    this.dialogRef.close(resourceIconValue(icon, this.activeStyle()));
  }

  clear(): void {
    this.dialogRef.close('');
  }
}
