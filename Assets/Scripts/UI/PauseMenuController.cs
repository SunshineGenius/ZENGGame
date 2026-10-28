
using UnityEngine;
using UnityEngine.SceneManagement;
using ZENGGame.Gameplay;

namespace ZENGGame.UI
{
    public sealed class PauseMenuController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField]
        private GameObject pausePanel;

        [SerializeField]
        private GameFlowController gameFlow;

        [Header("Scene Settings")]
        [SerializeField]
        private string mainMenuSceneName = "MainMenu";

        private bool isPaused;

        private void Awake()
        {
            if (gameFlow == null)
                gameFlow = GetComponent<GameFlowController>();
        }

        private void Start()
        {
            Time.timeScale = 1f;
            isPaused = false;

            if (pausePanel != null)
                pausePanel.SetActive(false);
        }

        private void Update()
        {
            // Do not open the pause menu after game end.
            if (gameFlow != null && gameFlow.IsEnded)
                return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (isPaused)
                    ResumeGame();
                else
                    PauseGame();
            }
        }

        public void PauseGame()
        {
            if (isPaused)
                return;

            if (gameFlow != null && gameFlow.IsEnded)
                return;

            isPaused = true;
            Time.timeScale = 0f;

            if (pausePanel != null)
                pausePanel.SetActive(true);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void ResumeGame()
        {
            if (gameFlow != null && gameFlow.IsEnded)
                return;

            isPaused = false;
            Time.timeScale = 1f;

            if (pausePanel != null)
                pausePanel.SetActive(false);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;

            Scene currentScene =
                SceneManager.GetActiveScene();

            SceneManager.LoadScene(currentScene.name);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }

        private void OnDestroy()
        {
            if (isPaused)
                Time.timeScale = 1f;
        }
    }
}
