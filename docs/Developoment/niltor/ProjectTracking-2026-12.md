# 2026-12 项目进度

## Iter2-NotificationAudit

- [PT0004](../../Development/Iter2-NotificationAudit/PT0004-BackendModuleLocalization.md)：模块本地化已完成；Notifier 安装兼容性验证进行中。
- 2026-12-01：修复 ResourceMod 实体对宿主全局 using 的依赖并重打 1.4.0；修复 CLI 安装时全局 using 的插入位置。Notifier 后端构建及 24 项无数据库测试通过，ResourceMod 在隔离副本重复安装成功。
- 待处理：生成的 OpenAPI 客户端与模块前端不兼容；缺少隔离 PostgreSQL，真实登录和初始化尚未验证。未执行 Native AOT 发布。
- 2026-12-01：Modules 和 MiniApi 模板配置 OpenAPI 完整 CLR 类型名称；CLI 保持短名称模型导入可用。隔离宿主验证完整类型名、8 个枚举和POST 筛选请求体；前端及实库验证继续进行。
- 2026-12-01：按用户决定将六个筛选端点改为 POST JSON，删除 FilterQuery；最终包已安装 Notifier。Modules 和 Notifier 前端构建、Notifier 后端构建和 24 项无数据库测试通过；数据库验证及 CLI 可空类型兼容仍待完成。
- 2026-12-01：Modules 和 MiniApi 自动按 Tag + handler 生成 operationId；真实 Modules OpenAPI 的 142 项均唯一。本地 11.0.0-beta1 CLI 重新生成 `api` 客户端；审核/CMS 分页筛选改用 POST，10 种 DTO 的 JSON context 分页测试通过。前端构建与模块包同步进行中。
- 2026-12-01：Modules 客户端统一迁至 `services/api`，删除旧 admin；Angular 生产构建通过。五个未发布模块包按原候选版本重打并验证，审计 facade 随包携带。现有 Notifier 尚使用 admin 客户端，新包安装前需先迁移宿主客户端。
- 2026-12-23：核对 16 个 index.html，补齐 12 个页面的分页，修正审核筛选页码。Angular 生产构建与分页状态断言通过。
- 2026-12-31：[DevCenter 资源查询](../../Development/Iter3-DevCenter/PT0001-ResourceBrowser.md) 已迁入 ResourceMod 独立路由 `/resource/browse`，保留宿主首页和登录跳转。前后端构建、15 项集成测试、31 项单元测试及 Edge 交互验证通过。2 项 Redis 测试跳过，未执行 Native AOT 发布。
- 2026-12-31：[后台资源批量管理](../../Development/Iter3-DevCenter/PT0001-ResourceBrowser.md) 已完成环境、分类和软删除操作。16 项集成测试、32 项单元测试及 Edge 交互验证通过，2 项 Redis 测试跳过。

- 2026-12-31：修复新增环境、分类时选择实心图标的显示与取消行为。Angular 生产构建及两个入口的 Edge 验证通过。

- 2026-12-31：管理员在 `/resource/config` 选择角色后，可查看并多选环境和分类。保存仅替换当前角色的授权，覆盖所选环境与分类的全部组合。任一列未勾选时，确认保存将清空该角色的资源授权。

- 2026-12-31：资源浏览页增加我的收藏和星标切换，复用资源权限过滤。16 项接口测试与 Edge 模拟接口交互验证通过。
- 2026-12-31：资源搜索面板与主页列表分离，图标选择器新增完整名称目录及模糊匹配。Angular 构建、国际化检查与 Edge 模拟接口验证通过。
- 2026-12-31：[Resource 端到端验收](../../Development/Iter3-DevCenter/PT0001-ResourceBrowser.md) 使用真实 API 和独立数据库验证授权、收藏、搜索、图标、颜色及批量管理。记录宿主普通用户登录落地页 403。
