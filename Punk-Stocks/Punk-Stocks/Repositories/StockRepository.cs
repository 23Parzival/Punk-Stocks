using System;
using System.Collections.Generic;
using System.Linq;

namespace Punk_Stocks.Repositories
{
    internal class StockRepository
    {
        public List<Stock> GetAll()
        {
            using (var db = new PunkStocksDBEntities())
            {
                return db.Stocks.AsNoTracking().OrderBy(s => s.Symbol).ToList();
            }
        }

        public Stock Find(PunkStocksDBEntities db, int stockId)
        {
            return db.Stocks.Find(stockId);
        }

        public bool SymbolExists(string symbol, int exceptStockId)
        {
            using (var db = new PunkStocksDBEntities())
            {
                return db.Stocks.Any(s => s.Symbol == symbol && s.StockID != exceptStockId);
            }
        }

        public void Add(Stock stock)
        {
            using (var db = new PunkStocksDBEntities())
            {
                db.Stocks.Add(stock);
                db.PriceHistories.Add(new PriceHistory { Stock = stock, Price = stock.CurrentPrice, RecordedAt = DateTime.Now });
                db.SaveChanges();
            }
        }

        public void Update(Stock changed)
        {
            using (var db = new PunkStocksDBEntities())
            {
                Stock stock = db.Stocks.Find(changed.StockID);
                if (stock == null)
                    return;

                if (stock.CurrentPrice != changed.CurrentPrice)
                    db.PriceHistories.Add(new PriceHistory { StockID = stock.StockID, Price = changed.CurrentPrice, RecordedAt = DateTime.Now });

                stock.Symbol = changed.Symbol;
                stock.CompanyName = changed.CompanyName;
                stock.Sector = changed.Sector;
                stock.CurrentPrice = changed.CurrentPrice;
                stock.Volatility = changed.Volatility;
                stock.DividendYield = changed.DividendYield;
                stock.Description = changed.Description;
                db.SaveChanges();
            }
        }

        //new prices and their history points saved together
        public void SavePrices(Dictionary<int, decimal> prices, List<PriceHistory> history)
        {
            using (var db = new PunkStocksDBEntities())
            {
                foreach (Stock stock in db.Stocks)
                {
                    decimal price;
                    if (prices.TryGetValue(stock.StockID, out price))
                        stock.CurrentPrice = price;
                }

                db.PriceHistories.AddRange(history);
                db.SaveChanges();
            }
        }
    }
}
