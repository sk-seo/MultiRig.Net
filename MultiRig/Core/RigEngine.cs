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
using System.Diagnostics;
using System.Globalization;
using System.Text;
using MultiRig.Com;

namespace MultiRig.Core
{
    internal enum RigCtlStatus { NotConfigured, Disabled, PortBusy, NotResponding, OnLine }

    /// <summary>
    /// One rig: port of TCustomRig (CustRig.pas), TRig (RigObj.pas) and the
    /// rig logic of TRigX (AutoRig.pas) of the Delphi original.
    /// All methods are called on the UI (STA) thread.
    /// </summary>
    internal sealed class RigEngine
    {
        private const long Never = long.MaxValue;
        // timeout for custom commands of the clients: a faulty command of one client
        // must not block the rig for the full timeout
        private const int CustomTimeoutMs = 1000;

        private static readonly Stopwatch Clock = Stopwatch.StartNew();

        private readonly object _sync = new object();

        private bool _enabled;
        private bool _online;
        private RigCommands _rigCommands;
        private long _nextStatusTime;
        private long _deadLineTime = Never;

        private readonly CommandQueue _queue = new CommandQueue();

        private int _freq;
        private int _freqA;
        private int _freqB;
        private int _ritOffset;
        private int _pitch;
        private RigParamX _vfo = RigParams.None;
        private RigParamX _split = RigParams.None;
        private RigParamX _rit = RigParams.None;
        private RigParamX _xit = RigParams.None;
        private RigParamX _tx = RigParams.None;
        private RigParamX _mode = RigParams.None;

        private int _changedParams;

        public RigEngine(int number, IRigPort port)
        {
            RigNumber = number;
            RigTabName = "RIG" + number;
            LastWrittenMode = RigParams.None;
            ComPort = port;
            ComPort.Received += RecvEvent;
            ComPort.Sent += SentEvent;
            ComPort.CtsDsr += CtsDsrEvent;
        }

        public int RigNumber { get; private set; }
        public string RigTabName { get; set; }
        public int PollMs { get; set; }
        public int TimeoutMs { get; set; }
        public IRigPort ComPort { get; private set; }
        public RigParamX LastWrittenMode { get; set; }

        /// <summary>Set the mode of both VFOs (option of the original, off by default).</summary>
        public static bool SetBothModes { get; set; }

        private static long Now { get { return Clock.ElapsedMilliseconds; } }

        private void Log(string format, params object[] args)
        {
            if (Logger.Enabled)
                Logger.Log(string.Format(format, args));
        }

        // =====================================================================
        // status
        // =====================================================================

        public RigCtlStatus Status
        {
            get
            {
                lock (_sync)
                {
                    if (_rigCommands == null) return RigCtlStatus.NotConfigured;
                    if (!_enabled) return RigCtlStatus.Disabled;
                    if (!ComPort.Open) return RigCtlStatus.PortBusy;
                    if (!_online) return RigCtlStatus.NotResponding;
                    return RigCtlStatus.OnLine;
                }
            }
        }

        public string StatusStr
        {
            get
            {
                switch (Status)
                {
                    case RigCtlStatus.NotConfigured: return "Rig is not configured";
                    case RigCtlStatus.Disabled: return "Rig is disabled";
                    case RigCtlStatus.PortBusy: return "Port is not available";
                    case RigCtlStatus.NotResponding: return "Rig is not responding";
                    default: return "On-line";
                }
            }
        }

        public string RigType
        {
            get { return _rigCommands == null ? "NONE" : _rigCommands.RigType; }
        }

        public int ReadableParams
        {
            get { return _rigCommands == null ? 0 : _rigCommands.ReadableParams; }
        }

        public int WriteableParams
        {
            get { return _rigCommands == null ? 0 : _rigCommands.WriteableParams; }
        }

        public RigCommands RigCommands
        {
            get { return _rigCommands; }
            set
            {
                _rigCommands = value;
                ServerState.NotifyRigType(RigNumber);
            }
        }

        // =====================================================================
        // comm port
        // =====================================================================

        public bool Enabled
        {
            get { return _enabled; }
            set
            {
                if (_enabled == value) return;

                // check for valid RigCommands
                if (value && _rigCommands == null) return;

                if (value) Start(); else Stop();
                ServerState.NotifyStatus(RigNumber);
                LastWrittenMode = RigParams.None;
            }
        }

        public void Start()
        {
            if (_rigCommands == null) return;

            Log("Starting RIG{0}", RigNumber);

            lock (_sync)
            {
                if (_enabled) return;
                _enabled = true;
                _queue.Clear();
                _queue.Phase = ExchangePhase.Idle;
                _deadLineTime = Never;

                AddCommands(_rigCommands.InitCmd, CommandKind.Init);
                AddCommands(_rigCommands.StatusCmd, CommandKind.Status);
                try { ComPort.Open = true; } catch (Exception) { }
            }

            if (ComPort.Open)
                CheckQueue();
            else
                Log("RIG{0} {{!}} Unable to open port", RigNumber);
        }

        public void Stop()
        {
            if (!_enabled) return;

            Log("Stopping RIG{0}", RigNumber);

            lock (_sync)
            {
                _enabled = false;
                _online = false;
                _queue.Clear();
                _queue.Phase = ExchangePhase.Idle;
                ComPort.Open = false;
            }
        }

        private void SentEvent(object sender, EventArgs e)
        {
            Log("RIG{0} data sent, {1} bytes in TX buffer", RigNumber, ComPort.TxQueue);

            if (ComPort.TxQueue > 0) return;

            bool check = false;
            lock (_sync)
            {
                // are we here by mistake?
                if (!ComPort.Open || _queue.Phase != ExchangePhase.Sending || _queue.Count == 0)
                    return;

                if (_queue.CurrentCmd.NeedsReply)
                {
                    // prepare to receive reply
                    _queue.Phase = ExchangePhase.Receiving;
                    _deadLineTime = Now + (_queue.CurrentCmd.Kind == CommandKind.Custom
                        ? Math.Min(CustomTimeoutMs, TimeoutMs)
                        : TimeoutMs);
                }
                else
                {
                    // send next cmd if queue not empty
                    _queue.Delete(0);
                    _queue.Phase = ExchangePhase.Idle;
                    _deadLineTime = Never;
                    check = true;
                }
            }
            if (check) CheckQueue();
        }

        private void RecvEvent(object sender, EventArgs e)
        {
            bool check = false;
            lock (_sync)
            {
                // read data
                byte[] data = ComPort.RxBuffer;
                if (ByteFuns.IsEmpty(data)) data = null;
                ComPort.PurgeRx();

                // some COM ports do not send EV_TXEMPTY
                if (_queue.Phase == ExchangePhase.Sending)
                {
                    _queue.Phase = ExchangePhase.Receiving;
                    Log("RIG{0} {1} bytes in TX buffer, accepting reply", RigNumber, ComPort.TxQueue);
                }

                if (_queue.Phase == ExchangePhase.Receiving)
                    Log("RIG{0} reply received: {1}", RigNumber, ByteFuns.BytesToHex(data));
                else
                    Log("RIG{0} {{!}}unexpected data received: {1}", RigNumber, ByteFuns.BytesToHex(data));

                // are we in the right state?
                if (!ComPort.Open || _queue.Phase != ExchangePhase.Receiving || _queue.Count == 0)
                    return;

                // process data
                try
                {
                    QueueItem cmd = _queue.CurrentCmd;
                    switch (cmd.Kind)
                    {
                        case CommandKind.Init: ProcessInitReply(cmd.Number, data); break;
                        case CommandKind.Write: ProcessWriteReply(cmd.Param, data); break;
                        case CommandKind.Status: ProcessStatusReply(cmd.Number, data); break;
                        case CommandKind.Custom: ProcessCustomReply(cmd.CustSender, cmd.Code, data); break;
                    }
                }
                catch (Exception ex)
                {
                    Log("RIG{0} {{!}}Processing reply: {1}", RigNumber, ex.Message);
                }

                // we are receiving data, therefore we are online
                if (!_online)
                {
                    _online = true;
                    ServerState.NotifyStatus(RigNumber);
                }

                // send next command if queue not empty
                _queue.Delete(0);
                _queue.Phase = ExchangePhase.Idle;
                _deadLineTime = Never;
                check = true;
            }
            if (check) CheckQueue();
        }

        private void CtsDsrEvent(object sender, EventArgs e)
        {
            Log("RIG{0} ctrl bits: CTS={1} DSR={2} RLS={3}", RigNumber,
                ComPort.CtsBit ? "ON" : "OFF", ComPort.DsrBit ? "ON" : "OFF", ComPort.RlsdBit ? "ON" : "OFF");
        }

        // =====================================================================
        // queue
        // =====================================================================

        public void CheckQueue()
        {
            lock (_sync)
            {
                if (!(ComPort.Open && _queue.Phase == ExchangePhase.Idle && _queue.Count > 0))
                    return;

                // anything in rx buffer?
                byte[] rx = ComPort.RxBuffer;
                if (!ByteFuns.IsEmpty(rx))
                {
                    Log("RIG{0} {{!}}unexpected bytes in RX buffer: {1}", RigNumber, ByteFuns.BytesToHex(rx));
                    ComPort.PurgeRx();
                }

                // prepare port for receiving reply
                QueueItem item = _queue[0];
                ComPort.RxBlockSize = item.ReplyLength;
                ComPort.RxBlockTerminator = item.ReplyEnd;
                if (!ByteFuns.IsEmpty(item.ReplyEnd)) ComPort.RxBlockMode = RxBlockMode.Terminator;
                else if (item.ReplyLength > 0) ComPort.RxBlockMode = RxBlockMode.BlockSize;
                else ComPort.RxBlockMode = RxBlockMode.Char;

                // log
                string s;
                switch (item.Kind)
                {
                    case CommandKind.Init: s = "init"; break;
                    case CommandKind.Write: s = RigParams.ToName(item.Param); break;
                    case CommandKind.Status: s = "status"; break;
                    default: s = "custom"; break;
                }
                Log("RIG{0} sending {1} command: {2}", RigNumber, s, ByteFuns.BytesToHex(item.Code));

                // send command
                _queue.Phase = ExchangePhase.Sending;
                _deadLineTime = Now + TimeoutMs;
                ComPort.Send(item.Code);

                Log("RIG{0} ComPort.Send called, {1} bytes in TX buffer", RigNumber, ComPort.TxQueue);
            }
        }
        
        /// <summary>Called every 100 ms (Timer1 of the original).</summary>
        public void TimerTick()
        {
            lock (_sync)
            {
                if (!_enabled) return;

                // try to open port
                if (!ComPort.Open)
                {
                    try { ComPort.Open = true; } catch (Exception) { }
                }

                // refresh params
                if (ComPort.Open && Now > _nextStatusTime)
                {
                    if (_queue.HasStatusCommands())
                    {
                        Log("RIG{0} Status commands already in queue", RigNumber);
                    }
                    else
                    {
                        Log("RIG{0} Adding status commands to queue", RigNumber);
                        AddCommands(_rigCommands.StatusCmd, CommandKind.Status);
                    }
                    _nextStatusTime = Now + PollMs;
                }

                // on-line timeout occurred
                if (Now > _deadLineTime)
                {
                    // an unanswered custom command of a client says nothing about the rig:
                    // do not switch off-line in this case
                    bool customCmd = _queue.Count > 0 && _queue.CurrentCmd.Kind == CommandKind.Custom;

                    // switch off-line
                    if (_online && !customCmd)
                    {
                        _online = false;
                        ServerState.NotifyStatus(RigNumber);
                        LastWrittenMode = RigParams.None;
                    }

                    // cancel pending operation
                    switch (_queue.Phase)
                    {
                        case ExchangePhase.Sending:
                            Log("RIG{0} {{!}}send timeout, {1} bytes still in TX buffer", RigNumber, ComPort.TxQueue);
                            // do not send the remaining part
                            ComPort.PurgeTx();
                            // send the same cmd again
                            _queue.Phase = ExchangePhase.Idle;
                            _deadLineTime = Never;
                            break;

                        case ExchangePhase.Receiving:
                            Log("RIG{0} {{!}}recv timeout{1}. RX Buffer: \"{2}\"", RigNumber,
                                customCmd ? " (custom command)" : string.Empty,
                                ByteFuns.BytesToHex(ComPort.RxBuffer));
                            // waste partial reply
                            ComPort.PurgeRx();
                            ComPort.RxBlockMode = RxBlockMode.Char;
                            // consider current cmd unreplied
                            _queue.Delete(0);
                            // allow next cmd
                            _queue.Phase = ExchangePhase.Idle;
                            _deadLineTime = Never;
                            break;
                    }
                }
            }

            CheckQueue();
        }

        // =====================================================================
        // add commands to the queue (RigObj.pas)
        // =====================================================================

        private void AddCommands(System.Collections.Generic.List<RigCommand> cmds, CommandKind kind)
        {
            lock (_sync)
            {
                for (int i = 0; i < cmds.Count; i++)
                {
                    // status commands go in front of the custom commands of the clients
                    QueueItem item = kind == CommandKind.Status
                        ? _queue.AddBeforeCustomCommands()
                        : _queue.Add();
                    item.Code = cmds[i].Code;
                    item.Number = i;
                    item.ReplyLength = cmds[i].ReplyLength;
                    item.ReplyEnd = cmds[i].ReplyEnd;
                    item.Kind = kind;
                }
            }
        }

        public void AddCustomCommand(MultiRigX sender, byte[] code, int replyLength, byte[] replyEnd)
        {
            if (ByteFuns.IsEmpty(code)) return;

            lock (_sync)
            {
                // a client polling faster than the rig answers must not flood the queue
                if (_queue.HasPendingCustomCommand(sender, code))
                {
                    Log("RIG{0} custom command already in queue, skipped: {1}", RigNumber, ByteFuns.BytesToHex(code));
                    return;
                }

                QueueItem item = _queue.Add();
                item.Code = code;
                item.Kind = CommandKind.Custom;
                item.CustSender = sender;
                item.ReplyLength = replyLength;
                item.ReplyEnd = replyEnd;
            }

            ServerState.PostCheckQueue(this);
        }

        public void AddWriteCommand(RigParamX param, int value = 0)
        {
            Log("RIG{0} Generating Write command for {1}", RigNumber, RigParams.ToName(param));

            // is cmd supported?
            if (_rigCommands == null) return;
            RigCommand cmd = _rigCommands.GetWriteCmd(param);
            if (cmd == null || ByteFuns.IsEmpty(cmd.Code))
            {
                Log("RIG{0} {{!}}Write command not supported for {1}", RigNumber, RigParams.ToName(param));
                return;
            }

            // generate cmd
            byte[] newCode = (byte[])cmd.Code.Clone();
            if (cmd.Value.Format != ValueFormat.vfNone)
            {
                try
                {
                    byte[] fmtValue = FormatValue(value, cmd.Value);
                    if (cmd.Value.Start + cmd.Value.Len > newCode.Length)
                        throw new InvalidOperationException("{!}Value too long");
                    Array.Copy(fmtValue, 0, newCode, cmd.Value.Start, cmd.Value.Len);
                }
                catch (Exception ex)
                {
                    Log("RIG{0} {{!}}Generating command: {1}", RigNumber, ex.Message);
                }
            }

            Log("RIG{0} Write command for {1}: {2}", RigNumber, RigParams.ToName(param), ByteFuns.BytesToHex(newCode));

            // add to queue
            lock (_sync)
            {
                QueueItem item = _queue.AddBeforeStatusCommands();
                item.Code = newCode;
                item.Param = param;
                item.Kind = CommandKind.Write;
                item.ReplyLength = cmd.ReplyLength;
                item.ReplyEnd = cmd.ReplyEnd;
            }

            // reminder to check queue
            ServerState.PostCheckQueue(this);
        }

        // =====================================================================
        // interpret reply
        // =====================================================================

        private bool ValidateReply(byte[] data, BitMask mask)
        {
            bool result;
            if (ByteFuns.IsEmpty(mask.Mask)) result = true;
            else if (ByteFuns.Len(data) != mask.Mask.Length) result = false;
            else if (ByteFuns.Len(data) != ByteFuns.Len(mask.Flags)) result = false;
            else result = ByteFuns.BytesEqual(ByteFuns.BytesAnd(data, mask.Mask), mask.Flags);

            if (!result)
                Log("{{!}}RIG{0} reply validation failed", RigNumber);
            return result;
        }

        private void ProcessCustomReply(MultiRigX sender, byte[] code, byte[] data)
        {
            ServerState.NotifyCustom(RigNumber, sender, code, data);
        }

        private void ProcessInitReply(int number, byte[] data)
        {
            ValidateReply(data, _rigCommands.InitCmd[number].Validation);
        }

        private void ProcessStatusReply(int number, byte[] data)
        {
            // validate reply
            RigCommand cmd = _rigCommands.StatusCmd[number];
            if (!ValidateReply(data, cmd.Validation)) return;

            // extract numeric values
            foreach (ParamValue value in cmd.Values)
            {
                try { StoreParam(value.Param, UnformatValue(data, value)); }
                catch (Exception) { }
            }

            // extract bit flags
            foreach (BitMask flag in cmd.Flags)
            {
                if (ByteFuns.Len(data) != ByteFuns.Len(flag.Mask) || ByteFuns.Len(data) != ByteFuns.Len(flag.Flags))
                    Log("{{!}}RIG{0}: incorrect reply length", RigNumber);
                else if (ByteFuns.BytesEqual(ByteFuns.BytesAnd(data, flag.Mask), flag.Flags))
                    StoreParam(flag.Param);
            }

            // tell clients
            if (_changedParams != 0)
                ServerState.NotifyParams(RigNumber, _changedParams);
            _changedParams = 0;
        }

        private void ProcessWriteReply(RigParamX param, byte[] data)
        {
            RigCommand cmd = _rigCommands.GetWriteCmd(param);
            if (cmd != null)
                ValidateReply(data, cmd.Validation);
        }

        // =====================================================================
        // format: value to bytes
        // =====================================================================

        private byte[] FormatValue(int value, ParamValue info)
        {
            int v = DelphiConvert.Round(value * (double)info.Mult + info.Add);
            var result = new byte[info.Len];

            if ((info.Format == ValueFormat.vfBcdLU || info.Format == ValueFormat.vfBcdBU) && v < 0)
            {
                Log("RIG{0}: {{!}}user passed invalid value: {1}", RigNumber, value);
                return result;
            }

            switch (info.Format)
            {
                case ValueFormat.vfText: ToText(result, v); break;
                case ValueFormat.vfBinL: ToBinL(result, v); break;
                case ValueFormat.vfBinB: ToBinB(result, v); break;
                case ValueFormat.vfBcdLU: ToBcdLU(result, v); break;
                case ValueFormat.vfBcdLS: ToBcdLS(result, v); break;
                case ValueFormat.vfBcdBU: ToBcdBU(result, v); break;
                case ValueFormat.vfBcdBS: ToBcdBS(result, v); break;
                case ValueFormat.vfYaesu: ToYaesu(result, v); break;
                case ValueFormat.vfDPIcom: ToDPIcom(result, v); break;
                case ValueFormat.vfTextUD: ToTextUD(result, v); break;
            }
            return result;
        }

        /// <summary>ASCII codes of digits, zero padded (Format('%.0nd')).</summary>
        private static void ToText(byte[] arr, int value)
        {
            int len = arr.Length;
            if (value < 0) len--;
            string digits = Math.Abs((long)value).ToString(CultureInfo.InvariantCulture);
            if (len > digits.Length) digits = digits.PadLeft(len, '0');
            string s = (value < 0 ? "-" : string.Empty) + digits;
            byte[] b = Encoding.ASCII.GetBytes(s);
            Array.Copy(b, 0, arr, 0, Math.Min(b.Length, arr.Length));
        }

        /// <summary>Decimal point format by Icom, value in MHz with 6 decimals.</summary>
        private static void ToDPIcom(byte[] arr, int value)
        {
            float f = (float)(value / 1000000.0);
            string s = new string('0', arr.Length) + ((double)f).ToString("F6", CultureInfo.InvariantCulture);
            byte[] b = Encoding.ASCII.GetBytes(s.Substring(s.Length - arr.Length));
            Array.Copy(b, 0, arr, 0, arr.Length);
        }

        /// <summary>'U' or 'D' followed by the absolute value as digits.</summary>
        private static void ToTextUD(byte[] arr, int value)
        {
            if (arr.Length == 0) return;
            string s = new string('0', arr.Length) + Math.Abs((long)value).ToString(CultureInfo.InvariantCulture);
            arr[0] = (byte)(value >= 0 ? 'U' : 'D');
            byte[] b = Encoding.ASCII.GetBytes(s.Substring(s.Length - (arr.Length - 1)));
            Array.Copy(b, 0, arr, 1, arr.Length - 1);
        }

        /// <summary>Integer, little endian.</summary>
        private static void ToBinL(byte[] arr, int value)
        {
            byte[] b = BitConverter.GetBytes(value); // little endian on Windows
            Array.Copy(b, 0, arr, 0, Math.Min(arr.Length, 4));
        }

        /// <summary>Integer, big endian.</summary>
        private static void ToBinB(byte[] arr, int value)
        {
            ToBinL(arr, value);
            ByteFuns.BytesReverse(arr);
        }

        /// <summary>BCD big endian unsigned.</summary>
        private static void ToBcdBU(byte[] arr, int value)
        {
            var chars = new byte[arr.Length * 2];
            ToText(chars, value);
            for (int i = 0; i < arr.Length; i++)
                arr[i] = (byte)(((chars[i * 2] - '0') << 4) | (chars[i * 2 + 1] - '0'));
        }

        /// <summary>BCD little endian unsigned.</summary>
        private static void ToBcdLU(byte[] arr, int value)
        {
            ToBcdBU(arr, value);
            ByteFuns.BytesReverse(arr);
        }

        /// <summary>BCD little endian signed; sign in high byte (00 or FF).</summary>
        private static void ToBcdLS(byte[] arr, int value)
        {
            ToBcdLU(arr, Math.Abs(value));
            if (value < 0) arr[arr.Length - 1] = 0xFF;
        }

        /// <summary>BCD big endian signed.</summary>
        private static void ToBcdBS(byte[] arr, int value)
        {
            ToBcdBU(arr, Math.Abs(value));
            if (value < 0) arr[0] = 0xFF;
        }

        /// <summary>16 bits; high bit of the first byte is the sign, rest absolute value big endian.</summary>
        private static void ToYaesu(byte[] arr, int value)
        {
            ToBinB(arr, Math.Abs(value));
            if (value < 0) arr[0] = (byte)(arr[0] | 0x80);
        }

        // =====================================================================
        // unformat: bytes to value
        // =====================================================================

        private int UnformatValue(byte[] data, ParamValue info)
        {
            data = ByteFuns.Copy(data, info.Start, info.Len);

            if (data.Length == 0 || data.Length != info.Len)
            {
                Log("RIG{0}: {{!}}reply too short", RigNumber);
                throw new RigFileAbort();
            }

            int result;
            switch (info.Format)
            {
                case ValueFormat.vfText: result = FromText(data); break;
                case ValueFormat.vfBinL: result = FromBinL(data); break;
                case ValueFormat.vfBinB: result = FromBinB(data); break;
                case ValueFormat.vfBcdLU: result = FromBcdLU(data); break;
                case ValueFormat.vfBcdLS: result = FromBcdLS(data); break;
                case ValueFormat.vfBcdBU: result = FromBcdBU(data); break;
                case ValueFormat.vfBcdBS: result = FromBcdBS(data); break;
                case ValueFormat.vfDPIcom: result = FromDPIcom(data); break;
                default: result = FromYaesu(data); break; // vfYaesu (and everything else, like the original)
            }

            return DelphiConvert.Round(result * (double)info.Mult + info.Add);
        }

        private int FromText(byte[] data)
        {
            string s = Encoding.ASCII.GetString(data);
            int value;
            if (!DelphiConvert.TryStrToInt(s, out value))
            {
                Log("RIG{0}: {{!}}invalid reply", RigNumber);
                throw new FormatException("invalid reply: " + s);
            }
            return value;
        }

        private int FromDPIcom(byte[] data)
        {
            string s = Encoding.ASCII.GetString(data);
            for (int i = 0; i < s.Length; i++)
            {
                if (!((s[i] >= '0' && s[i] <= '9') || s[i] == '.'))
                {
                    s = s.Substring(0, i);
                    break;
                }
            }
            try
            {
                return DelphiConvert.Round(1E6 * DelphiConvert.StrToFloat(s));
            }
            catch (Exception)
            {
                Log("RIG{0}: {{!}}invalid reply", RigNumber);
                throw;
            }
        }

        private static int FromBinL(byte[] data)
        {
            // propagate sign if data is less than 4 bytes
            int b = (data[data.Length - 1] & 0x80) == 0x80 ? -1 : 0;
            byte[] bytes = BitConverter.GetBytes(b);
            Array.Copy(data, 0, bytes, 0, Math.Min(data.Length, 4));
            return BitConverter.ToInt32(bytes, 0);
        }

        private static int FromBinB(byte[] data)
        {
            ByteFuns.BytesReverse(data);
            return FromBinL(data);
        }

        private int FromBcdBU(byte[] data)
        {
            var sb = new StringBuilder(data.Length * 2);
            foreach (byte b in data)
            {
                sb.Append((char)('0' + ((b >> 4) & 0x0F)));
                sb.Append((char)('0' + (b & 0x0F)));
            }
            int value;
            if (!DelphiConvert.TryStrToInt(sb.ToString(), out value))
            {
                Log("RIG{0}: {{!}}invalid BCD value", RigNumber);
                throw new FormatException("invalid BCD value");
            }
            return value;
        }

        private int FromBcdLU(byte[] data)
        {
            ByteFuns.BytesReverse(data);
            return FromBcdBU(data);
        }

        private int FromBcdBS(byte[] data)
        {
            int sign = data[0] == 0 ? 1 : -1;
            data[0] = 0;
            return sign * FromBcdBU(data);
        }

        private int FromBcdLS(byte[] data)
        {
            ByteFuns.BytesReverse(data);
            return FromBcdBS(data);
        }

        private static int FromYaesu(byte[] data)
        {
            int sign = (data[0] & 0x80) == 0 ? 1 : -1;
            data[0] = (byte)(data[0] & 0x7F);
            return sign * FromBinB(data);
        }

        // =====================================================================
        // store extracted param
        // =====================================================================

        private void StoreParam(RigParamX param)
        {
            if (RigParams.In(param, RigParams.VfoParams)) { if (!Store(ref _vfo, param)) return; }
            else if (RigParams.In(param, RigParams.SplitParams)) { if (!Store(ref _split, param)) return; }
            else if (RigParams.In(param, RigParams.RitOnParams)) { if (!Store(ref _rit, param)) return; }
            else if (RigParams.In(param, RigParams.XitOnParams)) { if (!Store(ref _xit, param)) return; }
            else if (RigParams.In(param, RigParams.TxParams)) { if (!Store(ref _tx, param)) return; }
            else if (RigParams.In(param, RigParams.ModeParams)) { if (!Store(ref _mode, param)) return; }
            else return;

            _changedParams |= (int)param;

            // unsolved problem of the original: there is no command to read the
            // mode of the other VFO, its change goes undetected
            if (RigParams.In(param, RigParams.ModeParams) && param != LastWrittenMode)
                LastWrittenMode = RigParams.None;

            Log("RIG{0} status changed: {1} enabled", RigNumber, RigParams.ToName(param));
        }

        private static bool Store(ref RigParamX field, RigParamX value)
        {
            if (field == value) return false;
            field = value;
            return true;
        }

        private void StoreParam(RigParamX param, int value)
        {
            switch (param)
            {
                case RigParamX.PM_FREQA: if (!Store(ref _freqA, value)) return; break;
                case RigParamX.PM_FREQB: if (!Store(ref _freqB, value)) return; break;
                case RigParamX.PM_FREQ: if (!Store(ref _freq, value)) return; break;
                case RigParamX.PM_PITCH: if (!Store(ref _pitch, value)) return; break;
                case RigParamX.PM_RITOFFSET: if (!Store(ref _ritOffset, value)) return; break;
                default: return;
            }

            _changedParams |= (int)param;
            Log("RIG{0} status changed: {1} = {2}", RigNumber, RigParams.ToName(param), value);
        }

        private static bool Store(ref int field, int value)
        {
            if (field == value) return false;
            field = value;
            return true;
        }

        // =====================================================================
        // current rig parameters (get) and set param (CustRig.pas)
        // =====================================================================

        public int Freq
        {
            get { return _freq; }
            set { if (_enabled) AddWriteCommand(RigParamX.PM_FREQ, value); }
        }

        public int FreqA
        {
            get { return _freqA; }
            set { if (_enabled && value != _freqA) AddWriteCommand(RigParamX.PM_FREQA, value); }
        }

        public int FreqB
        {
            get { return _freqB; }
            set { if (_enabled && value != _freqB) AddWriteCommand(RigParamX.PM_FREQB, value); }
        }

        public int Pitch
        {
            get { return _pitch; }
            set
            {
                if (!_enabled) return;
                AddWriteCommand(RigParamX.PM_PITCH, value);
                // remember the pitch that we set if we cannot read it back from the rig
                if (!RigParams.In(RigParamX.PM_PITCH, _rigCommands.ReadableParams)) _pitch = value;
            }
        }

        public int RitOffset
        {
            get { return _ritOffset; }
            set { if (_enabled && value != _ritOffset) AddWriteCommand(RigParamX.PM_RITOFFSET, value); }
        }

        public RigParamX Vfo
        {
            get { return _vfo; }
            set
            {
                if (_enabled && RigParams.In(value, RigParams.VfoParams) && value != _vfo)
                    AddWriteCommand(value);
            }
        }

        public void ForceVfo(RigParamX value)
        {
            if (_enabled) AddWriteCommand(value);
        }

        public RigParamX Split
        {
            get
            {
                if (_split != RigParams.None) return _split;
                if (_vfo == RigParamX.PM_VFOAA || _vfo == RigParamX.PM_VFOBB) return RigParamX.PM_SPLITOFF;
                if (_vfo == RigParamX.PM_VFOAB || _vfo == RigParamX.PM_VFOBA) return RigParamX.PM_SPLITON;
                return _split;
            }
            set
            {
                if (!(_enabled && RigParams.In(value, RigParams.SplitParams))) return;

                if (RigParams.In(value, _rigCommands.WriteableParams) && value != Split)
                {
                    AddWriteCommand(value);
                }
                else if (value == RigParamX.PM_SPLITON)
                {
                    if (Vfo == RigParamX.PM_VFOAA) Vfo = RigParamX.PM_VFOAB;
                    else if (Vfo == RigParamX.PM_VFOBB) Vfo = RigParamX.PM_VFOBA;
                }
                else
                {
                    if (Vfo == RigParamX.PM_VFOAB) Vfo = RigParamX.PM_VFOAA;
                    else if (Vfo == RigParamX.PM_VFOBA) Vfo = RigParamX.PM_VFOBB;
                }
            }
        }

        public RigParamX Rit
        {
            get { return _rit; }
            set { if (_enabled && RigParams.In(value, RigParams.RitOnParams) && value != _rit) AddWriteCommand(value); }
        }

        public RigParamX Xit
        {
            get { return _xit; }
            set { if (_enabled && RigParams.In(value, RigParams.XitOnParams) && value != _xit) AddWriteCommand(value); }
        }

        public RigParamX Tx
        {
            get { return _tx; }
            set { if (_enabled && RigParams.In(value, RigParams.TxParams)) AddWriteCommand(value); }
        }

        public RigParamX Mode
        {
            get { return _mode; }
            set { if (_enabled && RigParams.In(value, RigParams.ModeParams)) AddWriteCommand(value); }
        }

        // =====================================================================
        // methods of the COM interface (AutoRig.pas)
        // =====================================================================

        public void SetModeFromClient(RigParamX newMode)
        {
            if (SetBothModes)
                SetModeOfBothVfos(newMode);
            else
                Mode = newMode;
        }

        private void SetModeOfBothVfos(RigParamX newMode)
        {
            Log("RIG{0} Entering SetMode", RigNumber);
            if (newMode != LastWrittenMode && _rigCommands != null)
            {
                LastWrittenMode = newMode;
                int wr = _rigCommands.WriteableParams;

                if (RigParams.In(RigParamX.PM_VFOSWAP, wr))
                {
                    // the best way to set mode for both VFO's
                    ForceVfo(RigParamX.PM_VFOSWAP);
                    Mode = newMode;
                    ForceVfo(RigParamX.PM_VFOSWAP);
                    Mode = newMode;
                }
                else if (RigParams.In(RigParamX.PM_VFOB, wr))
                {
                    // changes VFO selection as a side effect
                    ForceVfo(RigParamX.PM_VFOB);
                    Mode = newMode;
                    ForceVfo(RigParamX.PM_VFOA);
                    Mode = newMode;
                }
                else if (RigParams.In(RigParamX.PM_VFOBB, wr))
                {
                    // changes VFO selection as a side effect
                    ForceVfo(RigParamX.PM_VFOBB);
                    Mode = newMode;
                    ForceVfo(RigParamX.PM_VFOAA);
                    Mode = newMode;
                }
                else if (RigParams.In(RigParamX.PM_VFOEQUAL, wr))
                {
                    // changes the frequency of the other VFO as a side effect
                    Mode = newMode;
                    ForceVfo(RigParamX.PM_VFOEQUAL);
                }
                else
                {
                    // for the radios without VFO selection
                    Mode = newMode;
                }
            }
            Log("RIG{0} Leaving SetMode", RigNumber);
        }

        public void ClearRit()
        {
            AddWriteCommand(RigParamX.PM_RIT0);
        }

        private static bool Has(int set, params RigParamX[] required)
        {
            foreach (RigParamX p in required)
                if (!RigParams.In(p, set))
                    return false;
            return true;
        }

        public void SetSimplexMode(int freq)
        {
            if (_rigCommands == null) return;

            Log("RIG{0} Entering SetSimplexMode", RigNumber);
            int wr = _rigCommands.WriteableParams;

            if (Has(wr, RigParamX.PM_FREQA, RigParamX.PM_VFOAA))
            {
                ForceVfo(RigParamX.PM_VFOAA);
                FreqA = freq;
            }
            else if (Has(wr, RigParamX.PM_FREQA, RigParamX.PM_VFOA, RigParamX.PM_SPLITOFF))
            {
                ForceVfo(RigParamX.PM_VFOA);
                FreqA = freq;
            }
            else if (Has(wr, RigParamX.PM_FREQ, RigParamX.PM_VFOA, RigParamX.PM_VFOB))
            {
                ForceVfo(RigParamX.PM_VFOB);
                Freq = freq;
                ForceVfo(RigParamX.PM_VFOA);
                Freq = freq;
            }
            else if (Has(wr, RigParamX.PM_FREQ, RigParamX.PM_VFOEQUAL))
            {
                Freq = freq;
                ForceVfo(RigParamX.PM_VFOEQUAL);
            }
            else if (Has(wr, RigParamX.PM_FREQ, RigParamX.PM_VFOSWAP))
            {
                ForceVfo(RigParamX.PM_VFOSWAP);
                Freq = freq;
                ForceVfo(RigParamX.PM_VFOSWAP);
                Freq = freq;
            }
            else if (Has(wr, RigParamX.PM_FREQ, RigParamX.PM_FREQB) && !RigParams.In(RigParamX.PM_FREQA, wr))
            {
                // Icom Marine NMEA (RA6UAZ)
                Freq = freq;
                FreqB = freq;
            }
            else if (Has(wr, RigParamX.PM_FREQ))
            {
                Freq = freq;
            }

            if (RigParams.In(RigParamX.PM_SPLITOFF, wr)) Split = RigParamX.PM_SPLITOFF;
            Rit = RigParamX.PM_RITOFF;
            Xit = RigParamX.PM_XITOFF;
            Log("RIG{0} Leaving SetSimplexMode", RigNumber);
        }

        public void SetSplitMode(int rxFreq, int txFreq)
        {
            if (_rigCommands == null) return;

            Log("RIG{0} Entering SetSplitMode", RigNumber);
            int wr = _rigCommands.WriteableParams;

            // set rx and tx frequencies and split
            if (Has(wr, RigParamX.PM_FREQA, RigParamX.PM_FREQB, RigParamX.PM_VFOAB))
            {
                // TS-570
                ForceVfo(RigParamX.PM_VFOAB);
                FreqA = rxFreq;
                FreqB = txFreq;
            }
            else if (Has(wr, RigParamX.PM_FREQ, RigParamX.PM_VFOEQUAL))
            {
                // IC-746
                Freq = txFreq;
                ForceVfo(RigParamX.PM_VFOEQUAL);
                Freq = rxFreq;
            }
            else if (Has(wr, RigParamX.PM_VFOB, RigParamX.PM_FREQ, RigParamX.PM_VFOA))
            {
                // FT-100D
                ForceVfo(RigParamX.PM_VFOB);
                Freq = txFreq;
                ForceVfo(RigParamX.PM_VFOA);
                Freq = rxFreq;
            }
            else if (Has(wr, RigParamX.PM_FREQ, RigParamX.PM_VFOSWAP))
            {
                // FT-817 ?
                ForceVfo(RigParamX.PM_VFOSWAP);
                Freq = txFreq;
                ForceVfo(RigParamX.PM_VFOSWAP);
                Freq = rxFreq;
            }
            else if (Has(wr, RigParamX.PM_FREQA, RigParamX.PM_FREQB, RigParamX.PM_VFOA))
            {
                // FT-1000 MP, IC-7610
                ForceVfo(RigParamX.PM_VFOA);
                FreqA = rxFreq;
                FreqB = txFreq;
            }
            else if (Has(wr, RigParamX.PM_FREQ, RigParamX.PM_FREQB) && !RigParams.In(RigParamX.PM_FREQA, wr))
            {
                // Icom Marine NMEA (RA6UAZ)
                Freq = rxFreq;
                FreqB = txFreq;
            }

            if (RigParams.In(RigParamX.PM_SPLITON, wr)) Split = RigParamX.PM_SPLITON;
            Rit = RigParamX.PM_RITOFF;
            Xit = RigParamX.PM_XITOFF;
            Log("RIG{0} Leaving SetSplitMode", RigNumber);
        }

        public int FrequencyOfTone(int tone)
        {
            lock (_sync)
            {
                int result = tone;
                if (_mode == RigParamX.PM_CW_U || _mode == RigParamX.PM_CW_L) result -= _pitch;
                if (_mode == RigParamX.PM_CW_L || _mode == RigParamX.PM_SSB_L) result = -result;
                return result + _freq;
            }
        }

        public int GetRxFrequency()
        {
            if (_rigCommands == null) return 0;

            int rd = _rigCommands.ReadableParams;
            lock (_sync)
            {
                int result;
                if (RigParams.In(RigParamX.PM_FREQA, rd)
                    && (_vfo == RigParamX.PM_VFOA || _vfo == RigParamX.PM_VFOAA || _vfo == RigParamX.PM_VFOAB))
                    result = _freqA;
                else if (RigParams.In(RigParamX.PM_FREQB, rd)
                    && (_vfo == RigParamX.PM_VFOB || _vfo == RigParamX.PM_VFOBA || _vfo == RigParamX.PM_VFOBB))
                    result = _freqB;
                else if (_tx != RigParamX.PM_TX || Split != RigParamX.PM_SPLITON)
                    result = _freq;
                else
                    result = 0;

                // include RIT
                if (_rit == RigParamX.PM_RITON) result += _ritOffset;
                return result;
            }
        }

        public int GetTxFrequency()
        {
            if (_rigCommands == null) return 0;

            int rd = _rigCommands.ReadableParams;
            lock (_sync)
            {
                int result;
                if (RigParams.In(RigParamX.PM_FREQA, rd) && (_vfo == RigParamX.PM_VFOAA || _vfo == RigParamX.PM_VFOBA))
                    result = _freqA;
                else if (RigParams.In(RigParamX.PM_FREQB, rd) && (_vfo == RigParamX.PM_VFOAB || _vfo == RigParamX.PM_VFOBB))
                    result = _freqB;
                else if (_tx == RigParamX.PM_TX)
                    result = _freq;
                else
                    result = 0;

                // include XIT
                if (_xit == RigParamX.PM_XITON) result += _ritOffset;
                return result;
            }
        }
    }
}
