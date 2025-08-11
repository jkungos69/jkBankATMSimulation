using BankATM.DAL.Interfaces;
using BankATM.DAL.Models;
using BankATM.BLL.Interfaces;

namespace BankATM.BLL.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IAccountRepository _repository;

        public AuthenticationService(IAccountRepository repository)
        {
            _repository = repository;
        }

        public BankAccount? Login(string accountNumber, string pin)
        {
            var account = _repository.GetByAccountNumber(accountNumber);
            return account != null && account.ValidatePin(pin) ? account : null;
        }
    }
}
