using System;
using System.Collections.Generic;

namespace Assignment3.Question1
{
    // Immutable record for transaction
    public record Transaction(int Id, DateTime Date, decimal Amount, string Category);

    // Interface for payment processors
    public interface ITransactionProcessor
    {
        void Process(Transaction transaction);
    }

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

    public sealed class SavingsAccount : Account
    {
        public SavingsAccount(string accountNumber, decimal initialBalance) : base(accountNumber, initialBalance) { }

        public override void ApplyTransaction(Transaction transaction)
        {
            if (transaction.Amount > Balance)
            {
                Console.WriteLine("Insufficient funds");
            }
            else
            {
                Balance -= transaction.Amount;
                Console.WriteLine($"Transaction applied. New Balance: {Balance:C}");
            }
        }
    }

    public class FinanceApp
    {
        private List<Transaction> _transactions = new();

        public void Run()
        {
            Console.WriteLine("=== Finance Management System ===\n");

            var account = new SavingsAccount("EV123456", 1000m);

            var transaction1 = new Transaction(1, DateTime.Now, 200m, "Groceries");
            var transaction2 = new Transaction(2, DateTime.Now, 300m, "Utilities");
            var transaction3 = new Transaction(3, DateTime.Now, 100m, "Entertainment");

            var processors = new ITransactionProcessor[]
            {
                new MobileMoneyProcessor(),
                new BankTransferProcessor(),
                new CryptoWalletProcessor()
            };

            var transactions = new[] { transaction1, transaction2, transaction3 };

            for (int i = 0; i < transactions.Length; i++)
            {
                processors[i].Process(transactions[i]);
                account.ApplyTransaction(transactions[i]);
                _transactions.Add(transactions[i]);
            }

            Console.WriteLine("\n--- Transaction Summary ---");
            foreach (var tx in _transactions)
            {
                Console.WriteLine($"ID: {tx.Id}, Category: {tx.Category}, Amount: {tx.Amount:C}, Date: {tx.Date}");
            }

            Console.WriteLine($"\nFinal Account Balance: {account.Balance:C}");
        }
    }
}
