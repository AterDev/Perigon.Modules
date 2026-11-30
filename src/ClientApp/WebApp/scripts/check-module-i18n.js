const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const modulesDir = path.join(root, 'src/app/modules');
const modules = fs.readdirSync(modulesDir, { withFileTypes: true })
  .filter((entry) => entry.isDirectory() && entry.name !== 'share')
  .map((entry) => entry.name);
const localeDir = path.join(root, 'src/assets/i18n');
const localeFiles = fs.readdirSync(localeDir).filter((file) => file.endsWith('.json'));
const locales = localeFiles.map((file) => ({
  file,
  data: JSON.parse(fs.readFileSync(path.join(localeDir, file), 'utf8')),
}));
const errors = [];

function getValue(data, key) {
  return key.split('.').reduce((value, part) => value?.[part], data);
}

function keys(data, prefix = '') {
  return Object.entries(data).flatMap(([key, value]) => {
    const fullKey = prefix ? `${prefix}.${key}` : key;
    return value && typeof value === 'object' && !Array.isArray(value)
      ? keys(value, fullKey)
      : [fullKey];
  });
}

function checkKey(key, location) {
  for (const locale of locales) {
    if (getValue(locale.data, key) === undefined) {
      errors.push(`${location}: ${locale.file} is missing ${key}`);
    }
  }
}

function checkFiles(dir, moduleName) {
  for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
    const file = path.join(dir, entry.name);
    if (entry.isDirectory()) {
      checkFiles(file, moduleName);
    } else if (/\.(ts|html)$/.test(entry.name)) {
      const content = fs.readFileSync(file, 'utf8');
      for (const match of content.matchAll(/\b(?:i18nKeys|I18N_KEYS)((?:\.[A-Za-z_$][\w$]*)+)/g)) {
        const key = match[1].slice(1);
        if (key !== moduleName && !key.startsWith(`${moduleName}.`)) {
          errors.push(`${file}: ${key} is outside ${moduleName}`);
        }
        checkKey(key, file);
      }
    }
  }
}

if (locales.length === 0) {
  errors.push('No language files found');
} else {
  const allKeys = new Set(locales.flatMap((locale) => keys(locale.data)));
  for (const key of allKeys) {
    checkKey(key, 'Locale parity');
  }
}

for (const moduleName of modules) {
  checkFiles(path.join(modulesDir, moduleName), moduleName);
}

const menus = JSON.parse(fs.readFileSync(path.join(root, 'src/assets/menus.json'), 'utf8'));
for (const menu of menus) {
  function checkMenu(item) {
    if (!item.name.startsWith(`${menu.accessCode}.menu.`)) {
      errors.push(`Menu ${item.name} is outside ${menu.accessCode}`);
    }
    checkKey(item.name, 'Menu');
    for (const child of item.children ?? []) {
      checkMenu(child);
    }
  }
  checkMenu(menu);
}

if (errors.length) {
  console.error(errors.join('\n'));
  process.exit(1);
}
console.log(`Validated ${modules.length} module translation boundaries and ${locales.length} locales.`);
