using BankATM.DAL.Models;

namespace BankATM.BLL.Interfaces
{
    public interface IAuthenticationService
    {
        BankAccount? Login(string accountNumber, string pin);
    }
}
