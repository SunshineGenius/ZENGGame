
using UnityEngine;
using UnityEngine.SceneManagement;
using ZENGGame.Character;
using ZENGGame.Tasks;

namespace ZENGGame.Gameplay
{
    public sealed class GameFlowController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private Creature player;

        [SerializeField]
        private MissionRunController missionRun;

        [Header("Result Panels")]
        [SerializeField]
        private GameObject victoryPanel;

        [SerializeField]
        private GameObject gameOverPanel;

        [Header("Scenes")]
        [SerializeField]
        private string mainMenuScene = "MainMenu";

        public bool IsEnded { get; private set; }

        private void Awake()
        {
            Time.timeScale = 1f;
            IsEnded = false;

            if (missionRun == null)
            {
                missionRun =
                    FindAnyObjectByType<MissionRunController>();
            }

            if (victoryPanel != null)
                victoryPanel.SetActive(false);

            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);
        }

        private void OnEnable()
        {
            if (missionRun == null)
            {
                missionRun =
                    FindAnyObjectByType<MissionRunController>();
            }

            if (missionRun != null)
            {
                missionRun.AllObjectivesCompleted
                    += OnAllObjectivesCompleted;
            }
        }

        private void Start()
        {
            if (missionRun == null)
            {
                Debug.LogError(
                    "GameFlowController: " +
                    "MissionRunController is missing.",
                    this);

                return;
            }

            Debug.Log(
                "GameFlowController: " +
                "Multi-objective mission system ready.",
                this);

            // Handle objectives that may already
            // have been completed before Start().
            CheckMissionCompletion();
        }

        private void Update()
        {
            if (IsEnded)
                return;

            // Player death takes priority over victory.
            if (player != null && !player.IsAlive)
            {
                ShowGameOver();
                return;
            }

            // Safety check in addition to the event.
            CheckMissionCompletion();
        }

        private void OnAllObjectivesCompleted()
        {
            CheckMissionCompletion();
        }

        private void CheckMissionCompletion()
        {
            if (IsEnded || missionRun == null)
                return;

            if (!missionRun.AllCompleted)
                return;

            if (player == null || !player.IsAlive)
            {
                if (player != null && !player.IsAlive)
                    ShowGameOver();

                return;
            }

            ShowVictory();
        }

        private void ShowVictory()
        {
            if (IsEnded)
                return;

            IsEnded = true;

            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            if (victoryPanel != null)
                victoryPanel.SetActive(true);

            Time.timeScale = 0f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Debug.Log(
                "GAME RESULT: VICTORY. " +
                "All mission objectives completed.",
                this);
        }

        private void ShowGameOver()
        {
            if (IsEnded)
                return;

            IsEnded = true;

            if (victoryPanel != null)
                victoryPanel.SetActive(false);

            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            Time.timeScale = 0f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Debug.Log(
                "GAME RESULT: GAME OVER.",
                this);
        }

        public void Retry()
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(mainMenuScene);
        }

        private void OnDisable()
        {
            if (missionRun != null)
            {
                missionRun.AllObjectivesCompleted
                    -= OnAllObjectivesCompleted;
            }
        }
    }
}
