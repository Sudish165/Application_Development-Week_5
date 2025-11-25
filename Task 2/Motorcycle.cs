using System;

public class Motorcycle : Vehicle
{
    // Unique field
    public bool HasCarrier { get; set; }

    // Constructor
    public Motorcycle(string brand, double speed, bool hasCarrier)
    {
        Brand = brand;
        Speed = speed;
        HasCarrier = hasCarrier;
    }

    // Override DisplayInfo
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Has Carrier: {HasCarrier}");
    }
}
