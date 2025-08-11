namespace BankATM.DAL.Models
{
    public abstract class BankAccount
    {
        public string AccountNumber { get; private set; }
        private string Pin { get; set; }
        public decimal Balance { get; protected set; }

        public BankAccount(string accountNumber, string pin, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            Pin = pin;
            Balance = initialBalance;
        }

        public bool ValidatePin(string pin) => Pin == pin;

        public abstract void Deposit(decimal amount);
        public abstract bool Withdraw(decimal amount);
    }
}
