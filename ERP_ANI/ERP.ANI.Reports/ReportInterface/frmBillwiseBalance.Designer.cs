namespace atACC.ANI.Reports
{
	partial class frmBillwiseBalance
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
			if(disposing && (components != null))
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBillwiseBalance));
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.chkPDC = new atACCFramework.UserControls.atCheckBox();
            this.radGrp = new atACCFramework.UserControls.atRadioButton();
            this.radAll = new atACCFramework.UserControls.atRadioButton();
            this.radLed = new atACCFramework.UserControls.atRadioButton();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpServiceJobCardWise = new atACCFramework.UserControls.atGroupBox();
            this.lblJobCardNo = new atACCFramework.UserControls.atLabel();
            this.cmbJobCardNo = new atACCFramework.UserControls.ComboBoxExt();
            this.grpSalemanOrServiceman = new atACCFramework.UserControls.atGroupBox();
            this.lblSalesman = new atACCFramework.UserControls.atLabel();
            this.cmbSalesman = new atACCFramework.UserControls.ComboBoxExt();
            this.grpBranch = new atACCFramework.UserControls.atGroupBox();
            this.chkBranchUnder = new atACCFramework.UserControls.atCheckBox();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.grpled = new atACCFramework.UserControls.atGroupBox();
            this.cmbLedgerName = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.grpAccGrp = new atACCFramework.UserControls.atGroupBox();
            this.cmbAccGrp = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.ChkOB = new atACCFramework.UserControls.atCheckBox();
            this.chkJobCard = new atACCFramework.UserControls.atCheckBox();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.pnlSalesAndPurchase = new atACCFramework.UserControls.atPanel();
            this.radpi = new atACCFramework.UserControls.atRadioButton();
            this.radsi = new atACCFramework.UserControls.atRadioButton();
            this.radallsiandpi = new atACCFramework.UserControls.atRadioButton();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.button2 = new System.Windows.Forms.Button();
            this.rbtFormat1 = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.rbtFormat2 = new atACCFramework.UserControls.atRadioButton();
            this.chkSalesman = new atACCFramework.UserControls.atCheckBox();
            this.chkVoucherDateOnly = new atACCFramework.UserControls.atCheckBox();
            this.atPanel6 = new atACCFramework.UserControls.atPanel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpServiceJobCardWise.SuspendLayout();
            this.grpSalemanOrServiceman.SuspendLayout();
            this.grpBranch.SuspendLayout();
            this.grpled.SuspendLayout();
            this.grpAccGrp.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSalesAndPurchase.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
            this.atPanel6.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            this.pnlBottom.Controls.Add(this.progressBar);
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.pnlBottom.Controls.SetChildIndex(this.progressBar, 0);
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.atLabel5);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Editable = false;
            this.atLabel5.Edited = false;
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // chkPDC
            // 
            resources.ApplyResources(this.chkPDC, "chkPDC");
            this.chkPDC.Name = "chkPDC";
            this.chkPDC.UseVisualStyleBackColor = true;
            // 
            // radGrp
            // 
            resources.ApplyResources(this.radGrp, "radGrp");
            this.radGrp.Name = "radGrp";
            this.radGrp.UseVisualStyleBackColor = true;
            this.radGrp.CheckedChanged += new System.EventHandler(this.radGrp_CheckedChanged);
            // 
            // radAll
            // 
            resources.ApplyResources(this.radAll, "radAll");
            this.radAll.Name = "radAll";
            this.radAll.UseVisualStyleBackColor = true;
            this.radAll.CheckedChanged += new System.EventHandler(this.radAll_CheckedChanged);
            // 
            // radLed
            // 
            resources.ApplyResources(this.radLed, "radLed");
            this.radLed.Checked = true;
            this.radLed.Name = "radLed";
            this.radLed.TabStop = true;
            this.radLed.UseVisualStyleBackColor = true;
            this.radLed.CheckedChanged += new System.EventHandler(this.radLed_CheckedChanged);
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpServiceJobCardWise);
            this.pnlMain.Controls.Add(this.grpSalemanOrServiceman);
            this.pnlMain.Controls.Add(this.grpBranch);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Controls.Add(this.grpled);
            this.pnlMain.Controls.Add(this.grpAccGrp);
            this.pnlMain.Name = "pnlMain";
            // 
            // grpServiceJobCardWise
            // 
            this.grpServiceJobCardWise.BackColor = System.Drawing.Color.Transparent;
            this.grpServiceJobCardWise.Controls.Add(this.lblJobCardNo);
            this.grpServiceJobCardWise.Controls.Add(this.cmbJobCardNo);
            resources.ApplyResources(this.grpServiceJobCardWise, "grpServiceJobCardWise");
            this.grpServiceJobCardWise.Name = "grpServiceJobCardWise";
            this.grpServiceJobCardWise.TabStop = false;
            // 
            // lblJobCardNo
            // 
            resources.ApplyResources(this.lblJobCardNo, "lblJobCardNo");
            this.lblJobCardNo.Editable = false;
            this.lblJobCardNo.Edited = false;
            this.lblJobCardNo.Name = "lblJobCardNo";
            this.lblJobCardNo.RequiredField = false;
            // 
            // cmbJobCardNo
            // 
            resources.ApplyResources(this.cmbJobCardNo, "cmbJobCardNo");
            this.cmbJobCardNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbJobCardNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbJobCardNo.DropDownHeight = 300;
            this.cmbJobCardNo.FormattingEnabled = true;
            this.cmbJobCardNo.Name = "cmbJobCardNo";
            // 
            // grpSalemanOrServiceman
            // 
            this.grpSalemanOrServiceman.BackColor = System.Drawing.Color.Transparent;
            this.grpSalemanOrServiceman.Controls.Add(this.lblSalesman);
            this.grpSalemanOrServiceman.Controls.Add(this.cmbSalesman);
            resources.ApplyResources(this.grpSalemanOrServiceman, "grpSalemanOrServiceman");
            this.grpSalemanOrServiceman.Name = "grpSalemanOrServiceman";
            this.grpSalemanOrServiceman.TabStop = false;
            // 
            // lblSalesman
            // 
            resources.ApplyResources(this.lblSalesman, "lblSalesman");
            this.lblSalesman.Editable = false;
            this.lblSalesman.Edited = false;
            this.lblSalesman.Name = "lblSalesman";
            this.lblSalesman.RequiredField = false;
            // 
            // cmbSalesman
            // 
            resources.ApplyResources(this.cmbSalesman, "cmbSalesman");
            this.cmbSalesman.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalesman.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalesman.DropDownHeight = 300;
            this.cmbSalesman.FormattingEnabled = true;
            this.cmbSalesman.Name = "cmbSalesman";
            // 
            // grpBranch
            // 
            this.grpBranch.BackColor = System.Drawing.Color.Transparent;
            this.grpBranch.Controls.Add(this.chkBranchUnder);
            this.grpBranch.Controls.Add(this.lblBranchName);
            this.grpBranch.Controls.Add(this.cmbBranchName);
            resources.ApplyResources(this.grpBranch, "grpBranch");
            this.grpBranch.Name = "grpBranch";
            this.grpBranch.TabStop = false;
            // 
            // chkBranchUnder
            // 
            resources.ApplyResources(this.chkBranchUnder, "chkBranchUnder");
            this.chkBranchUnder.Name = "chkBranchUnder";
            this.chkBranchUnder.UseVisualStyleBackColor = true;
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
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 0);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 997);
            // 
            // grpled
            // 
            this.grpled.BackColor = System.Drawing.Color.Transparent;
            this.grpled.Controls.Add(this.cmbLedgerName);
            this.grpled.Controls.Add(this.atLabel2);
            resources.ApplyResources(this.grpled, "grpled");
            this.grpled.Name = "grpled";
            this.grpled.TabStop = false;
            // 
            // cmbLedgerName
            // 
            resources.ApplyResources(this.cmbLedgerName, "cmbLedgerName");
            this.cmbLedgerName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLedgerName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLedgerName.DropDownHeight = 300;
            this.cmbLedgerName.FormattingEnabled = true;
            this.cmbLedgerName.Name = "cmbLedgerName";
            this.cmbLedgerName.SelectedValueChanged += new System.EventHandler(this.cmbLedgerName_SelectedValueChanged);
            // 
            // atLabel2
            // 
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // grpAccGrp
            // 
            this.grpAccGrp.BackColor = System.Drawing.Color.Transparent;
            this.grpAccGrp.Controls.Add(this.cmbAccGrp);
            this.grpAccGrp.Controls.Add(this.atLabel3);
            resources.ApplyResources(this.grpAccGrp, "grpAccGrp");
            this.grpAccGrp.Name = "grpAccGrp";
            this.grpAccGrp.TabStop = false;
            // 
            // cmbAccGrp
            // 
            resources.ApplyResources(this.cmbAccGrp, "cmbAccGrp");
            this.cmbAccGrp.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAccGrp.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAccGrp.DropDownHeight = 300;
            this.cmbAccGrp.FormattingEnabled = true;
            this.cmbAccGrp.Name = "cmbAccGrp";
            // 
            // atLabel3
            // 
            this.atLabel3.Editable = false;
            this.atLabel3.Edited = false;
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.ChkOB);
            this.pnlOptionalBar.Controls.Add(this.chkJobCard);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator3);
            this.pnlOptionalBar.Controls.Add(this.pnlSalesAndPurchase);
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.chkSalesman);
            this.pnlOptionalBar.Controls.Add(this.chkVoucherDateOnly);
            this.pnlOptionalBar.Controls.Add(this.radAll);
            this.pnlOptionalBar.Controls.Add(this.atPanel6);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.chkPDC);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // ChkOB
            // 
            resources.ApplyResources(this.ChkOB, "ChkOB");
            this.ChkOB.Name = "ChkOB";
            this.ChkOB.UseVisualStyleBackColor = true;
            // 
            // chkJobCard
            // 
            resources.ApplyResources(this.chkJobCard, "chkJobCard");
            this.chkJobCard.Name = "chkJobCard";
            this.chkJobCard.UseVisualStyleBackColor = true;
            this.chkJobCard.CheckedChanged += new System.EventHandler(this.chkJobCard_CheckedChanged);
            // 
            // btnSeperator3
            // 
            this.btnSeperator3.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator3.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator3, "btnSeperator3");
            this.btnSeperator3.Name = "btnSeperator3";
            this.btnSeperator3.UseVisualStyleBackColor = false;
            // 
            // pnlSalesAndPurchase
            // 
            this.pnlSalesAndPurchase.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSalesAndPurchase.Controls.Add(this.radpi);
            this.pnlSalesAndPurchase.Controls.Add(this.radsi);
            this.pnlSalesAndPurchase.Controls.Add(this.radallsiandpi);
            resources.ApplyResources(this.pnlSalesAndPurchase, "pnlSalesAndPurchase");
            this.pnlSalesAndPurchase.Name = "pnlSalesAndPurchase";
            // 
            // radpi
            // 
            resources.ApplyResources(this.radpi, "radpi");
            this.radpi.Name = "radpi";
            this.radpi.UseVisualStyleBackColor = true;
            // 
            // radsi
            // 
            resources.ApplyResources(this.radsi, "radsi");
            this.radsi.Name = "radsi";
            this.radsi.UseVisualStyleBackColor = true;
            // 
            // radallsiandpi
            // 
            resources.ApplyResources(this.radallsiandpi, "radallsiandpi");
            this.radallsiandpi.Checked = true;
            this.radallsiandpi.Name = "radallsiandpi";
            this.radallsiandpi.TabStop = true;
            this.radallsiandpi.UseVisualStyleBackColor = true;
            // 
            // pnlFormatslist
            // 
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.lblReportFormat);
            this.pnlFormatslist.Controls.Add(this.button2);
            this.pnlFormatslist.Controls.Add(this.rbtFormat1);
            this.pnlFormatslist.Controls.Add(this.button1);
            this.pnlFormatslist.Controls.Add(this.rbtFormat2);
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.lblReportFormat.Editable = false;
            this.lblReportFormat.Edited = false;
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.LightGray;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.button2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button2, "button2");
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // rbtFormat1
            // 
            resources.ApplyResources(this.rbtFormat1, "rbtFormat1");
            this.rbtFormat1.Checked = true;
            this.rbtFormat1.Name = "rbtFormat1";
            this.rbtFormat1.TabStop = true;
            this.rbtFormat1.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // rbtFormat2
            // 
            resources.ApplyResources(this.rbtFormat2, "rbtFormat2");
            this.rbtFormat2.Name = "rbtFormat2";
            this.rbtFormat2.UseVisualStyleBackColor = true;
            // 
            // chkSalesman
            // 
            resources.ApplyResources(this.chkSalesman, "chkSalesman");
            this.chkSalesman.Name = "chkSalesman";
            this.chkSalesman.UseVisualStyleBackColor = true;
            this.chkSalesman.CheckedChanged += new System.EventHandler(this.chkSalesman_CheckedChanged);
            // 
            // chkVoucherDateOnly
            // 
            resources.ApplyResources(this.chkVoucherDateOnly, "chkVoucherDateOnly");
            this.chkVoucherDateOnly.Checked = true;
            this.chkVoucherDateOnly.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkVoucherDateOnly.Name = "chkVoucherDateOnly";
            this.chkVoucherDateOnly.UseVisualStyleBackColor = true;
            // 
            // atPanel6
            // 
            this.atPanel6.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel6.Controls.Add(this.radGrp);
            this.atPanel6.Controls.Add(this.atLabel1);
            this.atPanel6.Controls.Add(this.radLed);
            this.atPanel6.Controls.Add(this.btnSeperator2);
            this.atPanel6.Controls.Add(this.btnSeperator1);
            resources.ApplyResources(this.atPanel6, "atPanel6");
            this.atPanel6.Name = "atPanel6";
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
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
            // progressBar
            // 
            resources.ApplyResources(this.progressBar, "progressBar");
            this.progressBar.Name = "progressBar";
            // 
            // frmBillwiseBalance
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmBillwiseBalance";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmBillwiseBalance_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmBillwiseBalance_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmBillwiseBalance_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmBillwiseBalance_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmBillwiseBalance_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmBillwiseBalance_Load);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpServiceJobCardWise.ResumeLayout(false);
            this.grpServiceJobCardWise.PerformLayout();
            this.grpSalemanOrServiceman.ResumeLayout(false);
            this.grpSalemanOrServiceman.PerformLayout();
            this.grpBranch.ResumeLayout(false);
            this.grpBranch.PerformLayout();
            this.grpled.ResumeLayout(false);
            this.grpAccGrp.ResumeLayout(false);
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlSalesAndPurchase.ResumeLayout(false);
            this.pnlSalesAndPurchase.PerformLayout();
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.atPanel6.ResumeLayout(false);
            this.atPanel6.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

        private atACCFramework.UserControls.atLabel atLabel5;
		private atACCFramework.UserControls.atRadioButton radGrp;
		private atACCFramework.UserControls.atRadioButton radAll;
        private atACCFramework.UserControls.atRadioButton radLed;
		private atACCFramework.UserControls.atPanel pnlMain;
		private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
		private atACCFramework.UserControls.atGroupBox grpled;
        private atACCFramework.UserControls.atCheckBox chkPDC;
		private atACCFramework.UserControls.atLabel atLabel2;
		private atACCFramework.UserControls.atGroupBox grpAccGrp;
		private atACCFramework.UserControls.ComboBoxExt cmbAccGrp;
		private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel atPanel6;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atCheckBox chkBranchUnder;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.atGroupBox grpBranch;
        private atACCFramework.UserControls.atCheckBox chkVoucherDateOnly;
        private atACCFramework.UserControls.atGroupBox grpSalemanOrServiceman;
        private atACCFramework.UserControls.atLabel lblSalesman;
        private atACCFramework.UserControls.ComboBoxExt cmbSalesman;
        private atACCFramework.UserControls.atCheckBox chkSalesman;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private atACCFramework.UserControls.atRadioButton rbtFormat1;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atRadioButton rbtFormat2;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private System.Windows.Forms.Button button2;
        private atACCFramework.UserControls.ComboBoxExt cmbLedgerName;
        private atACCFramework.UserControls.atRadioButton radpi;
        private atACCFramework.UserControls.atRadioButton radsi;
        private atACCFramework.UserControls.atRadioButton radallsiandpi;
        private System.Windows.Forms.Button btnSeperator3;
        private atACCFramework.UserControls.atPanel pnlSalesAndPurchase;
        private atACCFramework.UserControls.atGroupBox grpServiceJobCardWise;
        private atACCFramework.UserControls.atLabel lblJobCardNo;
        private atACCFramework.UserControls.ComboBoxExt cmbJobCardNo;
        private atACCFramework.UserControls.atCheckBox chkJobCard;
        private atACCFramework.UserControls.atCheckBox ChkOB;
        private System.Windows.Forms.ProgressBar progressBar;
    }
}