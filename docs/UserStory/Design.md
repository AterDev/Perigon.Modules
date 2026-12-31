# Product Design Index

## Architecture Decisions

Modules 使用单个 PostgreSQL 业务库，不再解析租户或按租户分库。ApiService 完成表结构迁移后，调用 SystemMod 的方法初始化默认管理员；现有账号保留。

实体直接声明枚举属性，由 Perigon.PostgreSQL 默认存为 `smallint`。升级已有实体时保留数据库列名和枚举数值，使用迁移原地转换列类型。

| Iteration | Product Design | Decision |
|---|---|---|
| `Iter1-EntityRelationship` | [PD0001-EntityRelationship](Iter1-EntityRelationship/PD0001-EntityRelationship.md) | 使用 Perigon.PostgreSQL 0.2.2；PostgreSQL-only；关系使用显式关联实体；资源搜索与收藏分页在数据库执行；旧库必须人工核对后显式 baseline。 |
| `Iter2-NotificationAudit` | [PD0002-NotificationAudit](Iter2-NotificationAudit/PD0002-NotificationAudit.md) | NotificationMod 与 AuditMod 接入 Angular 后台。站内消息区分消息和公告，每位收件人单独保存阅读状态。审核流转与管理权限由服务端校验。 |
| `Iter2-NotificationAudit` | [PD0003-ModuleLocalization](Iter2-NotificationAudit/PD0003-ModuleLocalization.md) | 前端业务模块使用各自的语言节点，宿主保留共享组件及旧菜单资源。 |
| `Iter2-NotificationAudit` | [PD0004-BackendModuleLocalization](Iter2-NotificationAudit/PD0004-BackendModuleLocalization.md) | 后端继续使用 Share Localizer，以模块名前缀区分待打包资源。 |
| `Iter3-DevCenter` | [PD0001-ResourceBrowser](Iter3-DevCenter/PD0001-ResourceBrowser.md) | 资源卡片、可选筛选项与详情共用服务端授权范围，属性按需加载。 |

- 服务 HTTP JSON 元数据按实际请求体、handler 声明返回类型和直接 JSON 调用生成；OpenAPI 所需的非 JSON 类型作为显式兼容项。登录策略 JSON 使用 SystemMod 自有的源生成 Context。

- ApiService 使用 OpenAPI 3.1 和共享构建任务生成的 `enum-meta.generated.xml`。非 Flags 整数枚举通过 `oneOf`/`const` 描述，别名使用 `anyOf`。枚举元数据嵌入程序集，Native AOT 不在运行时反射枚举字段。旧 `x-enumData` 扩展和 `/api/SysConfig/enum` 手写枚举目录已移除。

- ApiService Minimal API 的 operation summary 由路由 handler 的 XML `<summary>` 生成；映射 handler 保持 `public static` 以供构建期 OpenAPI 注释生成器关联。XML `<remarks>` 或 description metadata 对应 OpenAPI operation `description`。

- 资源配置、CMS 和 System 的接口响应逐步使用模块 DTO，映射保留原有路由与状态码；导航属性以 DTO 表达，OpenAPI schema 与客户端类型需同步核对。业务异常以资源键和可选格式参数交给全局处理中间件本地化。

- 可独立打包的模块在自身程序集中声明需要宿主实现的接口。随包提供的宿主骨架位于 `ModuleDemand/<模块名>`，安装时保留目标服务中的同名文件。支持该约定的源码生成器在 `AddModules` 静态注册 scoped 实现。

- ApiService 为未显式命名的 Minimal API 操作通过 OpenAPI operation transformer 按首个 Tag 和 handler 方法名生成 `Tag_Method`，方法名去掉末尾 `Async`；显式 operationId 保持不变。OpenAPI 契约测试检查名称非空及全局唯一。多字段分页筛选使用 POST JSON，以避开 .NET 11 Request Delegate Generator 对继承参数的绑定缺陷。
