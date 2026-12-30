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
using System.Runtime.InteropServices;
using System.Text;

namespace MultiRig.Core
{
    /// <summary>
    /// INI file access via the Windows profile API, exactly like Delphi's
    /// TIniFile (same trimming, quote handling and case insensitivity).
    /// </summary>
    internal sealed class IniFile
    {
        private const int BufferSize = 65536;

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetPrivateProfileString(string section, string key, string defaultValue,
            [Out] char[] returnedString, int size, string fileName);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetPrivateProfileString(string section, string key, string defaultValue,
            StringBuilder returnedString, int size, string fileName);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool WritePrivateProfileString(string section, string key, string value, string fileName);

        public IniFile(string fileName)
        {
            FileName = fileName;
        }

        public string FileName { get; private set; }

        /// <summary>Names of all sections, in file order.</summary>
        public List<string> ReadSections()
        {
            return ReadList(null, null);
        }

        /// <summary>Names of all keys of a section, in file order.</summary>
        public List<string> ReadSection(string section)
        {
            return ReadList(section, null);
        }

        private List<string> ReadList(string section, string key)
        {
            var buffer = new char[BufferSize];
            int len = GetPrivateProfileString(section, key, string.Empty, buffer, buffer.Length, FileName);
            var result = new List<string>();
            int start = 0;
            for (int i = 0; i < len; i++)
            {
                if (buffer[i] == '\0')
                {
                    if (i > start)
                        result.Add(new string(buffer, start, i - start));
                    start = i + 1;
                }
            }
            return result;
        }

        public string ReadString(string section, string key, string defaultValue)
        {
            var sb = new StringBuilder(BufferSize);
            GetPrivateProfileString(section, key, defaultValue, sb, sb.Capacity, FileName);
            return sb.ToString();
        }

        /// <summary>Like Delphi's TIniFile.ReadInteger (StrToIntDef, accepts $hex and 0x hex).</summary>
        public int ReadInteger(string section, string key, int defaultValue)
        {
            string s = ReadString(section, key, string.Empty);
            int value;
            return DelphiConvert.TryStrToInt(s, out value) ? value : defaultValue;
        }

        public void WriteString(string section, string key, string value)
        {
            WritePrivateProfileString(section, key, value, FileName);
        }

        public void WriteInteger(string section, string key, int value)
        {
            WriteString(section, key, value.ToString(CultureInfo.InvariantCulture));
        }

        public void EraseSection(string section)
        {
            WritePrivateProfileString(section, null, null, FileName);
        }
    }

    /// <summary>String to number conversions with Delphi semantics.</summary>
    internal static class DelphiConvert
    {
        /// <summary>
        /// Delphi StrToInt: optional leading blanks, optional sign,
        /// decimal digits or hex with '$' / '0x' prefix, no trailing characters.
        /// </summary>
        public static bool TryStrToInt(string s, out int value)
        {
            value = 0;
            if (s == null)
                return false;

            s = s.TrimStart(' ');
            if (s.Length == 0)
                return false;

            bool negative = false;
            if (s[0] == '+' || s[0] == '-')
            {
                negative = s[0] == '-';
                s = s.Substring(1);
            }

            long result;
            if (s.StartsWith("$"))
            {
                if (!long.TryParse(s.Substring(1), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out result))
                    return false;
            }
            else if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                if (!long.TryParse(s.Substring(2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out result))
                    return false;
            }
            else
            {
                if (s.Length == 0)
                    return false;
                foreach (char c in s)
                    if (c < '0' || c > '9')
                        return false;
                if (!long.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out result))
                    return false;
            }

            if (negative)
                result = -result;
            if (result < int.MinValue || result > int.MaxValue)
                return false;
            value = (int)result;
            return true;
        }

        public static int StrToInt(string s)
        {
            int value;
            if (!TryStrToInt(s, out value))
                throw new FormatException("'" + s + "' is not a valid integer value");
            return value;
        }

        /// <summary>Delphi StrToFloat with '.' as decimal separator.</summary>
        public static double StrToFloat(string s)
        {
            double value;
            if (s == null || !double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                throw new FormatException("'" + s + "' is not a valid floating point value");
            return value;
        }

        /// <summary>Delphi Round: banker's rounding.</summary>
        public static int Round(double value)
        {
            return (int)Math.Round(value, MidpointRounding.ToEven);
        }
    }
}
