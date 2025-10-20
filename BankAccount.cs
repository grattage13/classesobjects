using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPRAKTIK
{
    public class BankAccount
    {
        private string owner;
        private double balance;

        public string Owner
        {
            get { return owner; }
            set { owner = value; }
        }

        public double Balance
        {
            get { return balance; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Баланс не может быть отрицательным");
                }
                else
                {
                    balance = value;
                }
            }
        }

        public BankAccount(string accountOwner, double initialBalance)
        {
            Owner = accountOwner;
            Balance = initialBalance;
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"{Owner}, баланс: {Balance}.");
            }
            else
            {
                Console.WriteLine("Сумма пополнения должна быть положительной!");
            }
        }

        public void Withdraw(double amount)
        {
            if (amount > 0)
            {
                if (amount <= Balance)
                {
                    Balance -= amount;
                    Console.WriteLine($"{Owner}, баланс: {Balance}.");
                }
                else
                {
                    Console.WriteLine("Недостаточно средств");
                }
            }
            else
            {
                Console.WriteLine("Сумма не может быть отрицательной");
            }
        }
    }
}