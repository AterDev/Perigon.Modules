# 后端模块语言资源前缀

- Iteration: `Iter2-NotificationAudit`
- Source: [PD0004-BackendModuleLocalization](../../UserStory/Iter2-NotificationAudit/PD0004-BackendModuleLocalization.md)
- Status: done
- Progress: 2/2

- [x] TASK-001 [REQ-001, REQ-002, REQ-003] 为模块使用的资源添加对应前缀并迁移模块代码。
  - Verify: 资源键一致性、值等价及代码引用检查。
- [x] TASK-002 [REQ-002] 验证构建、测试和 C# 格式。
  - Verify: ApiService 构建、模块资源测试及 `dotnet format whitespace`；AOT 发布按风险和用户要求决定。

## 实现记录

### 2026-11-30 — TASK-001 / TASK-002

- Status: in-progress
- Implementation: 为五个模块资源增加前缀，迁移模块和 Endpoint 的引用。随后按用户要求删除已迁移的旧业务键；常量随构建从资源重新生成。增加两个文化下的资源值回归测试。按用户要求调整仓库 AOT 规则，改为按风险决定是否发布。
- Code evidence: `src/Definition/Share/Localizer.zh-CN.resx`、`test/UnitTest/ModuleLocalizationTests.cs`、`AGENTS.md`。
- Verification: 209 处模块引用、两种语言资源键与原值检查通过；`dotnet build src/Services/ApiService/ApiService.csproj --no-restore --disable-build-servers -m:1` 通过；`dotnet test/UnitTest/bin/Debug/net11.0/UnitTest.dll --treenode-filter '/*/*/ModuleLocalizationTests/*'` 1 项通过。`dotnet format whitespace Perigon.Modules.slnx --verify-no-changes --no-restore --include <本次 C# 文件>` 检查出已有文件的格式问题；新增测试文件已单独通过格式检查。对相同范围的 `dotnet format style ... --diagnostics IDE0011` 通过。
- AOT evidence: 用户提出不必每次发布前已执行 `dotnet publish src/Services/ApiService/ApiService.csproj -c Release -r win-x64 --self-contained true -p:PublishAot=true -p:PublishTrimmed=true --disable-build-servers -m:1 -o .artifacts/module-i18n-aot`，发布成功，报告 HybridCache 既有裁剪警告和 NuGet 漏洞数据访问警告；未运行产物。
- Documentation: 已同步 PD、索引与个人进度。
- Remaining: 本次涉及文件包含用户已有格式改动，避免大范围改写；格式检查未全部通过。CLI 打包安装及冲突策略不在本次范围。

### 2026-11-30 — 清理旧资源键

- Status: in-progress
- Implementation: 移除两种语言中 126 个已迁移的旧业务键，另将 8 个可识别的系统旧键改为 `System_` 前缀；保留共享基础设施键。测试直接验证生成的新常量及对应翻译。
- Verification: `dotnet build test/UnitTest/UnitTest.csproj --no-restore --disable-build-servers -m:1` 通过，存在 NuGet 漏洞数据访问警告；`dotnet test/UnitTest/bin/Debug/net11.0/UnitTest.dll --treenode-filter '/*/*/ModuleLocalizationTests/*'` 1 项通过；新测试文件的 `dotnet format whitespace` 和 `dotnet format style --diagnostics IDE0011` 通过。两种语言的资源键集合一致。
- AOT evidence: 本次未重新发布；仅调整现有资源键和对应测试。
- Remaining: 全范围 C# 格式检查仍有此前记录的既有问题；历史数据若存储旧语言键，不能再通过已删除的键查找翻译。

### 2026-11-30 — 本次变更的代码规范与格式

- Status: done
- Implementation: 对多语言变更相关的 26 个 C# 文件和资源测试文件按 `.editorconfig` 整理空白、大括号及方法体样式。
- Verification: 使用 `$taskFiles = @(rg -l 'Localizer\.(System_|Resource_|CMS_|Audit_|Notification_)' src/Modules src/Services/ApiService/Endpoints -g '*.cs'); $taskFiles += 'test/UnitTest/ModuleLocalizationTests.cs'` 确定范围；`dotnet format whitespace Perigon.Modules.slnx --verify-no-changes --no-restore --include $taskFiles` 和 `dotnet format style Perigon.Modules.slnx --verify-no-changes --no-restore --diagnostics IDE0011 IDE0022 --include $taskFiles` 均通过。`dotnet build test/UnitTest/UnitTest.csproj --no-restore --disable-build-servers -m:1` 通过（NuGet 漏洞数据访问警告）；`dotnet test/UnitTest/bin/Debug/net11.0/UnitTest.dll --treenode-filter '/*/*/ModuleLocalizationTests/*'` 1 项通过。
- AOT evidence: 本次仅调整代码格式，未重新发布。
- Remaining: CLI 按前缀提取和安装另行实现；历史数据如存储旧资源键，不能再通过已删除的键查找翻译。

### 2026-11-30 — CLI 多语言打包与模块包

- Status: done
- Implementation: Perigon.CLI 增加模块前后端资源的提取和合并；不同的同名键会拒绝覆盖。使用本地构建的 `11.0.2-local.1` 重打全部五个模块。
- Verification: CLI `ModuleLocalizationServiceTests` 与 `ModulePackageServiceTests` 共 23 项通过；隔离目录中的实际 CMS 打包通过。五个 ZIP 的 metadata 与 `modules.json` 一致，各自的中英文前后端资源与源文件一致。
- AOT evidence: 本次未重新执行发布；本地 CLI 包装与资源提取不改变 ApiService 运行时代码。
- Remaining: CLI 的本地测试版本尚未发布到 NuGet；旧键不会从历史数据中自动迁移。

### 2026-12-01 — Notifier 安装兼容性

- Status: in-progress
- Implementation: ResourceMod 实体显式引用 JSON 序列化命名空间，避免依赖目标宿主的全局 using；按原版本 1.4.0 重打候选包。CLI 修正全局 using 插入位置，避免排在程序集特性之后。Notifier 切换 SystemMod 的用户、初始化和授权策略，并适配模块共享契约。
- Verification: Notifier 解决方案构建成功，不依赖数据库的 24 项测试通过；CLI 相关定向测试 24 项通过。使用本地 CLI `11.0.2-local.2` 在隔离副本重复安装 ResourceMod 成功。实际 PostgreSQL 登录、初始化和前端构建仍待验证。
- AOT evidence: 未重新发布，按用户要求根据风险决定；JSON 上下文由 CLI 重新生成。
- Remaining: Notifier 的 OpenAPI 客户端生成结果与模块前端契约不一致，需修复并验证；无可用隔离 PostgreSQL，未运行真实登录。

### 2026-12-01 — OpenAPI 类型名称与模块分页

- Status: in-progress
- Implementation: Modules 与 MiniApi 模板基于 `JsonTypeInfo.Type.FullName` 输出组件 schema，保留默认内联规则及 CLR 泛型参数；CLI 修正不带命名空间时的模型相对导入。SystemMod、ResourceMod 的多字段分页查询改为 POST JSON，删除临时 FilterQuery；相关上游问题为 dotnet/aspnetcore#70852。
- Verification: Modules ApiService、MiniApi ApiService 和 MiniApi ApiTest 构建通过；`OpenApiSchemaNamesTests` 通过，覆盖完整名称、闭泛型和基础类型内联。隔离 Notifier 的实际 OpenAPI 显示分页参数，CLI 可解析 132 个 schema 和 8 个枚举；短 schema 导入测试通过。
- Remaining: 前端适配、真实数据库分页和登录验证、模板 Aspire 集成测试未完成；按用户要求未重复执行 Native AOT 发布。
- Verification update: .NET 11 在启用 Request Delegate Generator 时复现继承分页字段未绑定；POST JSON 在独立 HTTP 实验中可正确绑定。六个筛选路由已改为 POST，SystemMod 1.3.0 和 ResourceMod 1.4.0 已重新打包并安装到实际 Notifier；安装后的解决方案构建成功。前端与数据库验证继续进行。
- Final verification update: Modules 和实际 Notifier 的 Angular 生产构建通过；Notifier 最终安装后解决方案构建及 24 项无数据库测试通过，pnpm 10 冻结锁文件校验通过。MiniApi 模板 ApiService 与 ApiTest 项目构建通过。未执行数据库集成或 Native AOT 发布。CLI 的可空响应仍可能生成 any，标准字符串 enum 也需后续兼容验证。
