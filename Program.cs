// See https://aka.ms/new-console-template for more information
using Encapsulation;

class Program
{
    static void Main(string[] args)
    {
        // Create account object
        BankAccount acc = new BankAccount("ACC1001", 5000);

        // Display account number
        Console.WriteLine("Account Number: " + acc.AccountNumber);

        // Deposit money
        acc.Deposit(1500);

        // Withdraw money
        acc.Withdraw(1000);

        // Print remaining balance
        Console.WriteLine("Remaining Balance: " + acc.Balance);

        Console.ReadLine();
    }
}

