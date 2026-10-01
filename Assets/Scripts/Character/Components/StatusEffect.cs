namespace ZENGGame.Character.Components
{
    public abstract class StatusEffect
    {
        public float Duration { get; protected set; }

        public float ElapsedTime { get; private set; }

        public bool IsFinished => ElapsedTime >= Duration;

        public virtual void OnApply()
        {
        }

        public virtual void Tick(float deltaTime)
        {
            ElapsedTime += deltaTime;
        }

        public virtual void OnRemove()
        {
        }
    }
}