using System;
using System.IO;
using CompanyHierarchy.Controller;
using CompanyHierarchy.View;

namespace CompanyHierarchy
{
    class Program
    {
        public static void Main(string[] args)
        {
            string currentDir = Directory.GetCurrentDirectory();
            string filePath = Path.Combine(currentDir, "Data", "Corporate_Employee_Dataset.csv");

            CompanyController controller = new CompanyController();
            CompanyView view = new CompanyView();

            controller.LoadEmployees(filePath);
            controller.BuildTrees();
            controller.DeleteFromBST();

            Console.WriteLine("\n BST Traversals");
            view.DisplayTraversals(controller.bst.Root, controller.bst);

            Console.WriteLine("\nAVL Traversals");
            view.DisplayTraversals(controller.avl.Root, controller.avl);

            Console.WriteLine("\nProgram finished successfully!");
        }
    }
}