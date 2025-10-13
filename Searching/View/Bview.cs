using System;
using SearchingAlgorithms.Models;

namespace SearchingAlgorithms.Views
{
    public class BinarySearchView
    {
        public void Display(Passenger p)
        {
            if (p == null) Console.WriteLine("No passenger with that fare.");
            else Console.WriteLine($"Found: {p.PassengerId} - {p.Name} - Fare {p.Fare}");
        }
    }
}
