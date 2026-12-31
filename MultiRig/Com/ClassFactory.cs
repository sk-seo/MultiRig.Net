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
    /// Class factory for OmniRigX. Every client gets its own OmniRigX object
    /// (like the Delphi original, ciMultiInstance); all objects share the
    /// same four rigs.
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.None)]
    public sealed class MultiRigXClassFactory : IClassFactory
    {
        private static uint _cookie;

        public int CreateInstance(IntPtr pUnkOuter, ref Guid riid, out IntPtr ppvObject)
        {
            ppvObject = IntPtr.Zero;
            Logger.Log("COM CreateInstance requested, interface {0}", riid);

            if (pUnkOuter != IntPtr.Zero)
                return NativeMethods.CLASS_E_NOAGGREGATION;

            // registered early in Program.Main: not ready until the rigs are initialised
            if (ServerState.MainForm == null)
            {
                Logger.Log("COM CreateInstance rejected, server still starting");
                return unchecked((int)0x8001010A);   // RPC_E_SERVERCALL_RETRYLATER
            }

            try
            {
                var obj = new MultiRigX();
                IntPtr unknown = Marshal.GetIUnknownForObject(obj);
                try
                {
                    int hr = Marshal.QueryInterface(unknown, ref riid, out ppvObject);
                    if (hr != 0)
                        Logger.Log("COM CreateInstance: QueryInterface failed, 0x{0:X8}", hr);
                    return hr;
                }
                finally
                {
                    Marshal.Release(unknown);
                }
            }
            catch (Exception ex)
            {
                Logger.Log("COM CreateInstance failed: {0} (0x{1:X8}) {2}", ex.GetType().Name, ex.HResult, ex);
                return ex.HResult != 0 ? ex.HResult : unchecked((int)0x80004005);   // E_FAIL
            }
        }

        public int LockServer(bool fLock)
        {
            if (fLock)
                ServerState.Lock();
            else
                ServerState.Unlock();
            return NativeMethods.S_OK;
        }

        /// <summary>Make the class object available to COM clients.</summary>
        public static void Register()
        {
            Guid clsid = new Guid(ComIds.ClsidMultiRigX);
            int hr = NativeMethods.CoRegisterClassObject(
                ref clsid,
                new MultiRigXClassFactory(),
                NativeMethods.CLSCTX_LOCAL_SERVER,
                NativeMethods.REGCLS_MULTIPLEUSE | NativeMethods.REGCLS_SUSPENDED,
                out _cookie);
            if (hr != NativeMethods.S_OK)
                Marshal.ThrowExceptionForHR(hr);

            hr = NativeMethods.CoResumeClassObjects();
            if (hr != NativeMethods.S_OK)
                Marshal.ThrowExceptionForHR(hr);
        }

        public static void Revoke()
        {
            if (_cookie != 0)
            {
                NativeMethods.CoRevokeClassObject(_cookie);
                _cookie = 0;
            }
        }
    }
}
