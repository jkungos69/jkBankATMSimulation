using BankATM.DAL.Models;
using System.Collections.Generic;

namespace BankATM.DAL.Interfaces
{
    public interface IAccountRepository
    {
        BankAccount? GetByAccountNumber(string accountNumber);
        void Update(BankAccount account);
        IEnumerable<BankAccount> GetAll();
    }
}
