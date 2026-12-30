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
using System.Text;

namespace MultiRig.Core
{
    /// <summary>Byte array helpers (ByteFuns.pas). A null array equals an empty one.</summary>
    internal static class ByteFuns
    {
        /// <summary>ANSI code page, like AnsiString in the Delphi original.</summary>
        public static readonly Encoding Ansi = Encoding.Default;

        public static int Len(byte[] a)
        {
            return a == null ? 0 : a.Length;
        }

        public static bool IsEmpty(byte[] a)
        {
            return a == null || a.Length == 0;
        }

        public static bool BytesEqual(byte[] a1, byte[] a2)
        {
            if (Len(a1) != Len(a2))
                return false;
            for (int i = 0; i < Len(a1); i++)
                if (a1[i] != a2[i])
                    return false;
            return true;
        }

        /// <summary>The lengths must be verified before calling.</summary>
        public static byte[] BytesAnd(byte[] a1, byte[] a2)
        {
            int len = Math.Min(Len(a1), Len(a2));
            var result = new byte[len];
            for (int i = 0; i < len; i++)
                result[i] = (byte)(a1[i] & a2[i]);
            return result;
        }

        public static void BytesReverse(byte[] a)
        {
            if (Len(a) < 2)
                return;
            Array.Reverse(a);
        }

        /// <summary>Delphi Copy(Arr, Index, Count) for dynamic arrays (clamped).</summary>
        public static byte[] Copy(byte[] a, int index, int count)
        {
            int len = Len(a);
            if (index < 0) index = 0;
            if (index >= len || count <= 0)
                return new byte[0];
            if (count > len - index)
                count = len - index;
            var result = new byte[count];
            Array.Copy(a, index, result, 0, count);
            return result;
        }

        public static byte[] Clone(byte[] a)
        {
            return a == null ? null : (byte[])a.Clone();
        }

        public static string BytesToStr(byte[] a)
        {
            return IsEmpty(a) ? string.Empty : Ansi.GetString(a);
        }

        public static byte[] StrToBytes(string s)
        {
            return string.IsNullOrEmpty(s) ? new byte[0] : Ansi.GetBytes(s);
        }

        public static string BytesToHex(byte[] a)
        {
            if (IsEmpty(a))
                return string.Empty;
            var sb = new StringBuilder(a.Length * 2);
            foreach (byte b in a)
                sb.Append(b.ToString("X2"));
            return sb.ToString();
        }
    }

    /// <summary>
    /// TAlStringList.DelimText of the original: splits at '|', supports
    /// "quoted" items, control characters end an item.
    /// </summary>
    internal static class DelimitedList
    {
        public static List<string> Split(string text, char delimiter = '|')
        {
            var result = new List<string>();
            if (text == null)
                return result;

            int p = 0;
            int n = text.Length;
            while (p < n && text[p] >= '\x01' && text[p] <= '\x1F') p++;

            while (p < n)
            {
                string item;
                if (text[p] == '"')
                {
                    item = ExtractQuoted(text, ref p);
                }
                else
                {
                    int start = p;
                    while (p < n && text[p] >= ' ' && text[p] != delimiter) p++;
                    item = text.Substring(start, p - start);
                }
                result.Add(item);

                while (p < n && text[p] >= '\x01' && text[p] <= '\x1F') p++;
                if (p < n && text[p] == delimiter)
                {
                    do { p++; }
                    while (p < n && text[p] >= '\x01' && text[p] <= '\x1F');
                }
                else if (p < n && text[p] < ' ' && text[p] != '\0')
                {
                    // cannot happen, control characters are skipped above
                    p++;
                }
                else if (p < n && text[p] == '\0')
                {
                    break;
                }
            }
            return result;
        }

        /// <summary>AnsiExtractQuotedStr: doubled quotes are a literal quote.</summary>
        private static string ExtractQuoted(string text, ref int p)
        {
            var sb = new StringBuilder();
            p++; // opening quote
            while (p < text.Length)
            {
                if (text[p] == '"')
                {
                    if (p + 1 < text.Length && text[p + 1] == '"')
                    {
                        sb.Append('"');
                        p += 2;
                        continue;
                    }
                    p++; // closing quote
                    break;
                }
                sb.Append(text[p]);
                p++;
            }
            return sb.ToString();
        }
    }
}
