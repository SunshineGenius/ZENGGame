V6：以 V5（251 tests passed）为基础，新增 MissionRun、Block/AttackStrategy、GameSessionValidator、EnemyFactory/Save 测试。
新增测试未经 Unity 编辑器实测；请先备份 V5，整体替换 Assets/Tests 并执行 EditMode Run All。
如发生失败，请导出 Test Runner XML。不可将失败测试标记为通过。
Coverage 报告中请选择 NewAssembly 评估游戏业务代码覆盖率，不要把 Tests 程序集计入。
