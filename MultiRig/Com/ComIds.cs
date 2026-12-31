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
namespace MultiRig.Com
{
    /// <summary>
    /// GUIDs and names of the COM server.
    ///
    /// COMPATIBILITY: MultiRig.Net implements the COM interface of OmniRig 2.1
    /// so that existing clients (WS v3.3.x, HDSDR, ...) work unchanged. Therefore
    /// all GUIDs, the ProgID "OmniRig2.OmniRigV21X", the type library name
    /// "OmniRig Library" (version 2.1) and the COM type names (OmniRigX,
    /// IOmniRigX, IOmniRigXEvents, RigX, PortBits) MUST stay identical to the
    /// original type library. Only the C# names inside MultiRig.Net use the
    /// MultiRig prefix.
    /// </summary>
    internal static class ComIds
    {
        // type library "OmniRig Library" version 2.1
        public const string LibId = "959819FF-B57B-468A-9F30-BBA6BE319987";
        public const string LibVersion = "2.1";
        public const string LibName = "OmniRig Library";

        // coclasses
        public const string ClsidMultiRigX = "74E87CF5-F8CE-4C38-82AE-1673839DB15F";
        public const string ClsidRigX = "94830B61-70A0-4523-81C9-646085E60B21";
        public const string ClsidPortBits = "BA2C2E36-40DE-438C-B412-F0D893BC097A";

        // interfaces
        public const string IidMultiRigX = "29B7C26D-94C4-4939-9345-F6EA76BA4127";
        public const string IidRigX = "9EE526F3-8E48-4060-BB2D-4F944688556F";
        public const string IidPortBits = "C92A08EB-2C30-4E19-908D-A6B04B6318C6";
        public const string IidMultiRigXEvents = "9262D30B-EB2F-44C7-9F0A-847C7BBBB451";

        // enums
        public const string GuidRigParamX = "0AF2D395-6F51-42AD-880F-A10D6E153E0F";
        public const string GuidRigStatusX = "3722E843-290E-4DDF-9265-6304A803CD8F";

        // ProgID registered by MultiRig. "OmniRig.OmniRigX" is deliberately NOT used,
        // it belongs to OmniRig 1.x.
        public const string ProgId = "OmniRig2.OmniRigV21X";

        // file name of the original type library, shipped next to MultiRig.exe
        public const string TypeLibFileName = "MultiRig.Net.tlb";
    }
}
