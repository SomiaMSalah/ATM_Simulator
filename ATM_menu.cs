using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace ATMsimulator
{
    internal class ATM_menu
    {
        private const int MaxCardAttempts = 3;
        private const int LockSeconds = 30;
        private const int StepUnBlock = 5;
        private static void LockInput(int seconds,int sleep=5)
        { 
            sleep = sleep <= 0 ? Math.Max(1, seconds / 6) : sleep; 
            for (int s = seconds; s > 0; s-=sleep)
            {
                Console.Write($"\rPlease wait {s} seconds...   ");
                if (s < sleep)
                {
                    Thread.Sleep(s * 1000);
                }
                else
                {
                    Thread.Sleep(sleep * 1000);
                }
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
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"\rThis card is blocked. Please wait {minutes} minute(s) and {seconds} second(s) before trying again.      ");
            Console.ResetColor();
        }
        private static bool TryReadAmount(string prompt, out decimal amount)
        {
            ConsoleUI.Title(prompt);
            string input = Console.ReadLine();
            if (decimal.TryParse(input, out amount) && amount > 0)
            {
                return true;
            }
            else
            {
                ConsoleUI.Error("Invalid input. "); 
                ConsoleUI.Warning(" Please enter a positive numeric value.");
                amount = 0;
                return false;
            }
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
                ConsoleUI.Error("Invalid choice.");
                ConsoleUI.Warning(" Please select a valid option.");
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
                Console.WriteLine();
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
                for (int attempt = 0; attempt < MaxCardAttempts; attempt++)
                {
                    ConsoleUI.Title("Please enter your card number (or enter -1 to Clear screen): ");
                    string cardNumber = Console.ReadLine();
                    if (cardNumber == "-1")
                    {
                        Console.Clear();
                        ConsoleUI.Greeting("Welcome to the ATM Simulator!");
                        ConsoleUI.Line_();
                        attempt--; // Reset attempt count to allow for 3 more attempts after clearing the screen.
                        continue;
                    }
                    card = cards.Find(c => c.CardNumber == cardNumber);

                    if (card == null)
                    {
                        ConsoleUI.Error("Card not found.");
                        ConsoleUI.Warning("Please check the card number.");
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
                            attempt--;
                            ConsoleUI.Greeting("Welcome to the ATM Simulator!");
                            ConsoleUI.Line_();
                            continue;
                        }
                        
                    }
                    else
                    {
                        break;
                    }

                    int attemptsLeft = MaxCardAttempts - 1 - attempt;
                    if (attemptsLeft > 0)
                    {
                        ConsoleUI.Warning($" You have {attemptsLeft} attempts left.");
                    }
                }

                // After 3 failed attempts, lock the input for 30 seconds.
                if (card == null)
                {
                    ConsoleUI.Error($"Too many invalid attempts. Input is locked for {LockSeconds} seconds.");
                    LockInput(LockSeconds);
                }

            }

            while(!card.IsBlocked)
            {
               
                ConsoleUI.Title("Please enter your PIN: ");
                string pin = Console.ReadLine();
                if (card.Authenticate(pin))
                {
                    ConsoleUI.Success("Login successful!");
                    ConsoleUI.Greeting($" Welcome, {card.LinkedAccount.AccountHolderName}.");
                    return card;
                }
                else
                {  
                    if (!card.IsBlocked)
                    {
                        ConsoleUI.Error($"Invalid PIN.");
                        ConsoleUI.Warning($" You have {card.RemainingAttempts} attempts left.");
                    }
                    else
                    {
                        bool unblocked = WaitForUnblock(card);
                        if (unblocked)
                        {
                            continue;
                        }
                        else
                        {
                            return Login(cards);
                        }
                                              
                    }
                }
            }
            return null;
        }
        private static void ShowStatement(IStatementPrintable account)
        {
            account.PrintMiniStatement();
        }
        public static void ShowMenu(Card card, List<Card> cards)
        {
            while (true)
            {
                ConsoleUI.Line_();
                ConsoleUI.Title("ATM Menu:\n");
                Console.WriteLine(" 1. Check Balance");
                Console.WriteLine(" 2. Deposit");
                Console.WriteLine(" 3. Withdraw");
                Console.WriteLine(" 4. Transfer");
                Console.WriteLine(" 5. Print Mini Statement");
                Console.WriteLine(" 6. Print Bank Report");
                Console.WriteLine(" 0. Log out");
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
                        
                        if (TryReadAmount("Enter the amount to deposit: ", out decimal depositAmount))
                        {
                            if (card.LinkedAccount.Deposit(depositAmount))
                            {
                                ConsoleUI.Success($"Successfully deposited {depositAmount:C}. New balance: {card.LinkedAccount.Balance:C}");
                            }
                            else
                            {
                                ConsoleUI.Error("Deposit failed.");
                                ConsoleUI.Warning(" Please enter a valid amount.");
                            }
                        }
                       
                        break;
                    case "3":
                        if (TryReadAmount("Enter the amount to withdraw: ", out decimal withdrawAmount))
                        {
                            if (card.LinkedAccount.Withdraw(withdrawAmount))
                            {
                                ConsoleUI.Success($"Successfully withdrew {withdrawAmount:C}. New balance: {card.LinkedAccount.Balance:C}");
                            }
                            else
                            {
                                ConsoleUI.Error("Withdrawal failed.");
                                ConsoleUI.Warning(" Please check your balance and try again.");
                            }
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
                        if (TryReadAmount("Enter the amount to transfer: ", out decimal transferAmount))
                        {
                            if (card.LinkedAccount.Transfer(destinationAccount, transferAmount))
                            {
                                ConsoleUI.Success($"Successfully transferred {transferAmount:C}. New balance: {card.LinkedAccount.Balance:C}");
                            }
                            else
                            {
                                ConsoleUI.Error("Transfer failed.");
                                ConsoleUI.Warning(" Please check your balance and try again.");
                            }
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
                        Console.Clear();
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
                        ConsoleUI.Error("Invalid option.");
                        ConsoleUI.Warning(" Please select a valid option.");
                        break;
                }
                ConsoleUI.Line_();
                
            }
        }
    }
}
