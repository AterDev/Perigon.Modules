# 后端模块多语言前缀

- Iteration: `Iter2-NotificationAudit`
- Product Design: `PD0004-BackendModuleLocalization`
- Status: complete

## 范围和需求

- REQ-001：后端继续使用 Share 的 `Localizer`、`.resx` 和现有常量生成器。模块使用 `System_`、`Resource_`、`CMS_`、`Audit_`、`Notification_` 前缀的键，以便 CLI 按完整前缀提取。
- REQ-002：两种语言中对应键的翻译与迁移前相同。模块共用的文案允许按模块复制；基础设施资源保留，已迁移的旧业务键删除。
- REQ-003：业务模块和对应 Endpoint 使用所属模块前缀。CLI 的提取、安装合并及冲突策略在 CLI 工作中实现，本次不改 CLI。

## 设计与验收

既有带模块名的键增加分隔符，例如 `AuditRecordNotFound` 变为 `Audit_RecordNotFound`。无前缀共享业务键按使用模块分别复制，删除迁移后的旧业务键；异常机制和运行时资源定位不变。常量由资源文件在构建时生成。检查两语言键集合、模块引用与翻译并构建 ApiService；AOT 发布及运行验证按实际风险和用户要求决定。
