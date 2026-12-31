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
using System.Windows.Forms;

namespace MultiRig.Forms
{
    /// <summary>
    /// TabControl that can draw itself dark. The native TabControl cannot be
    /// colored; in dark mode the whole control (tabs and frame) is painted here,
    /// in light mode Windows paints it as usual.
    /// </summary>
    public class ThemedTabControl : TabControl
    {
        private bool _darkMode;

        public ThemedTabControl()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool DarkMode
        {
            get { return _darkMode; }
            set
            {
                if (_darkMode == value)
                    return;
                _darkMode = value;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, value);
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (!_darkMode)
            {
                base.OnPaint(e);
                return;
            }

            Graphics g = e.Graphics;
            using (var back = new SolidBrush(Theme.DarkBack))
                g.FillRectangle(back, ClientRectangle);

            // frame around the page area
            Rectangle page = DisplayRectangle;
            page.Inflate(2, 2);
            using (var pen = new Pen(Theme.DarkBorder))
                g.DrawRectangle(pen, page.X, page.Y, page.Width - 1, page.Height - 1);

            for (int i = 0; i < TabCount; i++)
            {
                Rectangle tab = GetTabRect(i);
                bool selected = i == SelectedIndex;
                if (selected)
                    tab.Inflate(0, 2);

                using (var fill = new SolidBrush(selected ? Theme.DarkBack : Theme.DarkSurface))
                    g.FillRectangle(fill, tab);
                using (var pen = new Pen(Theme.DarkBorder))
                {
                    g.DrawLine(pen, tab.Left, tab.Bottom, tab.Left, tab.Top);
                    g.DrawLine(pen, tab.Left, tab.Top, tab.Right - 1, tab.Top);
                    g.DrawLine(pen, tab.Right - 1, tab.Top, tab.Right - 1, tab.Bottom);
                }

                // image (status LED) to the left of the text, centered together with it
                int image = TabPages[i].ImageIndex;
                if (ImageList != null && image >= 0 && image < ImageList.Images.Count)
                {
                    const int gap = 3;
                    Size size = ImageList.ImageSize;
                    int textWidth = TextRenderer.MeasureText(g, TabPages[i].Text, Font).Width;
                    int left = tab.Left + Math.Max(gap, (tab.Width - size.Width - gap - textWidth) / 2);
                    ImageList.Draw(g, left, tab.Top + (tab.Height - size.Height) / 2, image);
                    tab = Rectangle.FromLTRB(left + size.Width + gap, tab.Top, tab.Right, tab.Bottom);
                }

                TextRenderer.DrawText(g, TabPages[i].Text, Font, tab,
                    selected ? Theme.DarkText : Theme.DarkDisabledText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }
        }
    }
}
