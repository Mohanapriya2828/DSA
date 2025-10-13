using System;
using RecursiveAlgorithms.Controllers;

namespace RecursiveAlgorithms
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Recursive Algorithms Menu ===");
            Console.WriteLine("1. Factorial");
            Console.WriteLine("2. Tower of Hanoi");
            Console.WriteLine("3. Recursive Tree Traversal");
            Console.Write("Enter choice: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter number: ");
                    int num = int.Parse(Console.ReadLine());
                    var factorialController = new FactorialController(num);
                    factorialController.Run();
                    break;

                case 2:
                    Console.Write("Enter number of disks: ");
                    int disks = int.Parse(Console.ReadLine());
                    var hanoiController = new TowerOfHanoiController(disks);
                    hanoiController.Run();
                    break;

                case 3:
                    var treeController = new TreeTraversalController();
                    treeController.Run();
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }
}
