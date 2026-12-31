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
using System.Runtime.InteropServices;
using MultiRig.Core;

namespace MultiRig.Com
{
    /// <summary>
    /// The PortBits COM object (AutoPort.pas): direct access to RTS/DTR/CTS/DSR
    /// of the serial port of a rig (used e.g. for PTT via RTS/DTR).
    /// </summary>
    [ComVisible(true)]
    [Guid(ComIds.ClsidPortBits)]
    [ClassInterface(ClassInterfaceType.None)]
    public sealed class PortBitsX : IPortBits
    {
        private readonly RigEngine _rig;

        internal PortBitsX(RigEngine rig)
        {
            _rig = rig;
        }

        /// <summary>Not implemented in the original either.</summary>
        public bool Lock() { return false; }

        public bool Rts { get { return _rig.ComPort.RtsBit; } set { _rig.ComPort.RtsBit = value; } }
        public bool Dtr { get { return _rig.ComPort.DtrBit; } set { _rig.ComPort.DtrBit = value; } }
        public bool Cts { get { return _rig.ComPort.CtsBit; } }
        public bool Dsr { get { return _rig.ComPort.DsrBit; } }

        /// <summary>Not implemented in the original either.</summary>
        public void Unlock() { }
    }
}
