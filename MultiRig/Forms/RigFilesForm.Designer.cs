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

namespace MultiRig.Forms
{
    partial class RigFilesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tblLists = new System.Windows.Forms.TableLayoutPanel();
            this.lblActive = new System.Windows.Forms.Label();
            this.lblUnused = new System.Windows.Forms.Label();
            this.lstActive = new System.Windows.Forms.ListBox();
            this.lstUnused = new System.Windows.Forms.ListBox();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnDeactivate = new System.Windows.Forms.Button();
            this.btnActivate = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.tblLists.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblLists
            // 
            this.tblLists.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tblLists.ColumnCount = 3;
            this.tblLists.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblLists.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tblLists.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblLists.Controls.Add(this.lblActive, 0, 0);
            this.tblLists.Controls.Add(this.lblUnused, 2, 0);
            this.tblLists.Controls.Add(this.lstActive, 0, 1);
            this.tblLists.Controls.Add(this.pnlButtons, 1, 1);
            this.tblLists.Controls.Add(this.lstUnused, 2, 1);
            this.tblLists.Location = new System.Drawing.Point(9, 9);
            this.tblLists.Name = "tblLists";
            this.tblLists.RowCount = 2;
            this.tblLists.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tblLists.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblLists.Size = new System.Drawing.Size(626, 380);
            this.tblLists.TabIndex = 0;
            // 
            // lblActive
            // 
            this.lblActive.AutoSize = true;
            this.lblActive.Location = new System.Drawing.Point(3, 0);
            this.lblActive.Name = "lblActive";
            this.lblActive.Size = new System.Drawing.Size(60, 13);
            this.lblActive.TabIndex = 0;
            this.lblActive.Text = "Active";
            // 
            // lblUnused
            // 
            this.lblUnused.AutoSize = true;
            this.lblUnused.Location = new System.Drawing.Point(344, 0);
            this.lblUnused.Name = "lblUnused";
            this.lblUnused.Size = new System.Drawing.Size(60, 13);
            this.lblUnused.TabIndex = 1;
            this.lblUnused.Text = "Unused";
            // 
            // lstActive
            // 
            this.lstActive.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstActive.FormattingEnabled = true;
            this.lstActive.IntegralHeight = false;
            this.lstActive.Location = new System.Drawing.Point(3, 23);
            this.lstActive.Name = "lstActive";
            this.lstActive.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lstActive.Size = new System.Drawing.Size(277, 354);
            this.lstActive.TabIndex = 2;
            this.lstActive.SelectedIndexChanged += new System.EventHandler(this.List_SelectedIndexChanged);
            // 
            // lstUnused
            // 
            this.lstUnused.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstUnused.FormattingEnabled = true;
            this.lstUnused.IntegralHeight = false;
            this.lstUnused.Location = new System.Drawing.Point(344, 23);
            this.lstUnused.Name = "lstUnused";
            this.lstUnused.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lstUnused.Size = new System.Drawing.Size(277, 354);
            this.lstUnused.TabIndex = 4;
            this.lstUnused.SelectedIndexChanged += new System.EventHandler(this.List_SelectedIndexChanged);
            // 
            // pnlButtons
            // 
            this.pnlButtons.Controls.Add(this.btnDeactivate);
            this.pnlButtons.Controls.Add(this.btnActivate);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlButtons.Location = new System.Drawing.Point(288, 23);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(50, 354);
            this.pnlButtons.TabIndex = 3;
            // 
            // btnDeactivate
            // 
            this.btnDeactivate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDeactivate.Location = new System.Drawing.Point(4, 137);
            this.btnDeactivate.Name = "btnDeactivate";
            this.btnDeactivate.Size = new System.Drawing.Size(42, 30);
            this.btnDeactivate.TabIndex = 0;
            this.btnDeactivate.Text = "►";
            this.btnDeactivate.UseVisualStyleBackColor = true;
            this.btnDeactivate.Click += new System.EventHandler(this.btnDeactivate_Click);
            // 
            // btnActivate
            // 
            this.btnActivate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnActivate.Location = new System.Drawing.Point(4, 177);
            this.btnActivate.Name = "btnActivate";
            this.btnActivate.Size = new System.Drawing.Size(42, 30);
            this.btnActivate.TabIndex = 1;
            this.btnActivate.Text = "◄";
            this.btnActivate.UseVisualStyleBackColor = true;
            this.btnActivate.Click += new System.EventHandler(this.btnActivate_Click);
            // 
            // lblHint
            // 
            this.lblHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHint.Location = new System.Drawing.Point(12, 396);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(520, 32);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "Only active rig files are loaded at startup.";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(542, 396);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 25);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // RigFilesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(644, 433);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.tblLists);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(480, 320);
            this.Name = "RigFilesForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Rig file manager";
            this.tblLists.ResumeLayout(false);
            this.tblLists.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblLists;
        private System.Windows.Forms.Label lblActive;
        private System.Windows.Forms.Label lblUnused;
        private System.Windows.Forms.ListBox lstActive;
        private System.Windows.Forms.ListBox lstUnused;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnDeactivate;
        private System.Windows.Forms.Button btnActivate;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnClose;
    }
}
