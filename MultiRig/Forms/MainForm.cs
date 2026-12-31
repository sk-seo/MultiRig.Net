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
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MultiRig.Com;
using MultiRig.Core;

namespace MultiRig.Forms
{
    public partial class MainForm : Form
    {
        /// <summary>Message from a second MultiRig instance: "show your window".</summary>
        public static readonly int WM_SHOWME =
            NativeMethods.RegisterWindowMessage("MultiRig_ShowDialog_{74E87CF5-F8CE-4C38-82AE-1673839DB15F}");

        /// <summary>Settings being edited in the dialog, applied with OK / Apply.</summary>
        private readonly RigSettings[] _edit = new RigSettings[RigManager.RigCount];
        private int _editIndex;
        private bool _loadingControls;

        public MainForm()
        {
            InitializeComponent();
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            // one row per rig, the LED column only changes its color
            colFreq.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvRigs.Rows.Add(RigManager.RigCount);
            for (int i = 0; i < RigManager.RigCount; i++)
            {
                dgvRigs.Rows[i].Cells[colRig.Index].Value = "Rig " + (i + 1);
                dgvRigs.Rows[i].Cells[colLed.Index].Value = StatusLed.Symbol;
            }

            // LEDs in the tab captions, image index see StatusLed.ImageIndex
            tabRigs.ImageList = StatusLed.CreateImageList(components);

            FillComboBoxes();
            ApplyLanguage();
            Theme.Apply(this);
            RestoreWindowPosition();

            Lang.Changed += (sender, e) => ApplyLanguage();
            Theme.Changed += (sender, e) =>
            {
                // may come from a system event thread (Windows setting changed)
                if (InvokeRequired)
                    BeginInvoke(new Action(() => Theme.Apply(this)));
                else
                    Theme.Apply(this);
            };
        }

        // =====================================================================
        // show / hide
        // =====================================================================

        /// <summary>Show and activate the window (also from DialogVisible).</summary>
        public void ShowDialogWindow()
        {
            if (!Visible)
                Show();
            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Normal;
            Activate();
            BringToFront();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_SHOWME)
            {
                // a second MultiRig instance was started and has terminated itself
                bool startedByCom = m.WParam != IntPtr.Zero;
                Logger.Log("Second instance (PID {0}, {1}) rejected, this instance keeps running",
                    m.LParam.ToInt64(), startedByCom ? "started by COM" : "started manually");

                if (!startedByCom)
                    ShowDialogWindow();
                return;
            }
            base.WndProc(ref m);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible)
            {
                LoadEditSettings();
                if (Lang.PendingError != null)
                    BeginInvoke(new Action(ShowLanguageError));
            }
            else
                SaveWindowPosition();
            ServerState.NotifyVisible();
        }

        /// <summary>Errors from loading the language files, shown once.</summary>
        private void ShowLanguageError()
        {
            string text = Lang.PendingError;
            Lang.PendingError = null;
            if (text != null)
                MessageBox.Show(this, text, Lang.T("Language.ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && ServerState.ClientCount > 0)
            {
                // clients are still connected: only hide the window
                e.Cancel = true;
                Hide();
                return;
            }
            SaveWindowPosition();
            ServerState.RequestExit();
        }

        /// <summary>Like closing the window: hide while clients are connected, otherwise exit.</summary>
        private void CloseDialog()
        {
            if (ServerState.ClientCount > 0)
                Hide();
            else
                Close();
        }

        // =====================================================================
        // settings dialog
        // =====================================================================

        private void FillComboBoxes()
        {
            // rig types: NONE + all valid rig files
            cboRigType.Items.Clear();
            if (RigManager.RigTypes != null)
                foreach (string name in RigManager.RigTypes.Names)
                    cboRigType.Items.Add(name);

            cboBaudRate.Items.Clear();
            foreach (int rate in RigSettings.BaudRates)
                cboBaudRate.Items.Add(rate.ToString());

            cboDataBits.Items.Clear();
            cboDataBits.Items.AddRange(RigSettings.DataBitsNames);
            cboStopBits.Items.Clear();
            cboStopBits.Items.AddRange(RigSettings.StopBitsNames);

            // parity, RTS and DTR are translated, see FillTranslatedComboBoxes
        }

        /// <summary>Copy the active settings into the dialog (FormShow of the original).</summary>
        private void LoadEditSettings()
        {
            if (RigManager.Settings == null)
                return;

            for (int i = 0; i < RigManager.RigCount; i++)
            {
                _edit[i] = RigManager.Settings[i].Clone();
                tabRigs.TabPages[i].Text = TabCaption(i);
            }

            FillPortList();

            _editIndex = tabRigs.SelectedIndex;
            SettingsToControls(_editIndex);
        }

        /// <summary>
        /// Port selection: the ports that exist on this computer, plus the ports
        /// configured for the rigs even if they are missing at the moment.
        /// Fallback when no port is found: COM 1..n, n from [General] ComPorts.
        /// </summary>
        private void FillPortList()
        {
            var configured = new System.Collections.Generic.List<int>();
            foreach (RigSettings s in _edit)
                if (s != null)
                    configured.Add(s.Port);

            var ports = ComPortList.GetPorts(new int[0]);
            if (ports.Count == 0)
            {
                var ini = new IniFile(AppPaths.SettingsFile);
                int maxPorts = Math.Max(1, ini.ReadInteger("General", "ComPorts", 20));
                for (int i = 1; i <= maxPorts; i++)
                    ports.Add(new ComPortItem { Number = i, Present = true });
            }

            // configured ports that are missing
            foreach (int number in configured)
            {
                if (number > 0 && ports.Find(p => p.Number == number) == null)
                    ports.Add(new ComPortItem { Number = number, Present = false });
            }
            ports.Sort((a, b) => a.Number.CompareTo(b.Number));

            cboPort.Items.Clear();
            foreach (ComPortItem item in ports)
                cboPort.Items.Add(item);
        }

        private void SelectPort(int number)
        {
            for (int i = 0; i < cboPort.Items.Count; i++)
            {
                var item = cboPort.Items[i] as ComPortItem;
                if (item != null && item.Number == number)
                {
                    cboPort.SelectedIndex = i;
                    return;
                }
            }
            cboPort.SelectedIndex = -1;
        }

        private string TabCaption(int index)
        {
            string name = _edit[index].RigTabName;
            return string.IsNullOrWhiteSpace(name) ? "RIG" + (index + 1) : name;
        }

        private static void SelectIndex(ComboBox combo, int index)
        {
            combo.SelectedIndex = index >= 0 && index < combo.Items.Count ? index : -1;
        }

        private void SettingsToControls(int index)
        {
            RigSettings s = _edit[index];
            if (s == null) return;

            _loadingControls = true;
            try
            {
                // the controls are shared by all tabs, move them to the selected tab
                pnlRig.Parent = tabRigs.TabPages[index];

                txtRigName.Text = s.RigTabName;
                SelectIndex(cboRigType, s.RigType);

                SelectPort(s.Port);

                SelectIndex(cboBaudRate, s.BaudRate);
                SelectIndex(cboDataBits, s.DataBits);
                SelectIndex(cboParity, s.Parity);
                SelectIndex(cboStopBits, s.StopBits);
                SelectIndex(cboRts, s.RtsMode);
                SelectIndex(cboDtr, s.DtrMode);

                numPoll.Value = Math.Max(numPoll.Minimum, Math.Min(numPoll.Maximum, s.PollMs));
                numTimeout.Value = Math.Max(numTimeout.Minimum, Math.Min(numTimeout.Maximum, s.TimeoutMs));
            }
            finally
            {
                _loadingControls = false;
            }
        }

        private void ControlsToSettings(int index)
        {
            RigSettings s = _edit[index];
            if (s == null) return;

            s.RigTabName = txtRigName.Text.Trim();
            if (cboRigType.SelectedIndex >= 0) s.RigType = cboRigType.SelectedIndex;
            var port = cboPort.SelectedItem as ComPortItem;
            if (port != null) s.Port = port.Number;
            if (cboBaudRate.SelectedIndex >= 0) s.BaudRate = cboBaudRate.SelectedIndex;
            if (cboDataBits.SelectedIndex >= 0) s.DataBits = cboDataBits.SelectedIndex;
            if (cboParity.SelectedIndex >= 0) s.Parity = cboParity.SelectedIndex;
            if (cboStopBits.SelectedIndex >= 0) s.StopBits = cboStopBits.SelectedIndex;
            if (cboRts.SelectedIndex >= 0) s.RtsMode = cboRts.SelectedIndex;
            if (cboDtr.SelectedIndex >= 0) s.DtrMode = cboDtr.SelectedIndex;
            s.PollMs = (int)numPoll.Value;
            s.TimeoutMs = (int)numTimeout.Value;
        }

        private void tabRigs_Selecting(object sender, TabControlCancelEventArgs e)
        {
            // store the controls of the tab that is left (TabControl1Changing)
            if (_edit[_editIndex] != null)
            {
                ControlsToSettings(_editIndex);
                tabRigs.TabPages[_editIndex].Text = TabCaption(_editIndex);
            }
        }

        private void tabRigs_SelectedIndexChanged(object sender, EventArgs e)
        {
            _editIndex = tabRigs.SelectedIndex;
            SettingsToControls(_editIndex);
        }

        private void txtRigName_Leave(object sender, EventArgs e)
        {
            if (_loadingControls || _edit[_editIndex] == null) return;
            _edit[_editIndex].RigTabName = txtRigName.Text.Trim();
            tabRigs.TabPages[_editIndex].Text = TabCaption(_editIndex);
        }

        private void ApplySettings()
        {
            ControlsToSettings(_editIndex);
            tabRigs.TabPages[_editIndex].Text = TabCaption(_editIndex);
            RigManager.ApplySettings(_edit);
            RefreshDisplay();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            ApplySettings();
            CloseDialog();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            ApplySettings();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // discard changes
            LoadEditSettings();
            CloseDialog();
        }

        // =====================================================================
        // window position ([MainWindow] LeftPos/TopPos like the original)
        // =====================================================================

        private void RestoreWindowPosition()
        {
            var ini = new IniFile(AppPaths.SettingsFile);
            int left = ini.ReadInteger("MainWindow", "LeftPos", int.MinValue);
            int top = ini.ReadInteger("MainWindow", "TopPos", int.MinValue);
            if (left == int.MinValue || top == int.MinValue)
                return;

            // only if the window is visible on one of the screens
            var bounds = new Rectangle(left, top, Width, Height);
            foreach (Screen screen in Screen.AllScreens)
            {
                if (screen.WorkingArea.IntersectsWith(bounds))
                {
                    StartPosition = FormStartPosition.Manual;
                    Location = new Point(left, top);
                    return;
                }
            }
        }

        private void SaveWindowPosition()
        {
            if (WindowState != FormWindowState.Normal || !IsHandleCreated)
                return;
            try
            {
                AppPaths.EnsureSettingsFolder();
                var ini = new IniFile(AppPaths.SettingsFile);
                ini.WriteInteger("MainWindow", "LeftPos", Left);
                ini.WriteInteger("MainWindow", "TopPos", Top);
            }
            catch (Exception)
            {
            }
        }

        // =====================================================================
        // rig table
        // =====================================================================

        private void tmrRefresh_Tick(object sender, EventArgs e)
        {
            if (Visible)
                RefreshDisplay();
        }

        private void ShowRigFileInfo()
        {
            RigTypeList types = RigManager.RigTypes;
            if (types == null)
                return;

            // the folder is only shown as a tooltip, it is too long for the status bar
            string text = Lang.T("Main.RigFilesLoaded", types.RigFileCount, types.Folder);
            if (types.RejectedFiles.Count > 0)
                text += Lang.T("Main.RigFilesFaulty", types.RejectedFiles.Count);
            lblRigFiles.Text = text;
            lblRigFiles.ToolTipText = types.Folder;
            btnErrors.Visible = types.RejectedFiles.Count > 0;
        }

        private void RefreshDisplay()
        {
            if (RigManager.Rigs == null)
                return;

            int activeRigs = 0;
            int configuredRigs = 0;

            for (int i = 0; i < RigManager.RigCount; i++)
            {
                RigEngine rig = RigManager.Rigs[i];
                DataGridViewCellCollection cells = dgvRigs.Rows[i].Cells;
                RigCtlStatus status = rig.Status;
                bool online = status == RigCtlStatus.OnLine;
                bool configured = rig.RigCommands != null;
                int readable = rig.ReadableParams;

                if (configured)
                    configuredRigs++;
                if (online)
                    activeRigs++;

                // frequency as the clients see it: FreqA/FreqB depending on the VFO, otherwise Freq
                int freq = online ? rig.GetRxFrequency() : 0;

                // split is only shown if the rig file can read it (directly or via the VFO)
                const int splitInfo = RigParams.SplitParams
                    | (int)(RigParamX.PM_VFOAA | RigParamX.PM_VFOAB | RigParamX.PM_VFOBA | RigParamX.PM_VFOBB);
                string split = string.Empty;
                if (online && (readable & splitInfo) != 0)
                    split = rig.Split == RigParamX.PM_SPLITON ? "Split" : "-";

                cells[colName.Index].Value = rig.RigTabName;
                cells[colType.Index].Value = rig.RigType;
                cells[colPort.Index].Value = configured ? rig.ComPort.Settings.ToString() : string.Empty;
                cells[colStatus.Index].Value = rig.StatusStr;
                cells[colFreq.Index].Value = freq != 0 ? freq.ToString("N0") + " Hz" : string.Empty;
                cells[colMode.Index].Value = online && (readable & RigParams.ModeParams) != 0 ? ModeText(rig.Mode) : string.Empty;
                cells[colSplit.Index].Value = split;

                // LED in the table and in the tab caption
                DataGridViewCellStyle led = cells[colLed.Index].Style;
                led.ForeColor = StatusLed.ColorOf(status);
                led.SelectionForeColor = led.ForeColor;
                int image = StatusLed.ImageIndex(status);
                if (tabRigs.TabPages[i].ImageIndex != image)
                    tabRigs.TabPages[i].ImageIndex = image;
            }

            lblActiveRigs.Text = Lang.T("Main.ActiveRigs", activeRigs, configuredRigs);
            // connected programs (COM objects), not radios: only as a tooltip
            lblActiveRigs.ToolTipText = Lang.T("Main.Clients", ServerState.ClientCount);
        }

        private static string ModeText(RigParamX mode)
        {
            switch (mode)
            {
                case RigParamX.PM_CW_U: return "CW-U";
                case RigParamX.PM_CW_L: return "CW-L";
                case RigParamX.PM_SSB_U: return "USB";
                case RigParamX.PM_SSB_L: return "LSB";
                case RigParamX.PM_DIG_U: return "DIG-U";
                case RigParamX.PM_DIG_L: return "DIG-L";
                case RigParamX.PM_AM: return "AM";
                case RigParamX.PM_FM: return "FM";
                default: return "?";
            }
        }

        private void btnErrors_Click(object sender, EventArgs e)
        {
            RigTypeList types = RigManager.RigTypes;
            if (types == null || types.Errors.Count == 0)
                return;

            try
            {
                string file = Path.Combine(Path.GetTempPath(), "MultiRig.Net_RigFileErrors.txt");
                File.WriteAllLines(file, types.Errors);
                Process.Start("notepad.exe", "\"" + file + "\"");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MultiRig.Net", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // language
        // =====================================================================

        /// <summary>Sets all texts of the window in the active language.</summary>
        private void ApplyLanguage()
        {
            mnuMultiRig.Text = Lang.T("Menu.MultiRig");
            mnuLanguage.Text = Lang.T("Menu.Language");
            mnuExportTemplate.Text = Lang.T("Menu.ExportTemplate");
            mnuTheme.Text = Lang.T("Menu.Theme");
            mnuThemeLight.Text = Lang.T("Theme.Light");
            mnuThemeDark.Text = Lang.T("Theme.Dark");
            mnuThemeSystem.Text = Lang.T("Theme.System");
            mnuRigFiles.Text = Lang.T("Menu.RigFiles");
            mnuRigFolder.Text = Lang.T("Menu.RigFolder");
            mnuSettingsFile.Text = Lang.T("Menu.SettingsFile");
            mnuLogFile.Text = Lang.T("Menu.LogFile");
            mnuClose.Text = Lang.T("Menu.Close");
            mnuHelp.Text = Lang.T("Menu.Help");
            mnuAbout.Text = Lang.T("Menu.About");

            lblRigName.Text = Lang.T("Main.RigName");
            lblRigType.Text = Lang.T("Main.RigType");
            lblPort.Text = Lang.T("Main.Port");
            lblPoll.Text = Lang.T("Main.Poll");
            lblTimeout.Text = Lang.T("Main.Timeout");
            lblBaudRate.Text = Lang.T("Main.BaudRate");
            lblDataBits.Text = Lang.T("Main.DataBits");
            lblParity.Text = Lang.T("Main.Parity");
            lblStopBits.Text = Lang.T("Main.StopBits");
            lblRts.Text = Lang.T("Main.Rts");
            lblDtr.Text = Lang.T("Main.Dtr");

            colRig.HeaderText = Lang.T("Column.Rig");
            colName.HeaderText = Lang.T("Column.Name");
            colType.HeaderText = Lang.T("Column.Type");
            colPort.HeaderText = Lang.T("Column.Port");
            colStatus.HeaderText = Lang.T("Column.Status");
            colFreq.HeaderText = Lang.T("Column.Frequency");
            colMode.HeaderText = Lang.T("Column.Mode");
            colSplit.HeaderText = Lang.T("Column.Split");

            btnErrors.Text = Lang.T("Main.ErrorList");
            btnOk.Text = Lang.T("Button.Ok");
            btnApply.Text = Lang.T("Button.Apply");
            btnCancel.Text = Lang.T("Button.Cancel");

            btnDonate.Text = Lang.T("Button.Donate");
            lblDonate.Text = Lang.T("Donate.Text");

            FillTranslatedComboBoxes();
            BuildLanguageMenu();
            ShowRigFileInfo();
            RefreshDisplay();
        }

        /// <summary>Combo boxes with translated items; the selection (index) is kept.</summary>
        private void FillTranslatedComboBoxes()
        {
            bool loading = _loadingControls;
            _loadingControls = true;
            try
            {
                SetItems(cboParity, "Parity.None", "Parity.Odd", "Parity.Even", "Parity.Mark", "Parity.Space");
                SetItems(cboRts, "Line.Low", "Line.High", "Line.Handshake");
                SetItems(cboDtr, "Line.Low", "Line.High");
            }
            finally
            {
                _loadingControls = loading;
            }
        }

        private static void SetItems(ComboBox combo, params string[] keys)
        {
            int index = combo.SelectedIndex;
            combo.BeginUpdate();
            combo.Items.Clear();
            foreach (string key in keys)
                combo.Items.Add(Lang.T(key));
            combo.SelectedIndex = index < combo.Items.Count ? index : -1;
            combo.EndUpdate();
        }

        /// <summary>Language entries above the separator, the active one is checked.</summary>
        private void BuildLanguageMenu()
        {
            while (mnuLanguage.DropDownItems.Count > 0 && mnuLanguage.DropDownItems[0] != mnuLanguageSep)
                mnuLanguage.DropDownItems.RemoveAt(0);

            int position = 0;
            foreach (LanguageInfo language in Lang.Available)
            {
                var item = new ToolStripMenuItem(language.Name)
                {
                    Tag = language.Code,
                    Checked = string.Equals(language.Code, Lang.Code, StringComparison.OrdinalIgnoreCase),
                    ToolTipText = language.FileName,
                };
                item.Click += mnuLanguageItem_Click;
                mnuLanguage.DropDownItems.Insert(position++, item);
            }
        }

        private void mnuLanguageItem_Click(object sender, EventArgs e)
        {
            var item = (ToolStripMenuItem)sender;
            Lang.Select((string)item.Tag);
        }

        private void mnuExportTemplate_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = Lang.T("Language.ExportTitle");
                dialog.Filter = "XML (*.xml)|*.xml";
                dialog.FileName = "Language_template.xml";
                try
                {
                    Directory.CreateDirectory(AppPaths.UserLanguageFolder);
                    dialog.InitialDirectory = AppPaths.UserLanguageFolder;
                }
                catch (Exception)
                {
                    // the dialog then starts in its default folder
                }

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    Lang.ExportTemplate(dialog.FileName);
                    MessageBox.Show(this, Lang.T("Language.TemplateSaved", dialog.FileName), "MultiRig.Net",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "MultiRig.Net", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // =====================================================================
        // menu
        // =====================================================================

        private void mnuMultiRig_DropDownOpening(object sender, EventArgs e)
        {
            mnuLogFile.Enabled = File.Exists(AppPaths.LogFile);
            mnuThemeLight.Checked = Theme.Mode == ThemeMode.Light;
            mnuThemeDark.Checked = Theme.Mode == ThemeMode.Dark;
            mnuThemeSystem.Checked = Theme.Mode == ThemeMode.System;
        }

        private void mnuThemeLight_Click(object sender, EventArgs e)
        {
            Theme.Select(ThemeMode.Light);
        }

        private void mnuThemeDark_Click(object sender, EventArgs e)
        {
            Theme.Select(ThemeMode.Dark);
        }

        private void mnuThemeSystem_Click(object sender, EventArgs e)
        {
            Theme.Select(ThemeMode.System);
        }

        /// <summary>Rig file manager: activate and deactivate rig files.</summary>
        private void mnuRigFiles_Click(object sender, EventArgs e)
        {
            // rig types in use, including selections that are not applied yet
            ControlsToSettings(_editIndex);
            var editTypes = new string[RigManager.RigCount];
            var usedBy = new System.Collections.Generic.Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < RigManager.RigCount; i++)
            {
                editTypes[i] = RigManager.RigTypes.NameAt(_edit[i].RigType);
                usedBy[editTypes[i]] = "Rig " + (i + 1);
                usedBy[RigManager.RigTypes.NameAt(RigManager.Settings[i].RigType)] = "Rig " + (i + 1);
            }

            using (var manager = new RigFilesForm(usedBy))
            {
                manager.ShowDialog(this);
                if (!manager.FilesMoved)
                    return;
            }

            // load the new list, the selections in this window are kept
            Cursor = Cursors.WaitCursor;
            try
            {
                RigManager.ReloadRigTypes();
                for (int i = 0; i < RigManager.RigCount; i++)
                    _edit[i].RigType = RigManager.RigTypes.IndexOf(editTypes[i]);
                FillComboBoxes();
                SettingsToControls(_editIndex);
                ShowRigFileInfo();
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void mnuRigFolder_Click(object sender, EventArgs e)
        {
            OpenWithShell("explorer.exe", "\"" + AppPaths.RigFolder + "\"");
        }

        private void mnuSettingsFile_Click(object sender, EventArgs e)
        {
            if (File.Exists(AppPaths.SettingsFile))
                OpenWithShell("notepad.exe", "\"" + AppPaths.SettingsFile + "\"");
            else
                OpenWithShell("explorer.exe", "\"" + AppPaths.SettingsFolder + "\"");
        }

        /// <summary>Opens a copy of the log, the original may be locked by the logger.</summary>
        private void mnuLogFile_Click(object sender, EventArgs e)
        {
            try
            {
                string copy = Path.Combine(Path.GetTempPath(), "MultiRig.Net_Log.txt");
                using (var source = new FileStream(AppPaths.LogFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (var target = new FileStream(copy, FileMode.Create, FileAccess.Write))
                    source.CopyTo(target);
                OpenWithShell("notepad.exe", "\"" + copy + "\"");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MultiRig.Net", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Like the original: same as OK (apply and close the window).</summary>
        private void mnuClose_Click(object sender, EventArgs e)
        {
            btnOk.PerformClick();
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            using (var about = new AboutForm())
                about.ShowDialog(this);
        }

        private static void OpenWithShell(string program, string arguments)
        {
            try
            {
                Process.Start(program, arguments);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "MultiRig.Net", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

		private void btnDonate_Click(object sender, EventArgs e)
		{
            Donation.Open();
        }
	}
}
