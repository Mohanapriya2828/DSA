using System;
using TitanicArrayApp.Model;

namespace TitanicArrayApp.View
{
    public class ConsoleView
    {
        public void ShowPassenger(Passenger p)
        {
            if (p == null)
            {
                Console.WriteLine("Passenger not found.");
                return;
            }
            Console.WriteLine($"ID:{p.PassengerId} | Name:{p.Name} | Class:{p.PClass} | Age:{p.Age} | Fare:{p.Fare} | Survived:{(p.Survived == 1 ? "Yes" : "No")}");
        }

        public void ShowAllPassengers(Passenger[] passengers)
        {
            Console.WriteLine("\n--- Passenger List ---");
            foreach (var p in passengers)
            {
                ShowPassenger(p);
            }
        }

        public void ShowFrequency(string label, int survived, int notSurvived)
        {
            Console.WriteLine($"\nSurvival Analysis - {label}");
            Console.WriteLine($"Survived: {survived}");
            Console.WriteLine($"Did not Survive: {notSurvived}");
        }
        public void Display2DArray(string[,] arr)
        {
            Console.WriteLine("\nPassengerId\tName\t\tAge");
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    Console.Write(arr[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
