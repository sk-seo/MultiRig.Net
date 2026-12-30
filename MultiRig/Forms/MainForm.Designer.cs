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
    partial class MainForm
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
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this.lvRigs = new System.Windows.Forms.ListView();
			this.colRig = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
			this.colName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
			this.colType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
			this.colPort = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
			this.colStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
			this.colFreq = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
			this.colMode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
			this.colSplit = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
			this.lblRigFiles = new System.Windows.Forms.Label();
			this.btnErrors = new System.Windows.Forms.Button();
			this.lblClients = new System.Windows.Forms.Label();
			this.btnOk = new System.Windows.Forms.Button();
			this.btnApply = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			this.tmrRefresh = new System.Windows.Forms.Timer(this.components);
			this.mnuMain = new System.Windows.Forms.MenuStrip();
			this.mnuMultiRig = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuLanguage = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuLanguageSep = new System.Windows.Forms.ToolStripSeparator();
			this.mnuExportTemplate = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuTheme = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuThemeLight = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuThemeDark = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuThemeSystem = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuSep0 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuRigFolder = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuSettingsFile = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuLogFile = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuSep1 = new System.Windows.Forms.ToolStripSeparator();
			this.mnuClose = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
			this.tabRigs = new MultiRig.Forms.ThemedTabControl();
			this.tpRig1 = new System.Windows.Forms.TabPage();
			this.pnlRig = new System.Windows.Forms.Panel();
			this.grDonate = new System.Windows.Forms.GroupBox();
			this.lblDonate = new System.Windows.Forms.Label();
			this.btnDonate = new System.Windows.Forms.Button();
			this.lblRigName = new System.Windows.Forms.Label();
			this.txtRigName = new System.Windows.Forms.TextBox();
			this.lblRigType = new System.Windows.Forms.Label();
			this.cboRigType = new System.Windows.Forms.ComboBox();
			this.lblPort = new System.Windows.Forms.Label();
			this.cboPort = new System.Windows.Forms.ComboBox();
			this.lblPoll = new System.Windows.Forms.Label();
			this.numPoll = new System.Windows.Forms.NumericUpDown();
			this.lblTimeout = new System.Windows.Forms.Label();
			this.numTimeout = new System.Windows.Forms.NumericUpDown();
			this.lblBaudRate = new System.Windows.Forms.Label();
			this.cboBaudRate = new System.Windows.Forms.ComboBox();
			this.lblDataBits = new System.Windows.Forms.Label();
			this.cboDataBits = new System.Windows.Forms.ComboBox();
			this.lblParity = new System.Windows.Forms.Label();
			this.cboParity = new System.Windows.Forms.ComboBox();
			this.lblStopBits = new System.Windows.Forms.Label();
			this.cboStopBits = new System.Windows.Forms.ComboBox();
			this.lblRts = new System.Windows.Forms.Label();
			this.cboRts = new System.Windows.Forms.ComboBox();
			this.lblDtr = new System.Windows.Forms.Label();
			this.cboDtr = new System.Windows.Forms.ComboBox();
			this.tpRig2 = new System.Windows.Forms.TabPage();
			this.tpRig3 = new System.Windows.Forms.TabPage();
			this.tpRig4 = new System.Windows.Forms.TabPage();
			this.mnuMain.SuspendLayout();
			this.tabRigs.SuspendLayout();
			this.tpRig1.SuspendLayout();
			this.pnlRig.SuspendLayout();
			this.grDonate.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.numPoll)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.numTimeout)).BeginInit();
			this.SuspendLayout();
			// 
			// lvRigs
			// 
			this.lvRigs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.lvRigs.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colRig,
            this.colName,
            this.colType,
            this.colPort,
            this.colStatus,
            this.colFreq,
            this.colMode,
            this.colSplit});
			this.lvRigs.FullRowSelect = true;
			this.lvRigs.GridLines = true;
			this.lvRigs.HideSelection = false;
			this.lvRigs.Location = new System.Drawing.Point(12, 261);
			this.lvRigs.MultiSelect = false;
			this.lvRigs.Name = "lvRigs";
			this.lvRigs.Size = new System.Drawing.Size(760, 115);
			this.lvRigs.TabIndex = 1;
			this.lvRigs.UseCompatibleStateImageBehavior = false;
			this.lvRigs.View = System.Windows.Forms.View.Details;
			// 
			// colRig
			// 
			this.colRig.Text = "Rig";
			this.colRig.Width = 45;
			// 
			// colName
			// 
			this.colName.Text = "Name";
			this.colName.Width = 80;
			// 
			// colType
			// 
			this.colType.Text = "Type";
			this.colType.Width = 90;
			// 
			// colPort
			// 
			this.colPort.Text = "Port";
			this.colPort.Width = 110;
			// 
			// colStatus
			// 
			this.colStatus.Text = "Status";
			this.colStatus.Width = 140;
			// 
			// colFreq
			// 
			this.colFreq.Text = "Frequency";
			this.colFreq.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.colFreq.Width = 110;
			// 
			// colMode
			// 
			this.colMode.Text = "Mode";
			// 
			// colSplit
			// 
			this.colSplit.Text = "Split";
			this.colSplit.Width = 50;
			// 
			// lblRigFiles
			// 
			this.lblRigFiles.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.lblRigFiles.AutoSize = true;
			this.lblRigFiles.Location = new System.Drawing.Point(12, 386);
			this.lblRigFiles.Name = "lblRigFiles";
			this.lblRigFiles.Size = new System.Drawing.Size(47, 13);
			this.lblRigFiles.TabIndex = 2;
			this.lblRigFiles.Text = "Rig files:";
			// 
			// btnErrors
			// 
			this.btnErrors.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.btnErrors.Location = new System.Drawing.Point(12, 428);
			this.btnErrors.Name = "btnErrors";
			this.btnErrors.Size = new System.Drawing.Size(100, 25);
			this.btnErrors.TabIndex = 4;
			this.btnErrors.Text = "Error list...";
			this.btnErrors.UseVisualStyleBackColor = true;
			this.btnErrors.Visible = false;
			this.btnErrors.Click += new System.EventHandler(this.btnErrors_Click);
			// 
			// lblClients
			// 
			this.lblClients.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.lblClients.AutoSize = true;
			this.lblClients.Location = new System.Drawing.Point(12, 406);
			this.lblClients.Name = "lblClients";
			this.lblClients.Size = new System.Drawing.Size(104, 13);
			this.lblClients.TabIndex = 3;
			this.lblClients.Text = "Connected clients: 0";
			// 
			// btnOk
			// 
			this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.btnOk.Location = new System.Drawing.Point(486, 428);
			this.btnOk.Name = "btnOk";
			this.btnOk.Size = new System.Drawing.Size(90, 25);
			this.btnOk.TabIndex = 5;
			this.btnOk.Text = "&OK";
			this.btnOk.UseVisualStyleBackColor = true;
			this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
			// 
			// btnApply
			// 
			this.btnApply.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.btnApply.Location = new System.Drawing.Point(584, 428);
			this.btnApply.Name = "btnApply";
			this.btnApply.Size = new System.Drawing.Size(90, 25);
			this.btnApply.TabIndex = 6;
			this.btnApply.Text = "&Apply";
			this.btnApply.UseVisualStyleBackColor = true;
			this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
			// 
			// btnCancel
			// 
			this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Location = new System.Drawing.Point(682, 428);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(90, 25);
			this.btnCancel.TabIndex = 7;
			this.btnCancel.Text = "&Cancel";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
			// 
			// tmrRefresh
			// 
			this.tmrRefresh.Enabled = true;
			this.tmrRefresh.Interval = 500;
			this.tmrRefresh.Tick += new System.EventHandler(this.tmrRefresh_Tick);
			// 
			// mnuMain
			// 
			this.mnuMain.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.mnuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuMultiRig,
            this.mnuHelp});
			this.mnuMain.Location = new System.Drawing.Point(0, 0);
			this.mnuMain.Name = "mnuMain";
			this.mnuMain.Size = new System.Drawing.Size(784, 24);
			this.mnuMain.TabIndex = 8;
			// 
			// mnuMultiRig
			// 
			this.mnuMultiRig.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLanguage,
            this.mnuTheme,
            this.mnuSep0,
            this.mnuRigFolder,
            this.mnuSettingsFile,
            this.mnuLogFile,
            this.mnuSep1,
            this.mnuClose});
			this.mnuMultiRig.Name = "mnuMultiRig";
			this.mnuMultiRig.Size = new System.Drawing.Size(64, 20);
			this.mnuMultiRig.Text = "&MultiRig";
			this.mnuMultiRig.DropDownOpening += new System.EventHandler(this.mnuMultiRig_DropDownOpening);
			// 
			// mnuLanguage
			// 
			this.mnuLanguage.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLanguageSep,
            this.mnuExportTemplate});
			this.mnuLanguage.Name = "mnuLanguage";
			this.mnuLanguage.Size = new System.Drawing.Size(173, 22);
			this.mnuLanguage.Text = "&Language";
			// 
			// mnuLanguageSep
			// 
			this.mnuLanguageSep.Name = "mnuLanguageSep";
			this.mnuLanguageSep.Size = new System.Drawing.Size(216, 6);
			// 
			// mnuExportTemplate
			// 
			this.mnuExportTemplate.Name = "mnuExportTemplate";
			this.mnuExportTemplate.Size = new System.Drawing.Size(219, 22);
			this.mnuExportTemplate.Text = "&Export language template...";
			this.mnuExportTemplate.Click += new System.EventHandler(this.mnuExportTemplate_Click);
			// 
			// mnuTheme
			// 
			this.mnuTheme.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuThemeLight,
            this.mnuThemeDark,
            this.mnuThemeSystem});
			this.mnuTheme.Name = "mnuTheme";
			this.mnuTheme.Size = new System.Drawing.Size(173, 22);
			this.mnuTheme.Text = "&Appearance";
			// 
			// mnuThemeLight
			// 
			this.mnuThemeLight.Name = "mnuThemeLight";
			this.mnuThemeLight.Size = new System.Drawing.Size(162, 22);
			this.mnuThemeLight.Text = "&Light";
			this.mnuThemeLight.Click += new System.EventHandler(this.mnuThemeLight_Click);
			// 
			// mnuThemeDark
			// 
			this.mnuThemeDark.Name = "mnuThemeDark";
			this.mnuThemeDark.Size = new System.Drawing.Size(162, 22);
			this.mnuThemeDark.Text = "&Dark";
			this.mnuThemeDark.Click += new System.EventHandler(this.mnuThemeDark_Click);
			// 
			// mnuThemeSystem
			// 
			this.mnuThemeSystem.Name = "mnuThemeSystem";
			this.mnuThemeSystem.Size = new System.Drawing.Size(162, 22);
			this.mnuThemeSystem.Text = "&Windows setting";
			this.mnuThemeSystem.Click += new System.EventHandler(this.mnuThemeSystem_Click);
			// 
			// mnuSep0
			// 
			this.mnuSep0.Name = "mnuSep0";
			this.mnuSep0.Size = new System.Drawing.Size(170, 6);
			// 
			// mnuRigFolder
			// 
			this.mnuRigFolder.Name = "mnuRigFolder";
			this.mnuRigFolder.Size = new System.Drawing.Size(173, 22);
			this.mnuRigFolder.Text = "Open &rig file folder";
			this.mnuRigFolder.Click += new System.EventHandler(this.mnuRigFolder_Click);
			// 
			// mnuSettingsFile
			// 
			this.mnuSettingsFile.Name = "mnuSettingsFile";
			this.mnuSettingsFile.Size = new System.Drawing.Size(173, 22);
			this.mnuSettingsFile.Text = "Open &settings file";
			this.mnuSettingsFile.Click += new System.EventHandler(this.mnuSettingsFile_Click);
			// 
			// mnuLogFile
			// 
			this.mnuLogFile.Name = "mnuLogFile";
			this.mnuLogFile.Size = new System.Drawing.Size(173, 22);
			this.mnuLogFile.Text = "Open &log file";
			this.mnuLogFile.Click += new System.EventHandler(this.mnuLogFile_Click);
			// 
			// mnuSep1
			// 
			this.mnuSep1.Name = "mnuSep1";
			this.mnuSep1.Size = new System.Drawing.Size(170, 6);
			// 
			// mnuClose
			// 
			this.mnuClose.Name = "mnuClose";
			this.mnuClose.Size = new System.Drawing.Size(173, 22);
			this.mnuClose.Text = "&Close";
			this.mnuClose.Click += new System.EventHandler(this.mnuClose_Click);
			// 
			// mnuHelp
			// 
			this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAbout});
			this.mnuHelp.Name = "mnuHelp";
			this.mnuHelp.Size = new System.Drawing.Size(44, 20);
			this.mnuHelp.Text = "&Help";
			// 
			// mnuAbout
			// 
			this.mnuAbout.Name = "mnuAbout";
			this.mnuAbout.Size = new System.Drawing.Size(116, 22);
			this.mnuAbout.Text = "&About...";
			this.mnuAbout.Click += new System.EventHandler(this.mnuAbout_Click);
			// 
			// tabRigs
			// 
			this.tabRigs.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.tabRigs.Controls.Add(this.tpRig1);
			this.tabRigs.Controls.Add(this.tpRig2);
			this.tabRigs.Controls.Add(this.tpRig3);
			this.tabRigs.Controls.Add(this.tpRig4);
			this.tabRigs.Location = new System.Drawing.Point(12, 36);
			this.tabRigs.Name = "tabRigs";
			this.tabRigs.SelectedIndex = 0;
			this.tabRigs.Size = new System.Drawing.Size(760, 215);
			this.tabRigs.TabIndex = 0;
			this.tabRigs.SelectedIndexChanged += new System.EventHandler(this.tabRigs_SelectedIndexChanged);
			this.tabRigs.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.tabRigs_Selecting);
			// 
			// tpRig1
			// 
			this.tpRig1.Controls.Add(this.pnlRig);
			this.tpRig1.Location = new System.Drawing.Point(4, 22);
			this.tpRig1.Name = "tpRig1";
			this.tpRig1.Padding = new System.Windows.Forms.Padding(3);
			this.tpRig1.Size = new System.Drawing.Size(752, 189);
			this.tpRig1.TabIndex = 0;
			this.tpRig1.Text = "RIG1";
			this.tpRig1.UseVisualStyleBackColor = true;
			// 
			// pnlRig
			// 
			this.pnlRig.Controls.Add(this.grDonate);
			this.pnlRig.Controls.Add(this.lblRigName);
			this.pnlRig.Controls.Add(this.txtRigName);
			this.pnlRig.Controls.Add(this.lblRigType);
			this.pnlRig.Controls.Add(this.cboRigType);
			this.pnlRig.Controls.Add(this.lblPort);
			this.pnlRig.Controls.Add(this.cboPort);
			this.pnlRig.Controls.Add(this.lblPoll);
			this.pnlRig.Controls.Add(this.numPoll);
			this.pnlRig.Controls.Add(this.lblTimeout);
			this.pnlRig.Controls.Add(this.numTimeout);
			this.pnlRig.Controls.Add(this.lblBaudRate);
			this.pnlRig.Controls.Add(this.cboBaudRate);
			this.pnlRig.Controls.Add(this.lblDataBits);
			this.pnlRig.Controls.Add(this.cboDataBits);
			this.pnlRig.Controls.Add(this.lblParity);
			this.pnlRig.Controls.Add(this.cboParity);
			this.pnlRig.Controls.Add(this.lblStopBits);
			this.pnlRig.Controls.Add(this.cboStopBits);
			this.pnlRig.Controls.Add(this.lblRts);
			this.pnlRig.Controls.Add(this.cboRts);
			this.pnlRig.Controls.Add(this.lblDtr);
			this.pnlRig.Controls.Add(this.cboDtr);
			this.pnlRig.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlRig.Location = new System.Drawing.Point(3, 3);
			this.pnlRig.Name = "pnlRig";
			this.pnlRig.Size = new System.Drawing.Size(746, 183);
			this.pnlRig.TabIndex = 0;
			// 
			// grDonate
			// 
			this.grDonate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.grDonate.Controls.Add(this.lblDonate);
			this.grDonate.Controls.Add(this.btnDonate);
			this.grDonate.Location = new System.Drawing.Point(579, 12);
			this.grDonate.Name = "grDonate";
			this.grDonate.Size = new System.Drawing.Size(164, 161);
			this.grDonate.TabIndex = 22;
			this.grDonate.TabStop = false;
			// 
			// lblDonate
			// 
			this.lblDonate.Location = new System.Drawing.Point(6, 45);
			this.lblDonate.Name = "lblDonate";
			this.lblDonate.Size = new System.Drawing.Size(152, 111);
			this.lblDonate.TabIndex = 1;
			this.lblDonate.Text = "Donate";
			// 
			// btnDonate
			// 
			this.btnDonate.Location = new System.Drawing.Point(6, 19);
			this.btnDonate.Name = "btnDonate";
			this.btnDonate.Size = new System.Drawing.Size(75, 23);
			this.btnDonate.TabIndex = 0;
			this.btnDonate.Text = "Spenden...";
			this.btnDonate.UseVisualStyleBackColor = true;
			this.btnDonate.Click += new System.EventHandler(this.btnDonate_Click);
			// 
			// lblRigName
			// 
			this.lblRigName.AutoSize = true;
			this.lblRigName.Location = new System.Drawing.Point(12, 15);
			this.lblRigName.Name = "lblRigName";
			this.lblRigName.Size = new System.Drawing.Size(35, 13);
			this.lblRigName.TabIndex = 0;
			this.lblRigName.Text = "Name";
			// 
			// txtRigName
			// 
			this.txtRigName.Location = new System.Drawing.Point(130, 12);
			this.txtRigName.MaxLength = 30;
			this.txtRigName.Name = "txtRigName";
			this.txtRigName.Size = new System.Drawing.Size(200, 20);
			this.txtRigName.TabIndex = 1;
			this.txtRigName.Leave += new System.EventHandler(this.txtRigName_Leave);
			// 
			// lblRigType
			// 
			this.lblRigType.AutoSize = true;
			this.lblRigType.Location = new System.Drawing.Point(12, 43);
			this.lblRigType.Name = "lblRigType";
			this.lblRigType.Size = new System.Drawing.Size(46, 13);
			this.lblRigType.TabIndex = 2;
			this.lblRigType.Text = "Rig type";
			// 
			// cboRigType
			// 
			this.cboRigType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboRigType.FormattingEnabled = true;
			this.cboRigType.Location = new System.Drawing.Point(130, 40);
			this.cboRigType.MaxDropDownItems = 20;
			this.cboRigType.Name = "cboRigType";
			this.cboRigType.Size = new System.Drawing.Size(200, 21);
			this.cboRigType.TabIndex = 3;
			// 
			// lblPort
			// 
			this.lblPort.AutoSize = true;
			this.lblPort.Location = new System.Drawing.Point(12, 71);
			this.lblPort.Name = "lblPort";
			this.lblPort.Size = new System.Drawing.Size(26, 13);
			this.lblPort.TabIndex = 4;
			this.lblPort.Text = "Port";
			// 
			// cboPort
			// 
			this.cboPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboPort.DropDownWidth = 420;
			this.cboPort.FormattingEnabled = true;
			this.cboPort.Location = new System.Drawing.Point(130, 68);
			this.cboPort.MaxDropDownItems = 20;
			this.cboPort.Name = "cboPort";
			this.cboPort.Size = new System.Drawing.Size(200, 21);
			this.cboPort.TabIndex = 5;
			// 
			// lblPoll
			// 
			this.lblPoll.AutoSize = true;
			this.lblPoll.Location = new System.Drawing.Point(12, 99);
			this.lblPoll.Name = "lblPoll";
			this.lblPoll.Size = new System.Drawing.Size(80, 13);
			this.lblPoll.TabIndex = 6;
			this.lblPoll.Text = "Poll interval, ms";
			// 
			// numPoll
			// 
			this.numPoll.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
			this.numPoll.Location = new System.Drawing.Point(130, 97);
			this.numPoll.Maximum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
			this.numPoll.Minimum = new decimal(new int[] {
            20,
            0,
            0,
            0});
			this.numPoll.Name = "numPoll";
			this.numPoll.Size = new System.Drawing.Size(80, 20);
			this.numPoll.TabIndex = 7;
			this.numPoll.Value = new decimal(new int[] {
            500,
            0,
            0,
            0});
			// 
			// lblTimeout
			// 
			this.lblTimeout.AutoSize = true;
			this.lblTimeout.Location = new System.Drawing.Point(12, 127);
			this.lblTimeout.Name = "lblTimeout";
			this.lblTimeout.Size = new System.Drawing.Size(64, 13);
			this.lblTimeout.TabIndex = 8;
			this.lblTimeout.Text = "Timeout, ms";
			// 
			// numTimeout
			// 
			this.numTimeout.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
			this.numTimeout.Location = new System.Drawing.Point(130, 125);
			this.numTimeout.Maximum = new decimal(new int[] {
            4000,
            0,
            0,
            0});
			this.numTimeout.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
			this.numTimeout.Name = "numTimeout";
			this.numTimeout.Size = new System.Drawing.Size(80, 20);
			this.numTimeout.TabIndex = 9;
			this.numTimeout.Value = new decimal(new int[] {
            4000,
            0,
            0,
            0});
			// 
			// lblBaudRate
			// 
			this.lblBaudRate.AutoSize = true;
			this.lblBaudRate.Location = new System.Drawing.Point(355, 15);
			this.lblBaudRate.Name = "lblBaudRate";
			this.lblBaudRate.Size = new System.Drawing.Size(53, 13);
			this.lblBaudRate.TabIndex = 10;
			this.lblBaudRate.Text = "Baud rate";
			// 
			// cboBaudRate
			// 
			this.cboBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboBaudRate.FormattingEnabled = true;
			this.cboBaudRate.Location = new System.Drawing.Point(445, 12);
			this.cboBaudRate.MaxDropDownItems = 15;
			this.cboBaudRate.Name = "cboBaudRate";
			this.cboBaudRate.Size = new System.Drawing.Size(120, 21);
			this.cboBaudRate.TabIndex = 11;
			// 
			// lblDataBits
			// 
			this.lblDataBits.AutoSize = true;
			this.lblDataBits.Location = new System.Drawing.Point(355, 43);
			this.lblDataBits.Name = "lblDataBits";
			this.lblDataBits.Size = new System.Drawing.Size(49, 13);
			this.lblDataBits.TabIndex = 12;
			this.lblDataBits.Text = "Data bits";
			// 
			// cboDataBits
			// 
			this.cboDataBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDataBits.FormattingEnabled = true;
			this.cboDataBits.Location = new System.Drawing.Point(445, 40);
			this.cboDataBits.Name = "cboDataBits";
			this.cboDataBits.Size = new System.Drawing.Size(120, 21);
			this.cboDataBits.TabIndex = 13;
			// 
			// lblParity
			// 
			this.lblParity.AutoSize = true;
			this.lblParity.Location = new System.Drawing.Point(355, 71);
			this.lblParity.Name = "lblParity";
			this.lblParity.Size = new System.Drawing.Size(33, 13);
			this.lblParity.TabIndex = 14;
			this.lblParity.Text = "Parity";
			// 
			// cboParity
			// 
			this.cboParity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboParity.FormattingEnabled = true;
			this.cboParity.Location = new System.Drawing.Point(445, 68);
			this.cboParity.Name = "cboParity";
			this.cboParity.Size = new System.Drawing.Size(120, 21);
			this.cboParity.TabIndex = 15;
			// 
			// lblStopBits
			// 
			this.lblStopBits.AutoSize = true;
			this.lblStopBits.Location = new System.Drawing.Point(355, 99);
			this.lblStopBits.Name = "lblStopBits";
			this.lblStopBits.Size = new System.Drawing.Size(48, 13);
			this.lblStopBits.TabIndex = 16;
			this.lblStopBits.Text = "Stop bits";
			// 
			// cboStopBits
			// 
			this.cboStopBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboStopBits.FormattingEnabled = true;
			this.cboStopBits.Location = new System.Drawing.Point(445, 96);
			this.cboStopBits.Name = "cboStopBits";
			this.cboStopBits.Size = new System.Drawing.Size(120, 21);
			this.cboStopBits.TabIndex = 17;
			// 
			// lblRts
			// 
			this.lblRts.AutoSize = true;
			this.lblRts.Location = new System.Drawing.Point(355, 127);
			this.lblRts.Name = "lblRts";
			this.lblRts.Size = new System.Drawing.Size(29, 13);
			this.lblRts.TabIndex = 18;
			this.lblRts.Text = "RTS";
			// 
			// cboRts
			// 
			this.cboRts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboRts.FormattingEnabled = true;
			this.cboRts.Location = new System.Drawing.Point(445, 124);
			this.cboRts.Name = "cboRts";
			this.cboRts.Size = new System.Drawing.Size(120, 21);
			this.cboRts.TabIndex = 19;
			// 
			// lblDtr
			// 
			this.lblDtr.AutoSize = true;
			this.lblDtr.Location = new System.Drawing.Point(355, 155);
			this.lblDtr.Name = "lblDtr";
			this.lblDtr.Size = new System.Drawing.Size(30, 13);
			this.lblDtr.TabIndex = 20;
			this.lblDtr.Text = "DTR";
			// 
			// cboDtr
			// 
			this.cboDtr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDtr.FormattingEnabled = true;
			this.cboDtr.Location = new System.Drawing.Point(445, 152);
			this.cboDtr.Name = "cboDtr";
			this.cboDtr.Size = new System.Drawing.Size(120, 21);
			this.cboDtr.TabIndex = 21;
			// 
			// tpRig2
			// 
			this.tpRig2.Location = new System.Drawing.Point(4, 22);
			this.tpRig2.Name = "tpRig2";
			this.tpRig2.Padding = new System.Windows.Forms.Padding(3);
			this.tpRig2.Size = new System.Drawing.Size(752, 189);
			this.tpRig2.TabIndex = 1;
			this.tpRig2.Text = "RIG2";
			this.tpRig2.UseVisualStyleBackColor = true;
			// 
			// tpRig3
			// 
			this.tpRig3.Location = new System.Drawing.Point(4, 22);
			this.tpRig3.Name = "tpRig3";
			this.tpRig3.Padding = new System.Windows.Forms.Padding(3);
			this.tpRig3.Size = new System.Drawing.Size(752, 189);
			this.tpRig3.TabIndex = 2;
			this.tpRig3.Text = "RIG3";
			this.tpRig3.UseVisualStyleBackColor = true;
			// 
			// tpRig4
			// 
			this.tpRig4.Location = new System.Drawing.Point(4, 22);
			this.tpRig4.Name = "tpRig4";
			this.tpRig4.Padding = new System.Windows.Forms.Padding(3);
			this.tpRig4.Size = new System.Drawing.Size(752, 189);
			this.tpRig4.TabIndex = 3;
			this.tpRig4.Text = "RIG4";
			this.tpRig4.UseVisualStyleBackColor = true;
			// 
			// MainForm
			// 
			this.AcceptButton = this.btnOk;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.btnCancel;
			this.ClientSize = new System.Drawing.Size(784, 465);
			this.Controls.Add(this.btnCancel);
			this.Controls.Add(this.btnApply);
			this.Controls.Add(this.btnOk);
			this.Controls.Add(this.btnErrors);
			this.Controls.Add(this.lblClients);
			this.Controls.Add(this.lblRigFiles);
			this.Controls.Add(this.lvRigs);
			this.Controls.Add(this.tabRigs);
			this.Controls.Add(this.mnuMain);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MainMenuStrip = this.mnuMain;
			this.MinimumSize = new System.Drawing.Size(639, 502);
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MultiRig.Net";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
			this.mnuMain.ResumeLayout(false);
			this.mnuMain.PerformLayout();
			this.tabRigs.ResumeLayout(false);
			this.tpRig1.ResumeLayout(false);
			this.pnlRig.ResumeLayout(false);
			this.pnlRig.PerformLayout();
			this.grDonate.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.numPoll)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.numTimeout)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private MultiRig.Forms.ThemedTabControl tabRigs;
        private System.Windows.Forms.MenuStrip mnuMain;
        private System.Windows.Forms.ToolStripMenuItem mnuMultiRig;
        private System.Windows.Forms.ToolStripMenuItem mnuLanguage;
        private System.Windows.Forms.ToolStripSeparator mnuLanguageSep;
        private System.Windows.Forms.ToolStripMenuItem mnuExportTemplate;
        private System.Windows.Forms.ToolStripSeparator mnuSep0;
        private System.Windows.Forms.ToolStripMenuItem mnuTheme;
        private System.Windows.Forms.ToolStripMenuItem mnuThemeLight;
        private System.Windows.Forms.ToolStripMenuItem mnuThemeDark;
        private System.Windows.Forms.ToolStripMenuItem mnuThemeSystem;
        private System.Windows.Forms.ToolStripMenuItem mnuRigFolder;
        private System.Windows.Forms.ToolStripMenuItem mnuSettingsFile;
        private System.Windows.Forms.ToolStripMenuItem mnuLogFile;
        private System.Windows.Forms.ToolStripSeparator mnuSep1;
        private System.Windows.Forms.ToolStripMenuItem mnuClose;
        private System.Windows.Forms.ToolStripMenuItem mnuHelp;
        private System.Windows.Forms.ToolStripMenuItem mnuAbout;
        private System.Windows.Forms.TabPage tpRig1;
        private System.Windows.Forms.TabPage tpRig2;
        private System.Windows.Forms.TabPage tpRig3;
        private System.Windows.Forms.TabPage tpRig4;
        private System.Windows.Forms.Panel pnlRig;
        private System.Windows.Forms.Label lblRigName;
        private System.Windows.Forms.TextBox txtRigName;
        private System.Windows.Forms.Label lblRigType;
        private System.Windows.Forms.ComboBox cboRigType;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.ComboBox cboPort;
        private System.Windows.Forms.Label lblPoll;
        private System.Windows.Forms.NumericUpDown numPoll;
        private System.Windows.Forms.Label lblTimeout;
        private System.Windows.Forms.NumericUpDown numTimeout;
        private System.Windows.Forms.Label lblBaudRate;
        private System.Windows.Forms.ComboBox cboBaudRate;
        private System.Windows.Forms.Label lblDataBits;
        private System.Windows.Forms.ComboBox cboDataBits;
        private System.Windows.Forms.Label lblParity;
        private System.Windows.Forms.ComboBox cboParity;
        private System.Windows.Forms.Label lblStopBits;
        private System.Windows.Forms.ComboBox cboStopBits;
        private System.Windows.Forms.Label lblRts;
        private System.Windows.Forms.ComboBox cboRts;
        private System.Windows.Forms.Label lblDtr;
        private System.Windows.Forms.ComboBox cboDtr;
        private System.Windows.Forms.ListView lvRigs;
        private System.Windows.Forms.ColumnHeader colRig;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colType;
        private System.Windows.Forms.ColumnHeader colPort;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.ColumnHeader colFreq;
        private System.Windows.Forms.ColumnHeader colMode;
        private System.Windows.Forms.ColumnHeader colSplit;
        private System.Windows.Forms.Label lblRigFiles;
        private System.Windows.Forms.Button btnErrors;
        private System.Windows.Forms.Label lblClients;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Timer tmrRefresh;
		private System.Windows.Forms.GroupBox grDonate;
		private System.Windows.Forms.Label lblDonate;
		private System.Windows.Forms.Button btnDonate;
	}
}
