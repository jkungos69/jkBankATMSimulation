using BankATM.DAL.Interfaces;
using BankATM.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace BankATM.DAL.Repositories
{
    public class InMemoryAccountRepository : IAccountRepository
    {
        private readonly List<BankAccount> _accounts = new();

        public InMemoryAccountRepository()
        {
            _accounts.Add(new SavingsAccount("123456", "1111", 1000));
            _accounts.Add(new CheckingAccount("654321", "2222", 500));
        }

        public BankAccount? GetByAccountNumber(string accountNumber)
            => _accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);

        public void Update(BankAccount account)
        {
            // Sa in-memory, no actual DB update
        }

        public IEnumerable<BankAccount> GetAll() => _accounts;
    }
}
