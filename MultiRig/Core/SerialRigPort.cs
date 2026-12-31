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
using System.Runtime.InteropServices;
using System.Threading;

namespace MultiRig.Core
{
    /// <summary>
    /// Serial port, port of TAlCommPort (AlComPrt.pas) of the Delphi original:
    /// Win32 API with overlapped I/O, a worker thread waits for port events
    /// (EV_RXCHAR, EV_TXEMPTY, EV_ERR, EV_CTS/DSR/RLSD) and hands them over
    /// to the UI thread, where the rig logic runs.
    /// </summary>
    internal sealed class SerialRigPort : IRigPort
    {
        private const int BufSize = 1024;
        private static readonly IntPtr InvalidHandle = new IntPtr(-1);

        private readonly PortSettings _settings = new PortSettings();
        private readonly SynchronizationContext _ui;
        private readonly List<byte> _rxBuffer = new List<byte>();

        private IntPtr _handle = InvalidHandle;
        private Win32.COMMTIMEOUTS _oldTimeouts;

        // worker thread
        private Thread _thread;
        private IntPtr _stopEvent = IntPtr.Zero;
        private IntPtr _waitEvent = IntPtr.Zero;
        private IntPtr _waitOverlapped = IntPtr.Zero;
        private IntPtr _eventMask = IntPtr.Zero;
        private volatile bool _stopping;

        // overlapped read and write
        private IntPtr _readEvent = IntPtr.Zero;
        private IntPtr _readOverlapped = IntPtr.Zero;
        private IntPtr _writeEvent = IntPtr.Zero;
        private IntPtr _writeOverlapped = IntPtr.Zero;
        private IntPtr _writeBuffer = IntPtr.Zero;

        // remember what was set via RtsBit, DtrBit
        private bool _lastDtrBit;
        private bool _lastRtsBit;

        public SerialRigPort()
        {
            // events of the worker thread are executed on the UI thread
            _ui = SynchronizationContext.Current;
            _settings.RtsMode = FlowControl.Low;
            _settings.DtrMode = FlowControl.Low;
            _settings.BaudRate = 19200;
        }

        public PortSettings Settings { get { return _settings; } }

        public RxBlockMode RxBlockMode { get; set; }
        public int RxBlockSize { get; set; }
        public byte[] RxBlockTerminator { get; set; }

        public event EventHandler Received;
        public event EventHandler Sent;
        public event EventHandler CtsDsr;

        public byte[] RxBuffer
        {
            get { return _rxBuffer.ToArray(); }
        }

        // =====================================================================
        // open / close
        // =====================================================================

        public bool Open
        {
            get { return _handle != InvalidHandle; }
            set
            {
                if (value == Open) return;
                if (value) OpenPort(); else ClosePort();
            }
        }

        private void OpenPort()
        {
            string name = @"\\.\COM" + _settings.Port;
            _handle = Win32.CreateFile(name, Win32.GENERIC_READ | Win32.GENERIC_WRITE, 0, IntPtr.Zero,
                Win32.OPEN_EXISTING, Win32.FILE_FLAG_OVERLAPPED, IntPtr.Zero);
            if (_handle == InvalidHandle)
                return;

            try
            {
                // set port params
                if (!Win32.SetupComm(_handle, BufSize, BufSize)) throw new RigFileAbort();

                Win32.DCB dcb = BuildDcb();
                if (!Win32.SetCommState(_handle, ref dcb)) throw new RigFileAbort();

                if (!Win32.GetCommTimeouts(_handle, out _oldTimeouts)) throw new RigFileAbort();

                // read returns immediately, write waits infinitely
                var timeouts = new Win32.COMMTIMEOUTS
                {
                    ReadIntervalTimeout = 0xFFFF,
                    ReadTotalTimeoutMultiplier = 0,
                    ReadTotalTimeoutConstant = 0,
                    WriteTotalTimeoutMultiplier = 0,
                    WriteTotalTimeoutConstant = 0
                };
                if (!Win32.SetCommTimeouts(_handle, ref timeouts)) throw new RigFileAbort();

                if (!Win32.SetCommMask(_handle, Win32.EV_TXEMPTY | Win32.EV_RXCHAR | Win32.EV_ERR
                    | Win32.EV_CTS | Win32.EV_DSR | Win32.EV_RLSD)) throw new RigFileAbort();

                AllocateOverlapped();

                // start sending/receiving
                StartThread();
            }
            catch (Exception)
            {
                // could not configure port, close it
                FreeOverlapped();
                Win32.CloseHandle(_handle);
                _handle = InvalidHandle;
            }
        }

        private void ClosePort()
        {
            PurgeRx();
            PurgeTx();
            StopThread();
            CancelPendingWrite();
            Win32.SetCommTimeouts(_handle, ref _oldTimeouts);
            Win32.CloseHandle(_handle);
            _handle = InvalidHandle;
            FreeOverlapped();
        }

        public void Dispose()
        {
            Open = false;
        }

        /// <summary>DCB like the original (TAlCommPort.Create and SetDtrMode/SetRtsMode).</summary>
        private Win32.DCB BuildDcb()
        {
            // flow control flags, see AlComPrt.pas
            uint[] dtrFlags = { 0x0000, 0x0010, 0x0024 };
            uint[] rtsFlags = { 0x0000, 0x1000, 0x2004 };
            const uint otherFlags = 0x0001; // fBinary

            return new Win32.DCB
            {
                DCBlength = (uint)Marshal.SizeOf(typeof(Win32.DCB)),
                BaudRate = (uint)_settings.BaudRate,
                Flags = dtrFlags[(int)_settings.DtrMode] | rtsFlags[(int)_settings.RtsMode] | otherFlags,
                XonLim = BufSize / 2,
                XoffLim = BufSize * 3 / 4,
                ByteSize = (byte)Math.Max(5, Math.Min(8, _settings.DataBits)),
                Parity = (byte)_settings.Parity,
                StopBits = (byte)_settings.StopBits,
                XonChar = 17,
                XoffChar = 19
            };
        }

        // =====================================================================
        // worker thread (TPortThread)
        // =====================================================================

        private void StartThread()
        {
            _stopping = false;
            _stopEvent = Win32.CreateEvent(IntPtr.Zero, true, false, null);
            _waitEvent = Win32.CreateEvent(IntPtr.Zero, true, false, null);
            _waitOverlapped = Win32.AllocOverlapped(_waitEvent);
            _eventMask = Marshal.AllocHGlobal(4);

            _thread = new Thread(ThreadProc)
            {
                IsBackground = true,
                Priority = ThreadPriority.Highest,
                Name = "MultiRig COM" + _settings.Port
            };
            _thread.Start();
        }

        private void StopThread()
        {
            if (_thread == null) return;

            _stopping = true;
            Win32.SetEvent(_stopEvent);
            // let a pending WaitCommEvent return
            Win32.SetCommMask(_handle, 0);
            _thread.Join(2000);
            _thread = null;

            // make sure the overlapped WaitCommEvent is finished before freeing its memory
            uint dummy;
            Win32.CancelIoEx(_handle, _waitOverlapped);
            Win32.GetOverlappedResult(_handle, _waitOverlapped, out dummy, true);

            Win32.CloseHandle(_stopEvent);
            Win32.CloseHandle(_waitEvent);
            Marshal.FreeHGlobal(_waitOverlapped);
            Marshal.FreeHGlobal(_eventMask);
            _stopEvent = _waitEvent = _waitOverlapped = _eventMask = IntPtr.Zero;
        }

        private void ThreadProc()
        {
            IntPtr[] handles = { _stopEvent, _waitEvent };

            while (!_stopping)
            {
                // ask system to report events
                Marshal.WriteInt32(_eventMask, 0);
                Win32.ResetEvent(_waitEvent);
                if (!Win32.WaitCommEvent(_handle, _eventMask, _waitOverlapped))
                {
                    int error = Marshal.GetLastWin32Error();
                    if (error != Win32.ERROR_IO_PENDING)
                    {
                        // port gone (e.g. USB adapter removed): avoid a busy loop
                        if (_stopping) break;
                        Thread.Sleep(50);
                        continue;
                    }

                    // wait for events
                    uint r = Win32.WaitForMultipleObjects(2, handles, false, Win32.INFINITE);
                    if (r == Win32.WAIT_OBJECT_0 || _stopping)
                        break;
                    if (r != Win32.WAIT_OBJECT_0 + 1)
                        continue;

                    uint dummy;
                    if (!Win32.GetOverlappedResult(_handle, _waitOverlapped, out dummy, false))
                        continue;
                }

                // handle the event on the UI thread
                uint occurred = (uint)Marshal.ReadInt32(_eventMask);
                if (occurred != 0)
                    Post(occurred);
            }
        }

        private void Post(uint occurred)
        {
            SendOrPostCallback handler = delegate
            {
                if (!Open) return;
                try
                {
                    if ((occurred & Win32.EV_ERR) != 0) FireErrEvent();
                    if ((occurred & Win32.EV_TXEMPTY) != 0) FireTxEvent();
                    if ((occurred & Win32.EV_RXCHAR) != 0) DataFromPort();
                    if ((occurred & (Win32.EV_CTS | Win32.EV_DSR | Win32.EV_RLSD)) != 0) FireCtsDsrEvent();
                }
                catch (Exception ex)
                {
                    Logger.Log("COM{0} {{!}}exception in port event: {1}", _settings.Port, ex.Message);
                }
            };

            if (_ui != null)
                _ui.Post(handler, null);
            else
                handler(null);
        }

        // =====================================================================
        // read / write
        // =====================================================================

        private void AllocateOverlapped()
        {
            _readEvent = Win32.CreateEvent(IntPtr.Zero, true, false, null);
            _readOverlapped = Win32.AllocOverlapped(_readEvent);
            _writeEvent = Win32.CreateEvent(IntPtr.Zero, true, false, null);
            _writeOverlapped = Win32.AllocOverlapped(_writeEvent);
        }

        private void FreeOverlapped()
        {
            if (_readOverlapped != IntPtr.Zero) Marshal.FreeHGlobal(_readOverlapped);
            if (_writeOverlapped != IntPtr.Zero) Marshal.FreeHGlobal(_writeOverlapped);
            if (_writeBuffer != IntPtr.Zero) Marshal.FreeHGlobal(_writeBuffer);
            if (_readEvent != IntPtr.Zero) Win32.CloseHandle(_readEvent);
            if (_writeEvent != IntPtr.Zero) Win32.CloseHandle(_writeEvent);
            _readOverlapped = _writeOverlapped = _writeBuffer = _readEvent = _writeEvent = IntPtr.Zero;
        }

        public void PurgeRx()
        {
            if (Open)
                Win32.PurgeComm(_handle, Win32.PURGE_RXCLEAR | Win32.PURGE_RXABORT);
            _rxBuffer.Clear();
        }

        public void PurgeTx()
        {
            if (Open)
                Win32.PurgeComm(_handle, Win32.PURGE_TXCLEAR | Win32.PURGE_TXABORT);
        }

        private void DataFromPort()
        {
            // read rx count
            uint errors;
            Win32.COMSTAT stat;
            Win32.ClearCommError(_handle, out errors, out stat);
            uint count = stat.cbInQue;
            if (count == 0) return;

            // read bytes
            IntPtr buffer = Marshal.AllocHGlobal((int)count);
            try
            {
                Win32.ResetEvent(_readEvent);
                Win32.ZeroOverlapped(_readOverlapped, _readEvent);
                uint read = 0;
                if (!Win32.ReadFile(_handle, buffer, count, IntPtr.Zero, _readOverlapped))
                {
                    if (Marshal.GetLastWin32Error() != Win32.ERROR_IO_PENDING)
                        return;
                }
                if (!Win32.GetOverlappedResult(_handle, _readOverlapped, out read, true))
                    return;

                var data = new byte[read];
                Marshal.Copy(buffer, data, 0, (int)read);
                _rxBuffer.AddRange(data);
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }

            // fire rx event according to RxBlockMode
            bool fire;
            switch (RxBlockMode)
            {
                case RxBlockMode.BlockSize: fire = _rxBuffer.Count >= RxBlockSize; break;
                case RxBlockMode.Terminator: fire = ContainsTerminator(); break;
                default: fire = true; break;
            }

            // purge buffer
            if (fire)
            {
                FireRxEvent();
                _rxBuffer.Clear();
            }
        }

        private bool ContainsTerminator()
        {
            byte[] t = RxBlockTerminator;
            if (ByteFuns.IsEmpty(t) || _rxBuffer.Count < t.Length)
                return false;
            for (int i = 0; i <= _rxBuffer.Count - t.Length; i++)
            {
                int j = 0;
                while (j < t.Length && _rxBuffer[i + j] == t[j]) j++;
                if (j == t.Length)
                    return true;
            }
            return false;
        }

        public void Send(byte[] data)
        {
            if (ByteFuns.IsEmpty(data) || !Open) return;

            CancelPendingWrite();

            _writeBuffer = Marshal.AllocHGlobal(data.Length);
            Marshal.Copy(data, 0, _writeBuffer, data.Length);
            Win32.ResetEvent(_writeEvent);
            Win32.ZeroOverlapped(_writeOverlapped, _writeEvent);

            if (Win32.WriteFile(_handle, _writeBuffer, (uint)data.Length, IntPtr.Zero, _writeOverlapped))
            {
                FireTxEvent();
                return;
            }

            int error = Marshal.GetLastWin32Error();
            if (error == Win32.ERROR_IO_PENDING)
                return; // EV_TXEMPTY follows
            FireErrEvent();
        }

        /// <summary>The memory of a previous overlapped write may only be freed when it is finished.</summary>
        private void CancelPendingWrite()
        {
            if (_writeBuffer == IntPtr.Zero) return;

            uint dummy;
            if (!Win32.GetOverlappedResult(_handle, _writeOverlapped, out dummy, false)
                && Marshal.GetLastWin32Error() == Win32.ERROR_IO_INCOMPLETE)
            {
                Win32.CancelIoEx(_handle, _writeOverlapped);
                Win32.GetOverlappedResult(_handle, _writeOverlapped, out dummy, true);
            }
            Marshal.FreeHGlobal(_writeBuffer);
            _writeBuffer = IntPtr.Zero;
        }

        public int TxQueue
        {
            get
            {
                if (!Open) return 0;
                uint errors;
                Win32.COMSTAT stat;
                Win32.ClearCommError(_handle, out errors, out stat);
                return (int)stat.cbOutQue;
            }
        }

        // =====================================================================
        // events
        // =====================================================================

        private void FireErrEvent()
        {
            Logger.Log("COM{0} {{!}}port error", _settings.Port);
        }

        private void FireTxEvent()
        {
            EventHandler h = Sent;
            if (h != null) h(this, EventArgs.Empty);
        }

        private void FireRxEvent()
        {
            EventHandler h = Received;
            if (h != null) h(this, EventArgs.Empty);
        }

        private void FireCtsDsrEvent()
        {
            EventHandler h = CtsDsr;
            if (h != null) h(this, EventArgs.Empty);
        }

        // =====================================================================
        // control bits
        // =====================================================================

        private uint ModemStatus
        {
            get
            {
                uint stat = 0;
                if (Open) Win32.GetCommModemStatus(_handle, out stat);
                return stat;
            }
        }

        public bool CtsBit { get { return (ModemStatus & Win32.MS_CTS_ON) != 0; } }
        public bool DsrBit { get { return (ModemStatus & Win32.MS_DSR_ON) != 0; } }
        public bool RlsdBit { get { return (ModemStatus & Win32.MS_RLSD_ON) != 0; } }

        public bool DtrBit
        {
            get { return _lastDtrBit; }
            set
            {
                if (_settings.DtrMode == FlowControl.Handshake) return;
                if (Open) Win32.EscapeCommFunction(_handle, value ? Win32.SETDTR : Win32.CLRDTR);
                _lastDtrBit = value;
            }
        }

        public bool RtsBit
        {
            get { return _lastRtsBit; }
            set
            {
                if (_settings.RtsMode == FlowControl.Handshake) return;
                if (Open) Win32.EscapeCommFunction(_handle, value ? Win32.SETRTS : Win32.CLRRTS);
                _lastRtsBit = value;
            }
        }
    }

    /// <summary>Win32 serial port API.</summary>
    internal static class Win32
    {
        public const uint GENERIC_READ = 0x80000000;
        public const uint GENERIC_WRITE = 0x40000000;
        public const uint OPEN_EXISTING = 3;
        public const uint FILE_FLAG_OVERLAPPED = 0x40000000;

        public const uint EV_RXCHAR = 0x0001;
        public const uint EV_TXEMPTY = 0x0004;
        public const uint EV_CTS = 0x0008;
        public const uint EV_DSR = 0x0010;
        public const uint EV_RLSD = 0x0020;
        public const uint EV_ERR = 0x0080;

        public const uint PURGE_TXABORT = 0x0001;
        public const uint PURGE_RXABORT = 0x0002;
        public const uint PURGE_TXCLEAR = 0x0004;
        public const uint PURGE_RXCLEAR = 0x0008;

        public const uint SETRTS = 3;
        public const uint CLRRTS = 4;
        public const uint SETDTR = 5;
        public const uint CLRDTR = 6;

        public const uint MS_CTS_ON = 0x0010;
        public const uint MS_DSR_ON = 0x0020;
        public const uint MS_RLSD_ON = 0x0080;

        public const int ERROR_IO_INCOMPLETE = 996;
        public const int ERROR_IO_PENDING = 997;
        public const uint WAIT_OBJECT_0 = 0;
        public const uint INFINITE = 0xFFFFFFFF;

        [StructLayout(LayoutKind.Sequential)]
        public struct DCB
        {
            public uint DCBlength;
            public uint BaudRate;
            public uint Flags;
            public ushort wReserved;
            public ushort XonLim;
            public ushort XoffLim;
            public byte ByteSize;
            public byte Parity;
            public byte StopBits;
            public byte XonChar;
            public byte XoffChar;
            public byte ErrorChar;
            public byte EofChar;
            public byte EvtChar;
            public ushort wReserved1;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct COMMTIMEOUTS
        {
            public uint ReadIntervalTimeout;
            public uint ReadTotalTimeoutMultiplier;
            public uint ReadTotalTimeoutConstant;
            public uint WriteTotalTimeoutMultiplier;
            public uint WriteTotalTimeoutConstant;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct COMSTAT
        {
            public uint Flags;
            public uint cbInQue;
            public uint cbOutQue;
        }

        /// <summary>OVERLAPPED: Internal, InternalHigh (pointer size), Offset, OffsetHigh, hEvent.</summary>
        private static int OverlappedSize { get { return 3 * IntPtr.Size + 8; } }
        private static int OverlappedEventOffset { get { return 2 * IntPtr.Size + 8; } }

        public static IntPtr AllocOverlapped(IntPtr hEvent)
        {
            IntPtr p = Marshal.AllocHGlobal(OverlappedSize);
            ZeroOverlapped(p, hEvent);
            return p;
        }

        public static void ZeroOverlapped(IntPtr p, IntPtr hEvent)
        {
            for (int i = 0; i < OverlappedSize; i++)
                Marshal.WriteByte(p, i, 0);
            Marshal.WriteIntPtr(p, OverlappedEventOffset, hEvent);
        }

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern IntPtr CreateFile(string fileName, uint access, uint share, IntPtr security,
            uint creation, uint flags, IntPtr template);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CloseHandle(IntPtr handle);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetupComm(IntPtr handle, uint inQueue, uint outQueue);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetCommState(IntPtr handle, ref DCB dcb);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetCommTimeouts(IntPtr handle, out COMMTIMEOUTS timeouts);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetCommTimeouts(IntPtr handle, ref COMMTIMEOUTS timeouts);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetCommMask(IntPtr handle, uint mask);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool WaitCommEvent(IntPtr handle, IntPtr eventMask, IntPtr overlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ClearCommError(IntPtr handle, out uint errors, out COMSTAT stat);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool PurgeComm(IntPtr handle, uint flags);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EscapeCommFunction(IntPtr handle, uint func);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetCommModemStatus(IntPtr handle, out uint modemStat);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadFile(IntPtr handle, IntPtr buffer, uint count, IntPtr bytesRead, IntPtr overlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool WriteFile(IntPtr handle, IntPtr buffer, uint count, IntPtr bytesWritten, IntPtr overlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetOverlappedResult(IntPtr handle, IntPtr overlapped, out uint bytes,
            [MarshalAs(UnmanagedType.Bool)] bool wait);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CancelIoEx(IntPtr handle, IntPtr overlapped);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern IntPtr CreateEvent(IntPtr security, [MarshalAs(UnmanagedType.Bool)] bool manualReset,
            [MarshalAs(UnmanagedType.Bool)] bool initialState, string name);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetEvent(IntPtr handle);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ResetEvent(IntPtr handle);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern uint WaitForMultipleObjects(uint count, IntPtr[] handles,
            [MarshalAs(UnmanagedType.Bool)] bool waitAll, uint milliseconds);
    }
}
