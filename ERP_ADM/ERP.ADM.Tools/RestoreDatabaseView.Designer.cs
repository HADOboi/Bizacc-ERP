namespace atACC.ADM.Tools
{
    partial class RestoreDatabaseView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RestoreDatabaseView));
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.lblPercentage = new atACCFramework.UserControls.atLabel();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.pbar = new System.Windows.Forms.ProgressBar();
            this.label1 = new atACCFramework.UserControls.atLabel();
            this.btnBrowse = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.txtFilename = new atACCFramework.UserControls.TextBoxExt();
            this.lblCompany = new atACCFramework.UserControls.atLabel();
            this.opnFileDlg = new System.Windows.Forms.OpenFileDialog();
            this.errprvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errprvdr)).BeginInit();
            this.SuspendLayout();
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
            // lblPercentage
            // 
            resources.ApplyResources(this.lblPercentage, "lblPercentage");
            this.lblPercentage.Editable = false;
            this.lblPercentage.Edited = false;
            this.lblPercentage.Name = "lblPercentage";
            this.lblPercentage.RequiredField = false;
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.Editable = false;
            this.lblStatus.Edited = false;
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // pbar
            // 
            resources.ApplyResources(this.pbar, "pbar");
            this.pbar.Name = "pbar";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Editable = false;
            this.label1.Edited = false;
            this.label1.Name = "label1";
            this.label1.RequiredField = false;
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
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // txtFilename
            // 
            this.txtFilename.BackColor = System.Drawing.SystemColors.Window;
            this.txtFilename.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtFilename, "txtFilename");
            this.txtFilename.Format = null;
            this.txtFilename.isAllowNegative = false;
            this.txtFilename.isAllowSpecialChar = false;
            this.txtFilename.isNumbersOnly = false;
            this.txtFilename.isNumeric = false;
            this.txtFilename.isTouchable = false;
            this.txtFilename.Name = "txtFilename";
            this.txtFilename.ReadOnly = true;
            this.txtFilename.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblCompany
            // 
            resources.ApplyResources(this.lblCompany, "lblCompany");
            this.lblCompany.Editable = false;
            this.lblCompany.Edited = false;
            this.lblCompany.Name = "lblCompany";
            this.lblCompany.RequiredField = false;
            // 
            // opnFileDlg
            // 
            this.opnFileDlg.FileName = "openFileDialog1";
            // 
            // errprvdr
            // 
            this.errprvdr.ContainerControl = this;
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
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Editable = false;
            this.atLabel5.Edited = false;
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // timer
            // 
            this.timer.Interval = 1000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // RestoreDatabaseView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.atLabel5);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblPercentage);
            this.Controls.Add(this.pbar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.txtFilename);
            this.Controls.Add(this.lblCompany);
            this.MaximizeBox = false;
            this.Name = "RestoreDatabaseView";
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errprvdr)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atLabel lblPercentage;
        private atACCFramework.UserControls.atLabel lblStatus;
        private System.Windows.Forms.ProgressBar pbar;
        private atACCFramework.UserControls.atLabel label1;
        private atACCFramework.UserControls.atButton btnBrowse;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.TextBoxExt txtFilename;
        private atACCFramework.UserControls.atLabel lblCompany;
        private System.Windows.Forms.OpenFileDialog opnFileDlg;
        private System.Windows.Forms.ErrorProvider errprvdr;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel atLabel5;
        private System.Windows.Forms.Timer timer;
    }
}