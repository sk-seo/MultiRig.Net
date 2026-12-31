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

namespace MultiRig.Core
{
    /// <summary>
    /// Settings of one rig as stored in the settings file (RigSett.pas).
    /// Baud rate, data bits, parity, stop bits, RTS and DTR are stored as
    /// indexes into the lists of the settings dialog, like the original.
    /// </summary>
    internal sealed class RigSettings
    {
        /// <summary>Baud rates of the settings dialog (index stored in the file).</summary>
        public static readonly int[] BaudRates =
        {
            110, 300, 600, 1200, 2400, 4800, 9600, 14400, 19200, 38400, 56000, 57600, 115200, 128000, 256000
        };

        public static readonly string[] DataBitsNames = { "5", "6", "7", "8" };
        public static readonly string[] ParityNames = { "None", "Odd", "Even", "Mark", "Space" };
        public static readonly string[] StopBitsNames = { "1", "1.5", "2" };
        public static readonly string[] RtsNames = { "Low", "High", "Handshake" };
        public static readonly string[] DtrNames = { "Low", "High" };

        public string RigTabName = string.Empty;
        public int RigType;      // index into RigTypeList
        public int Port = 1;     // COMx
        public int BaudRate;     // index into BaudRates
        public int DataBits;     // index, 0 = 5 bits
        public int Parity;
        public int StopBits;
        public int RtsMode;
        public int DtrMode;
        public int PollMs;
        public int TimeoutMs;

        public void FromIni(IniFile ini, string section, RigTypeList rigTypes)
        {
            string rigName = ini.ReadString(section, "RigType", RigTypeList.NoneName);
            RigTabName = ini.ReadString(section, "RigTabName", section);
            RigType = Math.Max(0, rigTypes.IndexOf(rigName));
            Port = ini.ReadInteger(section, "Port", Port);
            BaudRate = ini.ReadInteger(section, "BaudRate", 6);
            DataBits = ini.ReadInteger(section, "DataBits", 3);
            Parity = ini.ReadInteger(section, "Parity", 0);
            StopBits = ini.ReadInteger(section, "StopBits", 0);
            RtsMode = ini.ReadInteger(section, "RtsMode", 1);
            DtrMode = ini.ReadInteger(section, "DtrMode", 1);
            PollMs = ini.ReadInteger(section, "PollMs", 500);
            TimeoutMs = ini.ReadInteger(section, "TimeoutMs", 4000);
        }

        public void ToIni(IniFile ini, string section, RigTypeList rigTypes)
        {
            // erase the obsolete Flow entry
            ini.EraseSection(section);

            ini.WriteString(section, "RigTabName", RigTabName);
            ini.WriteString(section, "RigType", rigTypes.NameAt(RigType));
            ini.WriteInteger(section, "Port", Port);
            ini.WriteInteger(section, "BaudRate", BaudRate);
            ini.WriteInteger(section, "DataBits", DataBits);
            ini.WriteInteger(section, "Parity", Parity);
            ini.WriteInteger(section, "StopBits", StopBits);
            ini.WriteInteger(section, "RtsMode", RtsMode);
            ini.WriteInteger(section, "DtrMode", DtrMode);
            ini.WriteInteger(section, "PollMs", PollMs);
            ini.WriteInteger(section, "TimeoutMs", TimeoutMs);
        }

        public RigSettings Clone()
        {
            return (RigSettings)MemberwiseClone();
        }

        public bool SameAs(RigSettings other)
        {
            return other != null
                && RigTabName == other.RigTabName && RigType == other.RigType && Port == other.Port
                && BaudRate == other.BaudRate && DataBits == other.DataBits && Parity == other.Parity
                && StopBits == other.StopBits && RtsMode == other.RtsMode && DtrMode == other.DtrMode
                && PollMs == other.PollMs && TimeoutMs == other.TimeoutMs;
        }

        public static int IndexToBaudRate(int index)
        {
            return index >= 0 && index < BaudRates.Length ? BaudRates[index] : 9600;
        }

        public static int BaudRateToIndex(int rate)
        {
            return Math.Max(0, Array.IndexOf(BaudRates, rate));
        }

        /// <summary>Apply the settings to a rig (TRigSettings.ToRig).</summary>
        public void ToRig(RigEngine rig, RigTypeList rigTypes)
        {
            rig.Enabled = false;
            try
            {
                rig.RigTabName = RigTabName;
                rig.RigCommands = rigTypes.CommandsAt(RigType);

                PortSettings p = rig.ComPort.Settings;
                p.Port = Port;
                p.BaudRate = IndexToBaudRate(BaudRate);
                p.DataBits = DataBits + 5;
                p.Parity = (PortParity)Clamp(Parity, 0, 4);
                p.StopBits = (PortStopBits)Clamp(StopBits, 0, 2);
                p.DtrMode = (FlowControl)Clamp(DtrMode, 0, 2);
                p.RtsMode = (FlowControl)Clamp(RtsMode, 0, 2);

                rig.PollMs = PollMs;
                rig.TimeoutMs = TimeoutMs;
            }
            finally
            {
                rig.Enabled = true;
            }
        }

        private static int Clamp(int value, int min, int max)
        {
            return value < min ? min : (value > max ? max : value);
        }

        /// <summary>Text for the log, like TRigSettings.Text.</summary>
        public string Text(RigTypeList rigTypes)
        {
            return string.Format("Rig={0}|Port=COM{1}|Baud={2}|Data={3}|Parity={4}|Stop={5}|RTS={6}|Dtr={7}|Poll={8}|Timeout={9}",
                rigTypes.NameAt(RigType), Port, IndexToBaudRate(BaudRate),
                Item(DataBitsNames, DataBits), Item(ParityNames, Parity), Item(StopBitsNames, StopBits),
                Item(RtsNames, RtsMode), Item(DtrNames, DtrMode), PollMs, TimeoutMs);
        }

        private static string Item(string[] items, int index)
        {
            return index >= 0 && index < items.Length ? items[index] : "?";
        }
    }
}
