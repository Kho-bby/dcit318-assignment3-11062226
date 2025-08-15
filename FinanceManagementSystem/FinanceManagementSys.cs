using System;
using System.Collections.Generic;
using System.Data;

namespace FinanceManagement
{
    //a. Transaction record class
    public record Transaction(int Id, DateTime Date, decimal Amount, string Category);

    //b. TransactionProcessor interface
    public interface ITransactionProcessor
    {
        void Process(Transaction transaction);
    }

    //c. Concrete processors
    public class BankTransferProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[Bank Transfer] Processed {transaction.Amount: C} for {transaction.Category} on {transaction.Date:d}");
        }
    }

    public class MobileMoneyProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[Mobile Money] Processed {transaction.Amount: C} for {transaction.Category} on {transaction.Date:d}");
        }
    }

    public class CryptoWalletProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[Crypto Wallet] Processed {transaction.Amount: C} for {transaction.Category} on {transaction.Date:d}");
        }
    }

    //d. Base Amount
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
            Console.WriteLine($"Transaction applied. New balance: {Balance:C}");
        }
    }

    //e. Sealed Savings Account
    public sealed class SavingsAccount : Account
    {
        public SavingsAccount(string accountNumber, decimal initialBalance)
            : base(accountNumber, initialBalance) { }

        public override void ApplyTransaction(Transaction transaction)
        {
            if (transaction.Amount > Balance)
            {
                Console.WriteLine("Insufficient funds for this transaction.");
                return;
            }
            Balance -= transaction.Amount;
            Console.WriteLine($"[SavingsAccount] Deducted {transaction.Amount:C}. New balance: {Balance:C}");
        }
    }

    //f. Finance App
     public class FinanceApp
    {
        private readonly List<Transaction> _transactions = new();

        public void Run()
        {
            // i. Create account
            var account = new SavingsAccount("ACC-1001", 1000m);

            // ii. Create sample transactions
            var t1 = new Transaction(1, DateTime.Today, 120m, "Groceries");
            var t2 = new Transaction(2, DateTime.Today, 300m, "Utilities");
            var t3 = new Transaction(3, DateTime.Today, 80m, "Entertainment");

            // iii. Process transactions
            ITransactionProcessor p1 = new MobileMoneyProcessor();
            ITransactionProcessor p2 = new BankTransferProcessor();
            ITransactionProcessor p3 = new CryptoWalletProcessor();

            p1.Process(t1);
            p2.Process(t2);
            p3.Process(t3);

            // iv. Apply to account
            account.ApplyTransaction(t1);
            account.ApplyTransaction(t2);
            account.ApplyTransaction(t3);

            // v. Store transactions
            _transactions.AddRange(new[] { t1, t2, t3 });

            Console.WriteLine($"\nTotal transactions recorded: {_transactions.Count}");
        }
    }

}