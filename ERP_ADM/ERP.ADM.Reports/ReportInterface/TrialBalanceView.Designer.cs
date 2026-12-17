namespace atACC.ADM.Reports
{
    partial class TrialBalanceView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TrialBalanceView));
            this.chkExcludeZeroLedger = new atACCFramework.UserControls.atCheckBox();
            this.chkExcludeZeroGroup = new atACCFramework.UserControls.atCheckBox();
            this.chkLevels = new atACCFramework.UserControls.atCheckBox();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranch = new System.Windows.Forms.Label();
            this.radDetails = new atACCFramework.UserControls.atRadioButton();
            this.radSummary = new atACCFramework.UserControls.atRadioButton();
            this.dtAsondate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblAsOn = new System.Windows.Forms.Label();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.grpAnalysisWise = new atACCFramework.UserControls.atGroupBox();
            this.cmbAnalysisValue = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbAnalysisType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblAnalysisValue = new atACCFramework.UserControls.atLabel();
            this.lblAnalysisType = new atACCFramework.UserControls.atLabel();
            this.cmbLevels = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.lblDateType = new atACCFramework.UserControls.atLabel();
            this.radPeriod = new atACCFramework.UserControls.atRadioButton();
            this.radAsOnDate = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.chkAnalysisWise = new atACCFramework.UserControls.atCheckBox();
            this.pnlSearchList = new atACCFramework.UserControls.atPanel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblReportFormats = new atACCFramework.UserControls.atLabel();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atFlowLayoutPanel();
            this.grpCommon = new atACCFramework.UserControls.atGroupBox();
            this.grpLevelwise = new atACCFramework.UserControls.atGroupBox();
            this.lblLevelName = new atACCFramework.UserControls.atLabel();
            this.reportCriteria = new atACCFramework.UserControls.ucReportCriteria();
            this.grpAsonDate = new atACCFramework.UserControls.atGroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.grpAnalysisWise.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.atPanel1.SuspendLayout();
            this.pnlSearchList.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpCommon.SuspendLayout();
            this.grpLevelwise.SuspendLayout();
            this.grpAsonDate.SuspendLayout();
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
            // chkExcludeZeroLedger
            // 
            resources.ApplyResources(this.chkExcludeZeroLedger, "chkExcludeZeroLedger");
            this.chkExcludeZeroLedger.Checked = true;
            this.chkExcludeZeroLedger.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkExcludeZeroLedger.Name = "chkExcludeZeroLedger";
            this.chkExcludeZeroLedger.UseVisualStyleBackColor = true;
            // 
            // chkExcludeZeroGroup
            // 
            resources.ApplyResources(this.chkExcludeZeroGroup, "chkExcludeZeroGroup");
            this.chkExcludeZeroGroup.Name = "chkExcludeZeroGroup";
            this.chkExcludeZeroGroup.UseVisualStyleBackColor = true;
            // 
            // chkLevels
            // 
            resources.ApplyResources(this.chkLevels, "chkLevels");
            this.chkLevels.Name = "chkLevels";
            this.chkLevels.UseVisualStyleBackColor = true;
            this.chkLevels.CheckedChanged += new System.EventHandler(this.chkLevels_CheckedChanged);
            // 
            // cmbBranch
            // 
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Name = "cmbBranch";
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.lblBranch.Name = "lblBranch";
            // 
            // radDetails
            // 
            resources.ApplyResources(this.radDetails, "radDetails");
            this.radDetails.Name = "radDetails";
            this.radDetails.UseVisualStyleBackColor = true;
            this.radDetails.Click += new System.EventHandler(this.radDetails_Click);
            // 
            // radSummary
            // 
            resources.ApplyResources(this.radSummary, "radSummary");
            this.radSummary.Checked = true;
            this.radSummary.Name = "radSummary";
            this.radSummary.TabStop = true;
            this.radSummary.UseVisualStyleBackColor = true;
            this.radSummary.Click += new System.EventHandler(this.radDetails_Click);
            // 
            // dtAsondate
            // 
            resources.ApplyResources(this.dtAsondate, "dtAsondate");
            this.dtAsondate.BackColor = System.Drawing.Color.Transparent;
            this.dtAsondate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtAsondate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtAsondate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtAsondate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtAsondate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtAsondate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtAsondate.Checked = true;
            this.dtAsondate.DisbaleDateTimeFormat = false;
            this.dtAsondate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtAsondate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtAsondate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtAsondate.Name = "dtAsondate";
            this.dtAsondate.Value = new System.DateTime(2020, 3, 19, 15, 28, 5, 366);
            // 
            // lblAsOn
            // 
            resources.ApplyResources(this.lblAsOn, "lblAsOn");
            this.lblAsOn.Name = "lblAsOn";
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // grpAnalysisWise
            // 
            this.grpAnalysisWise.BackColor = System.Drawing.Color.Transparent;
            this.grpAnalysisWise.Controls.Add(this.cmbAnalysisValue);
            this.grpAnalysisWise.Controls.Add(this.cmbAnalysisType);
            this.grpAnalysisWise.Controls.Add(this.lblAnalysisValue);
            this.grpAnalysisWise.Controls.Add(this.lblAnalysisType);
            resources.ApplyResources(this.grpAnalysisWise, "grpAnalysisWise");
            this.grpAnalysisWise.Name = "grpAnalysisWise";
            this.grpAnalysisWise.TabStop = false;
            // 
            // cmbAnalysisValue
            // 
            resources.ApplyResources(this.cmbAnalysisValue, "cmbAnalysisValue");
            this.cmbAnalysisValue.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAnalysisValue.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAnalysisValue.DropDownHeight = 300;
            this.cmbAnalysisValue.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAnalysisValue.FormattingEnabled = true;
            this.cmbAnalysisValue.Name = "cmbAnalysisValue";
            // 
            // cmbAnalysisType
            // 
            resources.ApplyResources(this.cmbAnalysisType, "cmbAnalysisType");
            this.cmbAnalysisType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAnalysisType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAnalysisType.DropDownHeight = 300;
            this.cmbAnalysisType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAnalysisType.FormattingEnabled = true;
            this.cmbAnalysisType.Name = "cmbAnalysisType";
            this.cmbAnalysisType.SelectedValueChanged += new System.EventHandler(this.cmbAnalysisType_SelectedValueChanged);
            // 
            // lblAnalysisValue
            // 
            resources.ApplyResources(this.lblAnalysisValue, "lblAnalysisValue");
            this.lblAnalysisValue.Name = "lblAnalysisValue";
            this.lblAnalysisValue.RequiredField = false;
            // 
            // lblAnalysisType
            // 
            resources.ApplyResources(this.lblAnalysisType, "lblAnalysisType");
            this.lblAnalysisType.Name = "lblAnalysisType";
            this.lblAnalysisType.RequiredField = false;
            // 
            // cmbLevels
            // 
            this.cmbLevels.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLevels.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLevels.DropDownHeight = 300;
            this.cmbLevels.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbLevels, "cmbLevels");
            this.cmbLevels.FormattingEnabled = true;
            this.cmbLevels.Name = "cmbLevels";
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.atPanel1);
            this.pnlOptionalBar.Controls.Add(this.chkAnalysisWise);
            this.pnlOptionalBar.Controls.Add(this.chkLevels);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchList);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.chkExcludeZeroGroup);
            this.pnlOptionalBar.Controls.Add(this.chkExcludeZeroLedger);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.btnSeperator4);
            this.atPanel1.Controls.Add(this.lblDateType);
            this.atPanel1.Controls.Add(this.radPeriod);
            this.atPanel1.Controls.Add(this.radAsOnDate);
            this.atPanel1.Controls.Add(this.btnSeperator3);
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.Name = "atPanel1";
            // 
            // btnSeperator4
            // 
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // lblDateType
            // 
            resources.ApplyResources(this.lblDateType, "lblDateType");
            this.lblDateType.Name = "lblDateType";
            this.lblDateType.RequiredField = false;
            // 
            // radPeriod
            // 
            resources.ApplyResources(this.radPeriod, "radPeriod");
            this.radPeriod.Name = "radPeriod";
            this.radPeriod.UseVisualStyleBackColor = true;
            this.radPeriod.CheckedChanged += new System.EventHandler(this.radPeriod_CheckedChanged);
            // 
            // radAsOnDate
            // 
            resources.ApplyResources(this.radAsOnDate, "radAsOnDate");
            this.radAsOnDate.Checked = true;
            this.radAsOnDate.Name = "radAsOnDate";
            this.radAsOnDate.TabStop = true;
            this.radAsOnDate.UseVisualStyleBackColor = true;
            this.radAsOnDate.CheckedChanged += new System.EventHandler(this.radAsOnDate_CheckedChanged);
            // 
            // btnSeperator3
            // 
            this.btnSeperator3.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator3.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator3, "btnSeperator3");
            this.btnSeperator3.Name = "btnSeperator3";
            this.btnSeperator3.UseVisualStyleBackColor = false;
            // 
            // chkAnalysisWise
            // 
            resources.ApplyResources(this.chkAnalysisWise, "chkAnalysisWise");
            this.chkAnalysisWise.Name = "chkAnalysisWise";
            this.chkAnalysisWise.UseVisualStyleBackColor = true;
            this.chkAnalysisWise.CheckedChanged += new System.EventHandler(this.chkAnalysisWise_CheckedChanged);
            // 
            // pnlSearchList
            // 
            this.pnlSearchList.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchList.Controls.Add(this.btnSeperator2);
            this.pnlSearchList.Controls.Add(this.lblReportFormats);
            this.pnlSearchList.Controls.Add(this.radDetails);
            this.pnlSearchList.Controls.Add(this.radSummary);
            this.pnlSearchList.Controls.Add(this.btnSeperator1);
            resources.ApplyResources(this.pnlSearchList, "pnlSearchList");
            this.pnlSearchList.Name = "pnlSearchList";
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // lblReportFormats
            // 
            resources.ApplyResources(this.lblReportFormats, "lblReportFormats");
            this.lblReportFormats.Name = "lblReportFormats";
            this.lblReportFormats.RequiredField = false;
            // 
            // btnSeperator1
            // 
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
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
            this.pnlMain.Controls.Add(this.grpCommon);
            this.pnlMain.Controls.Add(this.grpLevelwise);
            this.pnlMain.Controls.Add(this.grpAnalysisWise);
            this.pnlMain.Controls.Add(this.reportCriteria);
            this.pnlMain.Controls.Add(this.grpAsonDate);
            this.pnlMain.Name = "pnlMain";
            // 
            // grpCommon
            // 
            this.grpCommon.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon.Controls.Add(this.cmbBranch);
            this.grpCommon.Controls.Add(this.lblBranch);
            resources.ApplyResources(this.grpCommon, "grpCommon");
            this.grpCommon.Name = "grpCommon";
            this.grpCommon.TabStop = false;
            // 
            // grpLevelwise
            // 
            this.grpLevelwise.BackColor = System.Drawing.Color.Transparent;
            this.grpLevelwise.Controls.Add(this.lblLevelName);
            this.grpLevelwise.Controls.Add(this.cmbLevels);
            resources.ApplyResources(this.grpLevelwise, "grpLevelwise");
            this.grpLevelwise.Name = "grpLevelwise";
            this.grpLevelwise.TabStop = false;
            // 
            // lblLevelName
            // 
            resources.ApplyResources(this.lblLevelName, "lblLevelName");
            this.lblLevelName.Name = "lblLevelName";
            this.lblLevelName.RequiredField = false;
            // 
            // reportCriteria
            // 
            this.reportCriteria.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.reportCriteria, "reportCriteria");
            this.reportCriteria.FromDate = new System.DateTime(2019, 2, 18, 11, 27, 10, 821);
            this.reportCriteria.Name = "reportCriteria";
            this.reportCriteria.ToDate = new System.DateTime(2019, 2, 18, 11, 27, 10, 821);
            // 
            // grpAsonDate
            // 
            this.grpAsonDate.BackColor = System.Drawing.Color.Transparent;
            this.grpAsonDate.Controls.Add(this.lblAsOn);
            this.grpAsonDate.Controls.Add(this.dtAsondate);
            resources.ApplyResources(this.grpAsonDate, "grpAsonDate");
            this.grpAsonDate.Name = "grpAsonDate";
            this.grpAsonDate.TabStop = false;
            // 
            // TrialBalanceView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "TrialBalanceView";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.TrialBalanceView_atPreviewClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.TrialBalanceView_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.TrialBalanceView_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.TrialBalanceView_atHyperLinkClick);
            this.Load += new System.EventHandler(this.TrialBalanceView_Load);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.grpAnalysisWise.ResumeLayout(false);
            this.grpAnalysisWise.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            this.pnlSearchList.ResumeLayout(false);
            this.pnlSearchList.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.grpLevelwise.ResumeLayout(false);
            this.grpLevelwise.PerformLayout();
            this.grpAsonDate.ResumeLayout(false);
            this.grpAsonDate.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atRadioButton radDetails;
        private atACCFramework.UserControls.atRadioButton radSummary;
        private atACCFramework.UserControls.atDateTimePicker dtAsondate;
        private System.Windows.Forms.Label lblAsOn;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private System.Windows.Forms.Label lblBranch;
        private atACCFramework.UserControls.atCheckBox chkLevels;
        private atACCFramework.UserControls.atCheckBox chkExcludeZeroGroup;
        private atACCFramework.UserControls.atCheckBox chkExcludeZeroLedger;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchList;
        private atACCFramework.UserControls.atLabel lblReportFormats;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.ComboBoxExt cmbLevels;
		private atACCFramework.UserControls.atGroupBox grpAnalysisWise;
		private atACCFramework.UserControls.ComboBoxExt cmbAnalysisValue;
		private atACCFramework.UserControls.ComboBoxExt cmbAnalysisType;
		private atACCFramework.UserControls.atLabel lblAnalysisValue;
		private atACCFramework.UserControls.atLabel lblAnalysisType;
		private atACCFramework.UserControls.atCheckBox chkAnalysisWise;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atFlowLayoutPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpCommon;
        private atACCFramework.UserControls.atGroupBox grpLevelwise;
        private atACCFramework.UserControls.atLabel lblLevelName;
        private atACCFramework.UserControls.atPanel atPanel1;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.atLabel lblDateType;
        private atACCFramework.UserControls.atRadioButton radPeriod;
        private atACCFramework.UserControls.atRadioButton radAsOnDate;
        private System.Windows.Forms.Button btnSeperator3;
        private atACCFramework.UserControls.ucReportCriteria reportCriteria;
        private atACCFramework.UserControls.atGroupBox grpAsonDate;
    }
}