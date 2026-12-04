using System;
using System.Collections.Generic;
using System.Linq;

namespace Punk_Stocks.Services
{
    //random news that moves one stock by a lot. at most 2 per real week
    internal class MarketEventService
    {
        private static readonly TimeSpan Week = TimeSpan.FromDays(7);

        //weeks are counted from this monday
        private static readonly DateTime FirstWeek = new DateTime(2000, 1, 3);

        private const double MinChange = 0.08;
        private const double MaxChange = 0.20;

        private const int HeadlineCount = 3;

        //events with from < Time <= to, oldest first. StockIndex is a position in a list of stockCount stocks
        public static List<MarketEvent> Between(DateTime from, DateTime to, int stockCount)
        {
            var events = new List<MarketEvent>();
            if (stockCount == 0 || to <= from)
                return events;

            for (long week = WeekNumber(from); week <= WeekNumber(to); week++)
                events.AddRange(ForWeek(week, stockCount).Where(e => e.Time > from && e.Time <= to));

            return events.OrderBy(e => e.Time).ToList();
        }

        //the headline with the stock's change
        public static string Describe(MarketEvent marketEvent)
        {
            string key = (marketEvent.Change > 0 ? "Event_Good" : "Event_Bad") + (marketEvent.Headline + 1);
            return LanguageManager.Format(key, marketEvent.CompanyName) + " (" + marketEvent.Symbol + " " + marketEvent.Change.ToString("+0.0%;-0.0%") + ")";
        }

        private static List<MarketEvent> ForWeek(long week, int stockCount)
        {
            var random = new Random((int)week);
            DateTime start = FirstWeek + TimeSpan.FromTicks(Week.Ticks * week);

            double roll = random.NextDouble();
            int count = roll < 0.25 ? 0 : roll < 0.70 ? 1 : 2;

            var events = new List<MarketEvent>();
            for (int i = 0; i < count; i++)
            {
                double size = MinChange + random.NextDouble() * (MaxChange - MinChange);
                bool good = random.Next(2) == 0;

                events.Add(new MarketEvent
                {
                    Time = start + TimeSpan.FromTicks((long)(random.NextDouble() * Week.Ticks)),
                    StockIndex = random.Next(stockCount),
                    Change = good ? size : -size,
                    Headline = random.Next(HeadlineCount)
                });
            }
            return events;
        }

        private static long WeekNumber(DateTime time)
        {
            return (time - FirstWeek).Ticks / Week.Ticks;
        }

        //an event triggered by admin
        private static readonly object manualLock = new object();
        private static readonly Random manualRandom = new Random();
        private static bool manualQueued;

        public static void QueueManual()
        {
            lock (manualLock)
                manualQueued = true;
        }

        //returns the queued event once. the lock is there because ticks run on another thread
        public static MarketEvent TakeManual(DateTime now, int stockCount)
        {
            lock (manualLock)
            {
                if (!manualQueued || stockCount == 0)
                    return null;
                manualQueued = false;

                double size = MinChange + manualRandom.NextDouble() * (MaxChange - MinChange);
                bool good = manualRandom.Next(2) == 0;

                return new MarketEvent
                {
                    Time = now,
                    StockIndex = manualRandom.Next(stockCount),
                    Change = good ? size : -size,
                    Headline = manualRandom.Next(HeadlineCount)
                };
            }
        }
    }

    internal class MarketEvent
    {
        public DateTime Time { get; set; }
        public int StockIndex { get; set; }
        public double Change { get; set; }
        public int Headline { get; set; }

        //set when event is applied
        public string Symbol { get; set; }
        public string CompanyName { get; set; }
    }
}
