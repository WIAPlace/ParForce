namespace Game.AI.Perception
{
    /// <summary>
    /// Contract used by the perception controller and central scheduler.
    /// Implementations are expected to be Unity components.
    /// </summary>
    public interface IAIPerceptionSensor
    {
        AIPerceptionController Owner { get; }
        bool IsInitialized { get; }
        bool IsEnabled { get; }
        float UpdateInterval { get; }
        PerceptionPriority Priority { get; }

        void Initialize(AIPerceptionController owner);
        void PerformDetection();
        void Shutdown();
    }
}
