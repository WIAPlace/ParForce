using System;

namespace Game.AI.Perception
{
    /// <summary>Implemented by sensors that publish normalized perception observations.</summary>
    public interface IPerceptionObservationSource
    {
        event Action<PerceptionObservation> ObservationProduced;
    }
}
