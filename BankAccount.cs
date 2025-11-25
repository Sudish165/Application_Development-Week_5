using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    public class BankAccount
    {
        // Private fields
        private string accountNumber;
        private double balance;

        // Public property (read-only)
        public string AccountNumber
        {
            get { return accountNumber; }
        }

        // Public property with private set
        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value > 0)
                {
                    balance = value;
                }
                else
                {
                    Console.WriteLine("Balance cannot be zero or negative!");
                }
            }
        }

        // Constructor
        public BankAccount(string accNum, double openingBalance)
        {
            accountNumber = accNum;
            Balance = openingBalance;   // uses the property to validate
        }

        // Deposit Method
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Successfully deposited: {amount}");
            }
            else
            {
                Console.WriteLine("Deposit amount must be greater than 0.");
            }
        }

        // Withdraw Method
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdraw amount must be greater than 0.");
            }
            else if (amount > balance)
            {
                Console.WriteLine("Insufficient balance!");
            }
            else
            {
                balance -= amount;
                Console.WriteLine($"Successfully withdrawn: {amount}");
            }
        }
    }

}
