using System;
using System.Collections.Generic;

public class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine("Device added to store.");
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
        Console.WriteLine("Device removed from store.");
    }

    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("\n--- Device Details ---");

        foreach (var device in devices)
        {
            device.ShowInfo();

            // Downcasting
            if (device is Laptop l)
            {
                Console.Write("  → Extra: ");
                l.TurnOnBattery();
            }
            else if (device is Smartphone s)
            {
                Console.Write("  → Extra: ");
                s.EnableCamera();
            }

            Console.WriteLine();
        }
    }
}
