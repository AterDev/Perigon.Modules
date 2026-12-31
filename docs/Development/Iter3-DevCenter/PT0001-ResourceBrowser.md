# DevCenter 资源查询实现记录

[设计与验收范围](../../UserStory/Iter3-DevCenter/PD0001-ResourceBrowser.md)

- [x] 新增 `POST /api/Resource/browse` 与 `GET /api/Resource/browse-options`，复用可见范围查询。分页最多 100 条。详情继续通过 `GET /api/Resource/{id}` 获取。
- [x] 在 `modules/resource/browse` 实现独立展示页，接入资源菜单、三组筛选、卡片、只读详情与复制。保留宿主首页、登录跳转和原有管理路由。
- [x] 同步 OpenAPI 客户端、中英文翻译与源生成 JSON 上下文。

2026-12-31 验证通过 .NET 构建、Angular 生产构建、翻译检查及 15 项 ResourceMod 和 OpenAPI 集成测试。单元测试通过 31 项，跳过 2 项 Redis 测试。Edge 使用模拟响应验证资源菜单入口、宿主首页文案、登录守卫、快捷键、组合筛选、空结果、只读详情、JSON 复制和手机窄屏长文本。已测试 JSON 源生成元数据，未执行 Native AOT 发布。

## 2026-12-31 后台批量管理

- [x] `PATCH /api/Resource/batch` 接收 ids、可选的 environmentId 和 categoryId，至少设置一项。`POST /api/Resource/batch-delete` 接收 ids。仅管理员可调用，每批 1 至 100 个 ID，返回去重后的处理数量。
- [x] 接入当前页选择、批量工具栏、关联变更提示、删除确认及结果刷新。更新客户端、语言资源和源生成 JSON 元数据。
- [x] .NET 和 Angular 生产前端构建、国际化检查、C# 格式检查、16 项 API 集成测试和 32 项单元测试通过。2 项 Redis 测试跳过。Edge 模拟响应验证选择、翻页清空、权限及三类操作。未执行 Native AOT 发布。

- [x] 2026-12-31 修复资源选图弹窗。模块自带图标变体样式，候选网格、预览和选择结果使用同一状态。Angular 生产构建通过。Edge 加载项目字体后，在保留及移除宿主图标变体样式两种情况下，验证了新增环境和分类的图标像素变化、重新打开、取消及模拟提交请求。

### 角色授权

管理员在 `/resource/config` 选择角色后，可查看并多选环境和分类。保存仅替换当前角色的授权，覆盖所选环境与分类的全部组合。任一列未勾选时，确认保存将清空该角色的资源授权。
