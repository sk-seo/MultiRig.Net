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
using MultiRig.Com;

namespace MultiRig.Core
{
    /// <summary>
    /// The rig parameters of the Delphi original (TRigParam, pmNone..pmFM).
    /// Each parameter is represented by its RigParamX bit (1 shl Ord(Param)),
    /// pmNone corresponds to PM_UNKNOWN. A parameter set (TRigParamSet) is an
    /// int bit mask, identical to ParamsToInt() of the original.
    /// </summary>
    internal static class RigParams
    {
        public const RigParamX None = RigParamX.PM_UNKNOWN;

        /// <summary>Names as used in the rig description files, index = Ord(TRigParam).</summary>
        private static readonly string[] Names =
        {
            "pmNone",
            "pmFreq", "pmFreqA", "pmFreqB", "pmPitch", "pmRitOffset", "pmRit0",
            "pmVfoAA", "pmVfoAB", "pmVfoBA", "pmVfoBB", "pmVfoA", "pmVfoB", "pmVfoEqual", "pmVfoSwap",
            "pmSplitOn", "pmSplitOff",
            "pmRitOn", "pmRitOff",
            "pmXitOn", "pmXitOff",
            "pmRx", "pmTx",
            "pmCW_U", "pmCW_L", "pmSSB_U", "pmSSB_L", "pmDIG_U", "pmDIG_L", "pmAM", "pmFM"
        };

        public const int Count = 31;

        // parameter groups of the original (RigCmds.pas)
        public const int NumericParams = (int)(RigParamX.PM_FREQ | RigParamX.PM_FREQA | RigParamX.PM_FREQB
            | RigParamX.PM_PITCH | RigParamX.PM_RITOFFSET);

        public const int VfoParams = (int)(RigParamX.PM_VFOAA | RigParamX.PM_VFOAB | RigParamX.PM_VFOBA
            | RigParamX.PM_VFOBB | RigParamX.PM_VFOA | RigParamX.PM_VFOB | RigParamX.PM_VFOEQUAL | RigParamX.PM_VFOSWAP);

        public const int SplitParams = (int)(RigParamX.PM_SPLITON | RigParamX.PM_SPLITOFF);
        public const int RitOnParams = (int)(RigParamX.PM_RITON | RigParamX.PM_RITOFF);
        public const int XitOnParams = (int)(RigParamX.PM_XITON | RigParamX.PM_XITOFF);
        public const int TxParams = (int)(RigParamX.PM_RX | RigParamX.PM_TX);

        public const int ModeParams = (int)(RigParamX.PM_CW_U | RigParamX.PM_CW_L | RigParamX.PM_SSB_U
            | RigParamX.PM_SSB_L | RigParamX.PM_DIG_U | RigParamX.PM_DIG_L | RigParamX.PM_AM | RigParamX.PM_FM);

        public static bool In(RigParamX param, int set)
        {
            return ((int)param & set) != 0;
        }

        public static RigParamX FromOrdinal(int ordinal)
        {
            return (RigParamX)(1 << ordinal);
        }

        public static int Ordinal(RigParamX param)
        {
            int value = (int)param;
            for (int i = 0; i < Count; i++)
                if (value == 1 << i)
                    return i;
            return 0;
        }

        public static string ToName(RigParamX param)
        {
            return Names[Ordinal(param)];
        }

        /// <summary>Like GetEnumValue(TypeInfo(TRigParam), S): case insensitive, -1 if unknown.</summary>
        public static bool TryParse(string name, out RigParamX param)
        {
            param = None;
            if (name == null)
                return false;
            for (int i = 0; i < Count; i++)
            {
                if (string.Equals(Names[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    param = FromOrdinal(i);
                    return true;
                }
            }
            return false;
        }

        /// <summary>IntToParam of the original: single valid bit, otherwise pmNone.</summary>
        public static RigParamX FromInt(int value)
        {
            for (int i = 0; i < Count; i++)
                if (value == 1 << i)
                    return FromOrdinal(i);
            return None;
        }

        /// <summary>ParamListToStr of the original, for the log.</summary>
        public static string ListToString(int set)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < Count; i++)
            {
                if ((set & (1 << i)) != 0)
                {
                    if (sb.Length > 0) sb.Append(',');
                    sb.Append(Names[i]);
                }
            }
            return sb.ToString();
        }
    }
}
