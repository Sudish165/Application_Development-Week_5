// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        // Create store
        ElectronicsStore store = new ElectronicsStore();

        // Create devices
        Laptop laptop = new Laptop("Dell", 85000);
        Smartphone phone = new Smartphone("Samsung", 45000);

        // Add devices to store
        store.AddDevice(laptop);
        store.AddDevice(phone);

        // Show all device details
        store.ShowAllDeviceDetails();

        Console.ReadLine();
    }
}
