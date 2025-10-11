using System;
using CustomerSupportQueue.Models;
using CustomerSupportQueue.Controllers;

namespace CustomerSupportQueue.Views
{
    public class ConsoleView
    {
        public static void DisplayMenu()
        {
            Console.WriteLine("\n Customer Support Queue ");
            Console.WriteLine("1. Simple Queue");
            Console.WriteLine("2. Circular Queue");
            Console.WriteLine("3. Priority Queue");
            Console.WriteLine("4. Dequeue");
            Console.WriteLine("0. Exit");
            Console.Write("Select Queue Type: ");
        }
    }
}
