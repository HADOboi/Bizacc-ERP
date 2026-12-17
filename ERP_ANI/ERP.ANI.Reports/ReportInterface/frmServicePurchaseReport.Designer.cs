namespace atACC.ANI.Reports
{
    partial class frmServicePurchaseReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmServicePurchaseReport));
            this.PnlPeriod = new atACCFramework.UserControls.atPanel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.rbtCash = new atACCFramework.UserControls.atRadioButton();
            this.rbtCredit = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.PnlForDetail = new atACCFramework.UserControls.atPanel();
            this.GrpVoucherNoWise = new atACCFramework.UserControls.atGroupBox();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.grpServiceWise = new atACCFramework.UserControls.atGroupBox();
            this.chkServiceGroup = new atACCFramework.UserControls.CheckBoxTouch();
            this.cmbServiceGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSeriveName = new atACCFramework.UserControls.atLabel();
            this.txtServiceName = new atACCFramework.UserControls.TextBoxExt();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.rbtVoucherNo = new atACCFramework.UserControls.atRadioButton();
            this.rbtServiceWise = new atACCFramework.UserControls.atRadioButton();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblAnalysisType = new atACCFramework.UserControls.atLabel();
            this.cmbServicePurchaseType = new atACCFramework.UserControls.ComboBoxExt();
            this.CmbAnalysisType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblServiceSalesType = new atACCFramework.UserControls.atLabel();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.GrpAmountwise = new atACCFramework.UserControls.atGroupBox();
            this.lblTo = new atACCFramework.UserControls.atLabel();
            this.lblFrom = new atACCFramework.UserControls.atLabel();
            this.txtAmountTo = new atACCFramework.UserControls.TextBoxExt();
            this.txtAmountFrom = new atACCFramework.UserControls.TextBoxExt();
            this.lblServiceSalesAccount = new atACCFramework.UserControls.atLabel();
            this.CmbPurchaseAccount = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.lblRemarks = new atACCFramework.UserControls.atLabel();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.txtPartysName = new atACCFramework.UserControls.TextBoxExt();
            this.lblPartyName = new atACCFramework.UserControls.atLabel();
            this.GrpSupplierWise = new atACCFramework.UserControls.atGroupBox();
            this.ChkSupplierGroup = new atACCFramework.UserControls.CheckBoxTouch();
            this.CmbSupplierGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSupplier = new atACCFramework.UserControls.atLabel();
            this.txtSupplier = new atACCFramework.UserControls.TextBoxExt();
            this.rbtNotSanctioned = new atACCFramework.UserControls.atRadioButton();
            this.rbtSanctioned = new atACCFramework.UserControls.atRadioButton();
            this.rbtAllForSanctionedOrNot = new atACCFramework.UserControls.atRadioButton();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.rbtDetail = new atACCFramework.UserControls.atRadioButton();
            this.rbtSummarised = new atACCFramework.UserControls.atRadioButton();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.pnlSearchByAdvanced = new atACCFramework.UserControls.atPanel();
            this.pnlSanctionStatus = new atACCFramework.UserControls.atPanel();
            this.btnSeperator5 = new System.Windows.Forms.Button();
            this.pnlFornatslist = new atACCFramework.UserControls.atPanel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.pnlSearchByCommon = new atACCFramework.UserControls.atPanel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperatorMiddle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.PnlPeriod.SuspendLayout();
            this.PnlForDetail.SuspendLayout();
            this.GrpVoucherNoWise.SuspendLayout();
            this.grpServiceWise.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.GrpAmountwise.SuspendLayout();
            this.GrpSupplierWise.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchByAdvanced.SuspendLayout();
            this.pnlSanctionStatus.SuspendLayout();
            this.pnlFornatslist.SuspendLayout();
            this.pnlSearchByCommon.SuspendLayout();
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
            // PnlPeriod
            // 
            resources.ApplyResources(this.PnlPeriod, "PnlPeriod");
            this.PnlPeriod.BackColor = System.Drawing.SystemColors.Window;
            this.PnlPeriod.Controls.Add(this.ucrDatePicker);
            this.PnlPeriod.Name = "PnlPeriod";
            // 
            // ucrDatePicker
            // 
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 2, 14, 16, 13, 34, 620);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 2, 14, 16, 13, 34, 604);
            // 
            // rbtCash
            // 
            resources.ApplyResources(this.rbtCash, "rbtCash");
            this.rbtCash.Name = "rbtCash";
            this.rbtCash.TabStop = true;
            this.rbtCash.UseVisualStyleBackColor = true;
            this.rbtCash.Click += new System.EventHandler(this.rbtCash_CheckedChanged);
            // 
            // rbtCredit
            // 
            resources.ApplyResources(this.rbtCredit, "rbtCredit");
            this.rbtCredit.Name = "rbtCredit";
            this.rbtCredit.TabStop = true;
            this.rbtCredit.UseVisualStyleBackColor = true;
            this.rbtCredit.Click += new System.EventHandler(this.rbtCredit_CheckedChanged);
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.Click += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // PnlForDetail
            // 
            resources.ApplyResources(this.PnlForDetail, "PnlForDetail");
            this.PnlForDetail.BackColor = System.Drawing.SystemColors.Window;
            this.PnlForDetail.Controls.Add(this.GrpVoucherNoWise);
            this.PnlForDetail.Controls.Add(this.grpServiceWise);
            this.PnlForDetail.Name = "PnlForDetail";
            // 
            // GrpVoucherNoWise
            // 
            resources.ApplyResources(this.GrpVoucherNoWise, "GrpVoucherNoWise");
            this.GrpVoucherNoWise.BackColor = System.Drawing.Color.Transparent;
            this.GrpVoucherNoWise.Controls.Add(this.lblVoucherNo);
            this.GrpVoucherNoWise.Controls.Add(this.txtVoucherNo);
            this.GrpVoucherNoWise.Name = "GrpVoucherNoWise";
            this.GrpVoucherNoWise.TabStop = false;
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // txtVoucherNo
            // 
            this.txtVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.Format = null;
            this.txtVoucherNo.isAllowNegative = false;
            this.txtVoucherNo.isAllowSpecialChar = false;
            this.txtVoucherNo.isNumbersOnly = false;
            this.txtVoucherNo.isNumeric = false;
            this.txtVoucherNo.isTouchable = false;
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // grpServiceWise
            // 
            resources.ApplyResources(this.grpServiceWise, "grpServiceWise");
            this.grpServiceWise.BackColor = System.Drawing.Color.Transparent;
            this.grpServiceWise.Controls.Add(this.chkServiceGroup);
            this.grpServiceWise.Controls.Add(this.cmbServiceGroup);
            this.grpServiceWise.Controls.Add(this.lblSeriveName);
            this.grpServiceWise.Controls.Add(this.txtServiceName);
            this.grpServiceWise.Name = "grpServiceWise";
            this.grpServiceWise.TabStop = false;
            // 
            // chkServiceGroup
            // 
            resources.ApplyResources(this.chkServiceGroup, "chkServiceGroup");
            this.chkServiceGroup.Name = "chkServiceGroup";
            this.chkServiceGroup.UseVisualStyleBackColor = true;
            this.chkServiceGroup.Click += new System.EventHandler(this.chkServiceGroup_CheckedChanged);
            // 
            // cmbServiceGroup
            // 
            this.cmbServiceGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbServiceGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbServiceGroup.DropDownHeight = 300;
            this.cmbServiceGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbServiceGroup, "cmbServiceGroup");
            this.cmbServiceGroup.FormattingEnabled = true;
            this.cmbServiceGroup.Name = "cmbServiceGroup";
            // 
            // lblSeriveName
            // 
            resources.ApplyResources(this.lblSeriveName, "lblSeriveName");
            this.lblSeriveName.Name = "lblSeriveName";
            this.lblSeriveName.RequiredField = false;
            // 
            // txtServiceName
            // 
            this.txtServiceName.BackColor = System.Drawing.SystemColors.Window;
            this.txtServiceName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtServiceName, "txtServiceName");
            this.txtServiceName.Format = null;
            this.txtServiceName.isAllowNegative = false;
            this.txtServiceName.isAllowSpecialChar = false;
            this.txtServiceName.isNumbersOnly = false;
            this.txtServiceName.isNumeric = false;
            this.txtServiceName.isTouchable = false;
            this.txtServiceName.Name = "txtServiceName";
            this.txtServiceName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // rbtVoucherNo
            // 
            resources.ApplyResources(this.rbtVoucherNo, "rbtVoucherNo");
            this.rbtVoucherNo.Name = "rbtVoucherNo";
            this.rbtVoucherNo.UseVisualStyleBackColor = true;
            this.rbtVoucherNo.Click += new System.EventHandler(this.rbtVoucherNo_CheckedChanged);
            // 
            // rbtServiceWise
            // 
            resources.ApplyResources(this.rbtServiceWise, "rbtServiceWise");
            this.rbtServiceWise.Checked = true;
            this.rbtServiceWise.Name = "rbtServiceWise";
            this.rbtServiceWise.TabStop = true;
            this.rbtServiceWise.UseVisualStyleBackColor = true;
            this.rbtServiceWise.Click += new System.EventHandler(this.rbtServiceWise_CheckedChanged);
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblAnalysisType);
            this.pnlMain.Controls.Add(this.cmbServicePurchaseType);
            this.pnlMain.Controls.Add(this.CmbAnalysisType);
            this.pnlMain.Controls.Add(this.lblServiceSalesType);
            this.pnlMain.Controls.Add(this.cmbBranchName);
            this.pnlMain.Controls.Add(this.GrpAmountwise);
            this.pnlMain.Controls.Add(this.lblServiceSalesAccount);
            this.pnlMain.Controls.Add(this.CmbPurchaseAccount);
            this.pnlMain.Controls.Add(this.lblBranchName);
            this.pnlMain.Controls.Add(this.lblRemarks);
            this.pnlMain.Controls.Add(this.txtRemarks);
            this.pnlMain.Controls.Add(this.txtPartysName);
            this.pnlMain.Controls.Add(this.lblPartyName);
            this.pnlMain.Controls.Add(this.GrpSupplierWise);
            this.pnlMain.Name = "pnlMain";
            // 
            // lblAnalysisType
            // 
            resources.ApplyResources(this.lblAnalysisType, "lblAnalysisType");
            this.lblAnalysisType.Name = "lblAnalysisType";
            this.lblAnalysisType.RequiredField = false;
            // 
            // cmbServicePurchaseType
            // 
            this.cmbServicePurchaseType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbServicePurchaseType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbServicePurchaseType.BackColor = System.Drawing.Color.White;
            this.cmbServicePurchaseType.DropDownHeight = 300;
            this.cmbServicePurchaseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbServicePurchaseType, "cmbServicePurchaseType");
            this.cmbServicePurchaseType.FormattingEnabled = true;
            this.cmbServicePurchaseType.Name = "cmbServicePurchaseType";
            // 
            // CmbAnalysisType
            // 
            this.CmbAnalysisType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbAnalysisType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbAnalysisType.BackColor = System.Drawing.Color.White;
            this.CmbAnalysisType.DropDownHeight = 300;
            this.CmbAnalysisType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.CmbAnalysisType, "CmbAnalysisType");
            this.CmbAnalysisType.FormattingEnabled = true;
            this.CmbAnalysisType.Name = "CmbAnalysisType";
            // 
            // lblServiceSalesType
            // 
            resources.ApplyResources(this.lblServiceSalesType, "lblServiceSalesType");
            this.lblServiceSalesType.Name = "lblServiceSalesType";
            this.lblServiceSalesType.RequiredField = false;
            // 
            // cmbBranchName
            // 
            this.cmbBranchName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranchName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranchName.BackColor = System.Drawing.Color.White;
            this.cmbBranchName.DropDownHeight = 300;
            this.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbBranchName, "cmbBranchName");
            this.cmbBranchName.FormattingEnabled = true;
            this.cmbBranchName.Name = "cmbBranchName";
            // 
            // GrpAmountwise
            // 
            this.GrpAmountwise.BackColor = System.Drawing.Color.Transparent;
            this.GrpAmountwise.Controls.Add(this.lblTo);
            this.GrpAmountwise.Controls.Add(this.lblFrom);
            this.GrpAmountwise.Controls.Add(this.txtAmountTo);
            this.GrpAmountwise.Controls.Add(this.txtAmountFrom);
            resources.ApplyResources(this.GrpAmountwise, "GrpAmountwise");
            this.GrpAmountwise.Name = "GrpAmountwise";
            this.GrpAmountwise.TabStop = false;
            // 
            // lblTo
            // 
            resources.ApplyResources(this.lblTo, "lblTo");
            this.lblTo.Name = "lblTo";
            this.lblTo.RequiredField = false;
            // 
            // lblFrom
            // 
            resources.ApplyResources(this.lblFrom, "lblFrom");
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.RequiredField = false;
            // 
            // txtAmountTo
            // 
            resources.ApplyResources(this.txtAmountTo, "txtAmountTo");
            this.txtAmountTo.BackColor = System.Drawing.SystemColors.Window;
            this.txtAmountTo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountTo.Format = null;
            this.txtAmountTo.isAllowNegative = false;
            this.txtAmountTo.isAllowSpecialChar = false;
            this.txtAmountTo.isNumbersOnly = false;
            this.txtAmountTo.isNumeric = true;
            this.txtAmountTo.isTouchable = false;
            this.txtAmountTo.Name = "txtAmountTo";
            this.txtAmountTo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtAmountFrom
            // 
            this.txtAmountFrom.BackColor = System.Drawing.SystemColors.Window;
            this.txtAmountFrom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountFrom.Format = null;
            this.txtAmountFrom.isAllowNegative = false;
            this.txtAmountFrom.isAllowSpecialChar = false;
            this.txtAmountFrom.isNumbersOnly = false;
            this.txtAmountFrom.isNumeric = true;
            this.txtAmountFrom.isTouchable = false;
            resources.ApplyResources(this.txtAmountFrom, "txtAmountFrom");
            this.txtAmountFrom.Name = "txtAmountFrom";
            this.txtAmountFrom.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblServiceSalesAccount
            // 
            resources.ApplyResources(this.lblServiceSalesAccount, "lblServiceSalesAccount");
            this.lblServiceSalesAccount.Name = "lblServiceSalesAccount";
            this.lblServiceSalesAccount.RequiredField = false;
            // 
            // CmbPurchaseAccount
            // 
            this.CmbPurchaseAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbPurchaseAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbPurchaseAccount.BackColor = System.Drawing.Color.White;
            this.CmbPurchaseAccount.DropDownHeight = 300;
            this.CmbPurchaseAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.CmbPurchaseAccount, "CmbPurchaseAccount");
            this.CmbPurchaseAccount.FormattingEnabled = true;
            this.CmbPurchaseAccount.Name = "CmbPurchaseAccount";
            // 
            // lblBranchName
            // 
            resources.ApplyResources(this.lblBranchName, "lblBranchName");
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.RequiredField = false;
            // 
            // lblRemarks
            // 
            resources.ApplyResources(this.lblRemarks, "lblRemarks");
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.RequiredField = false;
            // 
            // txtRemarks
            // 
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.Format = null;
            this.txtRemarks.isAllowNegative = false;
            this.txtRemarks.isAllowSpecialChar = false;
            this.txtRemarks.isNumbersOnly = false;
            this.txtRemarks.isNumeric = false;
            this.txtRemarks.isTouchable = false;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtPartysName
            // 
            this.txtPartysName.BackColor = System.Drawing.SystemColors.Window;
            this.txtPartysName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtPartysName, "txtPartysName");
            this.txtPartysName.Format = null;
            this.txtPartysName.isAllowNegative = false;
            this.txtPartysName.isAllowSpecialChar = false;
            this.txtPartysName.isNumbersOnly = false;
            this.txtPartysName.isNumeric = false;
            this.txtPartysName.isTouchable = false;
            this.txtPartysName.Name = "txtPartysName";
            this.txtPartysName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblPartyName
            // 
            resources.ApplyResources(this.lblPartyName, "lblPartyName");
            this.lblPartyName.Name = "lblPartyName";
            this.lblPartyName.RequiredField = false;
            // 
            // GrpSupplierWise
            // 
            this.GrpSupplierWise.BackColor = System.Drawing.Color.Transparent;
            this.GrpSupplierWise.Controls.Add(this.ChkSupplierGroup);
            this.GrpSupplierWise.Controls.Add(this.CmbSupplierGroup);
            this.GrpSupplierWise.Controls.Add(this.lblSupplier);
            this.GrpSupplierWise.Controls.Add(this.txtSupplier);
            resources.ApplyResources(this.GrpSupplierWise, "GrpSupplierWise");
            this.GrpSupplierWise.Name = "GrpSupplierWise";
            this.GrpSupplierWise.TabStop = false;
            // 
            // ChkSupplierGroup
            // 
            resources.ApplyResources(this.ChkSupplierGroup, "ChkSupplierGroup");
            this.ChkSupplierGroup.Name = "ChkSupplierGroup";
            this.ChkSupplierGroup.UseVisualStyleBackColor = true;
            this.ChkSupplierGroup.Click += new System.EventHandler(this.ChkPartyGroup_CheckedChanged);
            // 
            // CmbSupplierGroup
            // 
            this.CmbSupplierGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbSupplierGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbSupplierGroup.DropDownHeight = 300;
            this.CmbSupplierGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.CmbSupplierGroup, "CmbSupplierGroup");
            this.CmbSupplierGroup.FormattingEnabled = true;
            this.CmbSupplierGroup.Name = "CmbSupplierGroup";
            // 
            // lblSupplier
            // 
            resources.ApplyResources(this.lblSupplier, "lblSupplier");
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.RequiredField = false;
            // 
            // txtSupplier
            // 
            this.txtSupplier.BackColor = System.Drawing.SystemColors.Window;
            this.txtSupplier.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtSupplier, "txtSupplier");
            this.txtSupplier.Format = null;
            this.txtSupplier.isAllowNegative = false;
            this.txtSupplier.isAllowSpecialChar = false;
            this.txtSupplier.isNumbersOnly = false;
            this.txtSupplier.isNumeric = false;
            this.txtSupplier.isTouchable = false;
            this.txtSupplier.Name = "txtSupplier";
            this.txtSupplier.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSupplier.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSupplier_KeyDown);
            // 
            // rbtNotSanctioned
            // 
            resources.ApplyResources(this.rbtNotSanctioned, "rbtNotSanctioned");
            this.rbtNotSanctioned.Name = "rbtNotSanctioned";
            this.rbtNotSanctioned.UseVisualStyleBackColor = true;
            // 
            // rbtSanctioned
            // 
            resources.ApplyResources(this.rbtSanctioned, "rbtSanctioned");
            this.rbtSanctioned.Name = "rbtSanctioned";
            this.rbtSanctioned.UseVisualStyleBackColor = true;
            // 
            // rbtAllForSanctionedOrNot
            // 
            resources.ApplyResources(this.rbtAllForSanctionedOrNot, "rbtAllForSanctionedOrNot");
            this.rbtAllForSanctionedOrNot.Checked = true;
            this.rbtAllForSanctionedOrNot.Name = "rbtAllForSanctionedOrNot";
            this.rbtAllForSanctionedOrNot.TabStop = true;
            this.rbtAllForSanctionedOrNot.UseVisualStyleBackColor = true;
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // rbtDetail
            // 
            resources.ApplyResources(this.rbtDetail, "rbtDetail");
            this.rbtDetail.Name = "rbtDetail";
            this.rbtDetail.UseVisualStyleBackColor = true;
            this.rbtDetail.Click += new System.EventHandler(this.rbtDetail_CheckedChanged);
            // 
            // rbtSummarised
            // 
            resources.ApplyResources(this.rbtSummarised, "rbtSummarised");
            this.rbtSummarised.Checked = true;
            this.rbtSummarised.Name = "rbtSummarised";
            this.rbtSummarised.TabStop = true;
            this.rbtSummarised.UseVisualStyleBackColor = true;
            this.rbtSummarised.Click += new System.EventHandler(this.rbtSummarised_CheckedChanged);
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.lblReportFormat);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchByAdvanced);
            this.pnlOptionalBar.Controls.Add(this.pnlSanctionStatus);
            this.pnlOptionalBar.Controls.Add(this.pnlFornatslist);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchByCommon);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator1);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // pnlSearchByAdvanced
            // 
            this.pnlSearchByAdvanced.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchByAdvanced.Controls.Add(this.rbtVoucherNo);
            this.pnlSearchByAdvanced.Controls.Add(this.rbtServiceWise);
            resources.ApplyResources(this.pnlSearchByAdvanced, "pnlSearchByAdvanced");
            this.pnlSearchByAdvanced.Name = "pnlSearchByAdvanced";
            // 
            // pnlSanctionStatus
            // 
            this.pnlSanctionStatus.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSanctionStatus.Controls.Add(this.rbtNotSanctioned);
            this.pnlSanctionStatus.Controls.Add(this.rbtSanctioned);
            this.pnlSanctionStatus.Controls.Add(this.btnSeperator5);
            this.pnlSanctionStatus.Controls.Add(this.rbtAllForSanctionedOrNot);
            resources.ApplyResources(this.pnlSanctionStatus, "pnlSanctionStatus");
            this.pnlSanctionStatus.Name = "pnlSanctionStatus";
            // 
            // btnSeperator5
            // 
            this.btnSeperator5.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator5.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator5, "btnSeperator5");
            this.btnSeperator5.Name = "btnSeperator5";
            this.btnSeperator5.UseVisualStyleBackColor = false;
            // 
            // pnlFornatslist
            // 
            this.pnlFornatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFornatslist.Controls.Add(this.rbtDetail);
            this.pnlFornatslist.Controls.Add(this.btnSeperator2);
            this.pnlFornatslist.Controls.Add(this.rbtSummarised);
            resources.ApplyResources(this.pnlFornatslist, "pnlFornatslist");
            this.pnlFornatslist.Name = "pnlFornatslist";
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // pnlSearchByCommon
            // 
            this.pnlSearchByCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchByCommon.Controls.Add(this.rbtCash);
            this.pnlSearchByCommon.Controls.Add(this.lblSearchBy);
            this.pnlSearchByCommon.Controls.Add(this.rbtCredit);
            this.pnlSearchByCommon.Controls.Add(this.rbtAll);
            this.pnlSearchByCommon.Controls.Add(this.btnSeperator4);
            this.pnlSearchByCommon.Controls.Add(this.btnSeperator3);
            resources.ApplyResources(this.pnlSearchByCommon, "pnlSearchByCommon");
            this.pnlSearchByCommon.Name = "pnlSearchByCommon";
            // 
            // btnSeperator4
            // 
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // btnSeperator3
            // 
            this.btnSeperator3.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator3.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator3, "btnSeperator3");
            this.btnSeperator3.Name = "btnSeperator3";
            this.btnSeperator3.UseVisualStyleBackColor = false;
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
            // btnSeperatorMiddle
            // 
            resources.ApplyResources(this.btnSeperatorMiddle, "btnSeperatorMiddle");
            this.btnSeperatorMiddle.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperatorMiddle.FlatAppearance.BorderSize = 0;
            this.btnSeperatorMiddle.Name = "btnSeperatorMiddle";
            this.btnSeperatorMiddle.UseVisualStyleBackColor = false;
            // 
            // frmServicePurchaseReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.btnSeperatorMiddle);
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.PnlPeriod);
            this.Controls.Add(this.PnlForDetail);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmServicePurchaseReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmServicePurchaseReport_atPreviewClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmServicePurchaseReport_atValidate);
            this.Load += new System.EventHandler(this.frmServicePurchaseReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.PnlForDetail, 0);
            this.Controls.SetChildIndex(this.PnlPeriod, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.btnSeperatorMiddle, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.PnlPeriod.ResumeLayout(false);
            this.PnlForDetail.ResumeLayout(false);
            this.GrpVoucherNoWise.ResumeLayout(false);
            this.GrpVoucherNoWise.PerformLayout();
            this.grpServiceWise.ResumeLayout(false);
            this.grpServiceWise.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.GrpAmountwise.ResumeLayout(false);
            this.GrpAmountwise.PerformLayout();
            this.GrpSupplierWise.ResumeLayout(false);
            this.GrpSupplierWise.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlSearchByAdvanced.ResumeLayout(false);
            this.pnlSearchByAdvanced.PerformLayout();
            this.pnlSanctionStatus.ResumeLayout(false);
            this.pnlSanctionStatus.PerformLayout();
            this.pnlFornatslist.ResumeLayout(false);
            this.pnlFornatslist.PerformLayout();
            this.pnlSearchByCommon.ResumeLayout(false);
            this.pnlSearchByCommon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel PnlPeriod;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atRadioButton rbtCash;
        private atACCFramework.UserControls.atRadioButton rbtCredit;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atPanel PnlForDetail;
        private atACCFramework.UserControls.atGroupBox GrpVoucherNoWise;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNo;
        private atACCFramework.UserControls.atGroupBox grpServiceWise;
        private atACCFramework.UserControls.CheckBoxTouch chkServiceGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbServiceGroup;
        private atACCFramework.UserControls.atLabel lblSeriveName;
        private atACCFramework.UserControls.TextBoxExt txtServiceName;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atRadioButton rbtVoucherNo;
        private atACCFramework.UserControls.atRadioButton rbtServiceWise;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblAnalysisType;
        private atACCFramework.UserControls.ComboBoxExt cmbServicePurchaseType;
        private atACCFramework.UserControls.ComboBoxExt CmbAnalysisType;
        private atACCFramework.UserControls.atLabel lblServiceSalesType;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
        private atACCFramework.UserControls.atGroupBox GrpAmountwise;
        private atACCFramework.UserControls.atLabel lblTo;
        private atACCFramework.UserControls.atLabel lblFrom;
        private atACCFramework.UserControls.TextBoxExt txtAmountTo;
        private atACCFramework.UserControls.TextBoxExt txtAmountFrom;
        private atACCFramework.UserControls.atLabel lblServiceSalesAccount;
        private atACCFramework.UserControls.ComboBoxExt CmbPurchaseAccount;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.atLabel lblRemarks;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.TextBoxExt txtPartysName;
        private atACCFramework.UserControls.atLabel lblPartyName;
        private atACCFramework.UserControls.atGroupBox GrpSupplierWise;
        private atACCFramework.UserControls.CheckBoxTouch ChkSupplierGroup;
        private atACCFramework.UserControls.ComboBoxExt CmbSupplierGroup;
        private atACCFramework.UserControls.atLabel lblSupplier;
        private atACCFramework.UserControls.TextBoxExt txtSupplier;
        private atACCFramework.UserControls.atRadioButton rbtNotSanctioned;
        private atACCFramework.UserControls.atRadioButton rbtSanctioned;
        private atACCFramework.UserControls.atRadioButton rbtAllForSanctionedOrNot;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atRadioButton rbtDetail;
        private atACCFramework.UserControls.atRadioButton rbtSummarised;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private atACCFramework.UserControls.atPanel pnlSearchByAdvanced;
        private atACCFramework.UserControls.atPanel pnlSanctionStatus;
        private System.Windows.Forms.Button btnSeperator5;
        private atACCFramework.UserControls.atPanel pnlFornatslist;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atPanel pnlSearchByCommon;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator3;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperatorMiddle;
    }
}