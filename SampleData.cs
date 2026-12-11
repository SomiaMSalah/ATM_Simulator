using System;
using System.Collections.Generic;
using System.Text;

namespace ATMsimulator
{
    internal class SampleData
    {
        public static List<Card> LoadSampleData()
        {
            List<Card> cards = new List<Card>();
            // Create sample accounts
            SavingAccount savingAccount1 = new SavingAccount("SA001", "Jo");
            savingAccount1.Deposit(5000.0m);
            SavingAccount savingAccount2 = new SavingAccount("SA002", "Mona");
            savingAccount2.Deposit(3000.0m);
            CurrentAccount currentAccount1 = new CurrentAccount("CA001", "Ali");
            currentAccount1.Deposit(1500.0m);
            // Create sample cards linked to the accounts
            Card card1 = new Card("1234567890123456", savingAccount1, "1234");
            Card card2 = new Card("0987654321098765", savingAccount2, "5678");
            Card card3 = new Card("9876543210987654", currentAccount1, "7148");
            // Add the cards to the list
            cards.Add(card1);
            cards.Add(card2);
            cards.Add(card3);
            ConsoleUI.Success("Sample data loaded successfully.\nThree Cards Added.");
            ConsoleUI.Line_();
            return cards;
        }
    }
}
