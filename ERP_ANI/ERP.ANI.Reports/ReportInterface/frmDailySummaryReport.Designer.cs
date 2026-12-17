namespace atACC.ANI.Reports
{
    partial class frmDailySummaryReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDailySummaryReport));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.rbtFormat1 = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.rbtFormat2 = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.grpManualOB = new atACCFramework.UserControls.atGroupBox();
            this.chkManualCashOB = new atACCFramework.UserControls.atCheckBox();
            this.txtOpeningBalance = new atACCFramework.UserControls.TextBoxExt();
            this.cmbCrDr = new atACCFramework.UserControls.ComboBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.grpBranch = new atACCFramework.UserControls.atGroupBox();
            this.lblLoginUser = new atACCFramework.UserControls.atLabel();
            this.cmbLoginUser = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
            this.grpManualOB.SuspendLayout();
            this.grpBranch.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHeading);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.pnlOptionalBar);
            this.pnlMain.Controls.Add(this.grpManualOB);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Controls.Add(this.grpBranch);
            this.pnlMain.Name = "pnlMain";
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.lblReportFormat);
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator1);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.lblReportFormat.Editable = false;
            this.lblReportFormat.Edited = false;
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // pnlFormatslist
            // 
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.rbtFormat1);
            this.pnlFormatslist.Controls.Add(this.btnSeperator2);
            this.pnlFormatslist.Controls.Add(this.rbtFormat2);
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // rbtFormat1
            // 
            resources.ApplyResources(this.rbtFormat1, "rbtFormat1");
            this.rbtFormat1.Checked = true;
            this.rbtFormat1.Name = "rbtFormat1";
            this.rbtFormat1.TabStop = true;
            this.rbtFormat1.UseVisualStyleBackColor = true;
            this.rbtFormat1.CheckedChanged += new System.EventHandler(this.rbtFormat_CheckedChanged);
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // rbtFormat2
            // 
            resources.ApplyResources(this.rbtFormat2, "rbtFormat2");
            this.rbtFormat2.Name = "rbtFormat2";
            this.rbtFormat2.UseVisualStyleBackColor = true;
            this.rbtFormat2.CheckedChanged += new System.EventHandler(this.rbtFormat_CheckedChanged);
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // btnSeperator1
            // 
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // grpManualOB
            // 
            this.grpManualOB.BackColor = System.Drawing.Color.Transparent;
            this.grpManualOB.Controls.Add(this.chkManualCashOB);
            this.grpManualOB.Controls.Add(this.txtOpeningBalance);
            this.grpManualOB.Controls.Add(this.cmbCrDr);
            resources.ApplyResources(this.grpManualOB, "grpManualOB");
            this.grpManualOB.Name = "grpManualOB";
            this.grpManualOB.TabStop = false;
            // 
            // chkManualCashOB
            // 
            resources.ApplyResources(this.chkManualCashOB, "chkManualCashOB");
            this.chkManualCashOB.Name = "chkManualCashOB";
            this.chkManualCashOB.UseVisualStyleBackColor = true;
            this.chkManualCashOB.CheckedChanged += new System.EventHandler(this.chkManualCashOB_CheckedChanged);
            // 
            // txtOpeningBalance
            // 
            this.txtOpeningBalance.BackColor = System.Drawing.SystemColors.Window;
            this.txtOpeningBalance.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtOpeningBalance.Format = null;
            this.txtOpeningBalance.isAllowNegative = false;
            this.txtOpeningBalance.isAllowSpecialChar = false;
            this.txtOpeningBalance.isNumbersOnly = false;
            this.txtOpeningBalance.isNumeric = false;
            this.txtOpeningBalance.isTouchable = false;
            resources.ApplyResources(this.txtOpeningBalance, "txtOpeningBalance");
            this.txtOpeningBalance.Name = "txtOpeningBalance";
            this.txtOpeningBalance.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbCrDr
            // 
            resources.ApplyResources(this.cmbCrDr, "cmbCrDr");
            this.cmbCrDr.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCrDr.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCrDr.DropDownHeight = 300;
            this.cmbCrDr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCrDr.FormattingEnabled = true;
            this.cmbCrDr.Name = "cmbCrDr";
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 0);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 997);
            // 
            // grpBranch
            // 
            this.grpBranch.BackColor = System.Drawing.Color.Transparent;
            this.grpBranch.Controls.Add(this.lblLoginUser);
            this.grpBranch.Controls.Add(this.cmbLoginUser);
            this.grpBranch.Controls.Add(this.lblBranchName);
            this.grpBranch.Controls.Add(this.cmbBranchName);
            resources.ApplyResources(this.grpBranch, "grpBranch");
            this.grpBranch.Name = "grpBranch";
            this.grpBranch.TabStop = false;
            // 
            // lblLoginUser
            // 
            resources.ApplyResources(this.lblLoginUser, "lblLoginUser");
            this.lblLoginUser.Editable = false;
            this.lblLoginUser.Edited = false;
            this.lblLoginUser.Name = "lblLoginUser";
            this.lblLoginUser.RequiredField = false;
            // 
            // cmbLoginUser
            // 
            resources.ApplyResources(this.cmbLoginUser, "cmbLoginUser");
            this.cmbLoginUser.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLoginUser.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLoginUser.DropDownHeight = 300;
            this.cmbLoginUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoginUser.FormattingEnabled = true;
            this.cmbLoginUser.Name = "cmbLoginUser";
            // 
            // lblBranchName
            // 
            resources.ApplyResources(this.lblBranchName, "lblBranchName");
            this.lblBranchName.Editable = false;
            this.lblBranchName.Edited = false;
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.RequiredField = false;
            // 
            // cmbBranchName
            // 
            resources.ApplyResources(this.cmbBranchName, "cmbBranchName");
            this.cmbBranchName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranchName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranchName.DropDownHeight = 300;
            this.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranchName.FormattingEnabled = true;
            this.cmbBranchName.Name = "cmbBranchName";
            // 
            // frmDailySummaryReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmDailySummaryReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmDailySummaryReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmDailySummaryReport_atDesignClick);
            this.Load += new System.EventHandler(this.frmDailySummaryReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.grpManualOB.ResumeLayout(false);
            this.grpManualOB.PerformLayout();
            this.grpBranch.ResumeLayout(false);
            this.grpBranch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpBranch;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atLabel lblLoginUser;
        private atACCFramework.UserControls.ComboBoxExt cmbLoginUser;
        private atACCFramework.UserControls.atCheckBox chkManualCashOB;
        private atACCFramework.UserControls.TextBoxExt txtOpeningBalance;
        private atACCFramework.UserControls.ComboBoxExt cmbCrDr;
        private atACCFramework.UserControls.atGroupBox grpManualOB;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private atACCFramework.UserControls.atRadioButton rbtFormat1;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atRadioButton rbtFormat2;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnSeperator1;
    }
}