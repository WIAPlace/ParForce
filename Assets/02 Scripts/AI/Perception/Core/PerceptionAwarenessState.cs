namespace Game.AI.Perception
{
    /// <summary>Gameplay-facing awareness level derived from an AI's perception memory.</summary>
    public enum PerceptionAwarenessState
    {
        Unaware = 0,
        Suspicious = 1,
        Investigating = 2,
        Alerted = 3,
        CombatReady = 4
    }
}
