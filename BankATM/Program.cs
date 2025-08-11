using BankATM.DAL.Repositories;
using BankATM.BLL.Services;
using BankATM.BLL.Interfaces;
using BankATM.DAL.Interfaces;
using BankATM.DAL.Models;

class Program
{
    static void Main()
    {
        IAccountRepository repo = new InMemoryAccountRepository();
        IAuthenticationService authService = new AuthenticationService(repo);
        ITransactionService transactionService = new TransactionService(repo);

        Console.WriteLine("=== Welcome to ATM ===");

        string? accNum;
        string? pin;

        // Input account number with validation
        do
        {
            Console.Write("Enter Account Number: ");
            accNum = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(accNum))
                Console.WriteLine("Account Number cannot be empty.");
        } while (string.IsNullOrWhiteSpace(accNum));

        // Input PIN with validation
        do
        {
            Console.Write("Enter PIN: ");
            pin = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(pin))
                Console.WriteLine("PIN cannot be empty.");
        } while (string.IsNullOrWhiteSpace(pin));

        var account = authService.Login(accNum!, pin!);
        if (account == null)
        {
            Console.WriteLine("Invalid credentials.");
            return;
        }

        while (true)
        {
            Console.WriteLine("\n1. Check Balance");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");
            var choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine($"Balance: {transactionService.GetBalance(account):C}");
            }
            else if (choice == "2")
            {
                decimal amount = ReadValidDecimal("Amount to deposit: ");
                transactionService.Deposit(account, amount);
                Console.WriteLine("Deposit successful.");
            }
            else if (choice == "3")
            {
                decimal amount = ReadValidDecimal("Amount to withdraw: ");
                if (transactionService.Withdraw(account, amount))
                    Console.WriteLine("Withdrawal successful.");
                else
                    Console.WriteLine("Insufficient funds.");
            }
            else if (choice == "0")
            {
                Console.WriteLine("Thank you for using our ATM. Goodbye!");
                break;
            }
            else
            {
                Console.WriteLine("Invalid choice. Please select 0-3.");
            }
        }
    }

    // Helper method para magbasa ng valid decimal number with prompt
    static decimal ReadValidDecimal(string prompt)
    {
        decimal amount;
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (!decimal.TryParse(input, out amount) || amount <= 0)
            {
                Console.WriteLine("Please enter a valid positive number.");
                continue;
            }
            break;
        }
        return amount;
    }
}
