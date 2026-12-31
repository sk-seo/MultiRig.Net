//------------------------------------------------------------------------------
//                               MultiRig.Net
//
//              Copyright (c) 2026 Klaus Schrödl, DF6NP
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
using System.Windows.Forms;

namespace MultiRig.Core
{
    /// <summary>Voluntary donation link (PayPal). MultiRig.Net stays fully functional without donation.</summary>
    internal static class Donation
    {
        //PayPal.Me link
        public const string Url = "https://www.paypal.com/donate/?hosted_button_id=J3HAWEFNYF9Z8";

        /// <summary>Opens the donation page in the default browser.</summary>
        public static void Open()
        {
            try
            {
                Process.Start(Url);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MultiRig.Net", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}