using System;

public class Printer
{
    // Method to print a string
    public void Print(string message)
    {
        Console.WriteLine("Message: " + message);
    }

    // Method to print an integer
    public void Print(int number)
    {
        Console.WriteLine("Number: " + number);
    }

    // Method to print a string multiple times
    public void Print(string message, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"{i + 1}: {message}");
        }
    }
}
