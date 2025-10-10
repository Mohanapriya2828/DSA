using StockStackMVC.Model;
using System;
using System.Collections.Generic;

namespace StockStackMVC.Controller
{
    public class StockController
    {
        private StockManager manager;
        public StockController(StockManager manager) { this.manager = manager; }

        public void LoadStocks(string filePath) => manager.LoadStocks(filePath);
        public void AddStock(Stock stock) => manager.AddStock(stock);
        public void Undo() => manager.Undo();
        public void Redo() => manager.Redo();
        public Stock GetMax(DateTime start, DateTime end) => manager.GetMaxPrice(start, end);
        public Stock GetMin(DateTime start, DateTime end) => manager.GetMinPrice(start, end);
        public List<Stock> GetAll() => manager.GetAllStocks();
    }
}
