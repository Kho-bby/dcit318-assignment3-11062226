using System;
using System.Collections.Generic;

// Record type for Transaction
public record Transaction(int Id, DateTime Date, decimal Amount, string Category);

// Interface for transaction processing
public interface ITransactionProcessor
{
	void Process(Transaction transaction);
}

// Concrete processor implementations
public class BankTransferProcessor : ITransactionProcessor
{
	public void Process(Transaction transaction)
	{
		Console.WriteLine($"[Bank Transfer] Processed {transaction.Amount:C} for {transaction.Category}");
	}
}

public class MobileMoneyProcessor : ITransactionProcessor
{
	public void Process(Transaction transaction)
	{
		Console.WriteLine($"[Mobile Money] Processed {transaction.Amount:C} for {transaction.Category}");
	}
}

public class CryptoWalletProcessor : ITransactionProcessor
{
	public void Process(Transaction transaction)
	{
		Console.WriteLine($"[Crypto Wallet] Processed {transaction.Amount:C} for {transaction.Category}");
	}
}

// Base Account class
public class Account
{
	public string AccountNumber { get; }
	public decimal Balance { get; protected set; }

	public Account(string accountNumber, decimal initialBalance)
	{
		AccountNumber = accountNumber;
		Balance = initialBalance;
	}

	public virtual void ApplyTransaction(Transaction transaction)
	{
		Balance -= transaction.Amount;
	}
}

// Sealed SavingsAccount class
public sealed class SavingsAccount : Account
{
	public SavingsAccount(string accountNumber, decimal initialBalance)
		: base(accountNumber, initialBalance) { }

	public override void ApplyTransaction(Transaction transaction)
	{
		if (transaction.Amount > Balance)
		{
			Console.WriteLine("Insufficient funds");
		}
		else
		{
			Balance -= transaction.Amount;
			Console.WriteLine($"Transaction applied. New balance: {Balance:C}");
		}
	}
}

// FinanceApp class
public class FinanceApp
{
	private List<Transaction> _transactions = new();

	public void Run()
	{
		// i. Instantiate SavingsAccount
		var account = new SavingsAccount("SA-001", 1000m);

		// ii. Create three transactions
		var t1 = new Transaction(1, DateTime.Now, 150m, "Groceries");
		var t2 = new Transaction(2, DateTime.Now, 300m, "Utilities");
		var t3 = new Transaction(3, DateTime.Now, 700m, "Entertainment");

		// iii. Process transactions
		ITransactionProcessor mobileMoney = new MobileMoneyProcessor();
		ITransactionProcessor bankTransfer = new BankTransferProcessor();
		ITransactionProcessor cryptoWallet = new CryptoWalletProcessor();

		mobileMoney.Process(t1);
		bankTransfer.Process(t2);
		cryptoWallet.Process(t3);

		// iv. Apply transactions to account
		account.ApplyTransaction(t1);
		account.ApplyTransaction(t2);
		account.ApplyTransaction(t3);

		// v. Add transactions to list
		_transactions.AddRange(new[] { t1, t2, t3 });
	}
}

// Main entry point
class Program
{
	static void Main()
	{
		var app = new FinanceApp();
		app.Run();
	}
}
