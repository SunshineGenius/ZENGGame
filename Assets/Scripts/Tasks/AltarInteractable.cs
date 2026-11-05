using UnityEngine;
using ZENGGame.Interaction;
namespace ZENGGame.Tasks
{
    public sealed class AltarInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string altarTaskId = "activate_altar";
        private bool activated;
        public string Prompt => activated ? "Activated" : "Activate altar";
        public void Interact(InteractionController interactor)
        {
            if(activated) return;
            activated = true;
            var manager = FindFirstObjectByType<TaskManager>();
            if(manager != null) manager.AddProgress(altarTaskId,1);
            Debug.Log("Altar activated",this);
        }
    }
}
