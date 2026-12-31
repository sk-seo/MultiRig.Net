//------------------------------------------------------------------------------
//                               MultiRig.Net
//
//              Copyright (c) 2026 Klaus Schrödl, DF6NP
//
//  C# port of OmniRig 2.1, Copyright (c) 2020 Stephan Andratsch,
//  sponsored by HB9RYZ, based on OmniRig, Copyright (c) 2003
//  Alex Shovkoplyas, VE3NEA. Published under the GPL with the
//  permission of HB9RYZ.
//
//  This program is free software: you can redistribute it and/or modify
//  it under the terms of the GNU General Public License as published by
//  the Free Software Foundation, either version 3 of the License, or
//  (at your option) any later version.
//
//  This program is distributed in the hope that it will be useful,
//  but WITHOUT ANY WARRANTY; without even the implied warranty of
//  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
//  GNU General Public License for more details.
//
//  You should have received a copy of the GNU General Public License
//  along with this program. If not, see <https://www.gnu.org/licenses/>.
//------------------------------------------------------------------------------

using System;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;
using MultiRig.Core;

namespace MultiRig.Forms
{
    /// <summary>Setting [MainWindow] Theme in MultiRig.Net.ini.</summary>
    internal enum ThemeMode
    {
        Light,
        Dark,
        System,
    }

    /// <summary>
    /// Light / dark appearance. WinForms has no dark mode of its own: the colors
    /// are set control by control, the menu gets its own renderer, the title bar
    /// and scroll bars use the dark mode of Windows 10 (1809 and later).
    /// Light mode resets everything to the Windows defaults.
    /// </summary>
    internal static class Theme
    {
        private const string IniSection = "MainWindow";
        private const string IniKey = "Theme";

        // dark palette
        public static readonly Color DarkBack = Color.FromArgb(32, 32, 32);
        public static readonly Color DarkSurface = Color.FromArgb(45, 45, 45);
        public static readonly Color DarkButton = Color.FromArgb(55, 55, 55);
        public static readonly Color DarkBorder = Color.FromArgb(80, 80, 80);
        public static readonly Color DarkText = Color.FromArgb(230, 230, 230);
        public static readonly Color DarkDisabledText = Color.FromArgb(140, 140, 140);
        public static readonly Color DarkHighlight = Color.FromArgb(62, 62, 66);
        public static readonly Color DarkLink = Color.FromArgb(110, 170, 255);

        /// <summary>The setting: Light, Dark or System.</summary>
        public static ThemeMode Mode { get; private set; }

        /// <summary>The effective appearance (System resolved).</summary>
        public static bool IsDark { get; private set; }

        /// <summary>Raised when the effective appearance has changed.</summary>
        public static event EventHandler Changed;

        // colors for own painting (splash, tab control)
        public static Color BackColor { get { return IsDark ? DarkBack : SystemColors.Control; } }
        public static Color SurfaceColor { get { return IsDark ? DarkSurface : SystemColors.Window; } }
        public static Color TextColor { get { return IsDark ? DarkText : SystemColors.ControlText; } }
        public static Color BorderColor { get { return IsDark ? DarkBorder : SystemColors.ControlDark; } }

        // ---------------------------------------------------------------------
        // setting
        // ---------------------------------------------------------------------

        /// <summary>Test switch [Debug] NoTheme=1: no theme code at all.</summary>
        public static bool Disabled { get; private set; }

        public static void Initialize()
        {
            try
            {
                Disabled = new IniFile(AppPaths.SettingsFile).ReadInteger("Debug", "NoTheme", 0) != 0;
            }
            catch (Exception)
            {
                Disabled = false;
            }
            if (Disabled)
            {
                Logger.Log("Theme disabled by [Debug] NoTheme=1");
                Mode = ThemeMode.Light;
                IsDark = false;
                return;
            }

            ThemeMode mode = ThemeMode.Light;
            try
            {
                string value = new IniFile(AppPaths.SettingsFile).ReadString(IniSection, IniKey, "Light").Trim();
                if (!Enum.TryParse(value, true, out mode) || !Enum.IsDefined(typeof(ThemeMode), mode))
                    mode = ThemeMode.Light;
            }
            catch (Exception)
            {
                mode = ThemeMode.Light;
            }

            Mode = mode;
            IsDark = Resolve(mode);
            SystemEvents.UserPreferenceChanged += SystemEvents_UserPreferenceChanged;
        }

        public static void Select(ThemeMode mode)
        {
            if (Disabled)
                return;
            Mode = mode;
            try
            {
                AppPaths.EnsureSettingsFolder();
                new IniFile(AppPaths.SettingsFile).WriteString(IniSection, IniKey, mode.ToString());
            }
            catch (Exception ex)
            {
                Logger.Log("Writing theme to INI failed: {0}", ex.Message);
            }
            Update();
        }

        private static void Update()
        {
            bool dark = Resolve(Mode);
            if (dark == IsDark)
                return;
            IsDark = dark;
            EventHandler handler = Changed;
            if (handler != null)
                handler(null, EventArgs.Empty);
        }

        /// <summary>Windows switched between light and dark apps.</summary>
        private static void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (Mode == ThemeMode.System && e.Category == UserPreferenceCategory.General)
                Update();
        }

        private static bool Resolve(ThemeMode mode)
        {
            if (mode == ThemeMode.Dark)
                return true;
            if (mode == ThemeMode.Light)
                return false;

            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    object value = key == null ? null : key.GetValue("AppsUseLightTheme");
                    return value is int && (int)value == 0;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        // ---------------------------------------------------------------------
        // apply
        // ---------------------------------------------------------------------

        /// <summary>Applies the current appearance to a form and all its controls.</summary>
        public static void Apply(Form form)
        {
            if (Disabled)
                return;
            bool dark = IsDark;
            form.BackColor = dark ? DarkBack : Color.Empty;
            form.ForeColor = dark ? DarkText : Color.Empty;
            ApplyChildren(form.Controls, dark);
            SetDarkTitleBar(form, dark);
            form.Invalidate(true);
        }

        private static void ApplyChildren(Control.ControlCollection controls, bool dark)
        {
            foreach (Control c in controls)
            {
                ApplyControl(c, dark);
                if (c.HasChildren)
                    ApplyChildren(c.Controls, dark);
            }
        }

        private static void ApplyControl(Control c, bool dark)
        {
            Color back = dark ? DarkBack : Color.Empty;
            Color fore = dark ? DarkText : Color.Empty;

            // menu and status bar
            var strip = c as ToolStrip;
            if (strip != null)
            {
                if (dark)
                    strip.Renderer = new DarkMenuRenderer();
                else
                    strip.RenderMode = ToolStripRenderMode.ManagerRenderMode;
                strip.BackColor = back;
                strip.ForeColor = fore;
                return;
            }

            var link = c as LinkLabel;
            if (link != null)
            {
                link.ForeColor = fore;
                link.LinkColor = dark ? DarkLink : Color.Empty;
                link.ActiveLinkColor = dark ? DarkLink : Color.Empty;
                link.VisitedLinkColor = dark ? DarkLink : Color.Empty;
                return;
            }

            var button = c as Button;
            if (button != null)
            {
                if (dark)
                {
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderColor = DarkBorder;
                    button.FlatAppearance.MouseOverBackColor = DarkHighlight;
                    button.BackColor = DarkButton;
                    button.ForeColor = DarkText;
                }
                else
                {
                    button.FlatStyle = FlatStyle.Standard;
                    button.BackColor = Color.Empty;
                    button.ForeColor = Color.Empty;
                    button.UseVisualStyleBackColor = true;
                }
                return;
            }

            var tabPage = c as TabPage;
            if (tabPage != null)
            {
                tabPage.BackColor = back;
                tabPage.ForeColor = fore;
                if (!dark)
                    tabPage.UseVisualStyleBackColor = true;
                return;
            }

            var tabs = c as TabControl;
            if (tabs != null)
            {
                SetTabControlDark(tabs, dark);
                return;
            }

            var grid = c as DataGridView;
            if (grid != null)
            {
                Color cellBack = dark ? DarkSurface : SystemColors.Window;
                Color cellText = dark ? DarkText : SystemColors.ControlText;
                grid.BackgroundColor = cellBack;
                grid.GridColor = dark ? DarkBorder : SystemColors.ControlLight;
                SetCellColors(grid.DefaultCellStyle, cellBack, cellText);
                SetCellColors(grid.ColumnHeadersDefaultCellStyle, dark ? DarkButton : SystemColors.Control, cellText);
                return;
            }

            var listBox = c as ListBox;
            if (listBox != null)
            {
                listBox.BackColor = dark ? DarkSurface : Color.Empty;
                listBox.ForeColor = fore;
                listBox.BorderStyle = dark ? BorderStyle.FixedSingle : BorderStyle.Fixed3D;
                SetControlTheme(listBox, dark ? "DarkMode_Explorer" : null);   // scroll bar
                return;
            }

            if (c is TextBox || c is NumericUpDown || c is ComboBox)
            {
                c.BackColor = dark ? DarkSurface : Color.Empty;
                c.ForeColor = fore;
                var text = c as TextBox;
                if (text != null)
                    text.BorderStyle = dark ? BorderStyle.FixedSingle : BorderStyle.Fixed3D;
                var updown = c as NumericUpDown;
                if (updown != null)
                    updown.BorderStyle = dark ? BorderStyle.FixedSingle : BorderStyle.Fixed3D;
                if (c is ComboBox)
                    SetControlTheme(c, dark ? "DarkMode_CFD" : null);
                return;
            }

            if (c is PictureBox)
                return;   // painted by its owner

            // labels, panels and everything else
            c.BackColor = c is Label ? Color.Empty : back;
            c.ForeColor = fore;
        }

        /// <summary>The table is only a display: a selected row looks like all others.</summary>
        private static void SetCellColors(DataGridViewCellStyle style, Color back, Color text)
        {
            style.BackColor = back;
            style.ForeColor = text;
            style.SelectionBackColor = back;
            style.SelectionForeColor = text;
        }

        // ---------------------------------------------------------------------
        // tab control: Windows ignores its colors, in dark mode it is drawn by us
        // ---------------------------------------------------------------------

        private static void SetTabControlDark(TabControl tabs, bool dark)
        {
            // SetStyle is protected; called this way the form can use the normal
            // TabControl and the designer does not need a class of its own
            const ControlStyles styles = ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw;
            typeof(Control).GetMethod("SetStyle", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(tabs, new object[] { styles, dark });

            tabs.Paint -= TabControl_Paint;
            if (dark)
                tabs.Paint += TabControl_Paint;
            tabs.Invalidate();
        }

        private static void TabControl_Paint(object sender, PaintEventArgs e)
        {
            var tabs = (TabControl)sender;
            Graphics g = e.Graphics;
            using (var back = new SolidBrush(DarkBack))
                g.FillRectangle(back, tabs.ClientRectangle);

            // frame around the page area
            Rectangle page = tabs.DisplayRectangle;
            page.Inflate(2, 2);
            using (var pen = new Pen(DarkBorder))
                g.DrawRectangle(pen, page.X, page.Y, page.Width - 1, page.Height - 1);

            for (int i = 0; i < tabs.TabCount; i++)
            {
                Rectangle tab = tabs.GetTabRect(i);
                bool selected = i == tabs.SelectedIndex;
                if (selected)
                    tab.Inflate(0, 2);

                using (var fill = new SolidBrush(selected ? DarkBack : DarkSurface))
                    g.FillRectangle(fill, tab);
                using (var pen = new Pen(DarkBorder))
                {
                    g.DrawLine(pen, tab.Left, tab.Bottom, tab.Left, tab.Top);
                    g.DrawLine(pen, tab.Left, tab.Top, tab.Right - 1, tab.Top);
                    g.DrawLine(pen, tab.Right - 1, tab.Top, tab.Right - 1, tab.Bottom);
                }

                // image (status LED) to the left of the text, centered together with it
                int image = tabs.TabPages[i].ImageIndex;
                if (tabs.ImageList != null && image >= 0 && image < tabs.ImageList.Images.Count)
                {
                    const int gap = 3;
                    Size size = tabs.ImageList.ImageSize;
                    int textWidth = TextRenderer.MeasureText(g, tabs.TabPages[i].Text, tabs.Font).Width;
                    int left = tab.Left + Math.Max(gap, (tab.Width - size.Width - gap - textWidth) / 2);
                    tabs.ImageList.Draw(g, left, tab.Top + (tab.Height - size.Height) / 2, image);
                    tab = Rectangle.FromLTRB(left + size.Width + gap, tab.Top, tab.Right, tab.Bottom);
                }

                TextRenderer.DrawText(g, tabs.TabPages[i].Text, tabs.Font, tab,
                    selected ? DarkText : DarkDisabledText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }
        }

        // ---------------------------------------------------------------------
        // Windows dark mode for title bar and native controls
        // ---------------------------------------------------------------------

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string subIdList);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int cx, int cy, uint flags);

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;          // Windows 10 20H1 and later
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE_OLD = 19;      // Windows 10 1809 - 1909
        private const uint SWP_FRAME = 0x0001 | 0x0002 | 0x0004 | 0x0010 | 0x0020; // NOSIZE|NOMOVE|NOZORDER|NOACTIVATE|FRAMECHANGED

        private static void SetDarkTitleBar(Form form, bool dark)
        {
            if (!form.IsHandleCreated)
            {
                form.HandleCreated -= Form_HandleCreated;
                form.HandleCreated += Form_HandleCreated;
                return;
            }

            try
            {
                int value = dark ? 1 : 0;
                if (DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref value, sizeof(int)) != 0)
                    DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE_OLD, ref value, sizeof(int));
                SetWindowPos(form.Handle, IntPtr.Zero, 0, 0, 0, 0, SWP_FRAME);   // repaint the frame
            }
            catch (Exception)
            {
                // older Windows: light title bar, no problem
            }
        }

        private static void Form_HandleCreated(object sender, EventArgs e)
        {
            var form = (Form)sender;
            form.HandleCreated -= Form_HandleCreated;
            SetDarkTitleBar(form, IsDark);
        }

        private static void SetControlTheme(Control c, string subAppName)
        {
            if (!c.IsHandleCreated)
            {
                // the handle is created later (window not shown yet): apply it then
                EventHandler handler = null;
                handler = (sender, e) =>
                {
                    c.HandleCreated -= handler;
                    SetControlTheme(c, subAppName);
                };
                c.HandleCreated += handler;
                return;
            }
            try
            {
                SetWindowTheme(c.Handle, subAppName, null);
            }
            catch (Exception)
            {
                // uxtheme not available: default look
            }
        }
    }

    // =========================================================================
    // menu
    // =========================================================================

    /// <summary>Dark menu and status bar: colors from DarkColorTable, text, arrows and check marks light.</summary>
    internal sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        public DarkMenuRenderer() : base(new DarkColorTable())
        {
            RoundedEdges = false;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Theme.DarkText : Theme.DarkDisabledText;
            base.OnRenderItemText(e);
        }

        /// <summary>Status bar: one dark line at the top instead of the white one.</summary>
        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (!(e.ToolStrip is StatusStrip))
            {
                base.OnRenderToolStripBorder(e);
                return;
            }
            using (var pen = new Pen(Theme.DarkBorder))
                e.Graphics.DrawLine(pen, 0, 0, e.ToolStrip.Width, 0);
        }

        /// <summary>Status bar: separator between the panes.</summary>
        protected override void OnRenderToolStripStatusLabelBackground(ToolStripItemRenderEventArgs e)
        {
            var label = e.Item as ToolStripStatusLabel;
            if (label == null || (label.BorderSides & ToolStripStatusLabelBorderSides.Left) == 0)
                return;
            using (var pen = new Pen(Theme.DarkBorder))
                e.Graphics.DrawLine(pen, 0, 0, 0, label.Height - 1);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = Theme.DarkText;
            base.OnRenderArrow(e);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            Rectangle r = e.ImageRectangle;
            using (var back = new SolidBrush(Theme.DarkHighlight))
                e.Graphics.FillRectangle(back, r);

            // check mark
            var oldMode = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var pen = new Pen(Theme.DarkText, 2f))
            {
                e.Graphics.DrawLines(pen, new[]
                {
                    new PointF(r.Left + r.Width * 0.22f, r.Top + r.Height * 0.52f),
                    new PointF(r.Left + r.Width * 0.42f, r.Top + r.Height * 0.72f),
                    new PointF(r.Left + r.Width * 0.78f, r.Top + r.Height * 0.30f),
                });
            }
            e.Graphics.SmoothingMode = oldMode;
        }
    }

    internal sealed class DarkColorTable : ProfessionalColorTable
    {
        public override Color MenuStripGradientBegin { get { return Theme.DarkBack; } }
        public override Color MenuStripGradientEnd { get { return Theme.DarkBack; } }
        public override Color StatusStripGradientBegin { get { return Theme.DarkBack; } }
        public override Color StatusStripGradientEnd { get { return Theme.DarkBack; } }
        public override Color ToolStripDropDownBackground { get { return Theme.DarkSurface; } }
        public override Color ImageMarginGradientBegin { get { return Theme.DarkSurface; } }
        public override Color ImageMarginGradientMiddle { get { return Theme.DarkSurface; } }
        public override Color ImageMarginGradientEnd { get { return Theme.DarkSurface; } }
        public override Color MenuBorder { get { return Theme.DarkBorder; } }
        public override Color MenuItemBorder { get { return Theme.DarkHighlight; } }
        public override Color MenuItemSelected { get { return Theme.DarkHighlight; } }
        public override Color MenuItemSelectedGradientBegin { get { return Theme.DarkHighlight; } }
        public override Color MenuItemSelectedGradientEnd { get { return Theme.DarkHighlight; } }
        public override Color MenuItemPressedGradientBegin { get { return Theme.DarkSurface; } }
        public override Color MenuItemPressedGradientMiddle { get { return Theme.DarkSurface; } }
        public override Color MenuItemPressedGradientEnd { get { return Theme.DarkSurface; } }
        public override Color SeparatorDark { get { return Theme.DarkBorder; } }
        public override Color SeparatorLight { get { return Theme.DarkSurface; } }
        public override Color CheckBackground { get { return Theme.DarkHighlight; } }
        public override Color CheckSelectedBackground { get { return Theme.DarkHighlight; } }
        public override Color CheckPressedBackground { get { return Theme.DarkHighlight; } }
    }

    // =========================================================================
    // status LED
    // =========================================================================

    /// <summary>
    /// Status LED of a rig in the table and in the tab captions:
    /// green = on-line, red = configured but not connected, gray = not configured (NONE).
    /// </summary>
    internal static class StatusLed
    {
        /// <summary>The LED in the table is a character, its color is the color of the cell.</summary>
        public const string Symbol = "\u25CF";

        public static readonly Color Gray = Color.FromArgb(150, 150, 150);
        public static readonly Color Red = Color.FromArgb(220, 50, 50);
        public static readonly Color Green = Color.FromArgb(40, 175, 70);

        public static Color ColorOf(RigCtlStatus status)
        {
            switch (status)
            {
                case RigCtlStatus.OnLine: return Green;
                case RigCtlStatus.NotConfigured: return Gray;
                default: return Red;    // disabled, port not available, not responding
            }
        }

        /// <summary>Index in the list from CreateImageList.</summary>
        public static int ImageIndex(RigCtlStatus status)
        {
            switch (status)
            {
                case RigCtlStatus.OnLine: return 2;
                case RigCtlStatus.NotConfigured: return 0;
                default: return 1;
            }
        }

        /// <summary>LED images for the tab captions: 0 = gray, 1 = red, 2 = green.</summary>
        public static ImageList CreateImageList(System.ComponentModel.IContainer container)
        {
            var list = new ImageList(container)
            {
                ColorDepth = ColorDepth.Depth32Bit,
                ImageSize = new Size(12, 12),
            };
            foreach (Color color in new[] { Gray, Red, Green })
            {
                var image = new Bitmap(12, 12);
                using (Graphics g = Graphics.FromImage(image))
                using (var brush = new SolidBrush(color))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.FillEllipse(brush, 1, 1, 9, 9);
                }
                list.Images.Add(image);
            }
            return list;
        }
    }
}
