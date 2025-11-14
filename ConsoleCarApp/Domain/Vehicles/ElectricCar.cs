namespace ConsoleCarApp.Domain
{
    public class ElectricCar : Car
    {
        public int BatteryCapacityKwh { get; }

        public ElectricCar(
            string brand,
            string model,
            string color,
            int numberOfDoors,
            int batteryCapacityKwh)
            : base(
                brand,
                model,
                color,
                numberOfDoors,
                new ElectricEngine($"{brand} {model} Electric Engine", maxSpeed: 180, batteryCapacityKwh))
        {
            BatteryCapacityKwh = batteryCapacityKwh;
        }

        public override void Start()
        {
            Console.WriteLine("Checking battery status...");
            base.Start();
        }

        public override void Accelerate(double deltaSpeed)
        {
            Console.WriteLine("Smooth acceleration (electric).");
            base.Accelerate(deltaSpeed);
        }
    }
}
