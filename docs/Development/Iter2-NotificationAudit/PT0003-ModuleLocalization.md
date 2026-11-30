# 模块前端多语言迁移

- Iteration: `Iter2-NotificationAudit`
- Source: [PD0003-ModuleLocalization](../../UserStory/Iter2-NotificationAudit/PD0003-ModuleLocalization.md)
- Status: done
- Progress: 2/2

- [x] TASK-001 [REQ-001, REQ-002] 按模块整理中英文资源、菜单和业务模块引用，保留共享组件与旧菜单兼容。
  - Verify: `node scripts/check-module-i18n.js`。
- [x] TASK-002 [REQ-001] 生成键并完成 Angular 生产构建。
  - Verify: `node scripts/i18n-keys.js` 和 `node node_modules/@angular/cli/bin/ng.js build`。

## 实现记录

### 2026-11-30 — TASK-001 / TASK-002

- Status: done
- Implementation: 两种语言按五个模块归属；业务代码和新菜单使用模块键。共享组件和旧数据库菜单仍使用宿主资源。新增检查脚本验证模块引用、语言键和菜单键。
- Code evidence: `src/ClientApp/WebApp/src/assets/i18n/zh-CN.json`、`src/ClientApp/WebApp/src/assets/menus.json`、`src/ClientApp/WebApp/scripts/check-module-i18n.js`。
- Verification: 在 `src/ClientApp/WebApp` 下运行 `node scripts/check-module-i18n.js`、`node scripts/i18n-keys.js` 和 `node node_modules/@angular/cli/bin/ng.js build`，均通过。另比较迁移后的系统和公共文案与原语言文件，一致。`pnpm build` 因沙箱不允许 pnpm 创建符号链接失败，改用项目内 CLI 执行构建。
- AOT evidence: not-affected，前端资源与引用变更。
- Documentation: 已同步 PD、索引、个人进度和 Changelog。
- Remaining: 未做浏览器交互回归；已有数据库菜单需执行菜单同步才能切换至新键。CLI 打包安装和后端本地化不在本次范围。
