using Punk_Stocks.Forms;
using Punk_Stocks.Repositories;
using Punk_Stocks.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Punk_Stocks.Panels
{
    public partial class AdminPanel : UserControl, IContentPanel
    {
        private readonly UserRepository userRepository = new UserRepository();
        private readonly StockRepository stockRepository = new StockRepository();

        private List<User> users = new List<User>();
        private List<Stock> stocks = new List<Stock>();

        private bool fillingSpeeds;

        public AdminPanel()
        {
            InitializeComponent();
            PanelStyle.StyleGrid(usersGrid);
            PanelStyle.StyleGrid(stocksGrid);
            ApplyLanguage();
            UpdateUserButtons();
            UpdateStockButtons();
        }

        public void ApplyLanguage()
        {
            titleLabel.Text = LanguageManager.Get("Nav_Admin");

            usersGroupBox.Text = LanguageManager.Get("Admin_Users");
            resetCashButton.Text = LanguageManager.Get("Admin_ResetCash");
            deleteUserButton.Text = LanguageManager.Get("Admin_DeleteUser");

            idColumn.HeaderText = LanguageManager.Get("Column_ID");
            usernameColumn.HeaderText = LanguageManager.Get("Column_Username");
            cashColumn.HeaderText = LanguageManager.Get("Column_Cash");
            adminColumn.HeaderText = LanguageManager.Get("Column_IsAdmin");
            createdColumn.HeaderText = LanguageManager.Get("Column_CreatedAt");

            marketGroupBox.Text = LanguageManager.Get("Admin_Market");
            speedLabel.Text = LanguageManager.Get("Admin_Speed");
            marketEventButton.Text = LanguageManager.Get("Admin_TriggerEvent");
            addStockButton.Text = LanguageManager.Get("Admin_AddStock");
            editStockButton.Text = LanguageManager.Get("Admin_EditStock");

            stockSymbolColumn.HeaderText = LanguageManager.Get("Column_Symbol");
            stockCompanyColumn.HeaderText = LanguageManager.Get("Column_Company");
            stockSectorColumn.HeaderText = LanguageManager.Get("Column_Sector");
            stockPriceColumn.HeaderText = LanguageManager.Get("Column_Price");
            stockVolatilityColumn.HeaderText = LanguageManager.Get("Column_Volatility");
            stockDividendColumn.HeaderText = LanguageManager.Get("Column_DividendYield");

            FillSpeeds();

            toolTip.SetToolTip(resetCashButton, LanguageManager.Get("Tip_ResetAccount"));
            toolTip.SetToolTip(deleteUserButton, LanguageManager.Get("Tip_DeleteUser"));
            toolTip.SetToolTip(speedComboBox, LanguageManager.Get("Tip_Speed"));
            toolTip.SetToolTip(marketEventButton, LanguageManager.Get("Tip_TriggerEvent"));
            toolTip.SetToolTip(addStockButton, LanguageManager.Get("Tip_AddStock"));
            toolTip.SetToolTip(editStockButton, LanguageManager.Get("Tip_EditStock"));
        }

        private void FillSpeeds()
        {
            fillingSpeeds = true;
            speedComboBox.Items.Clear();
            foreach (int speed in PriceSimulator.Speeds)
            {
                if (speed == 0)
                    speedComboBox.Items.Add(LanguageManager.Get("Admin_SpeedPaused"));
                else if (speed == 1)
                    speedComboBox.Items.Add(LanguageManager.Get("Admin_SpeedNormal"));
                else
                    speedComboBox.Items.Add(LanguageManager.Format("Admin_SpeedFaster", speed));
            }
            speedComboBox.SelectedIndex = Math.Max(0, Array.IndexOf(PriceSimulator.Speeds, PriceSimulator.Speed));
            fillingSpeeds = false;

            UpdateEventButton();
        }

        public async void RefreshData()
        {
            List<User> loadedUsers;
            List<Stock> loadedStocks;
            try
            {
                loadedUsers = await Task.Run(() => userRepository.GetAll());
                loadedStocks = await Task.Run(() => stockRepository.GetAll());
            }
            catch (Exception ex)
            {
                PanelStyle.ShowLoadError(ex);
                return;
            }

            //the window can be closed (log out) while the data is loading
            if (IsDisposed)
                return;

            BindUsers(loadedUsers);
            BindStocks(loadedStocks, null);
        }

        private void BindUsers(List<User> loaded)
        {
            User selected = SelectedUser();
            int scroll = usersGrid.FirstDisplayedScrollingRowIndex;

            users = loaded;
            usersGrid.DataSource = users;

            if (selected != null)
                SelectRow(usersGrid, users.FindIndex(u => u.UserID == selected.UserID), idColumn.Index);
            KeepScroll(usersGrid, scroll);

            UpdateUserButtons();
        }

        //selectSymbol picks that stock, otherwise the selected stock stays selected
        private void BindStocks(List<Stock> loaded, string selectSymbol)
        {
            Stock selected = SelectedStock();
            int scroll = stocksGrid.FirstDisplayedScrollingRowIndex;
            string symbol = selectSymbol ?? selected?.Symbol;

            stocks = loaded;
            stocksGrid.DataSource = stocks;

            if (symbol != null)
                SelectRow(stocksGrid, stocks.FindIndex(s => s.Symbol == symbol), stockSymbolColumn.Index);
            if (selectSymbol == null)
                KeepScroll(stocksGrid, scroll);

            UpdateStockButtons();
        }

        private static void SelectRow(DataGridView grid, int index, int columnIndex)
        {
            if (index >= 0)
                grid.CurrentCell = grid.Rows[index].Cells[columnIndex];
        }

        //stops the grids from jumping back to the top since they reload every price update
        private static void KeepScroll(DataGridView grid, int scroll)
        {
            if (scroll >= 0 && scroll < grid.RowCount)
                grid.FirstDisplayedScrollingRowIndex = scroll;
        }

        private User SelectedUser()
        {
            if (usersGrid.CurrentRow == null || usersGrid.CurrentRow.Index >= users.Count)
                return null;

            return users[usersGrid.CurrentRow.Index];
        }

        private Stock SelectedStock()
        {
            if (stocksGrid.CurrentRow == null || stocksGrid.CurrentRow.Index >= stocks.Count)
                return null;

            return stocks[stocksGrid.CurrentRow.Index];
        }

        private void UpdateUserButtons()
        {
            User user = SelectedUser();
            User current = SessionManager.CurrentUser;

            resetCashButton.Enabled = user != null;
            deleteUserButton.Enabled = user != null && !user.IsAdmin && (current == null || user.UserID != current.UserID);
        }

        private void UpdateStockButtons()
        {
            editStockButton.Enabled = SelectedStock() != null;
        }

        private void UpdateEventButton()
        {
            marketEventButton.Enabled = PriceSimulator.Speed != 0;
        }

        private void usersGrid_SelectionChanged(object sender, EventArgs e)
        {
            UpdateUserButtons();
        }

        private void stocksGrid_SelectionChanged(object sender, EventArgs e)
        {
            UpdateStockButtons();
        }

        private async void resetCashButton_Click(object sender, EventArgs e)
        {
            User user = SelectedUser();
            if (user == null)
                return;

            string title = LanguageManager.Get("Admin_ResetCash");
            if (MessageBox.Show(LanguageManager.Format("Admin_ConfirmReset", user.Username), title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            decimal? cash;
            try
            {
                cash = await Task.Run(() => userRepository.ResetAccount(user.UserID));
            }
            catch (Exception ex)
            {
                ShowSaveError(ex);
                return;
            }

            //resetting yourself changes the cash in the status bar
            if (cash.HasValue && SessionManager.CurrentUser != null && SessionManager.CurrentUser.UserID == user.UserID)
                SessionManager.UpdateCash(cash.Value);

            RefreshData();
            if (cash.HasValue)
                MessageBox.Show(LanguageManager.Format("Admin_ResetDone", user.Username, cash.Value.ToString("C2")), title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void deleteUserButton_Click(object sender, EventArgs e)
        {
            User user = SelectedUser();
            User current = SessionManager.CurrentUser;
            if (user == null || current == null)
                return;

            string title = LanguageManager.Get("Admin_DeleteUser");
            if (user.UserID == current.UserID)
            {
                MessageBox.Show(LanguageManager.Get("Admin_CannotDeleteSelf"), title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (user.IsAdmin)
            {
                MessageBox.Show(LanguageManager.Get("Admin_CannotDeleteAdmin"), title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(LanguageManager.Format("Admin_ConfirmDelete", user.Username), title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                await Task.Run(() => userRepository.Delete(user.UserID));
            }
            catch (Exception ex)
            {
                ShowSaveError(ex);
                return;
            }

            RefreshData();
        }

        private void speedComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (fillingSpeeds || speedComboBox.SelectedIndex < 0)
                return;

            PriceSimulator.Speed = PriceSimulator.Speeds[speedComboBox.SelectedIndex];
            UpdateEventButton();

            MainForm mainForm = FindForm() as MainForm;
            if (mainForm != null)
                mainForm.RefreshStatusBar();
        }

        private void marketEventButton_Click(object sender, EventArgs e)
        {
            MarketEventService.QueueManual();
            MessageBox.Show(LanguageManager.Get("Admin_EventQueued"), LanguageManager.Get("Admin_TriggerEvent"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void addStockButton_Click(object sender, EventArgs e)
        {
            EditStock(null);
        }

        private void editStockButton_Click(object sender, EventArgs e)
        {
            Stock stock = SelectedStock();
            if (stock != null)
                EditStock(stock);
        }

        private void stocksGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < stocks.Count)
                EditStock(stocks[e.RowIndex]);
        }

        //null to add
        private async void EditStock(Stock stock)
        {
            List<string> sectors = stocks.Select(s => s.Sector).Distinct().OrderBy(s => s).ToList();

            Stock changed;
            using (var form = new StockForm(stock, sectors))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;
                changed = form.Stock;
            }

            List<Stock> loaded;
            try
            {
                if (stock == null)
                    await Task.Run(() => stockRepository.Add(changed));
                else
                    await Task.Run(() => stockRepository.Update(changed));

                loaded = await Task.Run(() => stockRepository.GetAll());
            }
            catch (Exception ex)
            {
                ShowSaveError(ex);
                return;
            }

            BindStocks(loaded, changed.Symbol);
        }

        private static void ShowSaveError(Exception ex)
        {
            MessageBox.Show(LanguageManager.Get("Error_Save") + "\n" + ex.Message, LanguageManager.Get("Error_Title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
