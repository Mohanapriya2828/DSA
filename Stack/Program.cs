using System;
using StockStackMVC.Model;
using StockStackMVC.View;
using StockStackMVC.Controller;

namespace StockStackMVC
{
    class Program
    {
        static void Main(string[] args)
        {
            StockManager manager = new StockManager();
            StockController controller = new StockController(manager);
            StockView view = new StockView();

            controller.LoadStocks("Data/sp500_stocks.csv");

            while (true)
            {
                Console.WriteLine("\n1. Show All Stocks");
                Console.WriteLine("2. Add Stock");
                Console.WriteLine("3. Undo");
                Console.WriteLine("4. Redo");
                Console.WriteLine("5. Max Price");
                Console.WriteLine("6. Min Price");
                Console.WriteLine("7. Exit");
                Console.Write("Choice: ");
                int ch = int.Parse(Console.ReadLine());
                switch (ch)
                {
                    case 1: view.DisplayStocks(controller.GetAll()); break;
                    case 2: controller.AddStock(view.GetStockInput()); break;
                    case 3: controller.Undo(); break;
                    case 4: controller.Redo(); break;
                    case 5:
                        var rangeMax = view.GetDateRange();
                        view.DisplayStock(controller.GetMax(rangeMax[0], rangeMax[1]));
                        break;
                    case 6:
                        var rangeMin = view.GetDateRange();
                        view.DisplayStock(controller.GetMin(rangeMin[0], rangeMin[1]));
                        break;
                    case 7: return;
                }
            }
        }
    }
}
