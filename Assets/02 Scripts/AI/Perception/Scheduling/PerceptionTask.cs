namespace Game.AI.Perception
{
    /// <summary>
    /// Runtime scheduling record for one registered sensor.
    /// </summary>
    internal sealed class PerceptionTask
    {
        public IAIPerceptionSensor Sensor { get; }
        public double NextExecutionTime { get; set; }
        public long RegistrationOrder { get; }

        public PerceptionTask(IAIPerceptionSensor sensor, double firstExecutionTime, long registrationOrder)
        {
            Sensor = sensor;
            NextExecutionTime = firstExecutionTime;
            RegistrationOrder = registrationOrder;
        }
    }
}
