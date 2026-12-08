using Punk_Stocks.Models.Enums;
using Punk_Stocks.Panels;
using Punk_Stocks.Repositories;
using Punk_Stocks.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Punk_Stocks.Forms
{
    public partial class MainForm : Form
    {
        private static readonly Color SidebarColor = Color.FromArgb(30, 30, 46);
        private static readonly Color ActiveColor = Color.FromArgb(99, 102, 241);

        private readonly UserRepository userRepository = new UserRepository();
        private readonly PriceSimulator priceSimulator = new PriceSimulator();
        private readonly AlertService alertService = new AlertService();
        private readonly Dictionary<Button, UserControl> panels = new Dictionary<Button, UserControl>();

        private Button activeButton;
        private bool simulating;
        public bool LogOutRequested { get; private set; }

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            User user = SessionManager.CurrentUser;
            adminButton.Visible = user.IsAdmin;

            SessionManager.CashChanged += SessionManager_CashChanged;
            LanguageManager.LanguageChanged += LanguageManager_LanguageChanged;

            ThemeManager.SetTheme((AppTheme)user.Theme);
            ThemeManager.ThemeChanged += ThemeManager_ThemeChanged;

            ApplyLanguage();
            ApplyTheme();
            clockLabel.Text = DateTime.Now.ToString("HH:mm:ss");
            ShowPanel(dashboardButton);
            StartPriceSimulation();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            priceTimer.Stop();
            SessionManager.CashChanged -= SessionManager_CashChanged;
            LanguageManager.LanguageChanged -= LanguageManager_LanguageChanged;
            ThemeManager.ThemeChanged -= ThemeManager_ThemeChanged;
        }

        private void ApplyLanguage()
        {
            fileMenuItem.Text = LanguageManager.Get("Menu_File");
            refreshMenuItem.Text = LanguageManager.Get("Menu_Refresh");
            logOutMenuItem.Text = LanguageManager.Get("Menu_LogOut");
            exitMenuItem.Text = LanguageManager.Get("Menu_Exit");
            viewMenuItem.Text = LanguageManager.Get("Menu_View");
            lightThemeMenuItem.Text = LanguageManager.Get("Menu_LightTheme");
            darkThemeMenuItem.Text = LanguageManager.Get("Menu_DarkTheme");
            settingsMenuItem.Text = LanguageManager.Get("Menu_Settings");
            languageMenuItem.Text = LanguageManager.Get("Menu_Language");
            helpMenuItem.Text = LanguageManager.Get("Menu_Help");
            glossaryMenuItem.Text = LanguageManager.Get("Menu_Glossary");
            aboutMenuItem.Text = LanguageManager.Get("Menu_About");

            englishMenuItem.Checked = LanguageManager.Current == AppLanguage.English;
            frenchMenuItem.Checked = LanguageManager.Current == AppLanguage.French;
            spanishMenuItem.Checked = LanguageManager.Current == AppLanguage.Spanish;

            dashboardButton.Text = LanguageManager.Get("Nav_Dashboard");
            marketButton.Text = LanguageManager.Get("Nav_Market");
            holdingsButton.Text = LanguageManager.Get("Nav_Holdings");
            watchlistButton.Text = LanguageManager.Get("Nav_Watchlist");
            historyButton.Text = LanguageManager.Get("Nav_History");
            reportsButton.Text = LanguageManager.Get("Nav_Reports");
            glossaryButton.Text = LanguageManager.Get("Nav_Glossary");
            adminButton.Text = LanguageManager.Get("Nav_Admin");
            settingsButton.Text = LanguageManager.Get("Nav_Settings");

            RefreshStatusBar();

            foreach (UserControl panel in panels.Values)
                ((IContentPanel)panel).ApplyLanguage();

            toolTip.SetToolTip(dashboardButton, LanguageManager.Get("Tip_Dashboard"));
            toolTip.SetToolTip(marketButton, LanguageManager.Get("Tip_Market"));
            toolTip.SetToolTip(holdingsButton, LanguageManager.Get("Tip_Holdings"));
            toolTip.SetToolTip(watchlistButton, LanguageManager.Get("Tip_Watchlist"));
            toolTip.SetToolTip(historyButton, LanguageManager.Get("Tip_History"));
            toolTip.SetToolTip(reportsButton, LanguageManager.Get("Tip_Reports"));
            toolTip.SetToolTip(glossaryButton, LanguageManager.Get("Tip_Glossary"));
            toolTip.SetToolTip(adminButton, LanguageManager.Get("Tip_Admin"));
            toolTip.SetToolTip(settingsButton, LanguageManager.Get("Tip_Settings"));
        }

        private void LanguageManager_LanguageChanged(object sender, EventArgs e)
        {
            ApplyLanguage();
            RefreshActivePanel();
        }

        //internal so the settings panel can use it too
        internal async void ChangeLanguage(AppLanguage language)
        {
            User user = SessionManager.CurrentUser;
            if (user == null || LanguageManager.Current == language)
                return;

            LanguageManager.SetLanguage(language);
            user.Language = (int)language;

            try
            {
                await Task.Run(() => userRepository.UpdateLanguage(user.UserID, (int)language));
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.Get("Error_Save") + "\n" + ex.Message, LanguageManager.Get("Error_Title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyTheme()
        {
            ThemeManager.Apply(this);
            lightThemeMenuItem.Checked = ThemeManager.Current == AppTheme.Light;
            darkThemeMenuItem.Checked = ThemeManager.Current == AppTheme.Dark;
        }

        private void ThemeManager_ThemeChanged(object sender, EventArgs e)
        {
            ApplyTheme();
            RefreshActivePanel();
        }

        internal async void ChangeTheme(AppTheme theme)
        {
            User user = SessionManager.CurrentUser;
            if (user == null || ThemeManager.Current == theme)
                return;

            ThemeManager.SetTheme(theme);
            user.Theme = (int)theme;

            try
            {
                await Task.Run(() => userRepository.UpdateTheme(user.UserID, (int)theme));
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.Get("Error_Save") + "\n" + ex.Message, LanguageManager.Get("Error_Title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //status bar
        public void RefreshStatusBar()
        {
            User user = SessionManager.CurrentUser;
            if (user == null)
                return;

            userStatusLabel.Text = LanguageManager.Format("Status_User", user.Username);
            cashStatusLabel.Text = LanguageManager.Format("Status_Cash", user.CashBalance.ToString("C2"));

            int speed = PriceSimulator.Speed;
            marketStatusLabel.Text = speed == 0 ? LanguageManager.Get("Status_MarketPaused") : LanguageManager.Format("Status_MarketRunning", speed);
            marketStatusLabel.ForeColor = speed == 0 ? Color.DarkOrange : Color.SeaGreen;
        }

        private void SessionManager_CashChanged(object sender, EventArgs e)
        {
            RefreshStatusBar();
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            clockLabel.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        //catches up the time the app was closed, then starts the timer
        private async void StartPriceSimulation()
        {
            simulating = true;
            List<Alert> triggered = null;
            List<MarketEvent> events = null;
            try
            {
                SimulationResult result = await Task.Run(() => priceSimulator.CatchUp());
                events = result.Events;
                if (result.DividendsPaid)
                    await ReloadCash();
                triggered = await CheckAlerts();
                RefreshActivePanel();
            }
            catch (Exception ex)
            {
                PanelStyle.ShowLoadError(ex);
            }
            finally
            {
                simulating = false;
            }

            //the window can be closed (log out) while catching up
            if (IsDisposed)
                return;

            priceTimer.Interval = (int)PriceSimulator.TickInterval.TotalMilliseconds;
            priceTimer.Start();
            ShowMarketEvents(events);
            ShowTriggeredAlerts(triggered);
        }

        private async void priceTimer_Tick(object sender, EventArgs e)
        {
            if (simulating)
                return;

            simulating = true;
            List<Alert> triggered = null;
            List<MarketEvent> events = null;
            try
            {
                SimulationResult result = await Task.Run(() => priceSimulator.Tick());
                events = result.Events;
                if (result.DividendsPaid)
                    await ReloadCash();
                triggered = await CheckAlerts();
                RefreshActivePanel();
            }
            catch (Exception)
            {
                //a failed tick is skipped. the next one tries again
            }
            finally
            {
                simulating = false;
            }

            if (IsDisposed)
                return;

            //shown after simulating is false, so prices keep moving while the message is open
            ShowMarketEvents(events);
            ShowTriggeredAlerts(triggered);
        }

        //one message with every news headline
        private void ShowMarketEvents(List<MarketEvent> events)
        {
            if (events == null || events.Count == 0)
                return;

            string message = string.Join("\n", events.Select(MarketEventService.Describe));
            MessageBox.Show(message, LanguageManager.Get("Event_Title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task<List<Alert>> CheckAlerts()
        {
            User user = SessionManager.CurrentUser;
            if (user == null)
                return null;

            return await Task.Run(() => alertService.Check(user.UserID));
        }

        //one message for every alert that went off at the same time
        private void ShowTriggeredAlerts(List<Alert> triggered)
        {
            if (triggered == null || triggered.Count == 0)
                return;

            string message = string.Join("\n", triggered.Select(AlertService.Describe));
            MessageBox.Show(message, LanguageManager.Get("Alert_Title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task ReloadCash()
        {
            User user = SessionManager.CurrentUser;
            if (user == null)
                return;

            User saved = await Task.Run(() => userRepository.GetById(user.UserID));
            if (saved != null)
                SessionManager.UpdateCash(saved.CashBalance);
        }

        //sidebar nav
        private void navButton_Click(object sender, EventArgs e)
        {
            ShowPanel((Button)sender);
        }

        private void ShowPanel(Button button)
        {
            SetActiveButton(button);

            UserControl panel;
            if (!panels.TryGetValue(button, out panel))
            {
                panel = CreatePanel(button);
                panel.Dock = DockStyle.Fill;
                ThemeManager.Apply(panel);
                panels.Add(button, panel);
                contentPanel.Controls.Add(panel);
            }

            foreach (UserControl other in panels.Values)
            {
                bool shown = false;
                if (other == panel)
                {
                    shown = true;
                }
                other.Visible = shown;
            }

            ((IContentPanel)panel).RefreshData();
        }

        private UserControl CreatePanel(Button button)
        {
            if (button == marketButton)
                return new MarketPanel();
            if (button == holdingsButton)
                return new HoldingsPanel();
            if (button == watchlistButton)
                return new WatchlistPanel();
            if (button == historyButton)
                return new HistoryPanel();
            if (button == reportsButton)
                return new ReportsPanel();
            if (button == glossaryButton)
                return new GlossaryPanel();
            if (button == adminButton)
                return new AdminPanel();
            if (button == settingsButton)
                return new SettingsPanel();
            return new DashboardPanel();
        }

        private void RefreshActivePanel()
        {
            UserControl panel;
            if (activeButton != null && panels.TryGetValue(activeButton, out panel))
                ((IContentPanel)panel).RefreshData();
        }

        private void SetActiveButton(Button button)
        {
            if (activeButton != null)
                activeButton.BackColor = SidebarColor;

            activeButton = button;
            activeButton.BackColor = ActiveColor;
        }

        //menu items
        private void refreshMenuItem_Click(object sender, EventArgs e)
        {
            RefreshActivePanel();
        }

        private void logOutMenuItem_Click(object sender, EventArgs e)
        {
            LogOutRequested = true;
            Close();
        }

        private void exitMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void lightThemeMenuItem_Click(object sender, EventArgs e)
        {
            ChangeTheme(AppTheme.Light);
        }

        private void darkThemeMenuItem_Click(object sender, EventArgs e)
        {
            ChangeTheme(AppTheme.Dark);
        }

        private void englishMenuItem_Click(object sender, EventArgs e)
        {
            ChangeLanguage(AppLanguage.English);
        }

        private void frenchMenuItem_Click(object sender, EventArgs e)
        {
            ChangeLanguage(AppLanguage.French);
        }

        private void spanishMenuItem_Click(object sender, EventArgs e)
        {
            ChangeLanguage(AppLanguage.Spanish);
        }

        private void glossaryMenuItem_Click(object sender, EventArgs e)
        {
            ShowPanel(glossaryButton);
        }

        private void aboutMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(LanguageManager.Get("About_Message"), LanguageManager.Get("About_Title"),MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
