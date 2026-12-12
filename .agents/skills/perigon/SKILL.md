---
name: perigon
description: Perigon.Modules 开发入口。用于使用 Perigon CLI/MCP、开发和接线官方模块、生成 DTO/Manager/Controller/Angular 客户端、执行仓库脚本、测试和模块包验证；普通非 Perigon .NET 项目不要使用。
---

# Perigon

当前仓库是 Perigon CLI 与官方模块的开发、集成验证和打包宿主。先识别受影响的模块、目标服务、实体/DTO/前端边界和包内容，再按任务读取相关 reference。以当前仓库代码、CLI 实时帮助和脚本实现为准；文档示例只提供决策依据，不覆盖实际版本。

## 核心原则

- 追求通用、简捷、灵活：优先官方和主流技术，避免为设计模式而设计、过度抽象、过度封装第三方库。
- Perigon 负责脚手架、模块和代码生成；构建、测试、运行和分布式编排分别使用 `dotnet`、项目包管理器和 Aspire。
- 先生成骨架，再审查业务语义。生成结果必须检查命名空间、DTO 边界、授权、租户隔离、查询规模、OpenAPI 契约和目标服务，不能把生成成功当作完成。
- 先复用 `src/Perigon`、`Definition/Share`、`ServiceDefaults` 与现有模块能力，再增加新的封装或依赖。
- 变更后按影响面验证；涉及数据库、鉴权、租户、生成契约或发布时，必须执行对应的专项检查。

## 仓库边界

- `src/Modules` 和 `src/Definition/Entity` 承载模块业务与实体；`src/Services` 承载 HTTP 边界，`src/ClientApp/WebApp/src/app/modules` 承载前端模块。
- `src/Perigon` 是从模板同步的基础库和源生成器。模块任务不要顺手修改它，除非任务明确涉及框架能力。
- `test/ApiTest` 是 TUnit + Aspire.Hosting.Testing 的黑盒集成测试；`scripts`、`package_modules` 和 `modules.json` 属于验证与打包闭环。
- 不要把宿主配置、迁移、共享框架或其他模块的私有代码误打入模块包。

## Reference routing

| 任务 | 必读 reference |
|---|---|
| CLI、MCP、Studio、代码生成、模块安装/打包 | [references/perigon-cli.md](references/perigon-cli.md) |
| 理解模块宿主目录、服务注入、配置与 AppHost 边界 | [references/architecture.md](references/architecture.md) |
| 实体、DbContext、租户、DTO、Manager、Controller、缓存/日志/鉴权 | [references/backend.md](references/backend.md) |
| 新建、复用、打包或安装业务模块 | [references/module.md](references/module.md) |
| Angular 页面、菜单、i18n 与生成客户端 | [references/angular.md](references/angular.md) |
| 清理、迁移、OpenAPI、菜单和镜像脚本 | [references/scripts.md](references/scripts.md) |
| 集成测试、验证矩阵、打包与发布检查 | [references/testing-operations.md](references/testing-operations.md) |

只读取当前任务需要的 reference。涉及 Aspire 生命周期、资源、日志或部署时，同时使用仓库的 Aspire skill；涉及测试实现细节时同时读取测试 skill。

## 默认工作流

1. 识别受影响模块、层、目标服务、租户与授权边界。
2. 检查现有实现和 Perigon 实时帮助；可生成的骨架优先由 CLI/MCP 生成。
3. 按架构边界补齐业务代码，并审查所有生成内容。
4. 若实体或公开接口变化，依次处理迁移/OpenAPI/客户端，不跳过契约同步。
5. 运行最小充分验证，并报告未执行的基础设施或发布验证。
6. 任何 AI coding 后使用 `docs` 和 `delivery-loop` 同步当前迭代 PT 的实现结果/验证证据、`ProjectTracking.md` 总进度和受影响 PD；文档未同步不属于完成。
