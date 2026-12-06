using Punk_Stocks.Services;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Punk_Stocks.Panels
{
    internal static class PanelStyle
    {
        public static readonly Color AccentColor = Color.FromArgb(99, 102, 241);
        public static readonly Color GainColor = Color.SeaGreen;
        public static readonly Color LossColor = Color.IndianRed;

        //grid settings for every panel
        public static void StyleGrid(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.DefaultCellStyle.SelectionBackColor = AccentColor;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        public static Color ProfitColor(decimal value)
        {
            if (value > 0)
                return GainColor;
            if (value < 0)
                return LossColor;
            return ThemeManager.TextColor;
        }

        //saves the grids columns to a .csv file
        public static void ExportCsv(DataGridView grid, string fileName)
        {
            if (grid.Rows.Count == 0)
            {
                MessageBox.Show(LanguageManager.Get("Export_Empty"), LanguageManager.Get("Export_Button"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = LanguageManager.Get("Export_Filter");
                dialog.FileName = fileName;
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                var columns = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
                var csv = new StringBuilder();
                csv.AppendLine(string.Join(",", columns.Select(c => CsvValue(c.HeaderText))));
                foreach (DataGridViewRow row in grid.Rows)
                    csv.AppendLine(string.Join(",", columns.Select(c => CsvValue(row.Cells[c.Index].FormattedValue))));

                try
                {
                    File.WriteAllText(dialog.FileName, csv.ToString(), new UTF8Encoding(true));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(LanguageManager.Get("Error_Save") + "\n" + ex.Message, LanguageManager.Get("Error_Title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string CsvValue(object value)
        {
            return "\"" + Convert.ToString(value).Replace("\"", "\"\"") + "\"";
        }

        public static void ShowLoadError(Exception ex)
        {
            MessageBox.Show(LanguageManager.Get("Error_Load") + "\n" + ex.Message, LanguageManager.Get("Error_Title"),MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
