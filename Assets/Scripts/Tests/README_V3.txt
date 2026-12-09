V3 TEST SUITE — 2026-12-07

Installation:
1. BACK UP Assets/Tests.
2. Replace the whole Assets/Tests folder with this Tests folder (not Assets/Scripts).
3. Open Unity, let scripts compile, run EditMode tests.
4. If any tests fail, export Test Runner XML with failure messages and stack traces. A screenshot with counts alone cannot identify the exact failing asserts.
5. Run EditMode + any verified PlayMode tests with Code Coverage enabled.
6. In coverage report, focus on NewAssembly, not the overall percentage, because the latter includes Tests and Editor code.

Changes from V2:
- CombatComponentCoverageTests.cs and EnemyAIControllerCoverageTests.cs: explicitly invoke private Awake in EditMode setup. This addresses a plausible cause of failures, but requires Unity validation.
- EquipmentComponentTests.cs: tests real inventory/equipment interactions and event rules.
- StatusEffectComponentTests.cs: checks effect application, time progression and expiration.
- All other V2 tests are retained.

NOTES:
- No Unity Editor execution is possible in the preparation environment, so passing status and 70%/80% code coverage are NOT claimed.
- Do not exclude production modules solely to artificially inflate coverage. Target 70%+ only through meaningful tests, mostly additional PlayMode coverage and isolated modules.
- The production code is not modified.
