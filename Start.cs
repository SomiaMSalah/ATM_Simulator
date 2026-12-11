using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace ATMsimulator
{
    internal class Start
    {
        static void Main(string[] args)
        {
            // Entery point: Load data , log in , then open the menu.
            // 
            List<Card> cards = SampleData.LoadSampleData();
            while(true)
            {
                Card loggedInCard = ATM_menu.Login(cards);
                if (loggedInCard != null)
                {
                    ATM_menu.ShowMenu(loggedInCard, cards);
                }
            
            }  
        }
    }
}
