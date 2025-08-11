namespace BankATM.DAL.Models
{
    public class CheckingAccount : BankAccount
    {
        public CheckingAccount(string accountNumber, string pin, decimal initialBalance)
            : base(accountNumber, pin, initialBalance) { }

        public override void Deposit(decimal amount)
        {
            Balance += amount;
        }

        public override bool Withdraw(decimal amount)
        {
            // Pwede mag-overdraft hanggang -500
            if (amount > 0 && Balance - amount >= -500)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
    }
}
