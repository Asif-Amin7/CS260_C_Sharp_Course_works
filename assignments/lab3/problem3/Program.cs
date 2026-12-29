using System.Globalization;

namespace Problem3;

/// <summary>
/// Represents an error when a transaction amount is invalid.
/// </summary>
public class InvalidAmountException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidAmountException"/> class.
    /// </summary>
    /// <param name="message">The reason the amount is invalid.</param>
    public InvalidAmountException(string message) : base(message)
    {
    }
}

/// <summary>
/// Represents an error when a withdrawal exceeds the current balance.
/// </summary>
public class InsufficientFundsException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InsufficientFundsException"/> class.
    /// </summary>
    /// <param name="message">The reason the withdrawal fails.</param>
    public InsufficientFundsException(string message) : base(message)
    {
    }
}

/// <summary>
/// Defines the common transaction operations available to a bank account.
/// </summary>
public interface ITransactable
{
    /// <summary>
    /// Deposits money into the account.
    /// </summary>
    /// <param name="amount">The amount to deposit.</param>
    void Deposit(double amount);

    /// <summary>
    /// Withdraws money from the account.
    /// </summary>
    /// <param name="amount">The amount to withdraw.</param>
    void Withdraw(double amount);
}

/// <summary>
/// Base type for all bank accounts.
/// </summary>
public abstract class Account : ITransactable
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Account"/> class.
    /// </summary>
    /// <param name="startingBalance">The initial balance.</param>
    protected Account(double startingBalance)
    {
        Balance = startingBalance;
    }

    /// <summary>
    /// Gets the current account balance.
    /// </summary>
    public double Balance { get; protected set; }

    /// <summary>
    /// Calculates the projected interest for the account.
    /// </summary>
    /// <returns>The projected interest amount.</returns>
    public abstract double CalculateInterest();

    /// <inheritdoc/>
    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            throw new InvalidAmountException($"Invalid amount '{amount}'");
        }

        Balance += amount;
    }

    /// <inheritdoc/>
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            throw new InvalidAmountException($"Invalid amount '{amount}'");
        }

        if (amount > Balance)
        {
            throw new InsufficientFundsException("Insufficient funds");
        }

        Balance -= amount;
    }
}

/// <summary>
/// Represents a savings account with a 4% annual interest rate.
/// </summary>
public class SavingsAccount : Account
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SavingsAccount"/> class.
    /// </summary>
    /// <param name="startingBalance">The opening balance for the account.</param>
    public SavingsAccount(double startingBalance) : base(startingBalance)
    {
    }

    /// <inheritdoc/>
    public override double CalculateInterest() => Balance * 0.04;
}

/// <summary>
/// Represents a checking account with a 1% annual interest rate.
/// </summary>
public class CheckingAccount : Account
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CheckingAccount"/> class.
    /// </summary>
    /// <param name="startingBalance">The opening balance for the account.</param>
    public CheckingAccount(double startingBalance) : base(startingBalance)
    {
    }

    /// <inheritdoc/>
    public override double CalculateInterest() => Balance * 0.01;
}

/// <summary>
/// Provides transaction-processing helpers for accounts.
/// </summary>
public static class TransactionProcessor
{
    /// <summary>
    /// Attempts to process a deposit or withdrawal for an account.
    /// </summary>
    /// <param name="acct">The account to update.</param>
    /// <param name="type">The transaction type: D for deposit, W for withdrawal.</param>
    /// <param name="amount">The transaction amount.</param>
    /// <param name="newBalance">The account balance after the transaction attempt.</param>
    /// <param name="transactionCount">The cumulative count of attempts.</param>
    /// <returns>True when the transaction succeeds; otherwise, false.</returns>
    public static bool TryProcessTransaction(Account acct, char type, double amount, out double newBalance, ref int transactionCount)
    {
        transactionCount++;

        try
        {
            switch (type)
            {
                case 'D':
                    acct.Deposit(amount);
                    break;
                case 'W':
                    acct.Withdraw(amount);
                    break;
                default:
                    throw new InvalidAmountException($"Invalid amount '{amount}'");
            }

            newBalance = acct.Balance;
            return true;
        }
        catch (InvalidAmountException)
        {
            newBalance = acct.Balance;
            return false;
        }
        catch (InsufficientFundsException)
        {
            newBalance = acct.Balance;
            return false;
        }
    }
}

/// <summary>
/// Runs the bank transaction processing demonstration.
/// </summary>
public class Program
{
    /// <summary>
    /// Starts the transaction log demonstration.
    /// </summary>
    public static void Main()
    {
        var culture = CultureInfo.GetCultureInfo("en-US");
        var account = new SavingsAccount(1000.00);
        int transactionCount = 0;

        Console.WriteLine($"=== Transaction Log (Starting Balance: {account.Balance.ToString("C2", culture)}) ===");

        string inputPath = Path.Combine(AppContext.BaseDirectory, "transactions.txt");
        if (!File.Exists(inputPath))
        {
            string fallback = Path.Combine(Directory.GetCurrentDirectory(), "transactions.txt");
            if (File.Exists(fallback))
            {
                inputPath = fallback;
            }
            else
            {
                Console.WriteLine("[ERROR] transactions.txt not found.");
                return;
            }
        }

        using var reader = new StreamReader(inputPath);
        string? line;
        int index = 0;

        while ((line = reader.ReadLine()) is not null)
        {
            index++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2)
            {
                transactionCount++;
                Console.WriteLine($"[{index}] [ERROR] Invalid amount '{line}'");
                continue;
            }

            char type = char.ToUpperInvariant(parts[0][0]);
            double amount;

            if (!double.TryParse(parts[1], NumberStyles.Float, culture, out amount))
            {
                transactionCount++;
                Console.WriteLine($"[{index}] [ERROR] Invalid amount '{parts[1]}'");
                continue;
            }

            double newBalance;
            bool success = TransactionProcessor.TryProcessTransaction(account, type, amount, out newBalance, ref transactionCount);

            if (success)
            {
                if (type == 'D')
                {
                    Console.WriteLine($"[{index}] Deposit {amount.ToString("C2", culture)} -> Balance: {newBalance.ToString("C2", culture)}");
                }
                else
                {
                    Console.WriteLine($"[{index}] Withdraw {amount.ToString("C2", culture)}");
                    Console.WriteLine($"-> Balance: {newBalance.ToString("C2", culture)}");
                }
            }
            else if (type == 'W')
            {
                Console.WriteLine($"[{index}] Withdraw {amount.ToString("C2", culture)} -> [ERROR] Insufficient funds");
                Console.WriteLine($"-> Balance: {newBalance.ToString("C2", culture)}");
            }
            else
            {
                Console.WriteLine($"[{index}] [ERROR] Invalid amount '{amount}'");
            }
        }

        Console.WriteLine("------------------------------------------------------");
        Console.WriteLine($"Transactions processed: {transactionCount}");
        Console.WriteLine($"Final Balance: {account.Balance.ToString("C2", culture)}");
        Console.WriteLine($"Account Type: {account.GetType().Name} | Projected Interest: {account.CalculateInterest().ToString("C2", culture)}");
    }
}
