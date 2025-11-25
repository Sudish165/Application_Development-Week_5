// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        // Nepali Teacher object
        NepaliTeacher nepTeacher = new NepaliTeacher();
        nepTeacher.Name = "Mr. Sharma";

        Console.WriteLine("Nepali Teacher:");
        nepTeacher.Teaching();      // overridden method
        nepTeacher.SalaryInfo();    // non-overridable
        Console.WriteLine();

        // English Teacher object
        EnglishTeacher engTeacher = new EnglishTeacher();
        engTeacher.Name = "Mrs. Taylor";

        Console.WriteLine("English Teacher:");
        engTeacher.Teaching();      // uses base class method
        engTeacher.SalaryInfo();    // non-overridable

        Console.ReadLine();
    }
}

