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
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using MultiRig.Core;

namespace MultiRig.Forms
{
    /// <summary>Info window: version, credits and licence.</summary>
    public partial class AboutForm : Form
    {
        private const string HomepageUrl = "http://www.hb9ryz.ch/multirig/index.html";
        private const string LicenseUrl = "https://www.gnu.org/licenses/gpl-3.0.txt";

        public AboutForm()
        {
            InitializeComponent();
            ApplyLanguage();
            Theme.Apply(this);

            // embedded resource: <default namespace>.<folder>.<file name>
            try
            {
                using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("MultiRig.Resources.MultiRig_ICON.ico"))
                {
                    if (stream != null)
                        picIcon.Image = new Icon(stream, new Size(48, 48)).ToBitmap();
                }
            }
            catch (Exception)
            {
                // no icon is not a reason to fail
            }

            if (picIcon.Image == null)
                picIcon.Image = SystemIcons.Application.ToBitmap();
        }

        private void ApplyLanguage()
        {
            Version version = Assembly.GetExecutingAssembly().GetName().Version;

            Text = Lang.T("About.Title");
            lblVersion.Text = Lang.T("About.Version", string.Format("{0}.{1}.{2}", version.Major, version.Minor, version.Build));
            lblCredits.Text = Lang.T("About.Credit1") + "\r\n\r\n"
                + Lang.T("About.Credit2") + "\r\n\r\n"
                + Lang.T("About.Credit3");
            lblLicense.Text = Lang.T("About.License");
            btnOk.Text = Lang.T("Button.Ok");
            btnDonate.Text = Lang.T("Button.Donate");
            lblDonate.Text = Lang.T("Donate.Text");
        }

        private void lnkHomepage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenUrl(HomepageUrl);
        }

        private void lnkLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenUrl(LicenseUrl);
        }

        private static void OpenUrl(string url)
        {
            try
            {
                Process.Start(url);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MultiRig.Net", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

		private void btnDonate_Click(object sender, EventArgs e)
		{
            Donation.Open();
        }
	}
}
