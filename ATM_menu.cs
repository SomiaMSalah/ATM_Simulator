using System;
using System.Collections.Generic;
using System.Text;

namespace ATMsimulator
{
    internal class ATM_menu
    {
        public static Card Login(List<Card> cards)
        {
            ConsoleUI.Title("Welcome to the ATM Simulator!\n");
            ConsoleUI.Title("Please enter your card number: ");
            string cardNumber = Console.ReadLine();
            Card card = cards.Find(c => c.CardNumber == cardNumber);
            if (card == null)
            {
                ConsoleUI.Error("Card not found. Please check the card number.");
                return null;
            }
            else
            {
                if (card.IsBlocked)
                {
                    ConsoleUI.Error("This card is blocked due to multiple incorrect PIN attempts.");
                    return null;
                }
            }
            ConsoleUI.Title("Please enter your PIN: ");
            string pin = Console.ReadLine();
            if (!card.Authenticate(pin))
            {
                for (int i = 0; i < 2; i++)
                {
                    ConsoleUI.Error($"Invalid PIN.");
                    ConsoleUI.Warning($" You have {2 - i} attempts left.");
                    ConsoleUI.Title("Please enter your PIN: ");
                    pin = Console.ReadLine();
                    if (card.Authenticate(pin))
                    {
                        ConsoleUI.Success($"Login successful! Welcome, {card.LinkedAccount.AccountHolderName}.");
                        return card;
                    }
                }
                ConsoleUI.Error("Invalid PIN. Access denied.");
                return null;
            }
            ConsoleUI.Success($"Login successful! Welcome, {card.LinkedAccount.AccountHolderName}.");
            return card;
        }
        static void ShowStatement(IStatementPrintable account)
        {
            account.PrintMiniStatement();
        }
        public static void ShowMenu(Card card, List<Card> cards)
        {
            while (true)
            {
                ConsoleUI.Line_();
                ConsoleUI.Title("ATM Menu:\n");
                Console.WriteLine("1. Check Balance");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Transfer");
                Console.WriteLine("5. Print Mini Statement");
                Console.WriteLine("6. Print Bank Report");
                Console.WriteLine("0. Exit");
                Console.WriteLine("-1. Clear Screen");
                ConsoleUI.Line_();
                Console.Write("Please select an option: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ConsoleUI.Info($"Your current balance is: {card.LinkedAccount.Balance:C}");
                        break;
                    case "2":
                        ConsoleUI.Title("Enter the amount to deposit: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                        {
                            if (card.LinkedAccount.Deposit(depositAmount))
                            {
                                ConsoleUI.Success($"Successfully deposited {depositAmount:C}. New balance: {card.LinkedAccount.Balance:C}");
                            }
                            else
                            {
                                ConsoleUI.Error("Deposit failed. Please enter a valid amount.");
                            }
                        }
                        else
                        {
                            ConsoleUI.Error("Invalid input. Please enter a numeric value.");
                        }
                        break;
                    case "3":
                        ConsoleUI.Title("Enter the amount to withdraw: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                        {
                            if (card.LinkedAccount.Withdraw(withdrawAmount))
                            {
                                ConsoleUI.Success($"Successfully withdrew {withdrawAmount:C}. New balance: {card.LinkedAccount.Balance:C}");
                            }
                            else
                            {
                                ConsoleUI.Error("Withdrawal failed. Please check your balance and try again.");
                            }
                        }
                        else
                        {
                            ConsoleUI.Error("Invalid input. Please enter a numeric value.");
                        }
                        break;
                    case "4":
                        ConsoleUI.Title("Enter the destination account number: ");
                        string destinationAccountNumber = Console.ReadLine();
                        ACCOUNT destinationAccount = null;
                        foreach (var c in cards)
                        {
                            if (c.LinkedAccount.AccountNumber == destinationAccountNumber)
                            {
                                destinationAccount = c.LinkedAccount;
                                break;
                            }
                        }
                        if (destinationAccount == null)
                        {
                            ConsoleUI.Error("Destination account not found.");
                            break;
                        }
                        ConsoleUI.Title("Enter the amount to transfer: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal transferAmount))
                        {
                            if (card.LinkedAccount.Transfer(destinationAccount, transferAmount))
                            {
                                ConsoleUI.Success($"Successfully transferred {transferAmount:C}. New balance: {card.LinkedAccount.Balance:C}");
                            }
                            else
                            {
                                ConsoleUI.Error("Transfer failed. Please check your balance and try again.");
                            }
                        }
                        else
                        {
                            ConsoleUI.Error("Invalid input. Please enter a numeric value.");
                        }
                        break;
                    case "5":
                        ShowStatement(card.LinkedAccount);
                        break;
                    case "6":
                        BankReport report = new BankReport(card.LinkedAccount);
                        ShowStatement(report);
                        break;
                    case "0":
                        Environment.Exit(0);
                        break;
                    case "-1":
                        Console.Clear();
                        return;
                    default:
                        ConsoleUI.Error("Invalid option. Please select a valid option.");
                        break;
                }
                ConsoleUI.Title("Thank you for using the ATM. Have a great day!\n");
                ConsoleUI.Line__();
            }
        }
    }
}
