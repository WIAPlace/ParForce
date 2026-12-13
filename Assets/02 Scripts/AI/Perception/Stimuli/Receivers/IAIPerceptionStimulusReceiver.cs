using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Receiver for event-driven stimuli; it is not polled by PerceptionScheduler.</summary>
    public interface IAIPerceptionStimulusReceiver
    {
        Transform ReceiverTransform { get; }
        bool IsReceiverActive { get; }
        void Initialize(AIPerceptionController owner);
        void ReceiveStimulus(AIStimulus stimulus);
        void Shutdown();
    }
}
