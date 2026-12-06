using Punk_Stocks.Panels;
using Punk_Stocks.Repositories;
using Punk_Stocks.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Punk_Stocks.Forms
{
    //admin dialog to add a new stock or edit one
    public partial class StockForm : Form
    {
        private readonly StockRepository stockRepository = new StockRepository();

        private readonly int stockId;

        internal Stock Stock { get; private set; }

        internal StockForm(Stock stock, List<string> sectors)
        {
            InitializeComponent();
            sectorComboBox.Items.AddRange(sectors.ToArray());

            if (stock != null)
            {
                stockId = stock.StockID;
                symbolTextBox.Text = stock.Symbol;
                companyTextBox.Text = stock.CompanyName;
                sectorComboBox.Text = stock.Sector;
                priceNumericUpDown.Value = Clamp(priceNumericUpDown, stock.CurrentPrice);
                volatilityNumericUpDown.Value = Clamp(volatilityNumericUpDown, stock.Volatility * 100);
                dividendNumericUpDown.Value = Clamp(dividendNumericUpDown, stock.DividendYield * 100);
                descriptionTextBox.Text = stock.Description;
            }

            ApplyLanguage(stock);
            ThemeManager.Apply(this);
        }

        private void ApplyLanguage(Stock stock)
        {
            Text = stock == null ? LanguageManager.Get("Admin_AddStock") : LanguageManager.Format("Stock_EditTitle", stock.Symbol);
            symbolLabel.Text = LanguageManager.Get("Column_Symbol");
            companyLabel.Text = LanguageManager.Get("Column_Company");
            sectorLabel.Text = LanguageManager.Get("Column_Sector");
            priceLabel.Text = LanguageManager.Get("Column_Price");
            volatilityLabel.Text = LanguageManager.Get("Stock_Volatility");
            dividendLabel.Text = LanguageManager.Get("Stock_DividendYield");
            descriptionLabel.Text = LanguageManager.Get("Stock_Description");
            okButton.Text = LanguageManager.Get("Common_OK");
            cancelButton.Text = LanguageManager.Get("Common_Cancel");

            toolTip.SetToolTip(symbolTextBox, LanguageManager.Get("Tip_StockSymbol"));
            toolTip.SetToolTip(companyTextBox, LanguageManager.Get("Tip_StockCompany"));
            toolTip.SetToolTip(sectorComboBox, LanguageManager.Get("Tip_StockSector"));
            toolTip.SetToolTip(priceNumericUpDown, LanguageManager.Get("Tip_StockPrice"));
            toolTip.SetToolTip(volatilityNumericUpDown, LanguageManager.Get("Tip_StockVolatility"));
            toolTip.SetToolTip(dividendNumericUpDown, LanguageManager.Get("Tip_StockDividend"));
            toolTip.SetToolTip(descriptionTextBox, LanguageManager.Get("Tip_StockDescription"));
            toolTip.SetToolTip(okButton, LanguageManager.Get("Tip_StockSave"));
            toolTip.SetToolTip(cancelButton, LanguageManager.Get("Tip_Cancel"));
        }

        private async void okButton_Click(object sender, EventArgs e)
        {
            string symbol = symbolTextBox.Text.Trim();
            string company = companyTextBox.Text.Trim();
            string sector = sectorComboBox.Text.Trim();
            string description = descriptionTextBox.Text.Trim();

            if (symbol.Length == 0 || !symbol.All(char.IsLetterOrDigit))
            {
                ShowWarning(LanguageManager.Get("Stock_SymbolInvalid"));
                symbolTextBox.Focus();
                return;
            }
            if (company.Length == 0 || sector.Length == 0 || description.Length == 0)
            {
                ShowWarning(LanguageManager.Get("Stock_FieldsRequired"));
                return;
            }

            okButton.Enabled = false;
            bool taken;
            try
            {
                taken = await Task.Run(() => stockRepository.SymbolExists(symbol, stockId));
            }
            catch (Exception ex)
            {
                PanelStyle.ShowLoadError(ex);
                return;
            }
            finally
            {
                okButton.Enabled = true;
            }

            if (taken)
            {
                ShowWarning(LanguageManager.Format("Stock_SymbolTaken", symbol));
                symbolTextBox.Focus();
                return;
            }

            Stock = new Stock
            {
                StockID = stockId,
                Symbol = symbol,
                CompanyName = company,
                Sector = sector,
                CurrentPrice = priceNumericUpDown.Value,
                Volatility = volatilityNumericUpDown.Value / 100,
                DividendYield = dividendNumericUpDown.Value / 100,
                Description = description
            };
            DialogResult = DialogResult.OK;
        }

        private static decimal Clamp(NumericUpDown box, decimal value)
        {
            return Math.Max(box.Minimum, Math.Min(box.Maximum, value));
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
