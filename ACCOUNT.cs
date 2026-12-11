using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace ATMsimulator
{
    abstract class ACCOUNT : IStatementPrintable
    {
        List<Transaction> transactionHistory = new List<Transaction>();
        public string AccountNumber { get; }
        public string AccountHolderName { get; }
        public decimal Balance { get; protected set; }
        public ACCOUNT(string accountNumber, string accountHolderName, decimal initialBalance, List<Transaction> _transactionHistory)
        {
            AccountNumber = accountNumber;
            AccountHolderName = accountHolderName;
            Balance = initialBalance;
            transactionHistory = _transactionHistory;
        }

        public ACCOUNT(string accountNumber, string accountHolderName) : this(accountNumber, accountHolderName, 0, new List<Transaction>()) { }
        public bool Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                return false;
            }
            Balance += amount;
            RecordTransaction(TransactionType.Deposit, amount);
            return true;
        }
       public abstract bool Withdraw(decimal amount,bool recordTransaction=true);
       protected void RecordTransaction(TransactionType type, decimal amount)
        {
            transactionHistory.Add(new Transaction(type, amount, Balance));
        }
        public List<Transaction> GetTransactionHistory()
        {
            return transactionHistory;
        }
        public bool Transfer (ACCOUNT destinationAccount, decimal amount)
        {
            if(destinationAccount == this || destinationAccount == null)
            {
                return false;
            }
            // withdraw without logging so the operation is recorded once , as a Transfer. 
            if(!Withdraw(amount,false))
            {
                return false;
            }
            destinationAccount.Balance += amount;
            this.RecordTransaction(TransactionType.Transfer, amount);
            destinationAccount.RecordTransaction(TransactionType.Transfer, amount); 
            return true;
        }
        public void PrintMiniStatement()
        {
            Console.WriteLine($"Mini Statement for Account: {AccountNumber} - {AccountHolderName}");
            ConsoleUI.Line_();
            Console.WriteLine("Date\t\tType\t\tAmount\tBalance");
            if(transactionHistory.Count == 0)
            {
                Console.WriteLine("No transactions found.");
            }
            else
            {
                int count = Math.Min(5, transactionHistory.Count);
                for (int i = transactionHistory.Count - count; i < transactionHistory.Count; i++)
                {
                    var transaction = transactionHistory[i];
                    Console.WriteLine($"{transaction.Date.ToShortDateString()}\t{transaction.Type}\t{transaction.Amount}\t{transaction.BalanceAfterTransaction}");
                }
            }
            ConsoleUI.Line_();

        }
        public Transaction this[int index]
        {
            get
            {
                if (index < 0 || index >= transactionHistory.Count)
                {
                    throw new IndexOutOfRangeException("Invalid transaction index.");
                }
                return transactionHistory[index];
            }
        }
    }
}
