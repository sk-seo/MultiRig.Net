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
using System.Linq;
using System.Reflection;
using System.Security;
using System.Threading;
using System.Windows.Forms;
using MultiRig.Com;
using MultiRig.Core;
using MultiRig.Forms;

namespace MultiRig
{
    internal static class Program
    {
        // unique for MultiRig.Net; deliberately different from OmniRig 1.x ("OMNIRIG")
        private const string MutexName = "MultiRigNet_{74E87CF5-F8CE-4C38-82AE-1673839DB15F}";

        [STAThread]
        private static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // log every exception that would otherwise end the program unnoticed
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) =>
                Logger.Log("UNHANDLED EXCEPTION (UI thread): " + e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
                Logger.Log("UNHANDLED EXCEPTION (terminating: " + e.IsTerminating + "): " + e.ExceptionObject);

            // events of the serial ports are handed over to this (UI) thread
            SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());

            // command line switches, accepted with "/" or "-"
            string[] switches = args.Select(a => a.TrimStart('/', '-').ToLowerInvariant()).ToArray();

            if (switches.Contains("regserver") || switches.Contains("unregserver"))
            {
                Lang.Initialize();
                return RegisterServer(switches.Contains("regserver"), switches.Contains("s"));
            }

            // started by COM to serve a client?
            bool startedByCom = switches.Contains("embedding") || switches.Contains("automation");

            bool createdNew;
            using (var mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew)
                {
                    // already running: notify the running instance, it logs the rejection
                    // and shows its window if this instance was started by hand
                    // (wParam: 1 = started by COM, lParam: process id of this instance)
                    NativeMethods.PostMessage(NativeMethods.HWND_BROADCAST, MainForm.WM_SHOWME,
                        new IntPtr(startedByCom ? 1 : 0), new IntPtr(Process.GetCurrentProcess().Id));
                    return 0;
                }

                // first start: create the user folders, copy the delivered rig files
                var migration = AppPaths.InitializeUserFolders();

                // First start: create MultiRig.Net.ini (template, optionally OmniRig settings)
                migration.AddRange(FirstRun.CreateSettings(!startedByCom));

                Logger.Open();
                foreach (string note in migration)
                    Logger.Log(note);

                Lang.Initialize();
                Theme.Initialize();

                // start window with progress while the rig files are loaded
                using (var splash = new SplashForm())
                {
                    splash.Show();
                    splash.Refresh();
                    RigManager.Initialize((percent, file) => splash.ShowNextStep(percent, file));
                    splash.ShowNextStep(100, Lang.T("Splash.Finishing"));
                }

                using (var form = new MainForm())
                {
                    // the window handle is needed for BeginInvoke even while hidden
                    _ = form.Handle;

                    ServerState.Initialize(form, startedByCom);

                    // Register the COM class factory only now, when everything is ready.
                    // The splash window processes messages while the rig files are loaded;
                    // an earlier registration lets activation requests arrive too early.
                    if (!RegisterComServer())
                        return 1;

                    if (!startedByCom)
                        form.ShowDialogWindow();

                    Application.Run(ServerState.AppContext);

                    MultiRigXClassFactory.Revoke();
                    RigManager.Shutdown();
                    Logger.Close();
                }
            }
            return 0;
        }

        /// <summary>Registers the class factory; on error logs, shows a message and returns false.</summary>
        private static bool RegisterComServer()
        {
            try
            {
                MultiRigXClassFactory.Register();
                Logger.Log("COM server registered, command line: {0}", Environment.CommandLine);
                return true;
            }
            catch (Exception ex)
            {
                Logger.Log("COM server registration failed: {0} (0x{1:X8}) {2}, command line: {3}",
                    ex.GetType().Name, ex.HResult, ex.Message, Environment.CommandLine);
                Logger.Close();
                MessageBox.Show(Lang.T("Message.ComRegisterFailed", ex.Message)
                    + string.Format(" (0x{0:X8})", ex.HResult),
                    "MultiRig.Net", MessageBoxButtons.OK, MessageBoxIcon.Error,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                return false;
            }
        }

        private static int RegisterServer(bool register, bool silent)
        {
            string exePath = Assembly.GetExecutingAssembly().Location;
            try
            {
                if (register)
                    ComRegistration.Register(exePath);
                else
                    ComRegistration.Unregister();

                if (!silent)
                    MessageBox.Show(register
                            ? Lang.T("Message.Registered", exePath)
                            : Lang.T("Message.Unregistered"),
                        "MultiRig.Net", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return 0;
            }
            catch (Exception ex)
            {
                if (!silent)
                {
                    string hint = (ex is UnauthorizedAccessException || ex is SecurityException)
                        ? "\n\n" + Lang.T("Message.RunAsAdmin")
                        : string.Empty;
                    MessageBox.Show(Lang.T("Message.RegisterError", ex.Message) + hint,
                        "MultiRig.Net", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return 1;
            }
        }
    }
}