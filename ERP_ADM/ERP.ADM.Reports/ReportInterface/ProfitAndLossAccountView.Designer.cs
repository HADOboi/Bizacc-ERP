namespace atACC.ADM.Reports
{
    partial class ProfitAndLossAccountView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProfitAndLossAccountView));
            this.reportCriteria = new atACCFramework.UserControls.ucReportCriteria();
            this.btnCalculate = new atACCFramework.UserControls.atButton();
            this.txtClosing = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.txtOpening = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.radDetail = new atACCFramework.UserControls.atRadioButton();
            this.radSummary = new atACCFramework.UserControls.atRadioButton();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.lblReportFormats = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.chkIgnoreZeroStock = new atACCFramework.UserControls.atCheckBox();
            this.chkAnalysisWise = new atACCFramework.UserControls.atCheckBox();
            this.pnlSearchList = new atACCFramework.UserControls.atPanel();
            this.btnSeperator5 = new System.Windows.Forms.Button();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atFlowLayoutPanel();
            this.grpOpeningStock = new atACCFramework.UserControls.atGroupBox();
            this.grpBranchwise = new atACCFramework.UserControls.atGroupBox();
            this.grpAnalysiswise = new atACCFramework.UserControls.atGroupBox();
            this.cmbAnalysisValue = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbAnalysisType = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.chkIgnoreStockTransfer = new atACCFramework.UserControls.atCheckBox();
            this.chkAutoCalculateStock = new atACCFramework.UserControls.atCheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchList.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpOpeningStock.SuspendLayout();
            this.grpBranchwise.SuspendLayout();
            this.grpAnalysiswise.SuspendLayout();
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
            // reportCriteria
            // 
            this.reportCriteria.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.reportCriteria, "reportCriteria");
            this.reportCriteria.FromDate = new System.DateTime(2019, 2, 18, 11, 27, 10, 0);
            this.reportCriteria.Name = "reportCriteria";
            this.reportCriteria.ToDate = new System.DateTime(2019, 2, 18, 11, 27, 10, 997);
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCalculate, "btnCalculate");
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // txtClosing
            // 
            this.txtClosing.BackColor = System.Drawing.SystemColors.Window;
            this.txtClosing.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtClosing, "txtClosing");
            this.txtClosing.Format = null;
            this.txtClosing.isAllowNegative = false;
            this.txtClosing.isAllowSpecialChar = false;
            this.txtClosing.isNumbersOnly = false;
            this.txtClosing.isNumeric = true;
            this.txtClosing.isReverseSign = false;
            this.txtClosing.isTouchable = false;
            this.txtClosing.Name = "txtClosing";
            this.txtClosing.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // txtOpening
            // 
            this.txtOpening.BackColor = System.Drawing.SystemColors.Window;
            this.txtOpening.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtOpening, "txtOpening");
            this.txtOpening.Format = null;
            this.txtOpening.isAllowNegative = false;
            this.txtOpening.isAllowSpecialChar = false;
            this.txtOpening.isNumbersOnly = false;
            this.txtOpening.isNumeric = true;
            this.txtOpening.isReverseSign = false;
            this.txtOpening.isTouchable = false;
            this.txtOpening.Name = "txtOpening";
            this.txtOpening.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // radDetail
            // 
            resources.ApplyResources(this.radDetail, "radDetail");
            this.radDetail.Name = "radDetail";
            this.radDetail.TabStop = true;
            this.radDetail.UseVisualStyleBackColor = true;
            // 
            // radSummary
            // 
            resources.ApplyResources(this.radSummary, "radSummary");
            this.radSummary.Checked = true;
            this.radSummary.Name = "radSummary";
            this.radSummary.TabStop = true;
            this.radSummary.UseVisualStyleBackColor = true;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // lblReportFormats
            // 
            resources.ApplyResources(this.lblReportFormats, "lblReportFormats");
            this.lblReportFormats.Editable = false;
            this.lblReportFormats.Edited = false;
            this.lblReportFormats.Name = "lblReportFormats";
            this.lblReportFormats.RequiredField = false;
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
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.chkAutoCalculateStock);
            this.pnlOptionalBar.Controls.Add(this.chkIgnoreStockTransfer);
            this.pnlOptionalBar.Controls.Add(this.chkIgnoreZeroStock);
            this.pnlOptionalBar.Controls.Add(this.chkAnalysisWise);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchList);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // chkIgnoreZeroStock
            // 
            resources.ApplyResources(this.chkIgnoreZeroStock, "chkIgnoreZeroStock");
            this.chkIgnoreZeroStock.Name = "chkIgnoreZeroStock";
            this.chkIgnoreZeroStock.UseVisualStyleBackColor = true;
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
            this.pnlSearchList.Controls.Add(this.btnSeperator5);
            this.pnlSearchList.Controls.Add(this.lblReportFormats);
            this.pnlSearchList.Controls.Add(this.radDetail);
            this.pnlSearchList.Controls.Add(this.radSummary);
            this.pnlSearchList.Controls.Add(this.btnSeperator4);
            resources.ApplyResources(this.pnlSearchList, "pnlSearchList");
            this.pnlSearchList.Name = "pnlSearchList";
            // 
            // btnSeperator5
            // 
            this.btnSeperator5.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator5.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator5, "btnSeperator5");
            this.btnSeperator5.Name = "btnSeperator5";
            this.btnSeperator5.UseVisualStyleBackColor = false;
            // 
            // btnSeperator4
            // 
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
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
            this.pnlMain.Controls.Add(this.grpOpeningStock);
            this.pnlMain.Controls.Add(this.grpBranchwise);
            this.pnlMain.Controls.Add(this.grpAnalysiswise);
            this.pnlMain.Controls.Add(this.reportCriteria);
            this.pnlMain.Name = "pnlMain";
            // 
            // grpOpeningStock
            // 
            this.grpOpeningStock.BackColor = System.Drawing.Color.Transparent;
            this.grpOpeningStock.Controls.Add(this.btnCalculate);
            this.grpOpeningStock.Controls.Add(this.txtClosing);
            this.grpOpeningStock.Controls.Add(this.atLabel1);
            this.grpOpeningStock.Controls.Add(this.atLabel2);
            this.grpOpeningStock.Controls.Add(this.txtOpening);
            resources.ApplyResources(this.grpOpeningStock, "grpOpeningStock");
            this.grpOpeningStock.Name = "grpOpeningStock";
            this.grpOpeningStock.TabStop = false;
            // 
            // grpBranchwise
            // 
            this.grpBranchwise.BackColor = System.Drawing.Color.Transparent;
            this.grpBranchwise.Controls.Add(this.cmbBranch);
            this.grpBranchwise.Controls.Add(this.label3);
            resources.ApplyResources(this.grpBranchwise, "grpBranchwise");
            this.grpBranchwise.Name = "grpBranchwise";
            this.grpBranchwise.TabStop = false;
            // 
            // grpAnalysiswise
            // 
            this.grpAnalysiswise.BackColor = System.Drawing.Color.Transparent;
            this.grpAnalysiswise.Controls.Add(this.cmbAnalysisValue);
            this.grpAnalysiswise.Controls.Add(this.cmbAnalysisType);
            this.grpAnalysiswise.Controls.Add(this.atLabel3);
            this.grpAnalysiswise.Controls.Add(this.atLabel4);
            resources.ApplyResources(this.grpAnalysiswise, "grpAnalysiswise");
            this.grpAnalysiswise.Name = "grpAnalysiswise";
            this.grpAnalysiswise.TabStop = false;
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
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Editable = false;
            this.atLabel3.Edited = false;
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.atLabel4.Editable = false;
            this.atLabel4.Edited = false;
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // chkIgnoreStockTransfer
            // 
            resources.ApplyResources(this.chkIgnoreStockTransfer, "chkIgnoreStockTransfer");
            this.chkIgnoreStockTransfer.Name = "chkIgnoreStockTransfer";
            this.chkIgnoreStockTransfer.UseVisualStyleBackColor = true;
            // 
            // chkAutoCalculateStock
            // 
            resources.ApplyResources(this.chkAutoCalculateStock, "chkAutoCalculateStock");
            this.chkAutoCalculateStock.Name = "chkAutoCalculateStock";
            this.chkAutoCalculateStock.UseVisualStyleBackColor = true;
            this.chkAutoCalculateStock.CheckedChanged += new System.EventHandler(this.chkAutoCalculateStock_CheckedChanged);
            // 
            // ProfitAndLossAccountView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "ProfitAndLossAccountView";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.ProfitAndLossAccountView_atPreviewClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.ProfitAndLossAccountView_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.ProfitAndLossAccountView_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.ProfitAndLossAccountView_atHyperLinkClick);
            this.Load += new System.EventHandler(this.ProfitAndLossAccountView_Load);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlSearchList.ResumeLayout(false);
            this.pnlSearchList.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpOpeningStock.ResumeLayout(false);
            this.grpOpeningStock.PerformLayout();
            this.grpBranchwise.ResumeLayout(false);
            this.grpBranchwise.PerformLayout();
            this.grpAnalysiswise.ResumeLayout(false);
            this.grpAnalysiswise.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.ucReportCriteria reportCriteria;
        private atACCFramework.UserControls.atButton btnCalculate;
        private atACCFramework.UserControls.TextBoxExt txtClosing;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.TextBoxExt txtOpening;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atRadioButton radDetail;
        private atACCFramework.UserControls.atRadioButton radSummary;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atLabel lblReportFormats;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchList;
        private System.Windows.Forms.Button btnSeperator4;
		private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
		private System.Windows.Forms.Label label3;
        private atACCFramework.UserControls.atFlowLayoutPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpOpeningStock;
        private atACCFramework.UserControls.atGroupBox grpBranchwise;
        private atACCFramework.UserControls.atGroupBox grpAnalysiswise;
        private atACCFramework.UserControls.ComboBoxExt cmbAnalysisValue;
        private atACCFramework.UserControls.ComboBoxExt cmbAnalysisType;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atCheckBox chkAnalysisWise;
        private System.Windows.Forms.Button btnSeperator5;
        private atACCFramework.UserControls.atCheckBox chkIgnoreZeroStock;
        private atACCFramework.UserControls.atCheckBox chkIgnoreStockTransfer;
        private atACCFramework.UserControls.atCheckBox chkAutoCalculateStock;
    }
}