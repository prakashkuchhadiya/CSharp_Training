using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phase2Day3.Class_Folder
{
    internal class BankAccount
    {
        public int accountNumber;
        public double balance;

        public void Deposit(double amount)
        {
            Console.WriteLine("Enter the amount to deposit:");
            amount = Convert.ToDouble(Console.ReadLine());
            balance += amount;
            Console.WriteLine($"Amount deposited: {amount}. New balance: {balance}");
        }

        public void Withdraw(double amount)
        {
            Console.WriteLine("Enter the amount to withdraw:");
            amount = Convert.ToDouble(Console.ReadLine());
            if (amount > balance)
            {
                Console.WriteLine("Insufficient funds. Withdrawal failed.");
            }
            else
            {
                balance -= amount;
                Console.WriteLine($"Amount withdrawn: {amount}. New balance: {balance}");
            }
        }
    }
}
