using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trader.Business.Accountant
{
    public class AccountService
    {
        private readonly Account account;

        public AccountService(Account account)
        {
            this.account = account;
        }

        public decimal GetBalance()
        {
            return account.GetBalance();
        }

        public bool CanAfford(decimal amount)
        {
            return amount <= account.GetBalance();
        }

        public void Deposit(decimal amount)
        {
            account.IncreaseBalance(amount);
        }

        public void Withdraw(decimal amount)
        {
            account.DecreaseBalance(amount);
        }

        public void Reset(decimal balance)
        {
            account.SetBalance(balance);
        }
    }
}
