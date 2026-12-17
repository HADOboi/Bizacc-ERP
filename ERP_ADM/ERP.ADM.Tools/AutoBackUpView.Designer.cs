namespace atACC.ADM.Tools
{
    partial class AutoBackUpView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AutoBackUpView));
            this.pnlHeading = new System.Windows.Forms.Panel();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.btnBrowse = new atACCFramework.UserControls.atButton();
            this.txtFilePath = new atACCFramework.UserControls.TextBoxExt();
            this.label1 = new System.Windows.Forms.Label();
            this.chkbackuplogin = new System.Windows.Forms.CheckBox();
            this.chkbackuplogoff = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBackupLimit = new atACCFramework.UserControls.TextBoxExt();
            this.label3 = new System.Windows.Forms.Label();
            this.chkhideAutoBackupWindow = new System.Windows.Forms.CheckBox();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.txtLocalFilePath = new atACCFramework.UserControls.TextBoxExt();
            this.btnLocalBrowse = new atACCFramework.UserControls.atButton();
            this.label4 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeading.SuspendLayout();
            this.atPanel1.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeading
            // 
            this.pnlHeading.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeading.Controls.Add(this.lblHeading);
            resources.ApplyResources(this.pnlHeading, "pnlHeading");
            this.pnlHeading.Name = "pnlHeading";
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.btnCancel);
            this.atPanel1.Controls.Add(this.btnOK);
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.Name = "atPanel1";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnBrowse.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnBrowse, "btnBrowse");
            this.btnBrowse.ForeColor = System.Drawing.Color.White;
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // txtFilePath
            // 
            this.txtFilePath.BackColor = System.Drawing.SystemColors.Window;
            this.txtFilePath.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtFilePath, "txtFilePath");
            this.txtFilePath.Format = null;
            this.txtFilePath.isAllowNegative = false;
            this.txtFilePath.isAllowSpecialChar = false;
            this.txtFilePath.isNumbersOnly = false;
            this.txtFilePath.isNumeric = false;
            this.txtFilePath.isTouchable = false;
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // chkbackuplogin
            // 
            resources.ApplyResources(this.chkbackuplogin, "chkbackuplogin");
            this.chkbackuplogin.Name = "chkbackuplogin";
            this.chkbackuplogin.UseVisualStyleBackColor = true;
            // 
            // chkbackuplogoff
            // 
            resources.ApplyResources(this.chkbackuplogoff, "chkbackuplogoff");
            this.chkbackuplogoff.Name = "chkbackuplogoff";
            this.chkbackuplogoff.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // txtBackupLimit
            // 
            this.txtBackupLimit.BackColor = System.Drawing.SystemColors.Window;
            this.txtBackupLimit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBackupLimit.Format = null;
            this.txtBackupLimit.isAllowNegative = false;
            this.txtBackupLimit.isAllowSpecialChar = false;
            this.txtBackupLimit.isNumbersOnly = false;
            this.txtBackupLimit.isNumeric = true;
            this.txtBackupLimit.isTouchable = false;
            resources.ApplyResources(this.txtBackupLimit, "txtBackupLimit");
            this.txtBackupLimit.Name = "txtBackupLimit";
            this.txtBackupLimit.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // chkhideAutoBackupWindow
            // 
            resources.ApplyResources(this.chkhideAutoBackupWindow, "chkhideAutoBackupWindow");
            this.chkhideAutoBackupWindow.Name = "chkhideAutoBackupWindow";
            this.chkhideAutoBackupWindow.UseVisualStyleBackColor = true;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.txtLocalFilePath);
            this.pnlMain.Controls.Add(this.btnLocalBrowse);
            this.pnlMain.Controls.Add(this.label4);
            this.pnlMain.Controls.Add(this.chkbackuplogoff);
            this.pnlMain.Controls.Add(this.chkhideAutoBackupWindow);
            this.pnlMain.Controls.Add(this.txtFilePath);
            this.pnlMain.Controls.Add(this.label3);
            this.pnlMain.Controls.Add(this.btnBrowse);
            this.pnlMain.Controls.Add(this.txtBackupLimit);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.label2);
            this.pnlMain.Controls.Add(this.chkbackuplogin);
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Name = "pnlMain";
            // 
            // txtLocalFilePath
            // 
            this.txtLocalFilePath.BackColor = System.Drawing.SystemColors.Window;
            this.txtLocalFilePath.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtLocalFilePath, "txtLocalFilePath");
            this.txtLocalFilePath.Format = null;
            this.txtLocalFilePath.isAllowNegative = false;
            this.txtLocalFilePath.isAllowSpecialChar = false;
            this.txtLocalFilePath.isNumbersOnly = false;
            this.txtLocalFilePath.isNumeric = false;
            this.txtLocalFilePath.isTouchable = false;
            this.txtLocalFilePath.Name = "txtLocalFilePath";
            this.txtLocalFilePath.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnLocalBrowse
            // 
            this.btnLocalBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnLocalBrowse.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnLocalBrowse, "btnLocalBrowse");
            this.btnLocalBrowse.ForeColor = System.Drawing.Color.White;
            this.btnLocalBrowse.Name = "btnLocalBrowse";
            this.btnLocalBrowse.UseVisualStyleBackColor = false;
            this.btnLocalBrowse.Click += new System.EventHandler(this.btnLocalBrowse_Click);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // AutoBackUpView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.atPanel1);
            this.Controls.Add(this.pnlHeading);
            this.MaximizeBox = false;
            this.Name = "AutoBackUpView";
            this.Load += new System.EventHandler(this.AutoBackUpView_Load);
            this.pnlHeading.ResumeLayout(false);
            this.pnlHeading.PerformLayout();
            this.atPanel1.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeading;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atButton btnBrowse;
        private atACCFramework.UserControls.TextBoxExt txtFilePath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkbackuplogin;
        private System.Windows.Forms.CheckBox chkbackuplogoff;
        private System.Windows.Forms.Label label2;
        private atACCFramework.UserControls.TextBoxExt txtBackupLimit;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chkhideAutoBackupWindow;
        private atACCFramework.UserControls.atPanel pnlMain;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.TextBoxExt txtLocalFilePath;
        private atACCFramework.UserControls.atButton btnLocalBrowse;
        private System.Windows.Forms.Label label4;
    }
}