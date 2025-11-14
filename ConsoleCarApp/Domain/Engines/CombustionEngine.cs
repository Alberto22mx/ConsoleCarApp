namespace ConsoleCarApp.Domain
{
    public class CombustionEngine : IEngine
    {
        public string Name { get; }
        public bool IsOn { get; private set; }
        public double MaxSpeed { get; }

        public CombustionEngine(string name, double maxSpeed)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            if (maxSpeed <= 0) throw new ArgumentOutOfRangeException(nameof(maxSpeed));
            MaxSpeed = maxSpeed;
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
