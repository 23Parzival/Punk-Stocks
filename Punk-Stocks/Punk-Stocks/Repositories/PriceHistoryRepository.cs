using System;
using System.Collections.Generic;
using System.Linq;

namespace Punk_Stocks.Repositories
{
    internal class PriceHistoryRepository
    {
        public DateTime? GetLastRecorded()
        {
            using (var db = new PunkStocksDBEntities())
            {
                return db.PriceHistories.Max(p => (DateTime?)p.RecordedAt);
            }
        }

        //history of the given stocks since a date, oldest first
        public List<PriceHistory> GetSince(List<int> stockIds, DateTime from)
        {
            using (var db = new PunkStocksDBEntities())
            {
                return db.PriceHistories.AsNoTracking()
                    .Where(p => stockIds.Contains(p.StockID) && p.RecordedAt >= from)
                    .OrderBy(p => p.RecordedAt)
                    .ToList();
            }
        }

        public void DeleteOlderThan(DateTime cutoff)
        {
            using (var db = new PunkStocksDBEntities())
            {
                db.Database.ExecuteSqlCommand("DELETE FROM PriceHistories WHERE RecordedAt < @p0", cutoff);
            }
        }
    }
}
