namespace atACC.ADM.Tools
{
    partial class WeighmachinePLUView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WeighmachinePLUView));
            this.fldrDlg = new System.Windows.Forms.FolderBrowserDialog();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnUpdatePLU = new atACCFramework.UserControls.atButton();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.txtPluFileName = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.txtPLUFormat = new System.Windows.Forms.TextBox();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.lstFields = new System.Windows.Forms.ListBox();
            this.label3 = new atACCFramework.UserControls.atLabel();
            this.txtFolderPath = new atACCFramework.UserControls.TextBoxExt();
            this.btnBrowse = new atACCFramework.UserControls.atButton();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnUpdatePLU);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnUpdatePLU
            // 
            this.btnUpdatePLU.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnUpdatePLU.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnUpdatePLU, "btnUpdatePLU");
            this.btnUpdatePLU.ForeColor = System.Drawing.Color.White;
            this.btnUpdatePLU.Name = "btnUpdatePLU";
            this.btnUpdatePLU.UseVisualStyleBackColor = false;
            this.btnUpdatePLU.Click += new System.EventHandler(this.btnUpdatePLU_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // txtPluFileName
            // 
            this.txtPluFileName.BackColor = System.Drawing.SystemColors.Window;
            this.txtPluFileName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtPluFileName, "txtPluFileName");
            this.txtPluFileName.Format = null;
            this.txtPluFileName.isAllowNegative = false;
            this.txtPluFileName.isAllowSpecialChar = false;
            this.txtPluFileName.isNumbersOnly = false;
            this.txtPluFileName.isNumeric = false;
            this.txtPluFileName.isTouchable = false;
            this.txtPluFileName.Name = "txtPluFileName";
            this.txtPluFileName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // txtPLUFormat
            // 
            resources.ApplyResources(this.txtPLUFormat, "txtPLUFormat");
            this.txtPLUFormat.Name = "txtPLUFormat";
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // lstFields
            // 
            this.lstFields.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lstFields, "lstFields");
            this.lstFields.FormattingEnabled = true;
            this.lstFields.Items.AddRange(new object[] {
            resources.GetString("lstFields.Items"),
            resources.GetString("lstFields.Items1"),
            resources.GetString("lstFields.Items2"),
            resources.GetString("lstFields.Items3"),
            resources.GetString("lstFields.Items4"),
            resources.GetString("lstFields.Items5"),
            resources.GetString("lstFields.Items6"),
            resources.GetString("lstFields.Items7")});
            this.lstFields.Name = "lstFields";
            this.lstFields.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstFields_MouseDoubleClick);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            this.label3.RequiredField = false;
            // 
            // txtFolderPath
            // 
            this.txtFolderPath.BackColor = System.Drawing.SystemColors.Window;
            this.txtFolderPath.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtFolderPath, "txtFolderPath");
            this.txtFolderPath.Format = null;
            this.txtFolderPath.isAllowNegative = false;
            this.txtFolderPath.isAllowSpecialChar = false;
            this.txtFolderPath.isNumbersOnly = false;
            this.txtFolderPath.isNumeric = false;
            this.txtFolderPath.isTouchable = false;
            this.txtFolderPath.Name = "txtFolderPath";
            this.txtFolderPath.ReadOnly = true;
            this.txtFolderPath.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnBrowse.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnBrowse, "btnBrowse");
            this.btnBrowse.ForeColor = System.Drawing.Color.White;
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.TabStop = false;
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.TabStop = false;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // WeighmachinePLUView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtPluFileName);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.atLabel4);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.txtPLUFormat);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.atLabel3);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lstFields);
            this.Controls.Add(this.atLabel2);
            this.Controls.Add(this.txtFolderPath);
            this.Controls.Add(this.btnBrowse);
            this.Name = "WeighmachinePLUView";
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FolderBrowserDialog fldrDlg;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atLabel label3;
        private atACCFramework.UserControls.TextBoxExt txtFolderPath;
        private atACCFramework.UserControls.atButton btnBrowse;
        private atACCFramework.UserControls.atLabel atLabel2;
        private System.Windows.Forms.ListBox lstFields;
        private System.Windows.Forms.TextBox txtPLUFormat;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atButton btnUpdatePLU;
        private atACCFramework.UserControls.TextBoxExt txtPluFileName;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.Button btnClose;
    }
}