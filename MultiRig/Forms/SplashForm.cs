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
using MultiRig.Core;

namespace MultiRig.Forms
{
    /// <summary>
    /// Small start window without title bar: progress bar with the name of
    /// the rig file currently being loaded (like the splash of OmniRig 2.1).
    /// </summary>
    public partial class SplashForm : Form
    {
        private int _percent;
        private string _text = string.Empty;

        public SplashForm()
        {
            InitializeComponent();
            lblTitle.Text = Lang.T("Splash.Title");
            Theme.Apply(this);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // thin frame, the window has no border
            ControlPaint.DrawBorder(e.Graphics, ClientRectangle, Color.Gray, ButtonBorderStyle.Solid);
        }

        /// <summary>Update progress (0..100) and text and repaint immediately.</summary>
        public void ShowNextStep(int percent, string text)
        {
            _percent = Math.Max(0, Math.Min(100, percent));
            _text = text ?? string.Empty;
            picProgress.Refresh();
        }

        private void picProgress_Paint(object sender, PaintEventArgs e)
        {
            Rectangle r = picProgress.ClientRectangle;
            Graphics g = e.Graphics;

            g.Clear(Theme.SurfaceColor);

            // filled part
            int width = (r.Width - 2) * _percent / 100;
            if (width > 0)
            {
                using (var brush = new SolidBrush(Color.FromArgb(6, 176, 37)))
                    g.FillRectangle(brush, 1, 1, width, r.Height - 2);
            }

            // frame
            using (var pen = new Pen(Color.FromArgb(160, 160, 160)))
                g.DrawRectangle(pen, 0, 0, r.Width - 1, r.Height - 1);

            // text inside the bar
            TextRenderer.DrawText(g, _text, picProgress.Font, r, Theme.TextColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
        }
    }
}
