using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trader.Business.Accountant
{
    public class Account
    {
        private decimal Balance { get; set; }

        public Account(decimal balance = 100.00m)
        {
            Balance = balance;
        }
        public void IncreaseBalance(decimal amount)
        {
            Balance += amount;
        }
        public void DecreaseBalance(decimal amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
            }
        }
        public void SetBalance(decimal balance)
        {
            Balance = balance;
        }
        public decimal GetBalance()
        {
            return Balance;
        }
    }
}
