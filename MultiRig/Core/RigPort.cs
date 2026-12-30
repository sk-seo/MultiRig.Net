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
    // -------------------------------------------------------------------------
    // Serial port abstraction used by RigEngine (TAlCommPort of the original).
    // SerialRigPort is the real port, NullRigPort a placeholder for tests.
    // -------------------------------------------------------------------------

    internal enum PortParity { None, Odd, Even, Mark, Space }
    internal enum PortStopBits { One, OnePointFive, Two }
    internal enum FlowControl { Low, High, Handshake }
    internal enum RxBlockMode { Char, BlockSize, Terminator }

    internal sealed class PortSettings
    {
        public int Port = 1;            // COMx
        public int BaudRate = 9600;
        public int DataBits = 8;
        public PortParity Parity = PortParity.None;
        public PortStopBits StopBits = PortStopBits.One;
        public FlowControl RtsMode = FlowControl.High;
        public FlowControl DtrMode = FlowControl.High;

        public override string ToString()
        {
            return string.Format("COM{0} {1} Bd", Port, BaudRate);
        }
    }

    internal interface IRigPort : IDisposable
    {
        PortSettings Settings { get; }

        /// <summary>Open/close the port. Setting true may throw when the port is not available.</summary>
        bool Open { get; set; }

        /// <summary>Bytes still waiting to be sent.</summary>
        int TxQueue { get; }

        /// <summary>Received bytes not yet taken by the rig.</summary>
        byte[] RxBuffer { get; }

        void PurgeRx();
        void PurgeTx();

        RxBlockMode RxBlockMode { get; set; }
        int RxBlockSize { get; set; }
        byte[] RxBlockTerminator { get; set; }

        void Send(byte[] data);

        bool RtsBit { get; set; }
        bool DtrBit { get; set; }
        bool CtsBit { get; }
        bool DsrBit { get; }
        bool RlsdBit { get; }

        /// <summary>A complete block (according to RxBlockMode) has been received.</summary>
        event EventHandler Received;

        /// <summary>The transmit buffer has become empty.</summary>
        event EventHandler Sent;

        /// <summary>CTS or DSR changed.</summary>
        event EventHandler CtsDsr;
    }

    /// <summary>Placeholder for tests: the port is never available.</summary>
    internal sealed class NullRigPort : IRigPort
    {
        private readonly PortSettings _settings = new PortSettings();

        public PortSettings Settings { get { return _settings; } }

        public bool Open
        {
            get { return false; }
            set { /* serial port support follows in step 3 */ }
        }

        public int TxQueue { get { return 0; } }
        public byte[] RxBuffer { get { return new byte[0]; } }
        public void PurgeRx() { }
        public void PurgeTx() { }

        public RxBlockMode RxBlockMode { get; set; }
        public int RxBlockSize { get; set; }
        public byte[] RxBlockTerminator { get; set; }

        public void Send(byte[] data) { }

        public bool RtsBit { get; set; }
        public bool DtrBit { get; set; }
        public bool CtsBit { get { return false; } }
        public bool DsrBit { get { return false; } }
        public bool RlsdBit { get { return false; } }

#pragma warning disable 67 // events are never raised by the placeholder
        public event EventHandler Received;
        public event EventHandler Sent;
        public event EventHandler CtsDsr;
#pragma warning restore 67

        public void Dispose() { }
    }
}
