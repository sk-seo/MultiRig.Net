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
namespace MultiRig.Core
{
    /// <summary>
    /// The four rigs shared by all clients, their settings and the list of
    /// rig types (SetupRigs/LoadRigCommands/LoadSettings of the original).
    /// </summary>
    internal static class RigManager
    {
        public const int RigCount = 4;

        public static RigEngine[] Rigs { get; private set; }
        public static RigSettings[] Settings { get; private set; }
        public static RigTypeList RigTypes { get; private set; }

        /// <param name="progress">optional: progress of loading the rig files (percent, file name)</param>
        public static void Initialize(System.Action<int, string> progress = null)
        {
            RigTypes = new RigTypeList();
            Rigs = new RigEngine[RigCount];
            Settings = new RigSettings[RigCount];

            for (int i = 0; i < RigCount; i++)
            {
                Rigs[i] = new RigEngine(i + 1, new SerialRigPort());
                Settings[i] = new RigSettings { Port = 1 };
            }

            RigTypes.Load(AppPaths.RigFolder, progress);
            Logger.Log("Rig folder: {0}, {1} rig files loaded, {2} rejected",
                RigTypes.Folder, RigTypes.RigFileCount, RigTypes.RejectedFiles.Count);

            LoadSettings();

            for (int i = 0; i < RigCount; i++)
            {
                Settings[i].ToRig(Rigs[i], RigTypes);
                Rigs[i].Enabled = true;
            }
        }

        public static void LoadSettings()
        {
            var ini = new IniFile(AppPaths.SettingsFile);
            for (int i = 0; i < RigCount; i++)
            {
                string section = "RIG" + (i + 1);
                Settings[i].FromIni(ini, section, RigTypes);
                Logger.Log("RIG {0} settings: {1}", i + 1, Settings[i].Text(RigTypes));
            }
        }

        /// <summary>
        /// Loads the rig files again after files have been moved. The settings store
        /// the rig type as an index into the list, so the indexes are updated.
        /// Running rigs are not interrupted, they keep their commands.
        /// </summary>
        public static void ReloadRigTypes()
        {
            var names = new string[RigCount];
            for (int i = 0; i < RigCount; i++)
                names[i] = RigTypes.NameAt(Settings[i].RigType);

            RigTypes.Load(AppPaths.RigFolder);
            Logger.Log("Rig files reloaded: {0} loaded, {1} rejected",
                RigTypes.RigFileCount, RigTypes.RejectedFiles.Count);

            for (int i = 0; i < RigCount; i++)
                Settings[i].RigType = RigTypes.IndexOf(names[i]);
        }

        /// <summary>
        /// Apply new settings from the settings dialog (OkBtnClick of the original).
        /// Only rigs whose settings have changed are restarted.
        /// </summary>
        public static void ApplySettings(RigSettings[] newSettings)
        {
            for (int i = 0; i < RigCount; i++)
            {
                Logger.Log("RIG {0} settings: {1}", i + 1, newSettings[i].Text(RigTypes));
                if (newSettings[i].SameAs(Settings[i]))
                    continue;

                Settings[i] = newSettings[i].Clone();
                Settings[i].ToRig(Rigs[i], RigTypes);
            }
            SaveSettings();
        }

        public static void SaveSettings()
        {
            AppPaths.EnsureSettingsFolder();
            var ini = new IniFile(AppPaths.SettingsFile);
            for (int i = 0; i < RigCount; i++)
                Settings[i].ToIni(ini, "RIG" + (i + 1), RigTypes);
        }

        /// <summary>Timer1 of the original, every 100 ms.</summary>
        public static void TimerTick()
        {
            if (Rigs == null) return;
            foreach (RigEngine rig in Rigs)
                rig.TimerTick();
        }

        public static void Shutdown()
        {
            if (Rigs == null) return;
            foreach (RigEngine rig in Rigs)
            {
                rig.Stop();
                rig.ComPort.Dispose();
            }
        }
    }
}
