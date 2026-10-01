namespace ZENGGame.Interaction
{
    public interface IInteractable
    {
        string Prompt { get; }
        void Interact(InteractionController interactor);
    }
}
