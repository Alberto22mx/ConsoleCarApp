namespace ConsoleCarApp.Domain
{
    public interface IEngine
    {
        string Name { get; }
        bool IsOn { get; }

        void TurnOn();
        void TurnOff();
        double GetMaxSpeed();
    }
}
