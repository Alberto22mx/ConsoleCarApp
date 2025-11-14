namespace ConsoleCarApp.Domain
{
    public class Car : Vehicle
    {
        public int NumberOfDoors { get; }

        public Car(
            string brand,
            string model,
            string color,
            int numberOfDoors,
            IEngine engine)
            : base(brand, model, color, engine)
        {
            if (numberOfDoors <= 0) throw new ArgumentOutOfRangeException(nameof(numberOfDoors));
            NumberOfDoors = numberOfDoors;
        }

        public override void Start()
        {
            base.Start();
            Console.WriteLine($"Car {Brand} {Model} is ready to drive.");
        }
    }
}
