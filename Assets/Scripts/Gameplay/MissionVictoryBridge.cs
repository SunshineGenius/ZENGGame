using UnityEngine;
using UnityEngine.SceneManagement;
using ZENGGame.Tasks;
namespace ZENGGame.Gameplay
{
    // Replace the old single-mainTask victory check; keep your existing death logic separately.
    public sealed class MissionVictoryBridge : MonoBehaviour
    {
        [SerializeField] private MissionRunController mission;
        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private GameObject gameOverPanel;
        public bool IsEnded { get; private set; }
        private void OnEnable()
        {
            if(mission == null) mission = FindFirstObjectByType<MissionRunController>();
            if(mission != null) mission.AllObjectivesCompleted += Win;
        }
        private void OnDisable()
        {
            if(mission != null) mission.AllObjectivesCompleted -= Win;
        }
        private void Start() { if(victoryPanel != null) victoryPanel.SetActive(false); }
        private void Win()
        {
            if(IsEnded || (gameOverPanel != null && gameOverPanel.activeSelf)) return;
            IsEnded = true;
            if(victoryPanel != null) victoryPanel.SetActive(true);
            Time.timeScale = 0;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        public void Retry()
        {
            Time.timeScale = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        public void ReturnToMainMenu()
        {
            Time.timeScale = 1;
            SceneManager.LoadScene("MainMenu");
        }
    }
}
