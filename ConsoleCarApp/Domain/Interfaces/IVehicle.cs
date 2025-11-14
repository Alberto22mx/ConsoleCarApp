namespace ConsoleCarApp.Domain
{
    public interface IVehicle
    {
        string Brand { get; }
        string Model { get; }
        string Color { get; }

        double CurrentSpeed { get; }
        bool IsRunning { get; }

        void Start();
        void Stop();
        void Accelerate(double deltaSpeed);
        void Brake(double deltaSpeed);
    }
}
