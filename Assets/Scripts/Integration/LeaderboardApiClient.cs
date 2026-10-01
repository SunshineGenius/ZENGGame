using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace ZENGGame.Integration
{
    public sealed class LeaderboardApiClient : MonoBehaviour
    {
        [Serializable]
        private sealed class ScoreRequest
        {
            public string playerName;
            public int score;
        }

        [SerializeField] private string endpoint = "https://example.com/api/scores";

        public void SubmitScore(string playerName, int score)
        {
            StartCoroutine(SubmitRoutine(playerName, score));
        }

        private IEnumerator SubmitRoutine(string playerName, int score)
        {
            ScoreRequest payload = new ScoreRequest { playerName = playerName, score = score };
            byte[] body = Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload));
            using (UnityWebRequest request = new UnityWebRequest(endpoint, UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(body);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                    Debug.Log("Score submitted: " + request.downloadHandler.text);
                else
                    Debug.LogWarning("Score API failed: " + request.error);
            }
        }
    }
}
