---
name: minimal-api-aot-generation
description: 根据实体模型为 Perigon MiniApi 生成 DTO、Manager 和 Minimal API Endpoint，适用于 Native AOT 项目的常规后端接口；不要使用 MVC Controller 生成模板。
---

# 从实体生成 MiniApi 代码

先读取目标项目实体、DbContext、模块约定和相邻实现，并遵循 `perigon` 的 backend reference。确认目标字段、权限、分页、更新语义和关联数据；不能从实体属性机械推断公开契约。Perigon CLI 的 MVC `generate dto|manager|controller` 不支持 AOT 项目：不要将其输出当作 MiniApi 实现。CLI 的实体解析与 DTO 分类可作参考，实际以目标项目和当前 CLI 版本为准。

## DTO 和映射

- 每个类型单独放入所属模块 `Models/{Entity}Dtos`，使用 `{Entity}AddDto`、`UpdateDto`、`FilterDto`、`ItemDto`、`DetailDto` 等名称。只为实际场景创建 DTO，嵌套数据也使用 DTO；不要把实体暴露为 HTTP 契约。
- 输入 DTO 按适用场景提供实例 `ToEntity()`；响应 DTO 提供静态 `FromEntity(entity)`。逐字段显式映射，禁止 Mapster、AutoMapper、反射映射和独立映射扩展。更新 DTO 使用 `ApplyTo(entity)` 等方式保留未提交字段与实体不变量，不用新建实体覆盖受保护字段。筛选、标识或聚合 DTO 不应虚构无意义的双向转换。
- 新增/更新 DTO 不暴露 ID、审计字段、软删除标记及敏感或不可写字段；检查 required、验证特性、可空性和嵌套数据。列表使用数据库可翻译的投影与分页，避免先加载无界实体或在查询表达式中调用不可翻译的 `FromEntity`。

## Manager 和 Endpoint

- Manager 负责业务校验、数据访问和事务，依目标项目的 `ManagerBase` 与 Perigon.PostgreSQL API 编写，调用 DTO 的显式映射；不用 MVC、EF Core 或租户模板假设。业务规则和导航关系由实际需求决定。
- Endpoint 继承 `RestEndpointBase`，提供 `public static void MapEndpoints(IEndpointRouteBuilder endpoints)`，使用项目 `MapGroup`、稳定的路径、tag 和授权。所有映射的路由 handler 必须是具名 `public static` typed 方法，每个 handler 必须有简短准确的标准 XML `<summary>` 注释，以供 OpenAPI 生成操作摘要；辅助方法按需保持私有。handler 只处理 HTTP 边界、绑定和响应；映射创建响应时调用 DTO 的 `FromEntity`，不要在 Endpoint 重复赋值。
- 多字段筛选或带分页的查询优先使用 POST 与 JSON FilterDto 请求体；简单按 ID 或少量独立参数的读取可使用 GET。当前 Request Delegate Generator 存在 [AsParameters] 忽略父类属性的问题（https://github.com/dotnet/aspnetcore/issues/70852），不要通过重复声明继承属性或辅助方法绕过；验证 OpenAPI requestBody、JSON source context 及实际 HTTP 绑定。协议变更须同步客户端。
- 所有生成方法使用花括号方法体；需要返回值时使用 `return`。不要生成 expression-bodied 方法 `=>`；查询表达式和 lambda 在需要时仍可使用 `=>`。遵循 `.editorconfig` 和 Allman 风格。
- `BusinessException` 的首个参数是本地化 LanguageKey，不能直接填写显示文本。先复用已有 key；新增时在实际使用的本地化资源中同步添加所有受支持语言的条目，并引用生成的 `Localizer` 常量。资源键须符合该项目常量生成器的标识符规则。保留状态码和参数化消息语义，检查异常类型与全局异常处理路径；支持参数的项目应把动态值单独传入，不拼接到语言键中。

## 完成检查

- 确认 DTO、handler、业务逻辑、权限、可空性、查询边界与错误响应满足需求；检查 OpenAPI、Request Delegate Generator 和 JSON source context，必要时更新客户端。
- 构建并按仓库规则执行修改文件的 `dotnet format whitespace --verify-no-changes` 和 IDE0011 检查。涉及 endpoint、DTO、序列化或资源的变更按 `native-aot` skill 评估风险，必要时执行 publish 与运行验证，记录失败和未覆盖项；需要时使用 `test` skill 验证真实 HTTP 契约。
- 按 `docs` 和 `delivery-loop` 更新适用的计划与实现记录。保留已有用户修改；不要隐式打包、提交或发布。
