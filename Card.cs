using System;
using System.Collections.Generic;
using System.Text;

namespace ATMsimulator
{
    internal class Card
    {
        
        public const int MaxPinAttempts = 3;
        public const int BlockMinutes = 3;
       
        private DateTime blockedUntil=DateTime.MinValue;
        public bool IsBlocked => DateTime.Now < blockedUntil;
        public int GetRemainingSeconds() => IsBlocked ? (int)Math.Ceiling((blockedUntil - DateTime.Now).TotalSeconds) : 0;
        // OR
        //public TimeSpan RemainingBlockTime => IsBlocked ? blockedUntil - DateTime.Now : TimeSpan.Zero;
        public string CardNumber { get; }
        public ACCOUNT LinkedAccount { get; }
        private string PIN { get; }
        private int wrongAttempts; 
        public int RemainingAttempts => IsBlocked ? 0 : MaxPinAttempts - wrongAttempts;
        public Card(string cardNumber, ACCOUNT linkedAccount, string pin)
        {
            CardNumber = cardNumber;
            LinkedAccount = linkedAccount;
            PIN = pin;
            wrongAttempts = 0;
        }
        public Card(string cardNumber, ACCOUNT linkedAccount) : this(cardNumber, linkedAccount, "0000") { }
        public void Block()
        {
            blockedUntil = DateTime.Now.AddMinutes(BlockMinutes);
            wrongAttempts = 0;
        }
        public void Unblock()
        {
            blockedUntil = DateTime.MinValue;
            wrongAttempts = 0;
        }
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
                if (wrongAttempts >= MaxPinAttempts)
                {
                    Block();
                }
                return false;
            }
        }
    }
}
