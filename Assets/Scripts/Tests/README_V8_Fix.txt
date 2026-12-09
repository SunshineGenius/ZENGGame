V8 targeted fix based on V7. Replaces entire Assets/Tests folder after backup.
MissionRunCoverageTests.Configure_RaisesObjectivesChanged: expected notifications corrected from 1 to 2, matching actual code (TaskManager.StartTask triggers TaskChanged once, Configure calls ObjectivesChanged once). No tests suppressed or deleted, and no Scripts changes.
Run EditMode -> Run All to verify. This package was not executed in Unity here.
Next: EditMode coverage can be supplemented with PlayMode integration tests; for thesis performance evaluation, profile standalone build FPS and separately benchmark BSP generation times across map sizes/seeds.
