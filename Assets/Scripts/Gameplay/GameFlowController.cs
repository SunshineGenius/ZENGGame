
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using ZENGGame.Character;
using ZENGGame.Tasks;

namespace ZENGGame.Gameplay
{
    public sealed class GameFlowController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Creature player;
        [SerializeField] private TaskManager taskManager;
        [SerializeField] private TaskDefinition mainTask;
        [SerializeField] private TMP_Text objectiveText;

        [Header("Result Panels")]
        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private GameObject gameOverPanel;

        [Header("Scenes")]
        [SerializeField] private string mainMenuScene = "MainMenu";

        public bool IsEnded { get; private set; }

        private void Awake()
        {
            Time.timeScale = 1f;

            if (taskManager == null)
                taskManager = FindFirstObjectByType<TaskManager>();

            if (victoryPanel != null)
                victoryPanel.SetActive(false);

            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);
        }

        private void Start()
        {
            if (taskManager != null && mainTask != null)
            {
                taskManager.StartTask(mainTask);
                RefreshObjective();
            }
            else
            {
                Debug.LogWarning(
                    "GameFlowController: Task references missing.",
                    this);
            }
        }

        private void OnEnable()
        {
            if (taskManager == null)
                taskManager = FindFirstObjectByType<TaskManager>();

            if (taskManager != null)
                taskManager.TaskChanged += OnTaskChanged;
        }

        private void OnDisable()
        {
            if (taskManager != null)
                taskManager.TaskChanged -= OnTaskChanged;
        }

        private void Update()
        {
            if (IsEnded || player == null)
                return;

            if (!player.IsAlive)
                ShowGameOver();
        }

        private void OnTaskChanged(TaskProgress progress)
        {
            if (progress == null || mainTask == null)
                return;

            if (progress.definition != mainTask)
                return;

            RefreshObjective();

            if (progress.IsCompleted && !IsEnded)
                ShowVictory();
        }

        private void RefreshObjective()
        {
            if (objectiveText == null || mainTask == null)
                return;

            int current = 0;

            if (taskManager != null)
            {
                foreach (TaskProgress progress
                         in taskManager.ActiveTasks)
                {
                    if (progress.definition == mainTask)
                    {
                        current = progress.currentAmount;
                        break;
                    }
                }
            }

            objectiveText.text =
                $"{mainTask.title}: " +
                $"{current}/{mainTask.requiredAmount}";
        }

        private void ShowVictory()
        {
            IsEnded = true;

            if (victoryPanel != null)
                victoryPanel.SetActive(true);

            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Debug.Log("GAME RESULT: VICTORY");
        }

        private void ShowGameOver()
        {
            IsEnded = true;

            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Debug.Log("GAME RESULT: GAME OVER");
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
    }
}
