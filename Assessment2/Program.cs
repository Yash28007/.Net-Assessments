using System;

namespace OOPAssessment
{
    // Base Class
    class BankAccount
    {
        protected int AccountNumber;
        protected string AccountHolder;
        protected double Balance;

        public BankAccount(int accNo, string name, double balance)
        {
            AccountNumber = accNo;
            AccountHolder = name;
            Balance = balance;
        }

        public virtual void Deposit(double amount)
        {
            Balance += amount;
            Console.WriteLine($"Amount Deposited: {amount}");
        }

        public virtual void Withdraw(double amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"Amount Withdrawn: {amount}");
            }
            else
            {
                Console.WriteLine("Insufficient Balance");
            }
        }

        public void DisplayDetails()
        {
            Console.WriteLine("\n--- Account Details ---");
            Console.WriteLine($"Account Number : {AccountNumber}");
            Console.WriteLine($"Account Holder : {AccountHolder}");
            Console.WriteLine($"Balance        : {Balance}");
        }
    }

    // Derived Class (Inheritance)
    class SavingsAccount : BankAccount
    {
        public SavingsAccount(int accNo, string name, double balance)
            : base(accNo, name, balance)
        {
        }

        // Polymorphism (Method Overriding)
        public override void Withdraw(double amount)
        {
            if (Balance - amount >= 500)
            {
                Balance -= amount;
                Console.WriteLine($"Amount Withdrawn: {amount}");
            }
            else
            {
                Console.WriteLine("Minimum balance of 500 must be maintained");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bank Account Management System\n");

            Console.Write("Enter Account Number: ");
            int accNo = int.Parse(Console.ReadLine());

            Console.Write("Enter Account Holder Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Initial Balance: ");
            double balance = double.Parse(Console.ReadLine());

            SavingsAccount account = new SavingsAccount(accNo, name, balance);

            Console.Write("\nEnter Deposit Amount: ");
            double depositAmount = double.Parse(Console.ReadLine());
            account.Deposit(depositAmount);

            Console.Write("Enter Withdrawal Amount: ");
            double withdrawAmount = double.Parse(Console.ReadLine());
            account.Withdraw(withdrawAmount);

            account.DisplayDetails();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
