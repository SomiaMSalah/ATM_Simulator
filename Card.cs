using System;
using System.Collections.Generic;
using System.Text;

namespace ATMsimulator
{
    internal class Card
    {
        public string CardNumber { get; }
        public ACCOUNT LinkedAccount { get; }
        public bool IsBlocked { get; private set; }
        private string PIN;
        private int wrongAttempts;
        public Card(string cardNumber, ACCOUNT linkedAccount, string pin)
        {
            CardNumber = cardNumber;
            LinkedAccount = linkedAccount;
            PIN = pin;
            IsBlocked = false;
            wrongAttempts = 0;
        }
        public Card(string cardNumber, ACCOUNT linkedAccount) : this(cardNumber, linkedAccount, "0000") { }
        public bool Authenticate(string pin)
        {
            if (IsBlocked)
            {
                return false;
            }
            else if (pin == PIN)
            {
                wrongAttempts = 0;
                return true;
            }
            else
            {
                wrongAttempts++;
                if (wrongAttempts >= 3)
                {
                    IsBlocked = true;
                }
                return false;
            }
        }
    }
}
