namespace ConsoleCarApp.Domain
{
    public class ElectricEngine : IEngine
    {
        public string Name { get; }
        public bool IsOn { get; private set; }
        public double MaxSpeed { get; }
        public int BatteryCapacityKwh { get; }

        public ElectricEngine(string name, double maxSpeed, int batteryCapacityKwh)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            if (maxSpeed <= 0) throw new ArgumentOutOfRangeException(nameof(maxSpeed));
            if (batteryCapacityKwh <= 0) throw new ArgumentOutOfRangeException(nameof(batteryCapacityKwh));

            MaxSpeed = maxSpeed;
            BatteryCapacityKwh = batteryCapacityKwh;
        }

        public void TurnOn()
        {
            IsOn = true;
        }

        public void TurnOff()
        {
            IsOn = false;
        }

        public double GetMaxSpeed()
        {
            return MaxSpeed;
        }
    }
}
