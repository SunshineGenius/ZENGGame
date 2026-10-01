using System;
using System.IO;
using UnityEngine;
using ZENGGame.Character;

namespace ZENGGame.Save
{
    public sealed class SaveSystem : MonoBehaviour
    {
        [SerializeField] private Creature player;
        [SerializeField] private string fileName = "savegame.json";

        public string SavePath { get { return Path.Combine(Application.persistentDataPath, fileName); } }

        public void SaveGame()
        {
            if (player == null) return;
            SaveData data = new SaveData
            {
                playerPosition = player.transform.position,
                playerHealth = player.Health.CurrentHealth,
                savedAtUtc = DateTime.UtcNow.ToString("O")
            };
            File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
            Debug.Log("Game saved to: " + SavePath);
        }

        public void LoadGame()
        {
            if (player == null || !File.Exists(SavePath)) return;
            SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;
            player.transform.position = data.playerPosition;
            if (controller != null) controller.enabled = true;
            player.Health.Restore(data.playerHealth);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F5)) SaveGame();
            if (Input.GetKeyDown(KeyCode.F9)) LoadGame();
        }
    }
}
