using BankATM.DAL.Interfaces;
using BankATM.DAL.Models;
using BankATM.BLL.Interfaces;

namespace BankATM.BLL.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly IAccountRepository _repository;

        public TransactionService(IAccountRepository repository)
        {
            _repository = repository;
        }

        public void Deposit(BankAccount account, decimal amount)
        {
            account.Deposit(amount);
            _repository.Update(account);
        }

        public bool Withdraw(BankAccount account, decimal amount)
        {
            var result = account.Withdraw(amount);
            if (result) _repository.Update(account);
            return result;
        }

        public decimal GetBalance(BankAccount account) => account.Balance;
    }
}
