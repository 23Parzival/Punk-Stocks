using Punk_Stocks.Models.Enums;
using Punk_Stocks.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Punk_Stocks.Services
{
    //rebuilds a user's net worth over time for the dashboard chart
    internal class PortfolioService
    {
        //the chart shows the last 24 real hours (24 simulated days)
        public static readonly TimeSpan ChartRange = TimeSpan.FromHours(24);

        public static readonly TimeSpan SimulatedDay = TimeSpan.FromHours(1);

        private readonly TransactionRepository transactionRepository = new TransactionRepository();
        private readonly DividendRepository dividendRepository = new DividendRepository();
        private readonly PriceHistoryRepository priceHistoryRepository = new PriceHistoryRepository();

        //starts from the cash and holdings right now and goes backwards, undoing the trades and dividends of the last 24 hours
        public List<NetWorthPoint> GetHistory(User user, List<Holding> holdings)
        {
            DateTime now = DateTime.Now;
            DateTime from = user.CreatedAt > now - ChartRange ? user.CreatedAt : now - ChartRange;

            List<Transaction> trades = transactionRepository.GetSince(user.UserID, from);
            List<Dividend> dividends = dividendRepository.GetSince(user.UserID, from);

            //stocks owned now, plus stocks traded in the range that may have been sold since
            List<int> stockIds = holdings.Select(h => h.StockID).Union(trades.Select(t => t.StockID)).ToList();
            List<PriceHistory> prices = priceHistoryRepository.GetSince(stockIds, from);

            var replay = new Replay(user.CashBalance, holdings, trades, dividends);
            var points = new List<NetWorthPoint> { new NetWorthPoint(now, replay.NetWorth()) };

            //every stock gets a history row at the same time, so each group is one moment. newest first
            foreach (var moment in prices.GroupBy(p => p.RecordedAt).OrderByDescending(g => g.Key))
            {
                replay.UndoAfter(moment.Key);
                foreach (PriceHistory price in moment)
                    replay.SetPrice(price.StockID, price.Price);

                points.Add(new NetWorthPoint(moment.Key, replay.NetWorth()));
            }

            //no price history in the range yet: one point at the start, valued at the latest known prices
            if (points.Count == 1)
            {
                replay.UndoAfter(from);
                points.Add(new NetWorthPoint(from, replay.NetWorth()));
            }

            //oldest first for the chart
            points.Reverse();
            return points;
        }

        //net worth one simulated day ago, or the oldest point if the history is shorter than that
        public static decimal ValueOneDayAgo(List<NetWorthPoint> points)
        {
            DateTime dayAgo = DateTime.Now - SimulatedDay;
            NetWorthPoint point = points.LastOrDefault(p => p.Time <= dayAgo) ?? points.First();
            return point.Value;
        }

        private class Replay
        {
            private readonly List<Transaction> trades;
            private readonly List<Dividend> dividends;
            private readonly Dictionary<int, int> shares = new Dictionary<int, int>();
            private readonly Dictionary<int, decimal> prices = new Dictionary<int, decimal>();
            private decimal cash;
            private int nextTrade;
            private int nextDividend;

            public Replay(decimal cashNow, List<Holding> holdings, List<Transaction> trades, List<Dividend> dividends)
            {
                cash = cashNow;
                this.trades = trades;
                this.dividends = dividends;

                foreach (Holding holding in holdings)
                {
                    shares[holding.StockID] = holding.Quantity;
                    prices[holding.StockID] = holding.Stock.CurrentPrice;
                }
            }

            //undoes every trade and dividend that happened after time
            public void UndoAfter(DateTime time)
            {
                while (nextTrade < trades.Count && trades[nextTrade].ExecutedAt > time)
                {
                    Transaction t = trades[nextTrade++];
                    decimal total = t.Quantity * t.PricePerShare;
                    int owned;
                    shares.TryGetValue(t.StockID, out owned);

                    if (t.TransactionType == (int)TransactionType.Buy)
                    {
                        cash += total;
                        shares[t.StockID] = owned - t.Quantity;
                    }
                    else
                    {
                        cash -= total;
                        shares[t.StockID] = owned + t.Quantity;
                    }

                    if (!prices.ContainsKey(t.StockID))
                        prices[t.StockID] = t.PricePerShare;
                }

                while (nextDividend < dividends.Count && dividends[nextDividend].PaidAt > time)
                    cash -= dividends[nextDividend++].Amount;
            }

            public void SetPrice(int stockId, decimal price)
            {
                prices[stockId] = price;
            }

            public decimal NetWorth()
            {
                decimal value = cash;
                foreach (var owned in shares)
                {
                    decimal price;
                    if (prices.TryGetValue(owned.Key, out price))
                        value += owned.Value * price;
                }
                return value;
            }
        }
    }

    internal class NetWorthPoint
    {
        public DateTime Time { get; private set; }
        public decimal Value { get; private set; }

        public NetWorthPoint(DateTime time, decimal value)
        {
            Time = time;
            Value = value;
        }
    }
}
