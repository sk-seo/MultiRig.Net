//------------------------------------------------------------------------------
//                               MultiRig.Net 1.1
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
using System.IO;
using System.Windows.Forms;

namespace MultiRig.Core
{
    /// <summary>
    /// First start: creates MultiRig.Net.ini if it does not exist yet.
    ///   1. The template MultiRig.Net.default.ini next to the EXE is copied.
    ///   2. If settings of OmniRig 2.1 (preferred) or OmniRig 1.x are found,
    ///      the user is asked whether to take over the rig settings; on "Yes"
    ///      the RIGn sections are copied over the template values.
    /// Started by COM (no user present) only the template is copied.
    /// </summary>
    internal static class FirstRun
    {
        private const string TemplateFileName = "MultiRig.Net.default.ini";

        // marker for "key not present" (an empty value is a valid value)
        private const string Missing = "\u0001";

        // rig settings taken over; same key names and value indices as OmniRig
        private static readonly string[] RigKeys =
        {
            "RigTabName", "RigType", "Port", "BaudRate", "DataBits", "Parity",
            "StopBits", "RtsMode", "DtrMode", "PollMs", "TimeoutMs",
        };

        private sealed class OmniRigSource
        {
            public string Name;
            public string File;
            public int RigCount;
        }

        /// <summary>
        /// Creates the settings file on the first start. Never throws;
        /// returns what was done, for the log.
        /// </summary>
        public static List<string> CreateSettings(bool interactive)
        {
            var notes = new List<string>();
            if (File.Exists(AppPaths.SettingsFile))
                return notes;

            try
            {
                AppPaths.EnsureSettingsFolder();

                string template = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, TemplateFileName);
                if (File.Exists(template))
                {
                    File.Copy(template, AppPaths.SettingsFile, false);
                    notes.Add("Settings file created from " + template);
                }
                else
                {
                    notes.Add("Template " + template + " not found, default values are used");
                }

                if (!interactive)
                    return notes;

                OmniRigSource source = FindOmniRig();
                if (source == null)
                    return notes;

                DialogResult answer = MessageBox.Show(
                    Lang.T("FirstRun.Import", source.Name, source.File, source.RigCount),
                    Lang.T("FirstRun.Title"),
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.Yes)
                {
                    int count = Import(source);
                    notes.Add(string.Format("{0} rig(s) taken over from {1}", count, source.File));
                }
                else
                {
                    notes.Add("Settings of " + source.Name + " not taken over (user)");
                }
            }
            catch (Exception ex)
            {
                notes.Add("Creating the settings file failed: " + ex.Message);
            }
            return notes;
        }

        private static OmniRigSource FindOmniRig()
        {
            string afreet = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                @"Afreet\Products");

            var candidates = new[]
            {
                new OmniRigSource { Name = "OmniRig 2.1", RigCount = 4,
                    File = Path.Combine(afreet, @"omnirig2\omnirig2.ini") },
                new OmniRigSource { Name = "OmniRig 1.x", RigCount = 2,
                    File = Path.Combine(afreet, @"OmniRig\OmniRig.ini") },
            };

            foreach (OmniRigSource candidate in candidates)
            {
                if (File.Exists(candidate.File) && HasRigSettings(candidate))
                    return candidate;
            }
            return null;
        }

        /// <summary>True if at least one rig in the file has a rig type set.</summary>
        private static bool HasRigSettings(OmniRigSource source)
        {
            var ini = new IniFile(source.File);
            for (int rig = 1; rig <= source.RigCount; rig++)
            {
                string type = ini.ReadString("RIG" + rig, "RigType", Missing);
                if (type == Missing)
                    continue;
                type = type.Trim();
                // OmniRig writes "NONE" for a rig that is not configured
                if (type.Length > 0 && !type.Equals("NONE", StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        /// <summary>Copies the RIGn sections; returns the number of rigs taken over.</summary>
        private static int Import(OmniRigSource source)
        {
            var src = new IniFile(source.File);
            var dst = new IniFile(AppPaths.SettingsFile);
            int count = 0;

            for (int rig = 1; rig <= source.RigCount; rig++)
            {
                string section = "RIG" + rig;
                bool any = false;
                foreach (string key in RigKeys)
                {
                    string value = src.ReadString(section, key, Missing);
                    if (value == Missing)
                        continue;
                    dst.WriteString(section, key, value);
                    any = true;
                }
                if (any)
                    count++;
            }
            return count;
        }
    }
}
