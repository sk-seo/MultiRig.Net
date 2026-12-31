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
using System.IO;
using Microsoft.Win32;

namespace MultiRig.Com
{
    /// <summary>
    /// Registration of MultiRig as the OmniRig 2.1 COM server.
    ///
    /// The registration is written into BOTH registry views (64 and 32 bit),
    /// so that 32-bit clients (e.g. HDSDR) and 64-bit clients (e.g. WS 3.3.x)
    /// find the server and can marshal the interfaces.
    ///
    /// The ProgID "OmniRig.OmniRigX" belongs to OmniRig 1.x and is never touched.
    /// Requires administrator rights.
    /// </summary>
    internal static class ComRegistration
    {
        private const string PSOAInterface = "{00020424-0000-0000-C000-000000000046}"; // type library marshaler (dual)
        private const string PSDispatch = "{00020420-0000-0000-C000-000000000046}";    // dispinterface marshaler

        private const string CatSafeForScripting = "{7DD95801-9882-11CF-9FA9-00AA006C42C4}";
        private const string CatSafeForInitializing = "{7DD95802-9882-11CF-9FA9-00AA006C42C4}";

        // COM names as in the type library - must not be renamed (compatibility with OmniRig 2.1 clients)
        private static readonly string[,] Interfaces =
        {
            // IID, name, proxy/stub
            { ComIds.IidMultiRigX, "IOmniRigX", PSOAInterface },
            { ComIds.IidRigX, "IRigX", PSOAInterface },
            { ComIds.IidPortBits, "IPortBits", PSOAInterface },
            { ComIds.IidMultiRigXEvents, "IOmniRigXEvents", PSDispatch },
        };

        private static readonly RegistryView[] Views = { RegistryView.Registry64, RegistryView.Registry32 };

        private static string Braced(string guid)
        {
            return "{" + guid + "}";
        }

        public static void Register(string exePath)
        {
            string exeDir = Path.GetDirectoryName(exePath);
            string tlbPath = Path.Combine(exeDir, ComIds.TypeLibFileName);
            if (!File.Exists(tlbPath))
                throw new FileNotFoundException("Type library not found next to MultiRig.exe", tlbPath);

            string clsid = Braced(ComIds.ClsidMultiRigX);
            string libId = Braced(ComIds.LibId);

            foreach (RegistryView view in Views)
            {
                using (RegistryKey hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
                using (RegistryKey classes = hklm.CreateSubKey(@"SOFTWARE\Classes"))
                {
                    // CLSID
                    using (RegistryKey k = classes.CreateSubKey(@"CLSID\" + clsid))
                    {
                        k.SetValue("", "OmniRigX Object");
                        using (RegistryKey s = k.CreateSubKey("LocalServer32"))
                            s.SetValue("", "\"" + exePath + "\"");
                        using (RegistryKey s = k.CreateSubKey("ProgID"))
                            s.SetValue("", ComIds.ProgId);
                        using (RegistryKey s = k.CreateSubKey("TypeLib"))
                            s.SetValue("", libId);
                        using (RegistryKey s = k.CreateSubKey("Version"))
                            s.SetValue("", ComIds.LibVersion);
                        using (RegistryKey s = k.CreateSubKey(@"Implemented Categories\" + CatSafeForScripting))
                            s.SetValue("", "");
                        using (RegistryKey s = k.CreateSubKey(@"Implemented Categories\" + CatSafeForInitializing))
                            s.SetValue("", "");
                    }

                    // ProgID
                    using (RegistryKey k = classes.CreateSubKey(ComIds.ProgId))
                    {
                        k.SetValue("", "OmniRigX Object");
                        using (RegistryKey s = k.CreateSubKey("CLSID"))
                            s.SetValue("", clsid);
                    }

                    // interfaces (needed for marshaling between processes)
                    for (int i = 0; i < Interfaces.GetLength(0); i++)
                    {
                        using (RegistryKey k = classes.CreateSubKey(@"Interface\" + Braced(Interfaces[i, 0])))
                        {
                            k.SetValue("", Interfaces[i, 1]);
                            using (RegistryKey s = k.CreateSubKey("ProxyStubClsid"))
                                s.SetValue("", Interfaces[i, 2]);
                            using (RegistryKey s = k.CreateSubKey("ProxyStubClsid32"))
                                s.SetValue("", Interfaces[i, 2]);
                            using (RegistryKey s = k.CreateSubKey("TypeLib"))
                            {
                                s.SetValue("", libId);
                                s.SetValue("Version", ComIds.LibVersion);
                            }
                        }
                    }
                }
            }

            // type library (shared key, contains win32 and win64 entries)
            using (RegistryKey hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
            using (RegistryKey k = hklm.CreateSubKey(@"SOFTWARE\Classes\TypeLib\" + libId + @"\" + ComIds.LibVersion))
            {
                k.SetValue("", ComIds.LibName);
                using (RegistryKey s = k.CreateSubKey(@"0\win32"))
                    s.SetValue("", tlbPath);
                using (RegistryKey s = k.CreateSubKey(@"0\win64"))
                    s.SetValue("", tlbPath);
                using (RegistryKey s = k.CreateSubKey("FLAGS"))
                    s.SetValue("", "0");
                using (RegistryKey s = k.CreateSubKey("HELPDIR"))
                    s.SetValue("", exeDir + @"\");
            }
        }

        public static void Unregister()
        {
            string clsid = Braced(ComIds.ClsidMultiRigX);
            string libId = Braced(ComIds.LibId);

            foreach (RegistryView view in Views)
            {
                using (RegistryKey hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
                using (RegistryKey classes = hklm.OpenSubKey(@"SOFTWARE\Classes", true))
                {
                    if (classes == null)
                        continue;

                    classes.DeleteSubKeyTree(@"CLSID\" + clsid, false);
                    classes.DeleteSubKeyTree(ComIds.ProgId, false);
                    for (int i = 0; i < Interfaces.GetLength(0); i++)
                        classes.DeleteSubKeyTree(@"Interface\" + Braced(Interfaces[i, 0]), false);
                }
            }

            using (RegistryKey hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
            using (RegistryKey typeLibs = hklm.OpenSubKey(@"SOFTWARE\Classes\TypeLib", true))
            {
                if (typeLibs != null)
                    typeLibs.DeleteSubKeyTree(libId, false);
            }
        }
    }
}
