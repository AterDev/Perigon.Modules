# DevCenter 资源查询实现记录

[设计与验收范围](../../UserStory/Iter3-DevCenter/PD0001-ResourceBrowser.md)

- [x] 新增 `POST /api/Resource/browse` 与 `GET /api/Resource/browse-options`，复用可见范围查询。分页最多 100 条。详情继续通过 `GET /api/Resource/{id}` 获取。
- [x] 在 `modules/resource/browse` 实现独立展示页，接入资源菜单、三组筛选、卡片、只读详情与复制。保留宿主首页、登录跳转和原有管理路由。
- [x] 同步 OpenAPI 客户端、中英文翻译与源生成 JSON 上下文。

2026-12-31 验证通过 .NET 构建、Angular 生产构建、翻译检查及 15 项 ResourceMod 和 OpenAPI 集成测试。单元测试通过 31 项，跳过 2 项 Redis 测试。Edge 使用模拟响应验证资源菜单入口、宿主首页文案、登录守卫、快捷键、组合筛选、空结果、只读详情、JSON 复制和手机窄屏长文本。已测试 JSON 源生成元数据，未执行 Native AOT 发布。
