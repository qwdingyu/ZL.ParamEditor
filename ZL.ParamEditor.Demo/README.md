演示（Demo）说明

目标：提供一个极简、易上手、能展示权限差异与编辑器功能的 Demo 界面。

运行方式：

1. 在 Windows 上打开解决方案并启动 `ZL.ParamEditor.Demo` 项目（WinForms）。
2. 启动时会弹出登录框，使用以下演示凭证登录：
   - 管理员: username=admin, password=admin (Role: Admin)
   - 工程师: username=engineer, password=engineer (Role: Engineer)
   - 操作员: username=operator, password=op (Role: Operator)
   - 访客: 任何其他用户名或取消登录 (Role: Guest)

演示要点：

- 登录后，界面会根据用户角色自动过滤可见参数（使用 ParameterDescriptor.RequiredLevel）。
- 部分参数（如 Config File / Output Folder / Files）设为 Admin 可见，Advanced Field 设为 Engineer 可见。
- 示例包含：文本、密码、多行文本、数字、下拉（异步加载）、开关、文件/文件夹选择、颜色、网格（Grid）等编辑器类型。

改进建议：

- 可加入更精致的样式/主题切换或图标，或将登录与用户管理持久化到简单 JSON 文件以便演示多用户场景。
