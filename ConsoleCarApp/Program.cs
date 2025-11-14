using ConsoleCarApp.Domain;

IVehicle car = VehicleFactory.CreateDefaultCar();
IVehicle electricCar = VehicleFactory.CreateDefaultElectricCar();

TestDrive(car);
Console.WriteLine();
TestDrive(electricCar);

static void TestDrive(IVehicle vehicle)
{
    Console.WriteLine("=== Test drive ===");
    Console.WriteLine(vehicle);

    vehicle.Start();
    vehicle.Accelerate(30);
    vehicle.Accelerate(50);
    vehicle.Brake(20);
    vehicle.Stop();

    Console.WriteLine(vehicle);
}
