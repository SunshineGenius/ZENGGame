ZENGGame - Tests V2 (coverage-targeted expansion)
================================================

基础版本：原来 Unity Test Runner 已通过的 131 个 EditMode 测试。
此次新增：
  CombatComponentCoverageTests.cs
  EnemyAIControllerCoverageTests.cs
  MapSceneCoverageTests.cs
  DamageResolverCoverageTests.cs

安装方法：
1. 先完整备份 Assets/Tests 文件夹。
2. 将此 ZIP 解压得到的 Tests 文件夹，整体覆盖 Assets/Tests（不是覆盖 Scripts）。
3. 不要同时保留新旧两个 Tests 目录，以免 NUnit 重复执行、Unity 类型重复定义。
4. 原 Tests.asmdef 与原测试文件已保留；Unity .meta 文件会在首次导入时为新增文件自动创建。
5. Unity 编译结束后先运行 EditMode -> Run All。
6. 如果存在失败，把 Console 中第一个失败用例完整堆栈发回；先修复失败，不要改动生产代码来强行通过。
7. 打开 Code Coverage，选择 NewAssembly（游戏代码）并排除 Tests/Editor 代码，重新执行测试。

注意：
- 新增测试是对实际上传的 Scripts(1).zip 编写，并已静态审查代码接口。
- 当前环境不能启动 Unity，故未声称新测试已编译通过。
- 需要最新 Unity 环境实际运行才能确认新增测试全部通过和覆盖率提升。
- AI tests 中只验证不依赖 NavMesh 场景的控制器查询逻辑；不等于完整行为导航集成测试。
- Combat tests 中重点验证动画攻击的开始、Pending 状态、体力消耗与取消；不是完整动画帧命中测试。
- Map factory 配置通过反射模拟 Inspector，反射仅限测试代码，不修改游戏脚本。
- 已有目标基线 NewAssembly 行覆盖率：12.6% (293/2313)。
