V5 COVERAGE EXPANSION (in addition to all V4 tests)
=================================================
1) PerceptionAndDetectionCoverageTests.cs: target ranges, FOV, null detection, line of sight without obstacles.
2) PatrolAndNavigationCoverageTests.cs: patrol cycle, empty paths, unbaked NavMesh behavior.
3) GameFlowAndMovementCoverageTests.cs: win/loss UI, terminal state idempotence, movement speed clamping.

Install: back up Assets/Tests, replace it with this entire Tests folder. Do not modify Assets/Scripts.
Run EditMode / Run All, export XML for any failures; then regenerate coverage filtered to NewAssembly.
All added cases were statically checked against the provided Scripts(1).zip. Unity execution has NOT been performed here.
Expected coverage gain depends on Unity instrumentation; 70-80% is NOT guaranteed. Additional PlayMode integration tests will be necessary to cover runtime-only behavior.

These tests use reflection on internal fields for controlled Unity test setup. Do not use these to claim functional equivalence with full gameplay testing.
