namespace ConsoleCarApp.Domain
{
    public static class VehicleFactory
    {
        public static Car CreateDefaultCar()
        {
            var engine = new CombustionEngine("Standard 1.6", maxSpeed: 180);
            return new Car("Toyota", "Corolla", "Red", 4, engine);
        }

        public static ElectricCar CreateDefaultElectricCar()
        {
            return new ElectricCar("Tesla", "Model 3", "White", 4, batteryCapacityKwh: 60);
        }
    }
}
