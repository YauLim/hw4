using System;

public interface IVehicle
{
    void Drive();
    void Refuel();
}

public class Car : IVehicle
{
    private string brand;
    private string model;
    private string fuelType;

    public Car(string brand, string model, string fuelType)
    {
        this.brand = brand;
        this.model = model;
        this.fuelType = fuelType;
    }

    public void Drive()
    {
        Console.WriteLine($"Вождение автомобиля {brand} {model}.");    
    }

    public void Refuel()
    {
        Console.WriteLine($"Заправка автомобиля топливом: {fuelType}.");
        
    }
}

public class Motorcycle : IVehicle
{
    private string type;
    private int engineSize;

    public Motorcycle(string type, int engineSize)
    {
        this.type = type;
        this.engineSize = engineSize;
    }

    public void Drive()
    {
        Console.WriteLine($"Езда на {type} мотоцикле с объемом двигателя {engineSize}cc.");
    }

    public void Refuel()
    {
        Console.WriteLine("Заправка мотоцикла бензином.");
    }
}

public class Truck : IVehicle
{
    private double payloadCapacity;
    private int axles;

    public Truck(double payloadCapacity, int axles)
    {
        this.payloadCapacity = payloadCapacity;
        this.axles = axles;
    }

    public void Drive()
    {
        Console.WriteLine($"Перевозка груза на {axles}-осном грузовике.");
    }

    public void Refuel()
    {
        Console.WriteLine($"Заправка грузовика дизельным топливом. Грузоподъемность: {payloadCapacity} тонн.");
    }
}

public class Bus : IVehicle
{
    private int passengerCapacity;
    private string route;

    public Bus(int passengerCapacity, string route)
    {
        this.passengerCapacity = passengerCapacity;
        this.route = route;
    }

    public void Drive()
    {
        Console.WriteLine($"Автобус маршрута №{route} начал движение. Вместимость: {passengerCapacity} пассажиров.");
    }

    public void Refuel()
    {
        Console.WriteLine("Заправка автобуса дизельным топливом");
    }
}

public abstract class VehicleFactory
{
    public abstract IVehicle CreateVehicle();
}

public class CarFactory : VehicleFactory
{
    private string brand;
    private string model;
    private string fuelType;

    public CarFactory(string brand, string model, string fuelType)
    {
        this.brand = brand;
        this.model = model;
        this.fuelType = fuelType;
    }

    public override IVehicle CreateVehicle()
    {
        return new Car(brand, model, fuelType);
    }
}

public class MotorcycleFactory : VehicleFactory
{
    private string type;
    private int engineSize;

    public MotorcycleFactory(string type, int engineSize)
    {
        this.type = type;
        this.engineSize = engineSize;
    }

    public override IVehicle CreateVehicle()
    {
        return new Motorcycle(type, engineSize);
    }
}

public class TruckFactory : VehicleFactory
{
    private double payloadCapacity;
    private int axles;

    public TruckFactory(double payloadCapacity, int axles)
    {
        this.payloadCapacity = payloadCapacity;
        this.axles = axles;
    }

    public override IVehicle CreateVehicle()
    {
        return new Truck(payloadCapacity, axles);
    }
}

public class BusFactory : VehicleFactory
{
    private int passengerCapacity;
    private string route;

    public BusFactory(int passengerCapacity, string route)
    {
        this.passengerCapacity = passengerCapacity;
        this.route = route;
    }

    public override IVehicle CreateVehicle()
    {
        return new Bus(passengerCapacity, route);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Выберите тип транспорта для создания:");
            Console.WriteLine("1: Автомобиль");
            Console.WriteLine("2: Мотоцикл");
            Console.WriteLine("3: Грузовик");
            Console.WriteLine("4: Автобус");
            Console.WriteLine("0: Выход");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();
            VehicleFactory factory = null;

            switch (choice)
            {
                case "1":
                    Console.Write("Введите марку: ");
                    string brand = Console.ReadLine();
                    Console.Write("Введите модель: ");
                    string model = Console.ReadLine();
                    Console.Write("Введите тип топлива: ");
                    string fuelType = Console.ReadLine();
                    factory = new CarFactory(brand, model, fuelType);
                    break;

                case "2":
                    Console.Write("Введите тип мотоцикла (например, Спортивный): ");
                    string type = Console.ReadLine();
                    Console.Write("Введите объем двигателя (cc): ");
                    int engineVolume = Convert.ToInt32(Console.ReadLine());
                    factory = new MotorcycleFactory(type, engineVolume);
                    break;

                case "3":
                    Console.Write("Введите грузоподъемность (в тоннах): ");
                    double loadCapacity = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Введите количество осей: ");
                    int axles = Convert.ToInt32(Console.ReadLine());
                    factory = new TruckFactory(loadCapacity, axles);
                    break;
                    
                case "4":
                    Console.Write("Введите вместимость пассажиров: ");
                    int capacity = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Введите номер маршрута: ");
                    string route = Console.ReadLine();
                    factory = new BusFactory(capacity, route);
                    break;

                case "0":
                    Console.WriteLine("Выход из программы.");
                    return;

                default:
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    break;
            }

            if (factory != null)
            {
                IVehicle vehicle = factory.CreateVehicle();
                Console.WriteLine("\n--- Транспортное средство создано ---");
                vehicle.Drive();
                vehicle.Refuel();
            }
        }
    }
}