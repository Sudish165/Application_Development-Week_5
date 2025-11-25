using System;

public class Teacher
{
    // Property
    public string Name { get; set; }

    // Virtual method (can be overridden)
    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // Method that cannot be overridden (sealed)
    public void SalaryInfo()
    {
        Console.WriteLine("Salary is provided monthly.");
    }
}
