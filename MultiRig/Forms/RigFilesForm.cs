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
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MultiRig.Core;

namespace MultiRig.Forms
{
    /// <summary>
    /// Rig file manager: moves rig files between the folder "Rigs" (active, loaded
    /// at startup) and its subfolder "Unused". Fewer active files = faster start.
    /// </summary>
    public partial class RigFilesForm : Form
    {
        /// <summary>Rig types in use (name, "Rig n"), these files must remain active.</summary>
        private readonly Dictionary<string, string> _usedBy;

        /// <summary>At least one file was moved, the rig types must be loaded again.</summary>
        public bool FilesMoved { get; private set; }

        public RigFilesForm(Dictionary<string, string> usedBy)
        {
            _usedBy = usedBy;
            InitializeComponent();
            ApplyLanguage();
            Theme.Apply(this);
            FillLists(new List<string>());
        }

        private void ApplyLanguage()
        {
            Text = Lang.T("RigFiles.Title");
            lblHint.Text = Lang.T("RigFiles.Hint");
            btnClose.Text = Lang.T("Menu.Close");
        }

        /// <summary>One entry of the lists: the name without ".ini", for files in use with the rig.</summary>
        private sealed class RigFile
        {
            public string Name;
            public string UsedBy;

            public override string ToString()
            {
                return UsedBy == null ? Name : Name + "  (" + UsedBy + ")";
            }
        }

        // =====================================================================
        // lists
        // =====================================================================

        /// <param name="selected">names to select, the files that were just moved</param>
        private void FillLists(List<string> selected)
        {
            FillList(lstActive, AppPaths.RigFolder, selected);
            FillList(lstUnused, AppPaths.UnusedRigFolder, selected);
            lblActive.Text = Lang.T("RigFiles.Active", lstActive.Items.Count);
            lblUnused.Text = Lang.T("RigFiles.Unused", lstUnused.Items.Count);
            UpdateButtons();
        }

        private void FillList(ListBox list, string folder, List<string> selected)
        {
            list.BeginUpdate();
            list.Items.Clear();
            if (Directory.Exists(folder))
            {
                IEnumerable<string> names = Directory.GetFiles(folder, "*.ini")
                    .Select(Path.GetFileNameWithoutExtension)
                    .OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase);
                foreach (string name in names)
                {
                    string rig = null;
                    if (list == lstActive)
                        _usedBy.TryGetValue(name, out rig);
                    int index = list.Items.Add(new RigFile { Name = name, UsedBy = rig });
                    if (selected.Contains(name))
                        list.SetSelected(index, true);
                }
            }
            list.EndUpdate();
        }

        private void UpdateButtons()
        {
            btnDeactivate.Enabled = lstActive.SelectedIndices.Count > 0;
            btnActivate.Enabled = lstUnused.SelectedIndices.Count > 0;
        }

        private void List_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        // =====================================================================
        // move
        // =====================================================================

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            MoveSelected(lstActive, AppPaths.RigFolder, AppPaths.UnusedRigFolder);
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            MoveSelected(lstUnused, AppPaths.UnusedRigFolder, AppPaths.RigFolder);
        }

        private void MoveSelected(ListBox list, string sourceFolder, string targetFolder)
        {
            var moved = new List<string>();
            var inUse = new List<string>();
            var failed = new List<string>();

            foreach (RigFile file in list.SelectedItems.Cast<RigFile>().ToList())
            {
                if (file.UsedBy != null)
                {
                    inUse.Add(file.ToString());
                    continue;
                }
                try
                {
                    // File.Move never overwrites: a file of the same name is reported as an error
                    Directory.CreateDirectory(targetFolder);
                    File.Move(Path.Combine(sourceFolder, file.Name + ".ini"), Path.Combine(targetFolder, file.Name + ".ini"));
                    moved.Add(file.Name);
                }
                catch (Exception ex)
                {
                    failed.Add(file.Name + ": " + ex.Message);
                }
            }

            if (moved.Count > 0)
            {
                FilesMoved = true;
                Logger.Log("{0} rig files moved to {1}", moved.Count, targetFolder);
            }
            FillLists(moved);

            if (inUse.Count > 0)
                MessageBox.Show(this, Lang.T("RigFiles.InUse", string.Join("\n", inUse)), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (failed.Count > 0)
                MessageBox.Show(this, Lang.T("RigFiles.MoveFailed", string.Join("\n", failed)), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
