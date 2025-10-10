using System;
using System.Collections.Generic;
using StockStackMVC.Model;

namespace StockStackMVC.View
{
    public class StockView
    {
        public void DisplayStocks(List<Stock> stocks)
        {
            foreach (var s in stocks)
                Console.WriteLine($"{s.Date.ToShortDateString()} | {s.Symbol} | Adj:{s.AdjClose} | Close:{s.Close} | High:{s.High} | Low:{s.Low} | Open:{s.Open} | Volume:{s.Volume}");
        }

        public void DisplayStock(Stock stock)
        {
            if (stock != null)
                Console.WriteLine($"{stock.Date.ToShortDateString()} | {stock.Symbol} | Adj:{stock.AdjClose} | Close:{stock.Close} | High:{stock.High} | Low:{stock.Low} | Open:{stock.Open} | Volume:{stock.Volume}");
            else
                Console.WriteLine("No data found.");
        }

        public Stock GetStockInput()
        {
            Stock s = new Stock();
            Console.Write("Date (yyyy-mm-dd): "); s.Date = DateTime.Parse(Console.ReadLine());
            Console.Write("Symbol: "); s.Symbol = Console.ReadLine();
            Console.Write("Adj Close: "); s.AdjClose = double.Parse(Console.ReadLine());
            Console.Write("Close: "); s.Close = double.Parse(Console.ReadLine());
            Console.Write("High: "); s.High = double.Parse(Console.ReadLine());
            Console.Write("Low: "); s.Low = double.Parse(Console.ReadLine());
            Console.Write("Open: "); s.Open = double.Parse(Console.ReadLine());
            Console.Write("Volume: "); s.Volume = long.Parse(Console.ReadLine());
            return s;
        }

        public DateTime[] GetDateRange()
        {
            Console.Write("Start Date (yyyy-mm-dd): "); DateTime start = DateTime.Parse(Console.ReadLine());
            Console.Write("End Date (yyyy-mm-dd): "); DateTime end = DateTime.Parse(Console.ReadLine());
            return new DateTime[] { start, end };
        }
    }
}
