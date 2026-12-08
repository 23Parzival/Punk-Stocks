using Punk_Stocks.Models.Enums;
using Punk_Stocks.Repositories;
using Punk_Stocks.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Punk_Stocks.Panels
{
    public partial class DashboardPanel : UserControl, IContentPanel
    {
        private const int RecentCount = 10;

        private readonly HoldingRepository holdingRepository = new HoldingRepository();
        private readonly TransactionRepository transactionRepository = new TransactionRepository();
        private readonly PortfolioService portfolioService = new PortfolioService();

        public DashboardPanel()
        {
            InitializeComponent();
            PanelStyle.StyleGrid(recentGrid);
            ApplyLanguage();
        }

        public void ApplyLanguage()
        {
            titleLabel.Text = LanguageManager.Get("Nav_Dashboard");
            cashCaptionLabel.Text = LanguageManager.Get("Dashboard_Cash");
            holdingsCaptionLabel.Text = LanguageManager.Get("Dashboard_HoldingsValue");
            netWorthCaptionLabel.Text = LanguageManager.Get("Dashboard_NetWorth");
            profitCaptionLabel.Text = LanguageManager.Get("Dashboard_Profit");
            dailyCaptionLabel.Text = LanguageManager.Get("Dashboard_Daily");
            performanceLabel.Text = LanguageManager.Get("Dashboard_Performance");
            recentLabel.Text = LanguageManager.Get("Dashboard_Recent");

            dateColumn.HeaderText = LanguageManager.Get("Column_Date");
            typeColumn.HeaderText = LanguageManager.Get("Column_Type");
            symbolColumn.HeaderText = LanguageManager.Get("Column_Symbol");
            quantityColumn.HeaderText = LanguageManager.Get("Column_Quantity");
            priceColumn.HeaderText = LanguageManager.Get("Column_Price");
            totalColumn.HeaderText = LanguageManager.Get("Column_Total");
        }

        public async void RefreshData()
        {
            User user = SessionManager.CurrentUser;
            if (user == null)
                return;

            List<Holding> holdings;
            List<Transaction> recent;
            List<NetWorthPoint> history;
            try
            {
                holdings = await Task.Run(() => holdingRepository.GetForUser(user.UserID));
                recent = await Task.Run(() => transactionRepository.GetRecent(user.UserID, RecentCount));
                history = await Task.Run(() => portfolioService.GetHistory(user, holdings));
            }
            catch (Exception ex)
            {
                PanelStyle.ShowLoadError(ex);
                return;
            }

            //the window can be closed (log out) while the data is loading
            if (IsDisposed)
                return;

            decimal holdingsValue = holdings.Sum(h => h.Quantity * h.Stock.CurrentPrice);
            decimal netWorth = user.CashBalance + holdingsValue;
            decimal profit = holdingsValue - holdings.Sum(h => h.Quantity * h.AvgCost);

            cashValueLabel.Text = user.CashBalance.ToString("C2");
            holdingsValueLabel.Text = holdingsValue.ToString("C2");
            netWorthValueLabel.Text = netWorth.ToString("C2");
            profitValueLabel.Text = profit.ToString("C2");
            profitValueLabel.ForeColor = PanelStyle.ProfitColor(profit);

            ShowDailyChange(netWorth, PortfolioService.ValueOneDayAgo(history));
            ShowChart(history);

            recentGrid.DataSource = recent.Select(t => new
            {
                t.ExecutedAt,
                Type = LanguageManager.Get(t.TransactionType == (int)TransactionType.Buy ? "Market_Buy" : "Market_Sell"),
                t.Stock.Symbol,
                t.Quantity,
                t.PricePerShare,
                Total = t.PricePerShare * t.Quantity
            }).ToList();
        }

        //change in net worth over the last simulated day, with the percent on a second line
        private void ShowDailyChange(decimal netWorth, decimal dayAgo)
        {
            decimal change = netWorth - dayAgo;
            decimal percent = dayAgo == 0 ? 0 : change / dayAgo;

            string sign = change > 0 ? "+" : "";
            dailyValueLabel.Text = sign + change.ToString("C2") + "\n" + percent.ToString("+0.00%;-0.00%;0.00%");
            dailyValueLabel.ForeColor = PanelStyle.ProfitColor(change);
        }

        private void ShowChart(List<NetWorthPoint> history)
        {
            Series series = performanceChart.Series["NetWorth"];
            series.Points.Clear();
            foreach (NetWorthPoint point in history)
                series.Points.AddXY(point.Time, point.Value);
        }
    }
}
