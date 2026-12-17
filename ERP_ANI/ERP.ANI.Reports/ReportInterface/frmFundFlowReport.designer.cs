namespace atACC.ANI.Reports
{
    partial class frmFundFlowReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFundFlowReport));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.grpAnalysisWise = new atACCFramework.UserControls.atGroupBox();
            this.lblAnalysisValue = new atACCFramework.UserControls.atLabel();
            this.cmbAnalysisValue = new atACCFramework.UserControls.ComboBoxExt();
            this.lblAnalysisType = new atACCFramework.UserControls.atLabel();
            this.cmbAnalysisType = new atACCFramework.UserControls.ComboBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.grpOpeningBalance = new atACCFramework.UserControls.atGroupBox();
            this.txtManualOB = new atACCFramework.UserControls.TextBoxExt();
            this.cmbCrDr = new atACCFramework.UserControls.ComboBoxExt();
            this.ChkManualOB = new atACCFramework.UserControls.atCheckBox();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.rbtConsolidated = new atACCFramework.UserControls.atRadioButton();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.rbtSummarised = new atACCFramework.UserControls.atRadioButton();
            this.button4 = new System.Windows.Forms.Button();
            this.pnlOptionalBar2 = new System.Windows.Forms.FlowLayoutPanel();
            this.chkAnalysisWise = new atACCFramework.UserControls.atCheckBox();
            this.button3 = new System.Windows.Forms.Button();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.cmbFormats = new atACCFramework.UserControls.ComboBoxExt();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.FlowLayoutPanel();
            this.grpMain = new atACCFramework.UserControls.atGroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.grpAnalysisWise.SuspendLayout();
            this.grpOpeningBalance.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.atPanel1.SuspendLayout();
            this.pnlOptionalBar2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpMain.SuspendLayout();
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
            // grpAnalysisWise
            // 
            this.grpAnalysisWise.BackColor = System.Drawing.Color.Transparent;
            this.grpAnalysisWise.Controls.Add(this.lblAnalysisValue);
            this.grpAnalysisWise.Controls.Add(this.cmbAnalysisValue);
            this.grpAnalysisWise.Controls.Add(this.lblAnalysisType);
            this.grpAnalysisWise.Controls.Add(this.cmbAnalysisType);
            resources.ApplyResources(this.grpAnalysisWise, "grpAnalysisWise");
            this.grpAnalysisWise.Name = "grpAnalysisWise";
            this.grpAnalysisWise.TabStop = false;
            // 
            // lblAnalysisValue
            // 
            resources.ApplyResources(this.lblAnalysisValue, "lblAnalysisValue");
            this.lblAnalysisValue.Editable = false;
            this.lblAnalysisValue.Edited = false;
            this.lblAnalysisValue.Name = "lblAnalysisValue";
            this.lblAnalysisValue.RequiredField = false;
            // 
            // cmbAnalysisValue
            // 
            this.cmbAnalysisValue.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAnalysisValue.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAnalysisValue.DropDownHeight = 300;
            this.cmbAnalysisValue.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbAnalysisValue, "cmbAnalysisValue");
            this.cmbAnalysisValue.FormattingEnabled = true;
            this.cmbAnalysisValue.Name = "cmbAnalysisValue";
            // 
            // lblAnalysisType
            // 
            resources.ApplyResources(this.lblAnalysisType, "lblAnalysisType");
            this.lblAnalysisType.Editable = false;
            this.lblAnalysisType.Edited = false;
            this.lblAnalysisType.Name = "lblAnalysisType";
            this.lblAnalysisType.RequiredField = false;
            // 
            // cmbAnalysisType
            // 
            this.cmbAnalysisType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAnalysisType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAnalysisType.DropDownHeight = 300;
            this.cmbAnalysisType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbAnalysisType, "cmbAnalysisType");
            this.cmbAnalysisType.FormattingEnabled = true;
            this.cmbAnalysisType.Name = "cmbAnalysisType";
            this.cmbAnalysisType.SelectedValueChanged += new System.EventHandler(this.cmbAnalysisType_SelectedValueChanged);
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 0);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 997);
            // 
            // grpOpeningBalance
            // 
            this.grpOpeningBalance.BackColor = System.Drawing.Color.Transparent;
            this.grpOpeningBalance.Controls.Add(this.txtManualOB);
            this.grpOpeningBalance.Controls.Add(this.cmbCrDr);
            this.grpOpeningBalance.Controls.Add(this.ChkManualOB);
            resources.ApplyResources(this.grpOpeningBalance, "grpOpeningBalance");
            this.grpOpeningBalance.Name = "grpOpeningBalance";
            this.grpOpeningBalance.TabStop = false;
            // 
            // txtManualOB
            // 
            this.txtManualOB.BackColor = System.Drawing.SystemColors.Window;
            this.txtManualOB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtManualOB.Format = null;
            this.txtManualOB.isAllowNegative = true;
            this.txtManualOB.isAllowSpecialChar = false;
            this.txtManualOB.isNumbersOnly = false;
            this.txtManualOB.isNumeric = true;
            this.txtManualOB.isReverseSign = false;
            this.txtManualOB.isTouchable = false;
            resources.ApplyResources(this.txtManualOB, "txtManualOB");
            this.txtManualOB.Name = "txtManualOB";
            this.txtManualOB.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtManualOB.Value2 = new decimal(new int[] {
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
            // ChkManualOB
            // 
            resources.ApplyResources(this.ChkManualOB, "ChkManualOB");
            this.ChkManualOB.Name = "ChkManualOB";
            this.ChkManualOB.UseVisualStyleBackColor = true;
            this.ChkManualOB.CheckedChanged += new System.EventHandler(this.ChkManualOB_CheckedChanged);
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
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.atPanel1);
            this.pnlOptionalBar.Controls.Add(this.pnlOptionalBar2);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.rbtConsolidated);
            this.atPanel1.Controls.Add(this.lblReportFormat);
            this.atPanel1.Controls.Add(this.rbtSummarised);
            this.atPanel1.Controls.Add(this.button4);
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.Name = "atPanel1";
            // 
            // rbtConsolidated
            // 
            resources.ApplyResources(this.rbtConsolidated, "rbtConsolidated");
            this.rbtConsolidated.Name = "rbtConsolidated";
            this.rbtConsolidated.UseVisualStyleBackColor = true;
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.lblReportFormat.Editable = false;
            this.lblReportFormat.Edited = false;
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // rbtSummarised
            // 
            resources.ApplyResources(this.rbtSummarised, "rbtSummarised");
            this.rbtSummarised.Checked = true;
            this.rbtSummarised.Name = "rbtSummarised";
            this.rbtSummarised.TabStop = true;
            this.rbtSummarised.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.LightGray;
            this.button4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button4, "button4");
            this.button4.Name = "button4";
            this.button4.UseVisualStyleBackColor = false;
            // 
            // pnlOptionalBar2
            // 
            this.pnlOptionalBar2.Controls.Add(this.chkAnalysisWise);
            this.pnlOptionalBar2.Controls.Add(this.button3);
            this.pnlOptionalBar2.Controls.Add(this.atLabel3);
            this.pnlOptionalBar2.Controls.Add(this.cmbFormats);
            resources.ApplyResources(this.pnlOptionalBar2, "pnlOptionalBar2");
            this.pnlOptionalBar2.Name = "pnlOptionalBar2";
            // 
            // chkAnalysisWise
            // 
            resources.ApplyResources(this.chkAnalysisWise, "chkAnalysisWise");
            this.chkAnalysisWise.Name = "chkAnalysisWise";
            this.chkAnalysisWise.UseVisualStyleBackColor = true;
            this.chkAnalysisWise.CheckedChanged += new System.EventHandler(this.chkAnalysisWise_CheckedChanged);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.LightGray;
            this.button3.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button3, "button3");
            this.button3.Name = "button3";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Editable = false;
            this.atLabel3.Edited = false;
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // cmbFormats
            // 
            resources.ApplyResources(this.cmbFormats, "cmbFormats");
            this.cmbFormats.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFormats.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFormats.DropDownHeight = 300;
            this.cmbFormats.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFormats.FormattingEnabled = true;
            this.cmbFormats.Name = "cmbFormats";
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Controls.Add(this.grpMain);
            this.pnlMain.Controls.Add(this.grpOpeningBalance);
            this.pnlMain.Controls.Add(this.grpAnalysisWise);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Name = "pnlMain";
            // 
            // grpMain
            // 
            this.grpMain.BackColor = System.Drawing.Color.Transparent;
            this.grpMain.Controls.Add(this.cmbBranchName);
            this.grpMain.Controls.Add(this.lblBranchName);
            resources.ApplyResources(this.grpMain, "grpMain");
            this.grpMain.Name = "grpMain";
            this.grpMain.TabStop = false;
            // 
            // frmFundFlowReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmFundFlowReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmFundFlowReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmFundFlowReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmFundFlowReport_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmFundFlowReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmFundFlowReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.grpAnalysisWise.ResumeLayout(false);
            this.grpAnalysisWise.PerformLayout();
            this.grpOpeningBalance.ResumeLayout(false);
            this.grpOpeningBalance.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            this.pnlOptionalBar2.ResumeLayout(false);
            this.pnlOptionalBar2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.ComboBoxExt cmbCrDr;
        private atACCFramework.UserControls.TextBoxExt txtManualOB;
        private atACCFramework.UserControls.atCheckBox ChkManualOB;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.atGroupBox grpOpeningBalance;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atGroupBox grpAnalysisWise;
        private atACCFramework.UserControls.atLabel lblAnalysisValue;
        private atACCFramework.UserControls.ComboBoxExt cmbAnalysisValue;
        private atACCFramework.UserControls.atLabel lblAnalysisType;
        private atACCFramework.UserControls.ComboBoxExt cmbAnalysisType;
        private atACCFramework.UserControls.atCheckBox chkAnalysisWise;
        private System.Windows.Forms.FlowLayoutPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpMain;
        private System.Windows.Forms.FlowLayoutPanel pnlOptionalBar2;
        private atACCFramework.UserControls.ComboBoxExt cmbFormats;
        private atACCFramework.UserControls.atLabel atLabel3;
        private System.Windows.Forms.Button button3;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atRadioButton rbtConsolidated;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private atACCFramework.UserControls.atRadioButton rbtSummarised;
        private System.Windows.Forms.Button button4;
    }
}