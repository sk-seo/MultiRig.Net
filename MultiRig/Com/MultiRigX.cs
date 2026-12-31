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
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using MultiRig.Core;

namespace MultiRig.Com
{
    /// <summary>
    /// The MultiRigX COM object (CoClass of OmniRig 2.1).
    /// One instance per client; all instances share the rigs of RigManager.
    /// </summary>
    [ComVisible(true)]
    [Guid(ComIds.ClsidMultiRigX)]
    [ProgId(ComIds.ProgId)]
    [ClassInterface(ClassInterfaceType.None)]
    [ComSourceInterfaces(typeof(IMultiRigXEvents))]
    public sealed class MultiRigX : IMultiRigX
    {
        // events of IOmniRigXEvents (names must match the dispinterface methods)
        public event VisibleChangeHandler VisibleChange;
        public event RigTypeChangeHandler RigTypeChange;
        public event StatusChangeHandler StatusChange;
        public event ParamsChangeHandler ParamsChange;
        public event CustomReplyHandler CustomReply;

        private readonly RigX[] _rigs = new RigX[RigManager.RigCount];

        public MultiRigX()
        {
            ServerState.ClientCreated();
            for (int i = 0; i < _rigs.Length; i++)
                _rigs[i] = new RigX(RigManager.Rigs[i], this);
            ServerState.RegisterMultiRigObject(this);
            Logger.Log("COM client connected, clients: {0}", ServerState.ClientCount);
        }

        ~MultiRigX()
        {
            ServerState.ClientReleased();
        }

        // ---------------------------------------------------------------------
        // IOmniRigX
        // ---------------------------------------------------------------------

        /// <summary>Same value as the Delphi original: 1.1</summary>
        public int InterfaceVersion
        {
            get { return 0x0101; }
        }

        /// <summary>
        /// Version reported to COM clients: always 2.1 (0x00020001), because
        /// MultiRig.Net implements the OmniRig 2.1 interface. The program's own
        /// version (AssemblyVersion) is independent of this.
        /// </summary>
        public int SoftwareVersion
        {
            get { return 0x00020001; }
        }

        public IRigX Rig1 { get { return _rigs[0]; } }
        public IRigX Rig2 { get { return _rigs[1]; } }
        public IRigX Rig3 { get { return _rigs[2]; } }
        public IRigX Rig4 { get { return _rigs[3]; } }

        public bool DialogVisible
        {
            get { return ServerState.MainForm != null && ServerState.MainForm.Visible; }
            set
            {
                if (ServerState.MainForm == null)
                    return;
                if (value)
                    ServerState.MainForm.ShowDialogWindow();
                else
                    ServerState.MainForm.Hide();
            }
        }

        // ---------------------------------------------------------------------
        // event firing, called on the UI (STA) thread by ServerState
        // a client that has gone away (crashed) is removed from the event
        // ---------------------------------------------------------------------

        private static void LogEventError(string eventName, Exception ex)
        {
            Logger.Log("{0} event could not be sent, client removed from the event: {1} (0x{2:X8}) {3}",
                eventName, ex.GetType().Name, ex.HResult, ex.Message);
        }

        internal void FireVisibleChange()
        {
            VisibleChangeHandler handlers = VisibleChange;
            if (handlers == null) return;
            foreach (VisibleChangeHandler h in handlers.GetInvocationList())
            {
                try { h(); }
                catch (Exception ex) { LogEventError("VisibleChange", ex); VisibleChange -= h; }
            }
        }

        internal void FireRigTypeChange(int rigNumber)
        {
            RigTypeChangeHandler handlers = RigTypeChange;
            if (handlers == null) return;
            foreach (RigTypeChangeHandler h in handlers.GetInvocationList())
            {
                try { h(rigNumber); }
                catch (Exception ex) { LogEventError("RigTypeChange", ex); RigTypeChange -= h; }
            }
        }

        internal void FireStatusChange(int rigNumber)
        {
            StatusChangeHandler handlers = StatusChange;
            if (handlers == null) return;
            foreach (StatusChangeHandler h in handlers.GetInvocationList())
            {
                try { h(rigNumber); }
                catch (Exception ex) { LogEventError("StatusChange", ex); StatusChange -= h; }
            }
        }

        internal void FireParamsChange(int rigNumber, int changedParams)
        {
            ParamsChangeHandler handlers = ParamsChange;
            if (handlers == null) return;
            foreach (ParamsChangeHandler h in handlers.GetInvocationList())
            {
                try { h(rigNumber, changedParams); }
                catch (Exception ex) { LogEventError("ParamsChange", ex); ParamsChange -= h; }
            }
        }

        internal void FireCustomReply(int rigNumber, object command, object reply)
        {
            CustomReplyHandler handlers = CustomReply;
            if (handlers == null) return;
            foreach (CustomReplyHandler h in handlers.GetInvocationList())
            {
                try { h(rigNumber, command, reply); }
                catch (Exception ex) { LogEventError("CustomReply", ex); CustomReply -= h; }
            }
        }
    }
}
