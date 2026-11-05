using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ZENGGame.GameSetup;

namespace ZENGGame.UI
{
    /// <summary>
    /// Phase 3: configure a run before loading SampleScene.
    /// Keep this component on an always-active object, NOT GameSetupPanel.
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        [Header("Scenes")]
        [SerializeField] private string gameplaySceneName = "SampleScene";

        [Header("Panels")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject gameSetupPanel;

        [Header("Selection Text (Optional)")]
        [SerializeField] private TMP_Text selectedDifficultyText;
        [SerializeField] private TMP_Text selectedMissionText;
        [SerializeField] private TMP_Text setupSummaryText;

        [Header("Selection Buttons (Optional Highlight)")]
        [SerializeField] private Button easyButton;
        [SerializeField] private Button normalButton;
        [SerializeField] private Button hardButton;
        [SerializeField] private Button crystalButton;
        [SerializeField] private Button eliminationButton;
        [SerializeField] private Button expeditionButton;

        [Header("Difficulty Assets (Optional; used for preview)")]
        [SerializeField] private DifficultyDefinition easy;
        [SerializeField] private DifficultyDefinition normal;
        [SerializeField] private DifficultyDefinition hard;

        private DifficultyLevel selectedDifficulty = DifficultyLevel.Normal;
        private MissionMode selectedMission = MissionMode.CrystalCollection;

        private void Awake()
        {
            // New game uses the defaults shown in the selection UI.
            selectedDifficulty = DifficultyLevel.Normal;
            selectedMission = MissionMode.CrystalCollection;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SetSetupVisible(false);
            RefreshSelection();
        }

        // Existing Start button can keep calling StartGame().
        public void StartGame()
        {
            OpenGameSetup();
        }

        public void OpenGameSetup()
        {
            SetSetupVisible(true);
            RefreshSelection();
        }

        public void BackToMainMenu()
        {
            SetSetupVisible(false);
        }

        public void SelectEasy() { selectedDifficulty = DifficultyLevel.Easy; RefreshSelection(); }
        public void SelectNormal() { selectedDifficulty = DifficultyLevel.Normal; RefreshSelection(); }
        public void SelectHard() { selectedDifficulty = DifficultyLevel.Hard; RefreshSelection(); }

        public void SelectCrystalMission() { selectedMission = MissionMode.CrystalCollection; RefreshSelection(); }
        public void SelectEliminationMission() { selectedMission = MissionMode.EnemyElimination; RefreshSelection(); }
        public void SelectExpeditionMission() { selectedMission = MissionMode.DungeonExpedition; RefreshSelection(); }

        public void StartAdventure()
        {
            GameSessionConfig.Select(selectedDifficulty, selectedMission);
            Debug.Log($"[PHASE3 MENU] difficulty={selectedDifficulty}, mission={selectedMission}", this);
            Time.timeScale = 1f;
            SceneManager.LoadScene(gameplaySceneName);
        }

        public void QuitGame()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void SetSetupVisible(bool show)
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(!show);
            if (gameSetupPanel != null) gameSetupPanel.SetActive(show);
            if (mainMenuPanel == null && gameSetupPanel == null)
                Debug.LogWarning("MainMenuController: Assign Main Menu Panel and Game Setup Panel.", this);
        }

        private DifficultyDefinition GetDifficulty()
        {
            switch (selectedDifficulty)
            {
                case DifficultyLevel.Easy: return easy;
                case DifficultyLevel.Hard: return hard;
                default: return normal;
            }
        }

        private void RefreshSelection()
        {
            if (selectedDifficultyText != null)
                selectedDifficultyText.text = "DIFFICULTY: " + selectedDifficulty.ToString().ToUpperInvariant();
            if (selectedMissionText != null)
                selectedMissionText.text = "MISSION: " + GetMissionTitle();

            DifficultyDefinition data = GetDifficulty();
            if (setupSummaryText != null)
            {
                if (data == null)
                {
                    setupSummaryText.text = "Assign difficulty assets to preview map and objectives.";
                }
                else
                {
                    setupSummaryText.text =
                        $"Map: {data.mapWidth} x {data.mapHeight}   |   Enemies: {data.enemyCount}\n" +
                        "Objectives: " + GetMissionObjectives(data);
                }
            }

            Mark(easyButton, selectedDifficulty == DifficultyLevel.Easy);
            Mark(normalButton, selectedDifficulty == DifficultyLevel.Normal);
            Mark(hardButton, selectedDifficulty == DifficultyLevel.Hard);
            Mark(crystalButton, selectedMission == MissionMode.CrystalCollection);
            Mark(eliminationButton, selectedMission == MissionMode.EnemyElimination);
            Mark(expeditionButton, selectedMission == MissionMode.DungeonExpedition);
        }

        private string GetMissionTitle()
        {
            switch (selectedMission)
            {
                case MissionMode.EnemyElimination: return "ENEMY ELIMINATION";
                case MissionMode.DungeonExpedition: return "DUNGEON EXPEDITION";
                default: return "CRYSTAL COLLECTION";
            }
        }

        private string GetMissionObjectives(DifficultyDefinition d)
        {
            switch (selectedMission)
            {
                case MissionMode.EnemyElimination:
                    return $"Defeat {d.eliminationGoal} enemies";
                case MissionMode.DungeonExpedition:
                    string objectives = $"Collect {d.expeditionCrystalGoal} crystals";
                    if (d.level != DifficultyLevel.Easy)
                        objectives += $" + Defeat {d.expeditionEliminationGoal} enemies";
                    if (d.expeditionRequiresAltar)
                        objectives += " + Activate altar";
                    return objectives;
                default:
                    return $"Collect {d.crystalGoal} crystals";
            }
        }

        private static void Mark(Button button, bool selected)
        {
            if (button == null) return;
            // UI highlight only. Does not change Button's transition / click handlers.
            var colors = button.colors;
            colors.normalColor = selected
                ? new Color(0.43f, 0.68f, 0.95f, 1f)
                : Color.white;
            colors.selectedColor = colors.normalColor;
            button.colors = colors;
        }
    }
}
