// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        // Create Printer object
        Printer printer = new Printer();

        // Call Print methods
        printer.Print("Hello, World!");     // Prints a string
        printer.Print(12345);               // Prints an integer
        printer.Print("Repeated Message", 3); // Prints message 3 times

        Console.ReadLine();
    }
}

