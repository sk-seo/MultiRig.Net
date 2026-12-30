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
using MultiRig.Com;

namespace MultiRig.Core
{
    // -------------------------------------------------------------------------
    // Port of RigCmds.pas: loads and validates a rig description file.
    // -------------------------------------------------------------------------

    internal enum ValueFormat
    {
        vfNone,
        vfText,    // asc codes
        vfBinL,    // integer, little endian
        vfBinB,    // integer, big endian
        vfBcdLU,   // BCD little endian unsigned
        vfBcdLS,   // BCD little endian signed; sign in high byte (00 or FF)
        vfBcdBU,   // big endian
        vfBcdBS,   // big endian
        vfYaesu,   // format invented by Yaesu
        vfDPIcom,  // decimal point by Icom (Icom Marine NMEA, added by RA6UAZ)
        vfTextUD   // Yaesu: text, but sign is U for + and D for -
    }

    internal struct ParamValue
    {
        public int Start;            // insert or extract bytes, 0-based
        public int Len;
        public ValueFormat Format;   // encode or decode according to this format
        public float Mult;           // linear transformation before encoding
        public float Add;            // or after decoding
        public RigParamX Param;      // param to insert or to report (PM_UNKNOWN = none)

        public static ParamValue Empty
        {
            get { return new ParamValue { Param = RigParams.None }; }
        }
    }

    internal struct BitMask
    {
        public byte[] Mask;          // do bitwise AND with this mask
        public byte[] Flags;         // compare result to these bits
        public RigParamX Param;      // report this param if bits match

        public static BitMask Empty
        {
            get { return new BitMask { Param = RigParams.None }; }
        }
    }

    internal sealed class RigCommand
    {
        // what to send
        public byte[] Code;
        public ParamValue Value = ParamValue.Empty;
        // what to wait for
        public int ReplyLength;
        public byte[] ReplyEnd;
        public BitMask Validation = BitMask.Empty;
        // what to extract
        public List<ParamValue> Values = new List<ParamValue>();
        public List<BitMask> Flags = new List<BitMask>();
    }

    /// <summary>Raised where the original calls Abort.</summary>
    internal sealed class RigFileAbort : Exception
    {
        public RigFileAbort() : base("Operation aborted") { }
    }

    internal sealed class RigCommands
    {
        private IniFile _ini;
        private string _section = string.Empty;
        private string _entry = string.Empty;
        private List<string> _list = new List<string>();

        public string RigType { get; private set; }
        public List<RigCommand> InitCmd { get; private set; }
        public List<RigCommand> StatusCmd { get; private set; }

        /// <summary>Write commands, index = Ord(TRigParam); null = not supported.</summary>
        public RigCommand[] WriteCmd { get; private set; }

        public int ReadableParams { get; private set; }
        public int WriteableParams { get; private set; }

        /// <summary>Errors found while loading. The file is only used when empty.</summary>
        public List<string> Log { get; private set; }

        public RigCommands()
        {
            Log = new List<string>();
            InitCmd = new List<RigCommand>();
            StatusCmd = new List<RigCommand>();
            WriteCmd = new RigCommand[RigParams.Count];
        }

        public RigCommand GetWriteCmd(RigParamX param)
        {
            return WriteCmd[RigParams.Ordinal(param)];
        }

        private void AddLog(string message, bool showValue = true)
        {
            string value = string.Empty;
            if (showValue && _entry != string.Empty)
                value = "in \"" + _ini.ReadString(_section, _entry, string.Empty) + "\"";
            Log.Add(string.Format("[{0}].{1}:  {2} {3}", _section, _entry, message, value));
        }

        // ---------------------------------------------------------------------
        // load
        // ---------------------------------------------------------------------

        public void FromIni(string fileName)
        {
            Log.Clear();
            RigType = Path.GetFileNameWithoutExtension(fileName);

            InitCmd.Clear();
            StatusCmd.Clear();
            for (int i = 0; i < WriteCmd.Length; i++)
                WriteCmd[i] = null;

            _ini = new IniFile(fileName);
            foreach (string section in _ini.ReadSections())
            {
                _section = section;
                string upper = section.ToUpperInvariant();
                if (upper.StartsWith("INIT"))
                    LoadInitCmd();
                else if (upper.StartsWith("STATUS"))
                    LoadStatusCmd();
                else
                    LoadWriteCmd();
            }

            ListSupportedParams();
        }

        /// <summary>Fields that are common to all commands.</summary>
        private RigCommand LoadCommon()
        {
            var result = new RigCommand();

            try
            {
                _entry = "Command";
                result.Code = StrToBytes(_ini.ReadString(_section, _entry, string.Empty));
            }
            catch (Exception) { AddLog("invalid byte string"); }

            if (ByteFuns.IsEmpty(result.Code))
                AddLog("command code is missing");

            try
            {
                _entry = "ReplyLength";
                result.ReplyLength = _ini.ReadInteger(_section, _entry, 0);
                if (result.ReplyLength < 0)
                    throw new RigFileAbort();
            }
            catch (Exception) { AddLog("invalid integer"); }

            try
            {
                _entry = "ReplyEnd";
                result.ReplyEnd = StrToBytes(_ini.ReadString(_section, _entry, string.Empty));
            }
            catch (Exception) { AddLog("invalid byte string"); }

            try
            {
                _entry = "Validate";
                result.Validation = StrToMask(_ini.ReadString(_section, _entry, string.Empty));
            }
            catch (Exception) { AddLog("invalid mask"); }

            ValidateMask(result.Validation, result.ReplyLength, result.ReplyEnd);
            return result;
        }

        /// <summary>Value=5|5|vfBcdL|1|0[|pmXXX]</summary>
        private ParamValue LoadValue()
        {
            ParamValue result = ParamValue.Empty;
            _list = DelimitedList.Split(_ini.ReadString(_section, _entry, string.Empty));

            switch (_list.Count)
            {
                case 0:
                    return result;
                case 5:
                    break;
                case 6:
                    result.Param = StrToParam(_list[5]);
                    break;
                default:
                    AddLog("invalid syntax");
                    break;
            }

            try { result.Start = DelphiConvert.StrToInt(_list[0]); }
            catch (Exception) { AddLog("invalid Start value"); }

            try { result.Len = DelphiConvert.StrToInt(_list[1]); }
            catch (Exception) { AddLog("invalid Length value"); }

            // not protected in the original: a missing item aborts loading the file
            result.Format = StrToFmt(_list[2]);

            try { result.Mult = (float)DelphiConvert.StrToFloat(_list[3]); }
            catch (Exception) { AddLog("invalid Multiplier value"); }

            try { result.Add = (float)DelphiConvert.StrToFloat(_list[4]); }
            catch (Exception) { AddLog("invalid Add value"); }

            return result;
        }

        private void LoadInitCmd()
        {
            ValidateEntryNames("COMMAND", "REPLYLENGTH", "REPLYEND", "VALIDATE");
            if (_list.Count == 0)
                return;

            int errors = Log.Count;
            RigCommand cmd = LoadCommon();

            _entry = "Value";
            if (cmd.Value.Format != ValueFormat.vfNone)
            {
                AddLog("value is not allowed in INIT");
                return;
            }

            if (Log.Count > errors)
                return;
            InitCmd.Add(cmd);
        }

        private void LoadWriteCmd()
        {
            int errors = Log.Count;

            _entry = string.Empty;
            RigParamX param = StrToParam(_section);
            if (Log.Count > errors)
                return;

            ValidateEntryNames("COMMAND", "REPLYLENGTH", "REPLYEND", "VALIDATE", "VALUE");
            if (_list.Count == 0)
                return;

            RigCommand cmd = LoadCommon();
            _entry = "Value";
            cmd.Value = LoadValue();
            ValidateValue(cmd.Value, ByteFuns.Len(cmd.Code));
            if (cmd.Value.Param != RigParams.None)
                AddLog("parameter name is not allowed");

            bool numeric = RigParams.In(param, RigParams.NumericParams);
            if (numeric && cmd.Value.Len == 0)
                AddLog("Value is missing");
            if (!numeric && cmd.Value.Len > 0)
                AddLog("parameter does not require a value", false);

            if (Log.Count == errors)
                WriteCmd[RigParams.Ordinal(param)] = cmd;
        }

        private void LoadStatusCmd()
        {
            ValidateEntryNames("COMMAND", "REPLYLENGTH", "REPLYEND", "VALIDATE", "VALUE*", "FLAG*");
            if (_list.Count == 0)
                return;

            int errors = Log.Count;

            // common fields
            RigCommand cmd = LoadCommon();

            _entry = string.Empty;
            if (cmd.ReplyLength == 0 && ByteFuns.IsEmpty(cmd.ReplyEnd))
                AddLog("ReplyLength or ReplyEnd must be specified");

            // values and flags to extract from a reply
            foreach (string key in _ini.ReadSection(_section))
            {
                string upper = key.ToUpperInvariant();
                if (upper.StartsWith("VALUE"))
                {
                    _entry = key;
                    ParamValue value = LoadValue();
                    ValidateValue(value, Math.Max(cmd.ReplyLength, ByteFuns.Len(cmd.Validation.Mask)));
                    if (value.Param == RigParams.None)
                        AddLog("parameter name is missing");
                    else if (!RigParams.In(value.Param, RigParams.NumericParams))
                        AddLog("parameter must be of numeric type");
                    cmd.Values.Add(value);
                }
                else if (upper.StartsWith("FLAG"))
                {
                    _entry = key;
                    // not protected in the original: an invalid flag aborts loading the file
                    BitMask flag = StrToMask(_ini.ReadString(_section, _entry, string.Empty));
                    ValidateMask(flag, cmd.ReplyLength, cmd.ReplyEnd);
                    cmd.Flags.Add(flag);
                }
            }

            if (cmd.Values.Count == 0 && cmd.Flags.Count == 0)
                AddLog("at least one ValueNN or FlagNN must be defined");

            if (Log.Count > errors)
                return;
            StatusCmd.Add(cmd);
        }

        // ---------------------------------------------------------------------
        // conversion functions
        // ---------------------------------------------------------------------

        private ValueFormat StrToFmt(string s)
        {
            ValueFormat result;
            if (s != null && Enum.TryParse(s, true, out result) && Enum.IsDefined(typeof(ValueFormat), result)
                && !IsNumeric(s))
                return result;
            AddLog("invalid format name");
            return ValueFormat.vfNone;
        }

        private static bool IsNumeric(string s)
        {
            int dummy;
            return int.TryParse(s, out dummy);
        }

        private RigParamX StrToParam(string s, bool showInLog = true)
        {
            RigParamX result;
            if (RigParams.TryParse(s, out result))
                return result;
            if (showInLog)
                AddLog("invalid parameter name", false);
            return RigParams.None;
        }

        /// <summary>"(ASCII)" or hex bytes "FE.FE.94.E0"; blank = empty.</summary>
        private static byte[] StrToBytes(string s)
        {
            s = (s ?? string.Empty).Trim();
            if (s.Length < 2)
                return null;

            // asc
            if (s[0] == '(')
            {
                if (s[s.Length - 1] != ')')
                    throw new RigFileAbort();
                return ByteFuns.StrToBytes(s.Substring(1, s.Length - 2));
            }

            // hex
            if ((s[0] >= '0' && s[0] <= '9') || (s[0] >= 'A' && s[0] <= 'F'))
            {
                s = s.Replace(".", string.Empty);
                if (s.Length % 2 != 0)
                    throw new RigFileAbort();
                var result = new byte[s.Length / 2];
                for (int i = 0; i < result.Length; i++)
                    result[i] = (byte)DelphiConvert.StrToInt("$" + s.Substring(i * 2, 2));
                return result;
            }

            // all other
            throw new RigFileAbort();
        }

        /// <summary>
        /// Flags inferred from a mask. Like the original, the mask itself is
        /// modified: '.' in an ASCII mask becomes 00, everything else FF.
        /// </summary>
        private static byte[] FlagsFromMask(byte[] mask, char char1)
        {
            byte[] result = (byte[])mask.Clone();
            if (char1 == '(')
            {
                for (int i = 0; i < mask.Length; i++)
                {
                    if (mask[i] == (byte)'.')
                    {
                        mask[i] = 0;
                        result[i] = 0;
                    }
                    else
                    {
                        mask[i] = 0xFF;
                    }
                }
            }
            else
            {
                for (int i = 0; i < mask.Length; i++)
                    if (mask[i] != 0)
                        mask[i] = 0xFF;
            }
            return result;
        }

        // Flag1=(.......................0..............)|pmRitOff
        // Flag1=13.00.00.00.00.00.00.00|00.00.00.00.00.00.00.00|pmVfoAA
        // Validate=FEFEE05EFBFD
        // Validate=FFFFFFFF.FF.0000000000.FF|FEFEE05E.03.0000000000.FD
        private BitMask StrToMask(string s)
        {
            BitMask result = BitMask.Empty;
            if (string.IsNullOrEmpty(s))
                return result;

            // extract mask
            _list = DelimitedList.Split(s);
            if (_list.Count == 0)
                throw new RigFileAbort();
            result.Mask = StrToBytes(_list[0]);
            if (ByteFuns.IsEmpty(result.Mask))
                throw new RigFileAbort();

            char char1 = _list[0].Length > 0 ? _list[0][0] : '\0';

            switch (_list.Count)
            {
                case 1: // just mask, infer flags
                    result.Flags = FlagsFromMask(result.Mask, char1);
                    break;

                case 2: // mask|param or mask|flags
                    result.Param = StrToParam(_list[1], false);
                    if (result.Param != RigParams.None)
                        result.Flags = FlagsFromMask(result.Mask, char1);
                    else
                        result.Flags = StrToBytes(_list[1]);
                    break;

                case 3: // mask|flags|param
                    result.Flags = StrToBytes(_list[1]);
                    result.Param = StrToParam(_list[2]);
                    break;

                default: // invalid number of '|'
                    throw new RigFileAbort();
            }
            return result;
        }

        // ---------------------------------------------------------------------
        // validation
        // ---------------------------------------------------------------------

        private void ValidateMask(BitMask mask, int len, byte[] replyEnd)
        {
            if (ByteFuns.IsEmpty(mask.Mask) && ByteFuns.IsEmpty(mask.Flags) && mask.Param == RigParams.None)
                return; // empty mask, that's fine

            if (ByteFuns.IsEmpty(mask.Mask) || ByteFuns.IsEmpty(mask.Flags))
                AddLog("incorrect mask length");
            else if (mask.Mask.Length != mask.Flags.Length)
                AddLog("incorrect mask length");
            else if (len > 0 && mask.Mask.Length != len)
                AddLog("mask length <> ReplyLength");
            // (the original also compares Flags AND Flags with Flags, which is always true)
            else if (_entry.ToUpperInvariant() == "VALIDATE")
            {
                // syntax is different for validation masks and flag masks
                if (mask.Param != RigParams.None)
                    AddLog("parameter name is not allowed");

                int endLen = ByteFuns.Len(replyEnd);
                byte[] ending = ByteFuns.Copy(mask.Flags, mask.Flags.Length - endLen, int.MaxValue);
                if (!ByteFuns.BytesEqual(ending, replyEnd))
                    AddLog("mask does not end with ReplyEnd");
            }
            else
            {
                if (mask.Param == RigParams.None)
                    AddLog("parameter name is missing");
            }
        }

        private void ValidateValue(ParamValue value, int len)
        {
            if (value.Param == RigParams.None)
                return;

            if (len == 0)
                len = int.MaxValue;

            if (value.Start < 0 || value.Start >= len)
                AddLog("invalid Start value");
            if (value.Len < 0 || (long)value.Start + value.Len > len)
                AddLog("invalid Length value");
            if (value.Mult <= 0)
                AddLog("invalid Multiplier value");
        }

        private void ValidateEntryNames(params string[] names)
        {
            _list = _ini.ReadSection(_section);

            foreach (string key in _list)
            {
                bool ok = false;
                foreach (string name in names)
                {
                    _entry = key;
                    string s1 = key.ToUpperInvariant();
                    string s2 = name;
                    if (s2.EndsWith("*"))
                    {
                        s2 = s2.Substring(0, s2.Length - 1);
                        if (s1.Length > s2.Length)
                            s1 = s1.Substring(0, s2.Length);
                    }
                    ok = ok || s1 == s2;
                }
                if (!ok)
                    AddLog("invalid entry name", false);
            }
        }

        // ---------------------------------------------------------------------
        // supported params
        // ---------------------------------------------------------------------

        private void ListSupportedParams()
        {
            int readable = 0;
            int writeable = 0;

            foreach (RigCommand cmd in StatusCmd)
            {
                foreach (ParamValue v in cmd.Values)
                    readable |= (int)v.Param;
                foreach (BitMask f in cmd.Flags)
                    readable |= (int)f.Param;
            }

            for (int i = 0; i < WriteCmd.Length; i++)
                if (WriteCmd[i] != null && !ByteFuns.IsEmpty(WriteCmd[i].Code))
                    writeable |= 1 << i;

            ReadableParams = readable;
            WriteableParams = writeable;
        }
    }
}
