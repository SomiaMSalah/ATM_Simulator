using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace ATMsimulator
{
    internal class ATM_menu
    {
        const int maxCardAttempts = 3;
        const int maxPinAttempts = 3;
        const int lockSeconds = 30;
        const int StepUnBlock = 10;

        private static void LockInput(int seconds,int sleep=5000)
        { 
            sleep = sleep <= 0 ? seconds * 1000 / 6 : sleep; 
            for (int s = seconds; s > 0; s-=5)
            {
                Console.Write($"\rPlease wait {s} seconds...   ");
                Thread.Sleep(sleep);
            }
            Console.WriteLine();
            // Discard anything typed while the input was locked.
            while (Console.KeyAvailable)
            {
                Console.ReadKey(true);
            }
        }
       private static void PrintRemainingBlockTime(int totalSeconds)
       {
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            ConsoleUI.Warning($"\rThis card is blocked. Please wait {minutes} minute(s) and {seconds} second(s) before trying again.");
       }
        private static bool WaitForUnblock(Card card)
        {
           ConsoleUI.Error("This card is temporarily blocked due to multiple incorrect PIN attempts.");
            PrintRemainingBlockTime(card.GetRemainingSeconds());
            Console.WriteLine();
            Console.WriteLine("1. Wait for the card to be unblocked");
            Console.WriteLine("2. Enter another card");
            ConsoleUI.Title("Please select an option: ");
            string choice = Console.ReadLine();
            if(choice != "1" && choice != "2")
            {
                ConsoleUI.Error("Invalid choice. Please select a valid option.");
                return WaitForUnblock(card);
            }
            else if(choice == "1")
            {
                while (card.IsBlocked)
                {
                    PrintRemainingBlockTime(card.GetRemainingSeconds());
                    int wait = card.GetRemainingSeconds();
                    if (wait > StepUnBlock)
                    {
                     wait = StepUnBlock;
                    }
                    Thread.Sleep(wait * 1000);
                }
                while(Console.KeyAvailable)
                {
                    Console.ReadKey(true);
                }
             ConsoleUI.Success("The card is now unblocked. You can try logging in again.");
                return true; 
            }
            else 
            {
                Console.Clear();
                ConsoleUI.Greeting("Welcome to the ATM Simulator!\n");
                return false;
            }
        }
        public static Card Login(List<Card> cards)
        {
            ConsoleUI.Greeting("Welcome to the ATM Simulator!");
            ConsoleUI.Line_();
            Card card = null;

            // Keep asking until a valid, unblocked card is entered.
            while (card == null)
            {
                for (int attempt = 0; attempt < maxCardAttempts; attempt++)
                {
                    ConsoleUI.Title("Please enter your card number (or enter -1 to Clear screen): ");
                    string cardNumber = Console.ReadLine();
                    if (cardNumber == "-1")
                    {
                        Console.Clear();
                        ConsoleUI.Greeting("Welcome to the ATM Simulator!\n");
                        ConsoleUI.Line_();
                        attempt = -1; // Reset attempt count to allow for 3 more attempts after clearing the screen.
                        continue;
                    }
                    card = cards.Find(c => c.CardNumber == cardNumber);

                    if (card == null)
                    {
                        ConsoleUI.Error("Card not found. Please check the card number.");
                    }
                    else if (card.IsBlocked)
                    {
                        //ConsoleUI.Error("This card is blocked due to multiple incorrect PIN attempts.");
                        bool unblocked = WaitForUnblock(card);
                        if (unblocked)
                        {
                            break;
                        }
                        else
                        {
                            card = null;
                            attempt = -1;
                            continue;
                        }
                        
                    }
                    else
                    {
                        break;
                    }

                    int attemptsLeft = maxCardAttempts - 1 - attempt;
                    if (attemptsLeft > 0)
                    {
                        ConsoleUI.Warning($" You have {attemptsLeft} attempts left.");
                    }
                }

                // After 3 failed attempts, lock the input for 30 seconds.
                if (card == null)
                {
                    ConsoleUI.Error($"Too many invalid attempts. Input is locked for {lockSeconds} seconds.");
                    LockInput(lockSeconds);
                }

            }

            for (int attempt = 0; attempt < maxPinAttempts; attempt++)
            {
                ConsoleUI.Title("Please enter your PIN: ");
                string pin = Console.ReadLine();
                if (card.Authenticate(pin))
                {
                    ConsoleUI.Success($"Login successful! Welcome, {card.LinkedAccount.AccountHolderName}.");
                    return card;
                }
                else
                {
                    int attemptsLeft = maxPinAttempts - 1 - attempt;
                    if (attemptsLeft > 0)
                    {
                        ConsoleUI.Error($"Invalid PIN. You have {attemptsLeft} attempts left.");
                    }
                    else
                    {
                        //Card.IsBlocked;
                      //  card.BlockCard();
                        ConsoleUI.Error($"Invalid PIN. This card is now blocked for {Card.BlockMinutes} minutes.");
                        return null;
                    }
                }
            }
            return null;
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
                Console.WriteLine("0. Log out");
                Console.WriteLine("-1. Clear Screen");
                ConsoleUI.Line_();
                ConsoleUI.Title("Please select an option: ");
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
                        if(destinationAccountNumber == card.LinkedAccount.AccountNumber)
                        {
                            ConsoleUI.Error("You cannot transfer to the same account.");
                            break;
                        }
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
                        ConsoleUI.Info($"Transferring to: {destinationAccount.AccountHolderName} ({destinationAccount.AccountNumber})");
                        Console.Write("Confirm? (y/n): ");
                        if (Console.ReadLine()?.Trim().ToLower() != "y")
                        {
                            ConsoleUI.Warning("Transfer cancelled.");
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
                        Console.Clear();
                        ConsoleUI.Success("You have been logged out.");
                        ConsoleUI.Greeting("Thank you for using the ATM. Have a great day!");
                        Thread.Sleep(1000);
                        Console.Clear();
                        return;
                       
                    case "-1":
                        Console.Clear();
                        Console.WriteLine("1. Stay logged in");
                        Console.WriteLine("2. Log in with another account");
                        ConsoleUI.Title("Please select an option: ");
                        string sessionChoice = Console.ReadLine();
                       
                        if (sessionChoice == "2")
                        {
                          Card newcard = Login(cards);
                            if (newcard == null)
                            {
                                ConsoleUI.Error("Login failed. Session ended");
                                return;
                            }
                            card = newcard;
                        }
                        else if(sessionChoice != "1")
                        {
                            ConsoleUI.Error("Invalid choice. Staying logged in.");
                        }
                        break;
                    default:
                        ConsoleUI.Error("Invalid option. Please select a valid option.");
                        break;
                }
                ConsoleUI.Line_();
                
            }
        }
    }
}
