Expanded NUnit Edit Mode test suite for the user's Unity3D RPG thesis
====================================================================

INSTALL
1. BACK UP the existing Assets/Tests folder.
2. Replace Assets/Tests with this Tests folder (keep the Scripts folder unchanged).
3. Open Unity > Window > General > Test Runner > EditMode > Run All.
4. If the test assembly has a missing assembly reference, check Tests.asmdef:
   it deliberately preserves the original runtime reference "NewAssembly".
   The supplied Scripts archive did not include the project's runtime .asmdef,
   so that reference must be checked in the actual Unity project.
5. Open Window > Analysis > Code Coverage (with the package installed),
   collect results from the tests, and export the real report.

CONTENTS
- CoreUnitTests.cs : 6 ORIGINAL tests, preserved without edits.
- HealthComponentTests.cs : health configuration, damage, death, healing, events.
- StaminaComponentTests.cs : consumption, recovery, limits, exact thresholds.
- EnemyStateMachineTests.cs : lifecycle, empty/null transitions, repeat transition.
- InventoryComponentTests.cs : stacks, capacity, atomic failure, remove, events.
- TaskManagerTests.cs : task start, progress, completion, event notifications.
- MapDataAndValidationTests.cs : grid bounds, rooms, graph, BFS connectivity.
- MapSettingsAndGenerationTests.cs : validation, deterministic BSP generation,
  map topology and room constraints across multiple sizes and random seeds.
- GameConfigAndDataTests.cs : selected config, damage info, task/slot data.

IMPORTANT LIMITATIONS
- These are EditMode tests built from the provided source files. They have not
  been compiled or run inside Unity in this environment. The number of pass/fail
  tests and line/branch coverage are therefore UNKNOWN until the user runs them.
- The source HealthComponent.TakeDamage currently makes all nonfatal damage
  at least 1, even for rawDamage=0. A test explicitly characterizes this
  existing behavior; this is not a claim that the behavior is ideal.
- The existing EnemyStateMachine.ChangeState allows a transition to the same
  state and will call Exit/Enter. A test characterizes this behavior.
- Map-size and seed tests confirm output constraints, NOT algorithm timing.
  Profiling and benchmark charts should be collected separately.
- This archive preserves the original assembly definition. If the runtime
  asmdef is named something other than NewAssembly, change its reference
  to the assembly containing ZENGGame code.
- Code coverage does not equal pass rate and must not be fabricated.

TEST COUNT
131 NUnit test cases estimated by counting 6 existing and 125 new
individual test case executions (including each [TestCase] row).
Count is static; actual Test Runner discovery must be checked in Unity.
