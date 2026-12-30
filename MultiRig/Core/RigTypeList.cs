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
    /// All usable rig types (RigTypes of the original main form):
    /// index 0 is "NONE", followed by the rig description files sorted by name.
    /// Files with errors are not listed (like the original).
    /// </summary>
    internal sealed class RigTypeList
    {
        public const string NoneName = "NONE";

        private readonly List<string> _names = new List<string>();
        private readonly List<RigCommands> _commands = new List<RigCommands>();

        public string Folder { get; private set; }

        /// <summary>Number of rig files (without "NONE").</summary>
        public int RigFileCount { get { return _names.Count - 1; } }

        /// <summary>Files that could not be loaded, with the error messages.</summary>
        public List<string> RejectedFiles { get; private set; }
        public List<string> Errors { get; private set; }

        public IList<string> Names { get { return _names.AsReadOnly(); } }

        public RigTypeList()
        {
            RejectedFiles = new List<string>();
            Errors = new List<string>();
        }

        /// <summary>
        /// Load all rig files of a folder. progress (optional) is called before
        /// each file with the percentage done and the file name.
        /// </summary>
        public void Load(string folder, Action<int, string> progress = null)
        {
            Folder = folder;
            _names.Clear();
            _commands.Clear();
            RejectedFiles.Clear();
            Errors.Clear();

            var loaded = new List<RigCommands>();
            string[] files = Directory.Exists(folder) ? Directory.GetFiles(folder, "*.ini") : new string[0];

            for (int f = 0; f < files.Length; f++)
            {
                string file = files[f];
                string name = Path.GetFileName(file);
                if (progress != null)
                    progress(f * 100 / files.Length, name);
                Logger.Log("Loading commands from \"{0}\"", name);
                var cmds = new RigCommands();
                try
                {
                    cmds.FromIni(file);
                }
                catch (Exception ex)
                {
                    cmds.Log.Add("loading aborted: " + ex.Message);
                }

                if (cmds.Log.Count == 0)
                {
                    loaded.Add(cmds);
                }
                else
                {
                    RejectedFiles.Add(name);
                    Errors.Add(name + ":");
                    foreach (string line in cmds.Log)
                        Errors.Add("  " + line);
                    Logger.Log("Errors:\r\n" + string.Join("\r\n", cmds.Log));
                }
            }

            // sorted case insensitive, "NONE" first
            foreach (RigCommands cmds in loaded.OrderBy(c => c.RigType, StringComparer.CurrentCultureIgnoreCase))
            {
                _names.Add(cmds.RigType);
                _commands.Add(cmds);
            }
            _names.Insert(0, NoneName);
            _commands.Insert(0, null);
        }

        /// <summary>Index of a rig type, 0 (NONE) when not found. Case insensitive.</summary>
        public int IndexOf(string name)
        {
            for (int i = 0; i < _names.Count; i++)
                if (string.Equals(_names[i], name, StringComparison.OrdinalIgnoreCase))
                    return i;
            return 0;
        }

        public string NameAt(int index)
        {
            return index >= 0 && index < _names.Count ? _names[index] : NoneName;
        }

        /// <summary>Commands of a rig type, null for NONE.</summary>
        public RigCommands CommandsAt(int index)
        {
            return index > 0 && index < _commands.Count ? _commands[index] : null;
        }
    }
}
