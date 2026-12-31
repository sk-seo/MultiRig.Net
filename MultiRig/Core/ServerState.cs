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
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using MultiRig.Com;
using MultiRig.Forms;

namespace MultiRig.Core
{
    /// <summary>
    /// Global server state: lifetime of the COM server, list of the
    /// connected OmniRigX objects and firing of the COM events.
    /// </summary>
    internal static class ServerState
    {
        private static int _lockCount;     // all COM objects + LockServer calls
        private static int _clientCount;   // OmniRigX objects only
        private static bool _hadClients;

        private static readonly List<WeakReference> MultiRigObjects = new List<WeakReference>();
        private static System.Windows.Forms.Timer _gcTimer;
        private static System.Windows.Forms.Timer _rigTimer;

        public static bool StartedByCom { get; private set; }
        public static MainForm MainForm { get; private set; }
        public static ApplicationContext AppContext { get; private set; }

        public static int ClientCount { get { return Volatile.Read(ref _clientCount); } }

        public static void Initialize(MainForm form, bool startedByCom)
        {
            MainForm = form;
            StartedByCom = startedByCom;
            AppContext = new ApplicationContext();

            // Released COM objects are only finalized when the garbage collector
            // runs. Collect regularly so that the server notices when the last
            // client has gone and can terminate (like the Delphi original).
            _gcTimer = new System.Windows.Forms.Timer { Interval = 5000 };
            _gcTimer.Tick += delegate
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                CheckShutdown();
            };
            _gcTimer.Start();

            // poll timer of the rigs (Timer1 of the original, 100 ms)
            _rigTimer = new System.Windows.Forms.Timer { Interval = 100 };
            _rigTimer.Tick += delegate { RigManager.TimerTick(); };
            _rigTimer.Start();
        }

        // ---------------------------------------------------------------------
        // lifetime
        // ---------------------------------------------------------------------

        public static void Lock()
        {
            Interlocked.Increment(ref _lockCount);
            _hadClients = true;
        }

        /// <summary>May be called from the finalizer thread.</summary>
        public static void Unlock()
        {
            Interlocked.Decrement(ref _lockCount);
        }

        public static void ClientCreated()
        {
            Interlocked.Increment(ref _clientCount);
            Lock();
        }

        /// <summary>Called from the finalizer of OmniRigX.</summary>
        public static void ClientReleased()
        {
            Interlocked.Decrement(ref _clientCount);
            Unlock();
        }

        /// <summary>
        /// Terminate the server when no client is connected any more and the
        /// window is not visible.
        /// </summary>
        public static void CheckShutdown()
        {
            if (_hadClients && Volatile.Read(ref _lockCount) <= 0 && MainForm != null && !MainForm.Visible)
                RequestExit();
        }

        public static void RequestExit()
        {
            if (_gcTimer != null)
                _gcTimer.Stop();
            if (_rigTimer != null)
                _rigTimer.Stop();
            AppContext.ExitThread();
        }

        // ---------------------------------------------------------------------
        // connected OmniRigX objects
        // ---------------------------------------------------------------------

        public static void RegisterMultiRigObject(MultiRigX obj)
        {
            lock (MultiRigObjects)
                MultiRigObjects.Add(new WeakReference(obj));
        }

        private static List<MultiRigX> LiveMultiRigObjects()
        {
            var result = new List<MultiRigX>();
            lock (MultiRigObjects)
            {
                for (int i = MultiRigObjects.Count - 1; i >= 0; i--)
                {
                    var obj = MultiRigObjects[i].Target as MultiRigX;
                    if (obj == null)
                        MultiRigObjects.RemoveAt(i);
                    else
                        result.Add(obj);
                }
            }
            return result;
        }

        // ---------------------------------------------------------------------
        // events: fired asynchronously on the UI thread (like PostMessage in
        // the Delphi original), never from within a running client call
        // ---------------------------------------------------------------------

        private static void Post(Action action)
        {
            if (MainForm == null || !MainForm.IsHandleCreated)
                return;
            MainForm.BeginInvoke(action);
        }

        public static void NotifyVisible()
        {
            Post(delegate
            {
                foreach (MultiRigX obj in LiveMultiRigObjects())
                    obj.FireVisibleChange();
            });
        }

        public static void NotifyRigType(int rigNumber)
        {
            Post(delegate
            {
                foreach (MultiRigX obj in LiveMultiRigObjects())
                    obj.FireRigTypeChange(rigNumber);
            });
            // rig type changed, client must re-read rig status
            NotifyStatus(rigNumber);
        }

        public static void NotifyStatus(int rigNumber)
        {
            Post(delegate
            {
                foreach (MultiRigX obj in LiveMultiRigObjects())
                    obj.FireStatusChange(rigNumber);
            });
        }

        public static void NotifyParams(int rigNumber, int changedParams)
        {
            Post(delegate
            {
                foreach (MultiRigX obj in LiveMultiRigObjects())
                    obj.FireParamsChange(rigNumber, changedParams);
            });
        }

        /// <summary>Reply to a custom command: only the client that sent it is notified.</summary>
        public static void NotifyCustom(int rigNumber, MultiRigX sender, byte[] command, byte[] reply)
        {
            if (sender == null)
                return;
            Post(delegate
            {
                // like BytesToSafeArray: empty data is passed as VT_EMPTY
                object cmd = ByteFuns.IsEmpty(command) ? null : (object)command;
                object rep = ByteFuns.IsEmpty(reply) ? null : (object)reply;
                sender.FireCustomReply(rigNumber, cmd, rep);
            });
        }

        /// <summary>Reminder to check the command queue of a rig (WM_TXQUEUE).</summary>
        public static void PostCheckQueue(RigEngine rig)
        {
            Post(delegate { rig.CheckQueue(); });
        }
    }
}
