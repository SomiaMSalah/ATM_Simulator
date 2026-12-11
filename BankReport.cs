using System;
using System.Collections.Generic;
using System.Text;

namespace ATMsimulator
{
    internal class BankReport : IStatementPrintable
    {
        private ACCOUNT _account;

        public BankReport(ACCOUNT account)
        {
            _account = account;
        }
        public void PrintMiniStatement()
        {
            var transactions = _account.GetTransactionHistory();
            decimal totalDeposit = 0;
            decimal totalWithdrawal = 0;
             
            foreach (var transaction in transactions)
            {
                if (transaction.Type == TransactionType.Deposit)
                {
                    totalDeposit += transaction.Amount;
                }
                else if (transaction.Type == TransactionType.Withdrawal)
                {
                    totalWithdrawal += transaction.Amount;
                }
            }
            ConsoleUI.Title($"Bank Report for Account: {_account.AccountNumber} - {_account.AccountHolderName}\n");
            ConsoleUI.Line__();
            ConsoleUI.Info($"Total Deposits: {totalDeposit:C}");
            ConsoleUI.Info($"Total Withdrawals: {totalWithdrawal:C}");
            ConsoleUI.Info($"Net Change: {totalDeposit - totalWithdrawal:C}");
            ConsoleUI.Info($"Current Balance: {_account.Balance:C}");
        }
    }
}
