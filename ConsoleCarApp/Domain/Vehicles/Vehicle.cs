
namespace ConsoleCarApp.Domain
{
    public abstract class Vehicle : IVehicle
    {
        private readonly IEngine _engine;

        public string Brand { get; }
        public string Model { get; }
        public string Color { get; }

        public double CurrentSpeed { get; protected set; }
        public bool IsRunning => _engine.IsOn;

        protected Vehicle(
            string brand,
            string model,
            string color,
            IEngine engine)
        {
            Brand = brand ?? throw new ArgumentNullException(nameof(brand));
            Model = model ?? throw new ArgumentNullException(nameof(model));
            Color = color ?? throw new ArgumentNullException(nameof(color));
            _engine = engine ?? throw new ArgumentNullException(nameof(engine));
        }

        public virtual void Start()
        {
            if (!IsRunning)
            {
                _engine.TurnOn();
                CurrentSpeed = 0;
                Console.WriteLine($"{Brand} {Model} is starting with engine: {_engine.Name}.");
            }
        }

        public virtual void Stop()
        {
            if (IsRunning)
            {
                CurrentSpeed = 0;
                _engine.TurnOff();
                Console.WriteLine($"{Brand} {Model} has stopped.");
            }
        }

        public virtual void Accelerate(double deltaSpeed)
        {
            if (!IsRunning)
            {
                Console.WriteLine("Cannot accelerate: engine is OFF.");
                return;
            }

            if (deltaSpeed <= 0)
            {
                Console.WriteLine("Delta speed must be positive.");
                return;
            }

            var maxSpeed = _engine.GetMaxSpeed();
            CurrentSpeed = Math.Min(CurrentSpeed + deltaSpeed, maxSpeed);

            Console.WriteLine($"{Brand} {Model} accelerating to {CurrentSpeed} km/h.");
        }

        public virtual void Brake(double deltaSpeed)
        {
            if (deltaSpeed <= 0)
            {
                Console.WriteLine("Delta speed must be positive.");
                return;
            }

            CurrentSpeed = Math.Max(0, CurrentSpeed - deltaSpeed);
            Console.WriteLine($"{Brand} {Model} braking to {CurrentSpeed} km/h.");
        }

        public override string ToString()
        {
            return $"{Brand} {Model} ({Color}) - Speed: {CurrentSpeed} km/h - Running: {IsRunning}";
        }
    }
}
