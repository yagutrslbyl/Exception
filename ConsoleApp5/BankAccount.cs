using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class BankAccount
    {
        public int Id { get; set; }
        public string Owner { get; set; }
        public decimal Balance { get; private set; }
        public BankAccount(string owner, decimal balance)
        {
            Owner = owner;
            Balance = balance;
        }
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new InvalidDepositException("Deposit amount must be positive.");
            }
            else
            {
                Balance += amount;
                Console.WriteLine("uğurlu depozit");
                Console.WriteLine(Balance);
            }
        }
        public decimal Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new InvalidWithdrawException("Amount must be positive");
            }
            if (amount > Balance)
            {
                throw new InsufficientFundsException("Insufficient balance!");
            }
            Balance = Balance - amount;
            Console.WriteLine("uğurlu deposit və withdraw");
            return Balance;
        }
        public void ShowBalance()
        {
            if (Balance == null || Balance == ' ')
            {
                throw new InvalidOwnerException("No balance");
            }
            else
            {
                Console.WriteLine($"Balance: {Balance}");
               
            }
        }

    }
}
