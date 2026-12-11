using System;
using System.Collections.Generic;
using System.Text;

namespace ATMsimulator
{
    /// <summary>
    /// The balance can go below zero up to the over draft limit.
    /// </summary>
    internal class CurrentAccount : ACCOUNT
    {
        private const decimal OverdraftLimit = 5000;
        public CurrentAccount(string accountNumber, string accountHolderName, decimal initialBalance, List<Transaction> _transactionHistory) : base(accountNumber, accountHolderName, initialBalance, _transactionHistory)
        {
        }
        public CurrentAccount(string accountNumber, string accountHolderName) : base(accountNumber, accountHolderName)
        {
        }
        public override bool Withdraw(decimal amount, bool recordTransaction = true)
        {
            if (amount <= 0 || Balance - amount < -OverdraftLimit)
            {
                return false;
            }
            Balance -= amount;
            if (recordTransaction)
            {
                RecordTransaction(TransactionType.Withdrawal, amount);
            }
            return true;
        }
    }
}