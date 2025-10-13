using System;
using SearchingAlgorithms.Models;

namespace SearchingAlgorithms.Views
{
    public class LinearSearchView
    {
        public void Display(Passenger p)
        {
            if (p == null) Console.WriteLine("Passenger not found.");
            else Console.WriteLine($"Found: {p.PassengerId} - {p.Name} - {p.Fare}");
        }
    }
}
