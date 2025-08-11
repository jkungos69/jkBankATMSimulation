using BankATM.DAL.Models;

namespace BankATM.BLL.Interfaces
{
    public interface ITransactionService
    {
        void Deposit(BankAccount account, decimal amount);
        bool Withdraw(BankAccount account, decimal amount);
        decimal GetBalance(BankAccount account);
    }
}
