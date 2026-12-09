V4 Combat EditMode 初始化修复
===========================
基于 V3 完整 Tests 文件夹，保留原有 210 项测试的结构及全部已有测试方法。

修改文件：CombatComponentCoverageTests.cs
修改内容：SetUp() 在 health.Configure(100f) 之后执行 stamina.RestoreFull()。
原因：在 EditMode 添加 StaminaComponent 时，Unity 不保证 Awake 自动执行。StaminaComponent.CurrentStamina 可能仍为 0，导致 TryBeginAnimatedAttack(...) 因体力不足而返回 false。六个与启动 Pending Attack 有关的测试会受到影响。

请注意：该原因是依据已上传源代码和截图推断的；未获得 Unity Test Runner 的失败消息或堆栈，因此不能断言六项失败一定全部由此造成。

使用：先备份 Assets/Tests，之后使用本压缩包的 Tests 文件夹完整替换旧版。不要更改 Assets/Scripts。执行 EditMode > Run All；如果仍失败，请在 Test Runner 中导出 XML 测试结果并提供失败详情。

代码覆盖率请只以 NewAssembly (生产代码) 计算，不应将 Tests 程序集包含在业务覆盖率分子和分母中。
