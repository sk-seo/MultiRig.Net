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
using System.IO;
using System.Text;

namespace MultiRig.Core
{
    /// <summary>
    /// Debug log like the Delphi original. Enabled by
    ///   [Debug]
    ///   Log=1     (log file kept open)
    ///   Log=2     (log file reopened for every line, survives crashes)
    /// in the settings file.
    /// </summary>
    internal static class Logger
    {
        private static readonly object Sync = new object();
        private static int _mode;
        private static StreamWriter _writer;

        public static bool Enabled { get { return _mode != 0; } }

        public static void Open()
        {
            var ini = new IniFile(AppPaths.SettingsFile);
            _mode = ini.ReadInteger("Debug", "Log", 0);
            if (_mode == 0)
                return;

            try
            {
                AppPaths.EnsureSettingsFolder();
                lock (Sync)
                {
                    if (_mode == 2)
                    {
                        // every line is appended separately; the file is not emptied,
                        // so the lines of several (re)started instances stay visible
                        File.AppendAllText(AppPaths.LogFile,
                            Environment.NewLine + "==========" + Environment.NewLine, Encoding.Default);
                    }
                    else
                    {
                        _writer = new StreamWriter(AppPaths.LogFile, false, Encoding.Default);
                        _writer.AutoFlush = true;
                    }
                }
            }
            catch (Exception)
            {
                _writer = null;
            }

            var v = typeof(Logger).Assembly.GetName().Version;
            Log("MultiRig.Net started: Version {0}.{1}, process {2}, {3} bit, command line: {4}",
                v.Major, v.Minor, System.Diagnostics.Process.GetCurrentProcess().Id,
                Environment.Is64BitProcess ? 64 : 32, Environment.CommandLine);
        }

        public static void Close()
        {
            Log("MultiRig.Net stopped");
            lock (Sync)
            {
                if (_writer != null)
                {
                    _writer.Dispose();
                    _writer = null;
                }
            }
        }

        public static void Log(string format, params object[] args)
        {
            if (_mode == 0)
                return;
            Log(args == null || args.Length == 0 ? format : string.Format(format, args));
        }

        public static void Log(string message)
        {
            if (_mode == 0)
                return;

            string line = DateTime.Now.ToString("HH:mm:ss.fff") + " " + message;
            lock (Sync)
            {
                try
                {
                    if (_mode == 2)
                    {
                        File.AppendAllText(AppPaths.LogFile, line + Environment.NewLine, Encoding.Default);
                    }
                    else if (_writer != null)
                    {
                        _writer.WriteLine(line);
                    }
                }
                catch (Exception)
                {
                    // logging must never break the server
                }
            }
        }
    }
}
