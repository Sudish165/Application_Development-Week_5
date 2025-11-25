// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        // Create Car object
        Car car = new Car("Toyota", 120, 5);
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        // Create Motorcycle object
        Motorcycle bike = new Motorcycle("Honda", 90, true);
        bike.Start();
        bike.DisplayInfo();
        bike.Stop();

        Console.ReadLine();
    }
}
