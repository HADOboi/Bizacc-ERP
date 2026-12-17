namespace atACC.ADM.Reports
{
    partial class BalanceSheetView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BalanceSheetView));
            this.radDetails = new atACCFramework.UserControls.atRadioButton();
            this.radSummary = new atACCFramework.UserControls.atRadioButton();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.chkIgnoreZeroStock = new atACCFramework.UserControls.atCheckBox();
            this.chkAnalysisWise = new atACCFramework.UserControls.atCheckBox();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.btnSeperator5 = new System.Windows.Forms.Button();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtasondate = new atACCFramework.UserControls.atDateTimePicker();
            this.txtClosingStock = new atACCFramework.UserControls.TextBoxExt();
            this.btnCalculate = new atACCFramework.UserControls.atButton();
            this.pnlMain = new atACCFramework.UserControls.atFlowLayoutPanel();
            this.grpCommon = new atACCFramework.UserControls.atGroupBox();
            this.grpBranchwise = new atACCFramework.UserControls.atGroupBox();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranch = new System.Windows.Forms.Label();
            this.grpAnalysisWise = new atACCFramework.UserControls.atGroupBox();
            this.cmbAnalysisValue = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbAnalysisType = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.chkIgnoreStockTransfer = new atACCFramework.UserControls.atCheckBox();
            this.chkAutoCalculateStock = new atACCFramework.UserControls.atCheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpCommon.SuspendLayout();
            this.grpBranchwise.SuspendLayout();
            this.grpAnalysisWise.SuspendLayout();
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
            // radDetails
            // 
            resources.ApplyResources(this.radDetails, "radDetails");
            this.radDetails.Name = "radDetails";
            this.radDetails.UseVisualStyleBackColor = true;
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
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.chkAutoCalculateStock);
            this.pnlOptionalBar.Controls.Add(this.chkIgnoreStockTransfer);
            this.pnlOptionalBar.Controls.Add(this.chkIgnoreZeroStock);
            this.pnlOptionalBar.Controls.Add(this.chkAnalysisWise);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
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
            // pnlSearchBylist
            // 
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.btnSeperator5);
            this.pnlSearchBylist.Controls.Add(this.lblSearchBy);
            this.pnlSearchBylist.Controls.Add(this.radSummary);
            this.pnlSearchBylist.Controls.Add(this.radDetails);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // btnSeperator5
            // 
            this.btnSeperator5.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator5.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator5, "btnSeperator5");
            this.btnSeperator5.Name = "btnSeperator5";
            this.btnSeperator5.UseVisualStyleBackColor = false;
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Editable = false;
            this.lblSearchBy.Edited = false;
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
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
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // dtasondate
            // 
            this.dtasondate.BackColor = System.Drawing.Color.Transparent;
            this.dtasondate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtasondate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtasondate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtasondate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtasondate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtasondate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtasondate.Checked = true;
            resources.ApplyResources(this.dtasondate, "dtasondate");
            this.dtasondate.DisableCheckingFinancialPeriod = false;
            this.dtasondate.DisbaleDateTimeFormat = false;
            this.dtasondate.DisbaleShortDateTimeFormat = false;
            this.dtasondate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtasondate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtasondate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtasondate.Name = "dtasondate";
            this.dtasondate.Value = new System.DateTime(2019, 6, 26, 7, 4, 56, 657);
            // 
            // txtClosingStock
            // 
            this.txtClosingStock.BackColor = System.Drawing.SystemColors.Window;
            this.txtClosingStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtClosingStock, "txtClosingStock");
            this.txtClosingStock.Format = null;
            this.txtClosingStock.isAllowNegative = true;
            this.txtClosingStock.isAllowSpecialChar = false;
            this.txtClosingStock.isNumbersOnly = false;
            this.txtClosingStock.isNumeric = true;
            this.txtClosingStock.isReverseSign = false;
            this.txtClosingStock.isTouchable = false;
            this.txtClosingStock.Name = "txtClosingStock";
            this.txtClosingStock.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Controls.Add(this.grpCommon);
            this.pnlMain.Controls.Add(this.grpBranchwise);
            this.pnlMain.Controls.Add(this.grpAnalysisWise);
            this.pnlMain.Name = "pnlMain";
            // 
            // grpCommon
            // 
            this.grpCommon.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon.Controls.Add(this.btnCalculate);
            this.grpCommon.Controls.Add(this.dtasondate);
            this.grpCommon.Controls.Add(this.label2);
            this.grpCommon.Controls.Add(this.txtClosingStock);
            this.grpCommon.Controls.Add(this.label1);
            resources.ApplyResources(this.grpCommon, "grpCommon");
            this.grpCommon.Name = "grpCommon";
            this.grpCommon.TabStop = false;
            // 
            // grpBranchwise
            // 
            this.grpBranchwise.BackColor = System.Drawing.Color.Transparent;
            this.grpBranchwise.Controls.Add(this.cmbBranch);
            this.grpBranchwise.Controls.Add(this.lblBranch);
            resources.ApplyResources(this.grpBranchwise, "grpBranchwise");
            this.grpBranchwise.Name = "grpBranchwise";
            this.grpBranchwise.TabStop = false;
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
            // grpAnalysisWise
            // 
            this.grpAnalysisWise.BackColor = System.Drawing.Color.Transparent;
            this.grpAnalysisWise.Controls.Add(this.cmbAnalysisValue);
            this.grpAnalysisWise.Controls.Add(this.cmbAnalysisType);
            this.grpAnalysisWise.Controls.Add(this.atLabel2);
            this.grpAnalysisWise.Controls.Add(this.atLabel1);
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
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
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
            // BalanceSheetView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "BalanceSheetView";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.BalanceSheetView_atPreviewClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.BalanceSheetView_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.BalanceSheetView_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.BalanceSheetView_atHyperLinkClick);
            this.Load += new System.EventHandler(this.BalanceSheetView_Load);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.grpBranchwise.ResumeLayout(false);
            this.grpBranchwise.PerformLayout();
            this.grpAnalysisWise.ResumeLayout(false);
            this.grpAnalysisWise.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atRadioButton radDetails;
        private atACCFramework.UserControls.atRadioButton radSummary;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atButton btnCalculate;
        private atACCFramework.UserControls.TextBoxExt txtClosingStock;
        private atACCFramework.UserControls.atDateTimePicker dtasondate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private atACCFramework.UserControls.atFlowLayoutPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpAnalysisWise;
        private atACCFramework.UserControls.ComboBoxExt cmbAnalysisValue;
        private atACCFramework.UserControls.ComboBoxExt cmbAnalysisType;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atGroupBox grpBranchwise;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private System.Windows.Forms.Label lblBranch;
        private atACCFramework.UserControls.atGroupBox grpCommon;
        private System.Windows.Forms.Button btnSeperator5;
        private atACCFramework.UserControls.atCheckBox chkAnalysisWise;
        private atACCFramework.UserControls.atCheckBox chkIgnoreZeroStock;
        private atACCFramework.UserControls.atCheckBox chkIgnoreStockTransfer;
        private atACCFramework.UserControls.atCheckBox chkAutoCalculateStock;
    }
}