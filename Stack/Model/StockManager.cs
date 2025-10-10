using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace StockStackMVC.Model
{
    public class StockManager
    {
        private Stack<Stock> stockStack = new Stack<Stock>();
        private Stack<Stock> undoStack = new Stack<Stock>();
        private Stack<Stock> redoStack = new Stack<Stock>();

        public void LoadStocks(string filePath)
        {
            var lines = File.ReadAllLines(filePath).Skip(1);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                Stock s = new Stock();
                s.Date = DateTime.Parse(parts[0]);
                s.Symbol = parts[1];
                double adj, close, high, low, open;
                long vol;
                double.TryParse(parts[2], out adj);
                double.TryParse(parts[3], out close);
                double.TryParse(parts[4], out high);
                double.TryParse(parts[5], out low);
                double.TryParse(parts[6], out open);
                long.TryParse(parts[7], out vol);
                s.AdjClose = adj;
                s.Close = close;
                s.High = high;
                s.Low = low;
                s.Open = open;
                s.Volume = vol;
                stockStack.Push(s);
            }
        }


        public void AddStock(Stock stock)
        {
            stockStack.Push(stock);
            undoStack.Push(stock);
            redoStack.Clear();
        }

        public void Undo()
        {
            if (stockStack.Count > 0)
                redoStack.Push(stockStack.Pop());
        }

        public void Redo()
        {
            if (redoStack.Count > 0)
                stockStack.Push(redoStack.Pop());
        }

        public Stock GetMaxPrice(DateTime start, DateTime end)
        {
            var filtered = stockStack.Where(s => s.Date >= start && s.Date <= end).ToList();
            Stack<Stock> monoStack = new Stack<Stock>();
            foreach (var s in filtered)
            {
                while (monoStack.Count > 0 && monoStack.Peek().High < s.High)
                    monoStack.Pop();
                monoStack.Push(s);
            }
            return monoStack.Peek();
        }

        public Stock GetMinPrice(DateTime start, DateTime end)
        {
            var filtered = stockStack.Where(s => s.Date >= start && s.Date <= end).ToList();
            Stack<Stock> monoStack = new Stack<Stock>();
            foreach (var s in filtered)
            {
                while (monoStack.Count > 0 && monoStack.Peek().Low > s.Low)
                    monoStack.Pop();
                monoStack.Push(s);
            }
            return monoStack.Peek();
        }

        public List<Stock> GetAllStocks() => stockStack.ToList();
    }
}
