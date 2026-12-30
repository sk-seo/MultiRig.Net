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
using System.Collections.Generic;
using System.Globalization;
using System.Management;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace MultiRig.Core
{
    /// <summary>A COM port for the port selection of the settings dialog.</summary>
    internal sealed class ComPortItem
    {
        public int Number;
        public string Description;
        public bool Present;

        public override string ToString()
        {
            string text = "COM" + Number;
            if (!Present)
                return Lang.T("Port.NotPresent", text);
            if (!string.IsNullOrEmpty(Description))
                return text + " – " + Description;
            return text;
        }
    }

    /// <summary>Lists the serial ports that exist on this computer.</summary>
    internal static class ComPortList
    {
        private static readonly Regex ComName = new Regex(@"^COM(\d+)$", RegexOptions.IgnoreCase);
        private static readonly Regex ComInName = new Regex(@"\((COM\d+)\)", RegexOptions.IgnoreCase);

        /// <summary>
        /// All present ports, sorted by number. Ports in <paramref name="alwaysInclude"/>
        /// are added as "not present" when they do not exist.
        /// </summary>
        public static List<ComPortItem> GetPorts(IEnumerable<int> alwaysInclude)
        {
            var ports = new SortedDictionary<int, ComPortItem>();

            // the ports known to Windows (like SerialPort.GetPortNames)
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DEVICEMAP\SERIALCOMM"))
                {
                    if (key != null)
                    {
                        foreach (string valueName in key.GetValueNames())
                        {
                            int number = ParseComName(key.GetValue(valueName) as string);
                            if (number > 0 && !ports.ContainsKey(number))
                                ports[number] = new ComPortItem { Number = number, Present = true };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log("Listing COM ports failed: {0}", ex.Message);
            }

            AddDescriptions(ports);

            foreach (int number in alwaysInclude)
            {
                if (number > 0 && !ports.ContainsKey(number))
                    ports[number] = new ComPortItem { Number = number, Present = false };
            }

            return new List<ComPortItem>(ports.Values);
        }

        /// <summary>Device names, e.g. "Silicon Labs CP210x USB to UART Bridge".</summary>
        private static void AddDescriptions(SortedDictionary<int, ComPortItem> ports)
        {
            if (ports.Count == 0)
                return;

            try
            {
                using (var searcher = new ManagementObjectSearcher(
                    "SELECT Name FROM Win32_PnPEntity WHERE Name LIKE '%(COM%'"))
                {
                    foreach (ManagementBaseObject obj in searcher.Get())
                    {
                        string name = obj["Name"] as string;
                        if (string.IsNullOrEmpty(name))
                            continue;

                        Match m = ComInName.Match(name);
                        if (!m.Success)
                            continue;

                        int number = ParseComName(m.Groups[1].Value);
                        ComPortItem item;
                        if (number > 0 && ports.TryGetValue(number, out item))
                            item.Description = name.Substring(0, m.Index).Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                // descriptions are optional
                Logger.Log("Reading COM port names failed: {0}", ex.Message);
            }
        }

        private static int ParseComName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return 0;
            Match m = ComName.Match(name.Trim().TrimEnd('\0'));
            int number;
            if (m.Success && int.TryParse(m.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out number))
                return number;
            return 0;
        }
    }
}
