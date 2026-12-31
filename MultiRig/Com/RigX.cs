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
using System.Runtime.InteropServices;
using MultiRig.Core;

namespace MultiRig.Com
{
    /// <summary>
    /// The RigX COM object (AutoRig.pas). Thin wrapper that forwards
    /// everything to the shared RigEngine of the corresponding rig number.
    /// </summary>
    [ComVisible(true)]
    [Guid(ComIds.ClsidRigX)]
    [ClassInterface(ClassInterfaceType.None)]
    public sealed class RigX : IRigX
    {
        private readonly RigEngine _rig;
        private readonly MultiRigX _parent;
        private readonly PortBitsX _portBits;

        internal RigX(RigEngine rig, MultiRigX parent)
        {
            _rig = rig;
            _parent = parent;
            _portBits = new PortBitsX(rig);
        }

        public string RigType { get { return _rig.RigType; } }
        public int ReadableParams { get { return _rig.ReadableParams; } }
        public int WriteableParams { get { return _rig.WriteableParams; } }

        public bool IsParamReadable(RigParamX Param)
        {
            return (_rig.ReadableParams & (int)Param) != 0;
        }

        public bool IsParamWriteable(RigParamX Param)
        {
            return (_rig.WriteableParams & (int)Param) != 0;
        }

        public RigStatusX Status { get { return (RigStatusX)(int)_rig.Status; } }
        public string StatusStr { get { return _rig.StatusStr; } }

        // get: values as last read from the rig; set: queue a write command
        public int Freq { get { return _rig.Freq; } set { _rig.Freq = value; } }
        public int FreqA { get { return _rig.FreqA; } set { _rig.FreqA = value; } }
        public int FreqB { get { return _rig.FreqB; } set { _rig.FreqB = value; } }
        public int RitOffset { get { return _rig.RitOffset; } set { _rig.RitOffset = value; } }
        public int Pitch { get { return _rig.Pitch; } set { _rig.Pitch = value; } }

        public RigParamX Vfo { get { return _rig.Vfo; } set { _rig.Vfo = RigParams.FromInt((int)value); } }
        public RigParamX Split { get { return _rig.Split; } set { _rig.Split = RigParams.FromInt((int)value); } }
        public RigParamX Rit { get { return _rig.Rit; } set { _rig.Rit = RigParams.FromInt((int)value); } }
        public RigParamX Xit { get { return _rig.Xit; } set { _rig.Xit = RigParams.FromInt((int)value); } }
        public RigParamX Tx { get { return _rig.Tx; } set { _rig.Tx = RigParams.FromInt((int)value); } }
        public RigParamX Mode { get { return _rig.Mode; } set { _rig.SetModeFromClient(RigParams.FromInt((int)value)); } }

        public void ClearRit() { _rig.ClearRit(); }
        public void SetSimplexMode(int Freq) { _rig.SetSimplexMode(Freq); }
        public void SetSplitMode(int RxFreq, int TxFreq) { _rig.SetSplitMode(RxFreq, TxFreq); }
        public int FrequencyOfTone(int Tone) { return _rig.FrequencyOfTone(Tone); }

        /// <summary>
        /// Command: byte array or string; ReplyEnd: byte array, string or empty.
        /// The reply is returned by the CustomReply event to this client only.
        /// </summary>
        public void SendCustomCommand(object Command, int ReplyLength, object ReplyEnd)
        {
            byte[] cmd;
            if (Command is byte[])
                cmd = (byte[])Command;
            else if (Command is string)
                cmd = ByteFuns.StrToBytes((string)Command);
            else
                return;

            byte[] trm;
            if (ReplyEnd is byte[])
                trm = (byte[])ReplyEnd;
            else if (ReplyEnd is string)
                trm = ByteFuns.StrToBytes((string)ReplyEnd);
            else
                trm = null;

            _rig.AddCustomCommand(_parent, cmd, ReplyLength, trm);
        }

        public int GetRxFrequency() { return _rig.GetRxFrequency(); }
        public int GetTxFrequency() { return _rig.GetTxFrequency(); }

        public IPortBits PortBits { get { return _portBits; } }
    }
}
