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
using System.IO;
using System.Linq;

namespace MultiRig.Core
{
    /// <summary>
    /// File locations of MultiRig.Net, all below %APPDATA%\MultiRig.Net:
    ///   MultiRig.Net.ini     settings
    ///   MultiRig.Net.log     debug log
    ///   Rigs\                rig description files
    ///   Rigs\Unused\         rig files that are not loaded, see RigFilesForm
    ///   Languages\           own language files
    /// On the first start the rig files delivered with the setup are copied,
    /// see <see cref="InitializeUserFolders"/>.
    /// </summary>
    internal static class AppPaths
    {
        private static string AppData
        {
            get { return Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData); }
        }

        /// <summary>%APPDATA%\MultiRig.Net</summary>
        public static string SettingsFolder
        {
            get { return Path.Combine(AppData, "MultiRig.Net"); }
        }

        /// <summary>%APPDATA%\MultiRig.Net\MultiRig.Net.ini</summary>
        public static string SettingsFile
        {
            get { return Path.Combine(SettingsFolder, "MultiRig.Net.ini"); }
        }

        /// <summary>Debug log, written when [Debug] Log=1 or 2 in the settings file.</summary>
        public static string LogFile
        {
            get { return Path.Combine(SettingsFolder, "MultiRig.Net.log"); }
        }

        /// <summary>%APPDATA%\MultiRig.Net\Rigs: rig description files (*.ini).</summary>
        public static string RigFolder
        {
            get { return Path.Combine(SettingsFolder, "Rigs"); }
        }

        /// <summary>%APPDATA%\MultiRig.Net\Rigs\Unused: rig files that are not loaded.</summary>
        public static string UnusedRigFolder
        {
            get { return Path.Combine(RigFolder, "Unused"); }
        }

        /// <summary>Language files of the installation (next to the EXE).</summary>
        public static string ProgramLanguageFolder
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Languages"); }
        }

        /// <summary>Language files of the user, they replace files with the same code.</summary>
        public static string UserLanguageFolder
        {
            get { return Path.Combine(SettingsFolder, "Languages"); }
        }

        /// <summary>Folders searched for language files, in this order.</summary>
        public static string[] LanguageFolders
        {
            get { return new[] { ProgramLanguageFolder, UserLanguageFolder }; }
        }

        public static void EnsureSettingsFolder()
        {
            try { Directory.CreateDirectory(SettingsFolder); }
            catch (Exception) { }
        }

        // ---------------------------------------------------------------------
        // first start
        // ---------------------------------------------------------------------

        /// <summary>Rig files delivered with the setup (next to the EXE).</summary>
        private static string ProgramRigFolder
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Rigs"); }
        }

        /// <summary>
        /// Creates %APPDATA%\MultiRig.Net and the rig folder. If the rig folder
        /// and its subfolder "Unused" contain no *.ini, the rig files delivered with
        /// the setup are copied into it. Existing files are never overwritten.
        /// Never throws; returns what was done, for the log.
        /// </summary>
        public static List<string> InitializeUserFolders()
        {
            var notes = new List<string>();
            try
            {
                Directory.CreateDirectory(SettingsFolder);
                Directory.CreateDirectory(RigFolder);

                bool hasRigFiles = Directory.EnumerateFiles(RigFolder, "*.ini").Any()
                    || (Directory.Exists(UnusedRigFolder) && Directory.EnumerateFiles(UnusedRigFolder, "*.ini").Any());
                if (!hasRigFiles)
                {
                    int count = CopyFiles(ProgramRigFolder, RigFolder, "*.ini");
                    if (count > 0)
                        notes.Add(string.Format("{0} rig files copied from {1}", count, ProgramRigFolder));
                }
            }
            catch (Exception ex)
            {
                notes.Add("Creating the user folders failed: " + ex.Message);
            }
            return notes;
        }

        private static int CopyFiles(string sourceFolder, string targetFolder, string pattern)
        {
            if (!Directory.Exists(sourceFolder))
                return 0;

            int count = 0;
            foreach (string file in Directory.GetFiles(sourceFolder, pattern))
            {
                string target = Path.Combine(targetFolder, Path.GetFileName(file));
                if (File.Exists(target))
                    continue;
                File.Copy(file, target, false);
                count++;
            }
            return count;
        }
    }
}
