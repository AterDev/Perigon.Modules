# 项目脚本

从解决方案根目录使用 PowerShell 7 运行脚本。先阅读当前脚本的参数和目标；脚本实现优先于文档示例。

## 共同脚本

### `CleanBinObj.ps1`

递归删除所有 csproj 所在目录的 `bin` / `obj`。这是破坏性清理，先用：

```powershell
pwsh ./scripts/CleanBinObj.ps1 -WhatIf
```

只在确有缓存/锁定问题或明确清理需求时执行，不作为每次构建的默认步骤。

### `PackModules.ps1`

按受影响模块计算版本、调用 Perigon CLI 打包并同步 `modules.json`。仅在用户明确要求打包或发布时执行；不要手工修改 zip。

```powershell
pwsh ./scripts/PackModules.ps1 -Modules CMSMod,ResourceMod -Bump minor
```

运行前确认 CLI 的 `module pack -h` 支持显式版本，运行后检查 zip metadata、未受影响模块版本和 `modules.json`。

### `UpdateMenus.ps1`

把 Angular `menus.json` POST 到服务。脚本包含项目占位 key 和本地/生产 URL，执行前必须核对 URL、路由、认证、目标环境和差异；不得把示例 production URL 当真实部署配置。

## 服务和数据库脚本

### `EFMigrations.ps1`

读取 AppHost 的 Database / IsMultiTenant，恢复本地 dotnet tools，以 AdminService 为 startup project、EntityFramework 为 migrations project：

```powershell
pwsh ./scripts/EFMigrations.ps1 -Name AddOrderStatus
pwsh ./scripts/EFMigrations.ps1 -Name Remove
```

实体、映射、约定或 schema 变化后生成描述性迁移。运行前确认开发数据库类型和工作树；运行后审查迁移，不手写或修改已发布历史迁移。AppHost 迁移资源负责本地应用和发布产物中的一次性迁移流程。

### `GenSwagger.ps1`

构建目标服务，用本地 swagger tool 输出 `src/Services/{Service}/swagger.json` 并规范 title：

```powershell
dotnet tool restore
pwsh ./scripts/GenSwagger.ps1 -ServiceName ApiService -DocumentName v1
```

公开端点或契约变化后、生成客户端前执行。审查 OperationId、schema、枚举、状态码和 swagger diff。

### `SyncPerigon.ps1` / `NgRequestSync.ps1`

基础库同步和 OpenAPI 客户端同步只在任务明确涉及时执行；先检查脚本中的相对源路径、目标服务、URL 和生成差异。脚本不存在的发布或 AOT 命令不要从其他模板复制。
