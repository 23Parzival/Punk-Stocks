using Punk_Stocks.Services;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Punk_Stocks.Forms
{
    //shows a stock's details and its price chart. opened by double-clicking a stock on the Market page
    public partial class StockInfoForm : Form
    {
        //history is the stock's saved prices, oldest first
        internal StockInfoForm(Stock stock, List<PriceHistory> history)
        {
            InitializeComponent();

            List<decimal> prices = history.Select(h => h.Price).ToList();
            prices.Add(stock.CurrentPrice);
            decimal first = prices[0];
            decimal change = first == 0 ? 0 : (stock.CurrentPrice - first) / first;

            Text = LanguageManager.Get("Info_Title");
            nameLabel.Text = stock.Symbol + " - " + stock.CompanyName;
            statsLabel.Text = LanguageManager.Format("Info_Stats",
                stock.Sector,
                stock.CurrentPrice.ToString("C2"),
                stock.Volatility.ToString("P2"),
                stock.DividendYield.ToString("P2"),
                prices.Min().ToString("C2"),
                prices.Max().ToString("C2"),
                change.ToString("+0.00%;-0.00%;0.00%"));
            closeButton.Text = LanguageManager.Get("Common_Close");

            Series series = priceChart.Series["Price"];
            foreach (PriceHistory point in history)
                series.Points.AddXY(point.RecordedAt, point.Price);

            ThemeManager.Apply(this);
        }
    }
}
