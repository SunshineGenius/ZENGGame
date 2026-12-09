V7 integrated test pack based on V6. Replace Assets/Tests entirely after backing up the current passing project.
IMPORTANT: Untested in Unity; this package does NOT certify 70% game code coverage. Include NewAssembly only in meaningful game-code coverage comparisons, not Tests or Assembly-CSharp-Editor.
One existing V6 test failed in the provided screenshot; obtain Export Results XML to identify it precisely. The V6 test has deliberately not been disabled or removed.
New: EnemyConcreteStateBehaviorTests.cs, WorldSpawnSafetyCoverageTests.cs, UIAndInteractionCoverageTests.cs. New tests exercise actual behavior and assertions, not artificial coverage padding.
Run EditMode -> Run All; export results, then regenerate coverage. PlayMode scene-dependent tests remain necessary for full 70% NewAssembly target.
