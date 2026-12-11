using System;
using System.Collections.Generic;
using System.Text;

namespace ATMsimulator
{
    /// <summary>
    /// A receipt for one operation.
    /// It is a struct because it is small and never changes.
    /// </summary>
    struct Transaction
    {
        public TransactionType Type { get; }
        public decimal Amount { get; }
        public DateTime Date { get; }
        public decimal BalanceAfterTransaction { get; }
        public Transaction(TransactionType type, decimal amount, decimal balanceAfterTransaction)
        {
            Type = type;
            Amount = amount;
            Date = DateTime.Now;
            BalanceAfterTransaction = balanceAfterTransaction;
        }
    }
}