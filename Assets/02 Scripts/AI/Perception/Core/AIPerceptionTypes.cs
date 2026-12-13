namespace Game.AI.Perception
{
    public enum PerceptionPriority
    {
        Critical = 0,
        High = 1,
        Normal = 2,
        Low = 3
    }

    public enum PerceptionType
    {
        Unknown = 0,
        Sight = 1,
        Hearing = 2,
        Smell = 3,
        Proximity = 4,
        Damage = 5,
        Custom = 100
    }
}
