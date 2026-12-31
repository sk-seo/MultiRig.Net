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
using System.Reflection;
using System.Runtime.InteropServices;

[assembly: AssemblyTitle("MultiRig.Net")]
[assembly: AssemblyDescription("MultiRig.Net - Multi-Rig CAT control COM server, compatible with the OmniRig 2.1 interface")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("MultiRig.Net")]
//[assembly: AssemblyCopyright(" 2026 Klaus Schrödl, DF6NP")]
[assembly: AssemblyCopyright("\u00A9 2026 Klaus Schr\u00F6dl, DF6NP")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Only the types explicitly marked [ComVisible(true)] are exposed to COM.
[assembly: ComVisible(false)]
[assembly: Guid("21B667BB-5E97-489F-83F5-83D1D76CFFAE")]

// Major.Minor is reported to COM clients as SoftwareVersion (0x00020001 = 2.1)
[assembly: AssemblyVersion("1.1.4.0")]
[assembly: AssemblyFileVersion("1.1.4.0")]
