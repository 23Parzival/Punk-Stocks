using Punk_Stocks.Models.Enums;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Punk_Stocks.Services
{
    //switches the app between light and dark by swapping colors on every control
    internal static class ThemeManager
    {
        private static readonly Color[] LightBackColors =
        {
            SystemColors.Control, //panel background
            Color.White, //cards, grids, text boxes
            SystemColors.Window, //text boxes, lists
            Color.Gainsboro, //grid and chart lines
            SystemColors.ControlDark //default grid lines
        };

        private static readonly Color[] DarkBackColors =
        {
            Color.FromArgb(24, 24, 37),
            Color.FromArgb(40, 40, 58),
            Color.FromArgb(40, 40, 58),
            Color.FromArgb(60, 60, 80),
            Color.FromArgb(70, 70, 92)
        };

        private static readonly Color[] LightTextColors =
        {
            SystemColors.ControlText, //normal text
            Color.Black, //text set to black in the designer
            Color.DimGray //card captions
        };

        private static readonly Color[] DarkTextColors =
        {
            Color.FromArgb(230, 230, 240),
            Color.FromArgb(230, 230, 240),
            Color.FromArgb(160, 160, 175)
        };

        private const int Background = 0;
        private const int Surface = 1;
        private const int Line = 3;

        public static AppTheme Current { get; private set; } = AppTheme.Light;
        public static event EventHandler ThemeChanged;

        private static bool IsDark
        {
            get { return Current == AppTheme.Dark; }
        }

        //normal text color for code that picks a color itself (PanelStyle.ProfitColor for zero)
        public static Color TextColor
        {
            get { return IsDark ? DarkTextColors[0] : SystemColors.ControlText; }
        }

        public static void SetTheme(AppTheme theme)
        {
            if (theme == Current)
                return;

            Current = theme;
            ThemeChanged?.Invoke(null, EventArgs.Empty);
        }

        //colors a control and everything inside it for the current theme
        public static void Apply(Control control)
        {
            if (control is ToolStrip)
            {
                ApplyToolStrip((ToolStrip)control);
                return;
            }

            if (control is Button)
                ApplyButton((Button)control);
            else
            {
                control.BackColor = SwapBack(control.BackColor);
                control.ForeColor = SwapText(control.ForeColor);
            }

            if (control is DataGridView)
                ApplyGrid((DataGridView)control);
            else if (control is Chart)
                ApplyChart((Chart)control);

            if (control is ScrollBar || control is ListBox || control is TextBoxBase)
                ApplyScrollBars(control);

            foreach (Control child in control.Controls)
                Apply(child);
        }

        private static void ApplyButton(Button button)
        {
            if (BackIndex(button.BackColor) < 0)
                return;

            if (IsDark)
            {
                button.UseVisualStyleBackColor = false;
                button.BackColor = DarkBackColors[Surface];
                button.ForeColor = DarkTextColors[0];
            }
            else
            {
                button.BackColor = SystemColors.Control;
                button.ForeColor = SystemColors.ControlText;
                button.UseVisualStyleBackColor = true;
            }
        }

        private static void ApplyGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = !IsDark;
            grid.ColumnHeadersBorderStyle = IsDark ? DataGridViewHeaderBorderStyle.Single : DataGridViewHeaderBorderStyle.Raised;

            grid.BackgroundColor = SwapBack(grid.BackgroundColor);
            grid.GridColor = SwapBack(grid.GridColor);
            grid.DefaultCellStyle.BackColor = SwapBack(grid.DefaultCellStyle.BackColor);
            grid.DefaultCellStyle.ForeColor = SwapText(grid.DefaultCellStyle.ForeColor);
            grid.ColumnHeadersDefaultCellStyle.BackColor = SwapBack(grid.ColumnHeadersDefaultCellStyle.BackColor);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = SwapText(grid.ColumnHeadersDefaultCellStyle.ForeColor);
        }

        private static void ApplyChart(Chart chart)
        {
            chart.BackColor = IsDark ? DarkBackColors[Surface] : Color.White;

            foreach (ChartArea area in chart.ChartAreas)
            {
                area.BackColor = Color.Transparent;
                foreach (Axis axis in area.Axes)
                {
                    axis.LineColor = SwapText(axis.LineColor);
                    axis.MajorGrid.LineColor = SwapBack(axis.MajorGrid.LineColor);
                    axis.MajorTickMark.LineColor = SwapText(axis.MajorTickMark.LineColor);
                    axis.LabelStyle.ForeColor = SwapText(axis.LabelStyle.ForeColor);
                }
            }
        }

        //menu bar and status bar
        private static void ApplyToolStrip(ToolStrip strip)
        {
            if (IsDark)
                strip.Renderer = new DarkRenderer();
            else
                strip.RenderMode = ToolStripRenderMode.ManagerRenderMode;

            strip.BackColor = SwapBack(strip.BackColor);
            strip.ForeColor = SwapText(strip.ForeColor);
            ApplyItems(strip.Items);
        }

        //menu items and their drop-down menus
        private static void ApplyItems(ToolStripItemCollection items)
        {
            foreach (ToolStripItem item in items)
            {
                item.ForeColor = SwapText(item.ForeColor);

                ToolStripDropDownItem dropDownItem = item as ToolStripDropDownItem;
                if (dropDownItem != null && dropDownItem.HasDropDownItems)
                {
                    dropDownItem.DropDown.BackColor = SwapBack(dropDownItem.DropDown.BackColor);
                    ApplyItems(dropDownItem.DropDownItems);
                }
            }
        }

        //scroll bars are drawn by Windows. "DarkMode_Explorer" is the dark style Windows 10 and 11 use in File Explorer
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string appName, string idList);

        private static void ApplyScrollBars(Control control)
        {
            control.HandleCreated -= Control_HandleCreated;
            if (control.IsHandleCreated)
                SetScrollBarTheme(control);
            else
                control.HandleCreated += Control_HandleCreated;
        }

        private static void Control_HandleCreated(object sender, EventArgs e)
        {
            SetScrollBarTheme((Control)sender);
        }

        private static void SetScrollBarTheme(Control control)
        {
            SetWindowTheme(control.Handle, IsDark ? "DarkMode_Explorer" : null, null);
            control.Invalidate();
        }

        private static Color SwapBack(Color color)
        {
            int index = BackIndex(color);
            if (index < 0)
                return color;
            return IsDark ? DarkBackColors[index] : LightBackColors[index];
        }

        private static Color SwapText(Color color)
        {
            int index = Find(color, LightTextColors, DarkTextColors);
            if (index < 0)
                return color;
            return IsDark ? DarkTextColors[index] : LightTextColors[index];
        }

        private static int BackIndex(Color color)
        {
            return Find(color, LightBackColors, DarkBackColors);
        }

        private static int Find(Color color, Color[] light, Color[] dark)
        {
            int argb = color.ToArgb();
            for (int i = 0; i < light.Length; i++)
            {
                if (light[i].ToArgb() == argb || dark[i].ToArgb() == argb)
                    return i;
            }
            return -1;
        }

        //dark colors for the menu bar, its drop-downs and the status bar
        private class DarkColorTable : ProfessionalColorTable
        {
            private static readonly Color Back = DarkBackColors[Background];
            private static readonly Color Menu = DarkBackColors[Surface];
            private static readonly Color Border = DarkBackColors[Line];
            private static readonly Color Hover = Color.FromArgb(55, 55, 80);

            public override Color MenuStripGradientBegin { get { return Back; } }
            public override Color MenuStripGradientEnd { get { return Back; } }
            public override Color StatusStripGradientBegin { get { return Back; } }
            public override Color StatusStripGradientEnd { get { return Back; } }
            public override Color ToolStripDropDownBackground { get { return Menu; } }
            public override Color ImageMarginGradientBegin { get { return Menu; } }
            public override Color ImageMarginGradientMiddle { get { return Menu; } }
            public override Color ImageMarginGradientEnd { get { return Menu; } }
            public override Color MenuBorder { get { return Border; } }
            public override Color MenuItemBorder { get { return Border; } }
            public override Color MenuItemSelected { get { return Hover; } }
            public override Color MenuItemSelectedGradientBegin { get { return Hover; } }
            public override Color MenuItemSelectedGradientEnd { get { return Hover; } }
            public override Color MenuItemPressedGradientBegin { get { return Menu; } }
            public override Color MenuItemPressedGradientMiddle { get { return Menu; } }
            public override Color MenuItemPressedGradientEnd { get { return Menu; } }
            public override Color SeparatorDark { get { return Border; } }
            public override Color SeparatorLight { get { return Border; } }
            public override Color CheckBackground { get { return Hover; } }
            public override Color CheckSelectedBackground { get { return Hover; } }
            public override Color CheckPressedBackground { get { return Hover; } }
        }

        private class DarkRenderer : ToolStripProfessionalRenderer
        {
            public DarkRenderer() : base(new DarkColorTable())
            {
            }

            //the small arrows next to sub-menus
            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
            {
                e.ArrowColor = TextColor;
                base.OnRenderArrow(e);
            }

            //status bar labels with borders are drawn with white 3D lines by default, this draws plain dark lines instead
            protected override void OnRenderLabelBackground(ToolStripItemRenderEventArgs e)
            {
                ToolStripStatusLabel label = e.Item as ToolStripStatusLabel;
                if (label == null || label.BorderSides == ToolStripStatusLabelBorderSides.None)
                {
                    base.OnRenderLabelBackground(e);
                    return;
                }

                int right = label.Width - 1;
                int bottom = label.Height - 1;
                using (var pen = new Pen(DarkBackColors[Line]))
                {
                    if ((label.BorderSides & ToolStripStatusLabelBorderSides.Left) != 0)
                        e.Graphics.DrawLine(pen, 0, 0, 0, bottom);
                    if ((label.BorderSides & ToolStripStatusLabelBorderSides.Top) != 0)
                        e.Graphics.DrawLine(pen, 0, 0, right, 0);
                    if ((label.BorderSides & ToolStripStatusLabelBorderSides.Right) != 0)
                        e.Graphics.DrawLine(pen, right, 0, right, bottom);
                    if ((label.BorderSides & ToolStripStatusLabelBorderSides.Bottom) != 0)
                        e.Graphics.DrawLine(pen, 0, bottom, right, bottom);
                }
            }
        }
    }
}
