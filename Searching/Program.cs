using System;
using SearchingAlgorithms.Models;
using SearchingAlgorithms.Controllers;

namespace SearchingAlgorithms
{
    class Program
    {
        static void Main(string[] args)
        {
            string path = @"Data\titanic.csv";
            var dataset = new TitanicDataset(path);

            Console.WriteLine("=== Searching Algorithms ===");
            Console.WriteLine("1. Linear Search by Name");
            Console.WriteLine("2. Binary Search by Fare");
            Console.WriteLine("3. Jump Search by PassengerId");
            Console.Write("Enter choice: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter passenger name keyword: ");
                    string name = Console.ReadLine();
                    var linear = new LinearSearchController(dataset);
                    linear.Run(name);
                    break;

                case 2:
                    Console.Write("Enter Fare to search: ");
                    double fare = double.Parse(Console.ReadLine());
                    var binary = new BinarySearchController(dataset);
                    binary.Run(fare);
                    break;

                case 3:
                    Console.Write("Enter PassengerId: ");
                    int id = int.Parse(Console.ReadLine());
                    var jump = new JumpSearchController(dataset);
                    jump.Run(id);
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }
}
