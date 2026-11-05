using TMPro;
using UnityEngine;
using ZENGGame.Tasks;
namespace ZENGGame.Gameplay
{
    public sealed class MissionObjectiveHUD : MonoBehaviour
    {
        [SerializeField] private MissionRunController mission;
        [SerializeField] private TMP_Text objectiveText;
        private void OnEnable()
        {
            if(mission == null) mission = FindFirstObjectByType<MissionRunController>();
            if(mission != null) mission.ObjectivesChanged += Refresh;
            Refresh();
        }
        private void OnDisable()
        {
            if(mission != null) mission.ObjectivesChanged -= Refresh;
        }
        private void Start() { Refresh(); }
        private void Refresh()
        {
            if(objectiveText != null)
                objectiveText.text = mission != null ? mission.GetObjectivesText() : "No mission";
        }
    }
}
