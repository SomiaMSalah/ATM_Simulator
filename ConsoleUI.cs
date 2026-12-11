using System;
using System.Collections.Generic;
using System.Text;

namespace ATMsimulator
{
    internal static class ConsoleUI
    {
        public static void Success(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }
        public static void Error(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }
        public static void Warning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(message);
            Console.ResetColor();
        }
        public static void Info(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(message);
            Console.ResetColor();
        } 
        public static void Title(string message)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write(message);
            Console.ResetColor();
        }
        public static void Line_()
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(new string('-', 60));
            Console.ResetColor();
        }
        public static void Line__()
        {   Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(new string('=', 60));
            Console.ResetColor();
        }
        public static void Greeting(string message)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(message);
            Console.ResetColor();
        }

    }
}
