namespace BankATM.DAL.Models
{
    public class SavingsAccount : BankAccount
    {
        public SavingsAccount(string accountNumber, string pin, decimal initialBalance)
            : base(accountNumber, pin, initialBalance) { }

        public override void Deposit(decimal amount)
        {
            if (amount > 0) Balance += amount;
        }

        public override bool Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
    }
}
