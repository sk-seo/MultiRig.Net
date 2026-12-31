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

namespace MultiRig.Com
{
    // -------------------------------------------------------------------------
    // 1:1 translation of the OmniRig 2.1 type library (OmniRig.ridl).
    // The ORDER of the members defines the vtable layout of the dual
    // interfaces and must match the type library exactly. Do not reorder!
    // -------------------------------------------------------------------------

    [ComVisible(true)]
    [Guid(ComIds.GuidRigParamX)]
    public enum RigParamX
    {
        PM_UNKNOWN = 1,
        PM_FREQ = 2,
        PM_FREQA = 4,
        PM_FREQB = 8,
        PM_PITCH = 16,
        PM_RITOFFSET = 32,
        PM_RIT0 = 64,
        PM_VFOAA = 128,
        PM_VFOAB = 256,
        PM_VFOBA = 512,
        PM_VFOBB = 1024,
        PM_VFOA = 2048,
        PM_VFOB = 4096,
        PM_VFOEQUAL = 8192,
        PM_VFOSWAP = 16384,
        PM_SPLITON = 32768,
        PM_SPLITOFF = 65536,
        PM_RITON = 131072,
        PM_RITOFF = 262144,
        PM_XITON = 524288,
        PM_XITOFF = 1048576,
        PM_RX = 2097152,
        PM_TX = 4194304,
        PM_CW_U = 8388608,
        PM_CW_L = 16777216,
        PM_SSB_U = 33554432,
        PM_SSB_L = 67108864,
        PM_DIG_U = 134217728,
        PM_DIG_L = 268435456,
        PM_AM = 536870912,
        PM_FM = 1073741824
    }

    [ComVisible(true)]
    [Guid(ComIds.GuidRigStatusX)]
    public enum RigStatusX
    {
        ST_NOTCONFIGURED = 0,
        ST_DISABLED = 1,
        ST_PORTBUSY = 2,
        ST_NOTRESPONDING = 3,
        ST_ONLINE = 4
    }

    [ComVisible(true)]
    [Guid(ComIds.IidMultiRigX)]
    [InterfaceType(ComInterfaceType.InterfaceIsDual)]
    public interface IMultiRigX
    {
        [DispId(1)]
        int InterfaceVersion { get; }

        [DispId(2)]
        int SoftwareVersion { get; }

        [DispId(3)]
        IRigX Rig1 { get; }

        [DispId(4)]
        IRigX Rig2 { get; }

        [DispId(5)]
        IRigX Rig3 { get; }

        [DispId(6)]
        IRigX Rig4 { get; }

        [DispId(7)]
        bool DialogVisible
        {
            [return: MarshalAs(UnmanagedType.VariantBool)] get;
            [param: MarshalAs(UnmanagedType.VariantBool)] set;
        }
    }

    [ComVisible(true)]
    [Guid(ComIds.IidRigX)]
    [InterfaceType(ComInterfaceType.InterfaceIsDual)]
    public interface IRigX
    {
        [DispId(1)]
        string RigType { [return: MarshalAs(UnmanagedType.BStr)] get; }

        [DispId(2)]
        int ReadableParams { get; }

        [DispId(3)]
        int WriteableParams { get; }

        [DispId(4)]
        [return: MarshalAs(UnmanagedType.VariantBool)]
        bool IsParamReadable(RigParamX Param);

        [DispId(5)]
        [return: MarshalAs(UnmanagedType.VariantBool)]
        bool IsParamWriteable(RigParamX Param);

        [DispId(6)]
        RigStatusX Status { get; }

        [DispId(7)]
        string StatusStr { [return: MarshalAs(UnmanagedType.BStr)] get; }

        [DispId(8)]
        int Freq { get; set; }

        [DispId(9)]
        int FreqA { get; set; }

        [DispId(10)]
        int FreqB { get; set; }

        [DispId(11)]
        int RitOffset { get; set; }

        [DispId(12)]
        int Pitch { get; set; }

        [DispId(13)]
        RigParamX Vfo { get; set; }

        [DispId(14)]
        RigParamX Split { get; set; }

        [DispId(15)]
        RigParamX Rit { get; set; }

        [DispId(16)]
        RigParamX Xit { get; set; }

        [DispId(17)]
        RigParamX Tx { get; set; }

        [DispId(18)]
        RigParamX Mode { get; set; }

        [DispId(19)]
        void ClearRit();

        [DispId(20)]
        void SetSimplexMode(int Freq);

        [DispId(21)]
        void SetSplitMode(int RxFreq, int TxFreq);

        [DispId(22)]
        int FrequencyOfTone(int Tone);

        [DispId(23)]
        void SendCustomCommand([MarshalAs(UnmanagedType.Struct)] object Command,
                               int ReplyLength,
                               [MarshalAs(UnmanagedType.Struct)] object ReplyEnd);

        [DispId(24)]
        int GetRxFrequency();

        [DispId(25)]
        int GetTxFrequency();

        [DispId(26)]
        IPortBits PortBits { get; }
    }

    [ComVisible(true)]
    [Guid(ComIds.IidPortBits)]
    [InterfaceType(ComInterfaceType.InterfaceIsDual)]
    public interface IPortBits
    {
        [DispId(1)]
        [return: MarshalAs(UnmanagedType.VariantBool)]
        bool Lock();

        [DispId(2)]
        bool Rts
        {
            [return: MarshalAs(UnmanagedType.VariantBool)] get;
            [param: MarshalAs(UnmanagedType.VariantBool)] set;
        }

        [DispId(3)]
        bool Dtr
        {
            [return: MarshalAs(UnmanagedType.VariantBool)] get;
            [param: MarshalAs(UnmanagedType.VariantBool)] set;
        }

        [DispId(4)]
        bool Cts { [return: MarshalAs(UnmanagedType.VariantBool)] get; }

        [DispId(5)]
        bool Dsr { [return: MarshalAs(UnmanagedType.VariantBool)] get; }

        [DispId(6)]
        void Unlock();
    }

    /// <summary>Outgoing (event) interface, implemented by the clients.</summary>
    [ComVisible(true)]
    [Guid(ComIds.IidMultiRigXEvents)]
    [InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
    public interface IMultiRigXEvents
    {
        [DispId(1)]
        void VisibleChange();

        [DispId(2)]
        void RigTypeChange(int RigNumber);

        [DispId(3)]
        void StatusChange(int RigNumber);

        [DispId(4)]
        void ParamsChange(int RigNumber, int Params);

        [DispId(5)]
        void CustomReply(int RigNumber,
                         [MarshalAs(UnmanagedType.Struct)] object Command,
                         [MarshalAs(UnmanagedType.Struct)] object Reply);
    }

    // delegates for the events of OmniRigX; names of the events must match
    // the method names of IOmniRigXEvents
    [ComVisible(false)] public delegate void VisibleChangeHandler();
    [ComVisible(false)] public delegate void RigTypeChangeHandler(int RigNumber);
    [ComVisible(false)] public delegate void StatusChangeHandler(int RigNumber);
    [ComVisible(false)] public delegate void ParamsChangeHandler(int RigNumber, int Params);
    [ComVisible(false)] public delegate void CustomReplyHandler(int RigNumber, object Command, object Reply);
}
