namespace atACC.ADM.Tools
{
    partial class ExportView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExportView));
            this.atPanel21 = new atACCFramework.UserControls.atPanel2();
            this.btnClose = new atACCFramework.UserControls.atButton();
            this.btnExport = new atACCFramework.UserControls.atButton();
            this.chkListbox = new System.Windows.Forms.CheckedListBox();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.folderBrowse = new System.Windows.Forms.FolderBrowserDialog();
            this.atPanel23 = new atACCFramework.UserControls.atPanel2();
            this.btnSelectNone = new atACCFramework.UserControls.atButton();
            this.btnSelectAll = new atACCFramework.UserControls.atButton();
            this.btnBrowse = new atACCFramework.UserControls.atButton();
            this.txtPath = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.btClose = new System.Windows.Forms.Button();
            this.atPanel21.SuspendLayout();
            this.atPanel23.SuspendLayout();
            this.SuspendLayout();
            // 
            // atPanel21
            // 
            resources.ApplyResources(this.atPanel21, "atPanel21");
            this.atPanel21.Controls.Add(this.btnClose);
            this.atPanel21.Controls.Add(this.btnExport);
            this.atPanel21.Name = "atPanel21";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnExport
            // 
            resources.ApplyResources(this.btnExport, "btnExport");
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Name = "btnExport";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // chkListbox
            // 
            resources.ApplyResources(this.chkListbox, "chkListbox");
            this.chkListbox.BackColor = System.Drawing.Color.WhiteSmoke;
            this.chkListbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.chkListbox.FormattingEnabled = true;
            this.chkListbox.Name = "chkListbox";
            this.chkListbox.SelectedIndexChanged += new System.EventHandler(this.chkListbox_SelectedIndexChanged);
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // folderBrowse
            // 
            resources.ApplyResources(this.folderBrowse, "folderBrowse");
            // 
            // atPanel23
            // 
            resources.ApplyResources(this.atPanel23, "atPanel23");
            this.atPanel23.Controls.Add(this.btnSelectNone);
            this.atPanel23.Controls.Add(this.btnSelectAll);
            this.atPanel23.Controls.Add(this.btnBrowse);
            this.atPanel23.Controls.Add(this.txtPath);
            this.atPanel23.Controls.Add(this.atLabel2);
            this.atPanel23.Controls.Add(this.chkListbox);
            this.atPanel23.Name = "atPanel23";
            // 
            // btnSelectNone
            // 
            resources.ApplyResources(this.btnSelectNone, "btnSelectNone");
            this.btnSelectNone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSelectNone.FlatAppearance.BorderSize = 0;
            this.btnSelectNone.ForeColor = System.Drawing.Color.White;
            this.btnSelectNone.Name = "btnSelectNone";
            this.btnSelectNone.UseVisualStyleBackColor = false;
            this.btnSelectNone.Click += new System.EventHandler(this.btnSelectNone_Click);
            // 
            // btnSelectAll
            // 
            resources.ApplyResources(this.btnSelectAll, "btnSelectAll");
            this.btnSelectAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSelectAll.FlatAppearance.BorderSize = 0;
            this.btnSelectAll.ForeColor = System.Drawing.Color.White;
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.UseVisualStyleBackColor = false;
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);
            // 
            // btnBrowse
            // 
            resources.ApplyResources(this.btnBrowse, "btnBrowse");
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnBrowse.FlatAppearance.BorderSize = 0;
            this.btnBrowse.ForeColor = System.Drawing.Color.White;
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // txtPath
            // 
            resources.ApplyResources(this.txtPath, "txtPath");
            this.txtPath.BackColor = System.Drawing.SystemColors.Window;
            this.txtPath.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPath.Format = null;
            this.txtPath.isAllowNegative = false;
            this.txtPath.isAllowSpecialChar = false;
            this.txtPath.isNumeric = false;
            this.txtPath.isTouchable = false;
            this.txtPath.Name = "txtPath";
            this.txtPath.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // btClose
            // 
            resources.ApplyResources(this.btClose, "btClose");
            this.btClose.FlatAppearance.BorderSize = 0;
            this.btClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btClose.Name = "btClose";
            this.btClose.UseVisualStyleBackColor = true;
            this.btClose.Click += new System.EventHandler(this.btClose_Click);
            this.btClose.MouseEnter += new System.EventHandler(this.btClose_MouseEnter);
            this.btClose.MouseLeave += new System.EventHandler(this.btClose_MouseLeave);
            // 
            // ExportView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.btClose);
            this.Controls.Add(this.atPanel23);
            this.Controls.Add(this.atPanel21);
            this.Name = "ExportView";
            this.atPanel21.ResumeLayout(false);
            this.atPanel23.ResumeLayout(false);
            this.atPanel23.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel2 atPanel21;
        private atACCFramework.UserControls.atButton btnClose;
        private atACCFramework.UserControls.atButton btnExport;
        private System.Windows.Forms.CheckedListBox chkListbox;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowse;
        private atACCFramework.UserControls.atPanel2 atPanel23;
        private atACCFramework.UserControls.atButton btnBrowse;
        private atACCFramework.UserControls.TextBoxExt txtPath;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atButton btnSelectNone;
        private atACCFramework.UserControls.atButton btnSelectAll;
        private System.Windows.Forms.Button btClose;
    }
}