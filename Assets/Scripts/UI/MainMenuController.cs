using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZENGGame.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string gameplaySceneName = "SampleScene";
        private void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        public void StartGame()
        {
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
    }
}
