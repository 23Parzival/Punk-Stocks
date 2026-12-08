using Punk_Stocks.Models.Enums;
using Punk_Stocks.Repositories;
using Punk_Stocks.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Punk_Stocks.Panels
{
    public partial class HistoryPanel : UserControl, IContentPanel
    {
        //0 is all types
        private const int BuyType = 1;
        private const int SellType = 2;
        private const int DividendType = 3;

        private readonly TransactionRepository transactionRepository = new TransactionRepository();
        private readonly DividendRepository dividendRepository = new DividendRepository();

        private List<HistoryRow> rows = new List<HistoryRow>();

        public HistoryPanel()
        {
            InitializeComponent();
            PanelStyle.StyleGrid(historyGrid);
            ApplyLanguage();
        }

        public void ApplyLanguage()
        {
            titleLabel.Text = LanguageManager.Get("Nav_History");
            searchLabel.Text = LanguageManager.Get("Market_Search");
            typeLabel.Text = LanguageManager.Get("History_Type");
            fromLabel.Text = LanguageManager.Get("History_From");
            toLabel.Text = LanguageManager.Get("History_To");

            int selected = Math.Max(typeComboBox.SelectedIndex, 0);
            typeComboBox.Items.Clear();
            typeComboBox.Items.Add(LanguageManager.Get("History_AllTypes"));
            typeComboBox.Items.Add(LanguageManager.Get("Market_Buy"));
            typeComboBox.Items.Add(LanguageManager.Get("Market_Sell"));
            typeComboBox.Items.Add(LanguageManager.Get("History_Dividend"));
            typeComboBox.SelectedIndex = selected;

            dateColumn.HeaderText = LanguageManager.Get("Column_Date");
            typeColumn.HeaderText = LanguageManager.Get("Column_Type");
            symbolColumn.HeaderText = LanguageManager.Get("Column_Symbol");
            quantityColumn.HeaderText = LanguageManager.Get("Column_Quantity");
            priceColumn.HeaderText = LanguageManager.Get("Column_Price");
            totalColumn.HeaderText = LanguageManager.Get("Column_Total");

            toolTip.SetToolTip(searchTextBox, LanguageManager.Get("Tip_HistorySearch"));
            toolTip.SetToolTip(typeComboBox, LanguageManager.Get("Tip_HistoryType"));
            toolTip.SetToolTip(fromDateTimePicker, LanguageManager.Get("Tip_HistoryFrom"));
            toolTip.SetToolTip(toDateTimePicker, LanguageManager.Get("Tip_HistoryTo"));

            exportButton.Text = LanguageManager.Get("Export_Button");
            toolTip.SetToolTip(exportButton, LanguageManager.Get("Tip_ExportHistory"));
        }

        public async void RefreshData()
        {
            User user = SessionManager.CurrentUser;
            if (user == null)
                return;

            List<Transaction> transactions;
            List<Dividend> dividends;
            try
            {
                transactions = await Task.Run(() => transactionRepository.GetRecent(user.UserID, int.MaxValue));
                dividends = await Task.Run(() => dividendRepository.GetForUser(user.UserID));
            }
            catch (Exception ex)
            {
                PanelStyle.ShowLoadError(ex);
                return;
            }

            //the window can be closed (log out) while the data is loading
            if (IsDisposed)
                return;

            //trades and dividends in one list, newest first
            var trades = transactions.Select(t => new HistoryRow
            {
                Kind = t.TransactionType == (int)TransactionType.Buy ? BuyType : SellType,
                ExecutedAt = t.ExecutedAt,
                Type = LanguageManager.Get(t.TransactionType == (int)TransactionType.Buy ? "Market_Buy" : "Market_Sell"),
                Symbol = t.Stock.Symbol,
                Quantity = t.Quantity,
                PricePerShare = t.PricePerShare,
                Total = t.PricePerShare * t.Quantity
            });
            var payouts = dividends.Select(d => new HistoryRow
            {
                Kind = DividendType,
                ExecutedAt = d.PaidAt,
                Type = LanguageManager.Get("History_Dividend"),
                Symbol = d.Stock.Symbol,
                Total = d.Amount
            });

            rows = trades.Concat(payouts).OrderByDescending(r => r.ExecutedAt).ToList();
            ApplyFilters();
        }

        private void exportButton_Click(object sender, EventArgs e)
        {
            PanelStyle.ExportCsv(historyGrid, "punk-stocks-history.csv");
        }

        private void ApplyFilters()
        {
            string search = searchTextBox.Text.Trim();
            int type = typeComboBox.SelectedIndex;

            IEnumerable<HistoryRow> shown = rows;
            if (search != "")
                shown = shown.Where(r => r.Symbol.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
            if (type > 0)
                shown = shown.Where(r => r.Kind == type);

            if (fromDateTimePicker.Checked)
                shown = shown.Where(r => r.ExecutedAt >= fromDateTimePicker.Value.Date);
            if (toDateTimePicker.Checked)
                shown = shown.Where(r => r.ExecutedAt < toDateTimePicker.Value.Date.AddDays(1));

            historyGrid.DataSource = shown.ToList();
        }

        private void filter_Changed(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private class HistoryRow
        {
            public int Kind { get; set; }
            public DateTime ExecutedAt { get; set; }
            public string Type { get; set; }
            public string Symbol { get; set; }
            public int? Quantity { get; set; }
            public decimal? PricePerShare { get; set; }
            public decimal Total { get; set; }
        }
    }
}
