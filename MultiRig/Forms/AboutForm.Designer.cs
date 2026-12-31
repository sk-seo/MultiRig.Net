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
//----

namespace MultiRig.Forms
{
    partial class AboutForm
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
			this.picIcon = new System.Windows.Forms.PictureBox();
			this.lblProduct = new System.Windows.Forms.Label();
			this.lblVersion = new System.Windows.Forms.Label();
			this.lblCredits = new System.Windows.Forms.Label();
			this.lblLicense = new System.Windows.Forms.Label();
			this.lnkLicense = new System.Windows.Forms.LinkLabel();
			this.lnkHomepage = new System.Windows.Forms.LinkLabel();
			this.btnOk = new System.Windows.Forms.Button();
			this.grDonate = new System.Windows.Forms.GroupBox();
			this.lblDonate = new System.Windows.Forms.Label();
			this.btnDonate = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.picIcon)).BeginInit();
			this.grDonate.SuspendLayout();
			this.SuspendLayout();
			// 
			// picIcon
			// 
			this.picIcon.Location = new System.Drawing.Point(16, 16);
			this.picIcon.Name = "picIcon";
			this.picIcon.Size = new System.Drawing.Size(48, 48);
			this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.picIcon.TabIndex = 0;
			this.picIcon.TabStop = false;
			// 
			// lblProduct
			// 
			this.lblProduct.AutoSize = true;
			this.lblProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblProduct.Location = new System.Drawing.Point(78, 16);
			this.lblProduct.Name = "lblProduct";
			this.lblProduct.Size = new System.Drawing.Size(123, 24);
			this.lblProduct.TabIndex = 1;
			this.lblProduct.Text = "MultiRig.Net";
			// 
			// lblVersion
			// 
			this.lblVersion.AutoSize = true;
			this.lblVersion.Location = new System.Drawing.Point(80, 46);
			this.lblVersion.Name = "lblVersion";
			this.lblVersion.Size = new System.Drawing.Size(42, 13);
			this.lblVersion.TabIndex = 2;
			this.lblVersion.Text = "Version";
			// 
			// lblCredits
			// 
			this.lblCredits.Location = new System.Drawing.Point(16, 80);
			this.lblCredits.Name = "lblCredits";
			this.lblCredits.Size = new System.Drawing.Size(338, 80);
			this.lblCredits.TabIndex = 3;
			this.lblCredits.Text = "OmniRig © 2003 Alex Shovkoplyas, VE3NEA\r\n\r\nOmniRig 2.1 © 2020 Stephan Andratsch, " +
    "sponsored by HB9RYZ\r\n\r\nMultiRig.Net (C# port) © 2026 Klaus Schrödl, DF6NP";
			// 
			// lblLicense
			// 
			this.lblLicense.AutoSize = true;
			this.lblLicense.Location = new System.Drawing.Point(16, 172);
			this.lblLicense.Name = "lblLicense";
			this.lblLicense.Size = new System.Drawing.Size(241, 13);
			this.lblLicense.TabIndex = 4;
			this.lblLicense.Text = "GNU General Public License v3 (GPL-3.0-or-later)";
			// 
			// lnkLicense
			// 
			this.lnkLicense.AutoSize = true;
			this.lnkLicense.Location = new System.Drawing.Point(16, 192);
			this.lnkLicense.Name = "lnkLicense";
			this.lnkLicense.Size = new System.Drawing.Size(200, 13);
			this.lnkLicense.TabIndex = 5;
			this.lnkLicense.TabStop = true;
			this.lnkLicense.Text = "https://www.gnu.org/licenses/gpl-3.0.txt";
			this.lnkLicense.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkLicense_LinkClicked);
			// 
			// lnkHomepage
			// 
			this.lnkHomepage.AutoSize = true;
			this.lnkHomepage.Location = new System.Drawing.Point(16, 212);
			this.lnkHomepage.Name = "lnkHomepage";
			this.lnkHomepage.Size = new System.Drawing.Size(200, 13);
			this.lnkHomepage.TabIndex = 6;
			this.lnkHomepage.TabStop = true;
			this.lnkHomepage.Text = "http://www.hb9ryz.ch/multirig/index.html";
			this.lnkHomepage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkHomepage_LinkClicked);
			// 
			// btnOk
			// 
			this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.btnOk.Location = new System.Drawing.Point(457, 240);
			this.btnOk.Name = "btnOk";
			this.btnOk.Size = new System.Drawing.Size(90, 25);
			this.btnOk.TabIndex = 0;
			this.btnOk.Text = "&OK";
			this.btnOk.UseVisualStyleBackColor = true;
			// 
			// grDonate
			// 
			this.grDonate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.grDonate.Controls.Add(this.lblDonate);
			this.grDonate.Controls.Add(this.btnDonate);
			this.grDonate.Location = new System.Drawing.Point(360, 16);
			this.grDonate.Name = "grDonate";
			this.grDonate.Size = new System.Drawing.Size(186, 144);
			this.grDonate.TabIndex = 7;
			this.grDonate.TabStop = false;
			// 
			// lblDonate
			// 
			this.lblDonate.Location = new System.Drawing.Point(6, 45);
			this.lblDonate.Name = "lblDonate";
			this.lblDonate.Size = new System.Drawing.Size(174, 87);
			this.lblDonate.TabIndex = 1;
			this.lblDonate.Text = "Donate";
			// 
			// btnDonate
			// 
			this.btnDonate.Location = new System.Drawing.Point(6, 14);
			this.btnDonate.Name = "btnDonate";
			this.btnDonate.Size = new System.Drawing.Size(75, 23);
			this.btnDonate.TabIndex = 0;
			this.btnDonate.Text = "Spenden...";
			this.btnDonate.UseVisualStyleBackColor = true;
			this.btnDonate.Click += new System.EventHandler(this.btnDonate_Click);
			// 
			// AboutForm
			// 
			this.AcceptButton = this.btnOk;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.btnOk;
			this.ClientSize = new System.Drawing.Size(563, 280);
			this.Controls.Add(this.grDonate);
			this.Controls.Add(this.btnOk);
			this.Controls.Add(this.lnkHomepage);
			this.Controls.Add(this.lnkLicense);
			this.Controls.Add(this.lblLicense);
			this.Controls.Add(this.lblCredits);
			this.Controls.Add(this.lblVersion);
			this.Controls.Add(this.lblProduct);
			this.Controls.Add(this.picIcon);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "AboutForm";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "About MultiRig.Net";
			((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
			this.grDonate.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picIcon;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblCredits;
        private System.Windows.Forms.Label lblLicense;
        private System.Windows.Forms.LinkLabel lnkLicense;
        private System.Windows.Forms.LinkLabel lnkHomepage;
        private System.Windows.Forms.Button btnOk;
		private System.Windows.Forms.GroupBox grDonate;
		private System.Windows.Forms.Button btnDonate;
		private System.Windows.Forms.Label lblDonate;
	}
}
