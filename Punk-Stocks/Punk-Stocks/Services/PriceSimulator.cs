using Punk_Stocks.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Punk_Stocks.Services
{
    //moves every stock price on a timer, and catches up the time the app was closed
    internal class PriceSimulator
    {
        public static readonly TimeSpan TickInterval = TimeSpan.FromSeconds(10);

        //one real hour counts as one simulated day
        private static readonly TimeSpan SimulatedDay = TimeSpan.FromHours(1);

        //small upward trend so the market grows over time. 0.08 = about 8% growth per simulated year of 252 trading days
        private const double YearlyTrend = 0.08;
        private const double TradingDaysPerYear = 252;

        //history is saved less often than prices change to keep the table small
        private static readonly TimeSpan HistoryInterval = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan CatchUpHistoryInterval = TimeSpan.FromHours(1);

        private static readonly TimeSpan MaxCatchUp = TimeSpan.FromDays(10);
        private static readonly TimeSpan HistoryKept = TimeSpan.FromDays(30);
        private static readonly TimeSpan CleanupInterval = TimeSpan.FromDays(1);

        private const decimal MinPrice = 0.01m;

        public static readonly int[] Speeds = { 0, 1, 2, 5, 10 };

        //set from the admin panel and read on the timer thread. resets to 1 when the app restarts
        private static volatile int speed = 1;
        public static int Speed
        {
            get { return speed; }
            set { speed = value; }
        }

        private readonly StockRepository stockRepository = new StockRepository();
        private readonly PriceHistoryRepository historyRepository = new PriceHistoryRepository();
        private readonly DividendService dividendService = new DividendService();
        private readonly Random random = new Random();

        private DateTime lastHistory = DateTime.MinValue;
        private DateTime lastCleanup = DateTime.MinValue;
        private DateTime lastDividendCheck = DateTime.MinValue;
        private DateTime lastEventCheck = DateTime.MinValue;

        //replays the ticks missed while the app was closed (up to MaxCatchUp)
        public SimulationResult CatchUp()
        {
            DateTime now = DateTime.Now;
            DateTime? lastRecorded = historyRepository.GetLastRecorded();
            var result = new SimulationResult();

            if (lastRecorded.HasValue)
            {
                DateTime start = lastRecorded.Value > now - MaxCatchUp ? lastRecorded.Value : now - MaxCatchUp;
                long tickCount = (now - start).Ticks / TickInterval.Ticks;

                if (tickCount > 0)
                    result.Events = Simulate(start, now, tickCount, CatchUpHistoryInterval);

                //dividends that came due while the app was closed
                result.DividendsPaid = dividendService.PayDue(start, now);
            }

            lastHistory = now;
            lastDividendCheck = now;
            lastEventCheck = now;
            Cleanup(now);
            return result;
        }

        //runs every TickInterval while the app is open
        public SimulationResult Tick()
        {
            DateTime now = DateTime.Now;
            int tickSpeed = Speed;

            if (tickSpeed == 0)
            {
                lastEventCheck = now;
                return new SimulationResult();
            }

            bool recordHistory = now - lastHistory >= HistoryInterval;

            List<Stock> stocks = stockRepository.GetAll();
            var prices = new Dictionary<int, decimal>();
            var history = new List<PriceHistory>();

            if (lastEventCheck == DateTime.MinValue)
                lastEventCheck = now;

            List<MarketEvent> events = MarketEventService.Between(lastEventCheck, now, stocks.Count);
            lastEventCheck = now;

            MarketEvent manual = MarketEventService.TakeManual(now, stocks.Count);
            if (manual != null)
                events.Add(manual);

            if (events.Count > 0)
                recordHistory = true;

            foreach (Stock stock in stocks)
            {
                double next = Step((double)stock.CurrentPrice, (double)stock.Volatility, tickSpeed);
                foreach (MarketEvent marketEvent in events.Where(e => stocks[e.StockIndex] == stock))
                    next = ApplyEvent(marketEvent, stock, next);

                decimal price = ToPrice(next);
                prices[stock.StockID] = price;

                if (recordHistory)
                    history.Add(new PriceHistory { StockID = stock.StockID, Price = price, RecordedAt = now });
            }

            stockRepository.SavePrices(prices, history);

            if (recordHistory)
                lastHistory = now;

            if (now - lastCleanup >= CleanupInterval)
                Cleanup(now);

            //if CatchUp never ran, start counting from now instead of paying from year 1
            if (lastDividendCheck == DateTime.MinValue)
                lastDividendCheck = now;

            var result = new SimulationResult { Events = events };
            result.DividendsPaid = dividendService.PayDue(lastDividendCheck, now);
            lastDividendCheck = now;
            return result;
        }

        //returns the market events that happened between start and end
        private List<MarketEvent> Simulate(DateTime start, DateTime end, long tickCount, TimeSpan historyInterval)
        {
            List<Stock> stocks = stockRepository.GetAll();
            List<MarketEvent> events = MarketEventService.Between(start, end, stocks.Count);
            int nextEvent = 0;

            //kept as double between ticks so small moves are not lost to rounding
            Dictionary<int, double> prices = stocks.ToDictionary(s => s.StockID, s => (double)s.CurrentPrice);
            var history = new List<PriceHistory>();
            DateTime nextHistory = start + historyInterval;

            for (long i = 1; i <= tickCount; i++)
            {
                DateTime time = start + TimeSpan.FromTicks(TickInterval.Ticks * i);

                foreach (Stock stock in stocks)
                    prices[stock.StockID] = Math.Max((double)MinPrice, Step(prices[stock.StockID], (double)stock.Volatility, 1));

                while (nextEvent < events.Count && (events[nextEvent].Time <= time || i == tickCount))
                {
                    MarketEvent marketEvent = events[nextEvent++];
                    Stock stock = stocks[marketEvent.StockIndex];
                    prices[stock.StockID] = ApplyEvent(marketEvent, stock, prices[stock.StockID]);
                }

                //a history point every historyInterval, and always one at the end
                if (time >= nextHistory || i == tickCount)
                {
                    foreach (Stock stock in stocks)
                        history.Add(new PriceHistory { StockID = stock.StockID, Price = ToPrice(prices[stock.StockID]), RecordedAt = time });

                    nextHistory = time + historyInterval;
                }
            }

            stockRepository.SavePrices(prices.ToDictionary(p => p.Key, p => ToPrice(p.Value)), history);
            return events;
        }

        //moves the price by the event's change and remembers which stock it hit
        private static double ApplyEvent(MarketEvent marketEvent, Stock stock, double price)
        {
            marketEvent.Symbol = stock.Symbol;
            marketEvent.CompanyName = stock.CompanyName;
            return Math.Max((double)MinPrice, price * (1.0 + marketEvent.Change));
        }

        private void Cleanup(DateTime now)
        {
            historyRepository.DeleteOlderThan(now - HistoryKept);
            lastCleanup = now;
        }

        //price * e^(trend + sigma * z). trend and sigma are both from one simulated day down to one tick
        //tickSpeed 5 makes one tick count as 5 ticks of simulated time
        private double Step(double price, double volatility, int tickSpeed)
        {
            double daysPerTick = TickInterval.TotalSeconds / SimulatedDay.TotalSeconds * tickSpeed;
            double trend = Math.Log(1.0 + YearlyTrend) / TradingDaysPerYear * daysPerTick;
            double sigma = volatility * Math.Sqrt(daysPerTick);
            return price * Math.Exp(trend + sigma * NextChange());
        }

        //random number between -1.73 and 1.73
        //sqrt(3) makes it -1..1 so the average move size matches the volatility
        private double NextChange()
        {
            return (random.NextDouble() * 2.0 - 1.0) * Math.Sqrt(3.0);
        }

        private static decimal ToPrice(double price)
        {
            return Math.Max(MinPrice, Math.Round((decimal)price, 2));
        }
    }

    internal class SimulationResult
    {
        public bool DividendsPaid { get; set; }
        public List<MarketEvent> Events { get; set; } = new List<MarketEvent>();
    }
}
