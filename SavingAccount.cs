using System;
using System.Collections.Generic;
using System.Text;

namespace ATMsimulator
{
    /// <summary>
    /// A Saving account.Withdrawals are allowed only 
    /// if the remaining balance stays at or above a fixed minimum.
    /// </summary>
    internal class SavingAccount : ACCOUNT
    {
        // Balance that must always remain in the account after a withdrawal.
        private const decimal MinimumBalance = 1000;
        public SavingAccount(string accountNumber, string accountHolderName, decimal initialBalance, List<Transaction> _transactionHistory) : base(accountNumber, accountHolderName, initialBalance, _transactionHistory)
        {
        }
        public SavingAccount(string accountNumber, string accountHolderName) : base(accountNumber, accountHolderName)
        {
        }
        public override bool Withdraw(decimal amount, bool recordTransaction = true)
        {
            if (amount <= 0 || Balance - amount < MinimumBalance)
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

