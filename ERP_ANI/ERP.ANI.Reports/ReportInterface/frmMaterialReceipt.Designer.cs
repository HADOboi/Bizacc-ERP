namespace atACC.ANI.Reports
{
    partial class frmMaterialReceiptReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMaterialReceiptReport));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlHead = new atACCFramework.UserControls.atPanel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSanctionStatus = new atACCFramework.UserControls.atPanel();
            this.rbtAllForSanctionedOrNot = new atACCFramework.UserControls.atRadioButton();
            this.rbtNonSactioned = new atACCFramework.UserControls.atRadioButton();
            this.rbtSanctioned = new atACCFramework.UserControls.atRadioButton();
            this.pnlSearchByAdvanced = new atACCFramework.UserControls.atPanel();
            this.rbtVoucherNowise = new atACCFramework.UserControls.atRadioButton();
            this.rbtProductwise = new atACCFramework.UserControls.atRadioButton();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.rbtSummarised = new atACCFramework.UserControls.atRadioButton();
            this.rbtDetailed = new atACCFramework.UserControls.atRadioButton();
            this.pnlSearchByCommon = new atACCFramework.UserControls.atPanel();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtCashPurchase = new atACCFramework.UserControls.atRadioButton();
            this.rbtCreditPurchase = new atACCFramework.UserControls.atRadioButton();
            this.pnlSearchBy = new atACCFramework.UserControls.atPanel();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.pnlReportFormat = new atACCFramework.UserControls.atPanel();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.ChkPartysVoucherDate = new atACCFramework.UserControls.atCheckBox();
            this.dtpPartysVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblPartysVoucherNumber = new atACCFramework.UserControls.atLabel();
            this.txtPartysVoucherNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.lblAnalysisType = new atACCFramework.UserControls.atLabel();
            this.CmbAnalysisType = new atACCFramework.UserControls.ComboBoxExt();
            this.GrpAmountwise = new atACCFramework.UserControls.atGroupBox();
            this.lblTo = new atACCFramework.UserControls.atLabel();
            this.lblFrom = new atACCFramework.UserControls.atLabel();
            this.txtAmountTo = new atACCFramework.UserControls.TextBoxExt();
            this.txtAmountFrom = new atACCFramework.UserControls.TextBoxExt();
            this.CmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblPurchaseType = new atACCFramework.UserControls.atLabel();
            this.lblRemarks = new atACCFramework.UserControls.atLabel();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.CmbPurchaseType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblPurchaseAccount = new atACCFramework.UserControls.atLabel();
            this.GrpPartywise = new atACCFramework.UserControls.atGroupBox();
            this.ChkSupplierGroup = new atACCFramework.UserControls.atCheckBox();
            this.txtSupplier = new atACCFramework.UserControls.TextBoxExt();
            this.lblSupplier = new atACCFramework.UserControls.atLabel();
            this.CmbSupplierGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblPartyandSupplier = new atACCFramework.UserControls.atLabel();
            this.CmbPurchaseAccount = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlForDetail = new atACCFramework.UserControls.atPanel();
            this.GrpUserTypewise = new atACCFramework.UserControls.atGroupBox();
            this.lblUserType4 = new atACCFramework.UserControls.atLabel();
            this.lblUserType2 = new atACCFramework.UserControls.atLabel();
            this.lblUserType3 = new atACCFramework.UserControls.atLabel();
            this.txtUserType4 = new atACCFramework.UserControls.TextBoxExt();
            this.txtUserType2 = new atACCFramework.UserControls.TextBoxExt();
            this.txtUserType3 = new atACCFramework.UserControls.TextBoxExt();
            this.txtUserType1 = new atACCFramework.UserControls.TextBoxExt();
            this.lblUserType1 = new atACCFramework.UserControls.atLabel();
            this.GrpVoucherNumberwise = new atACCFramework.UserControls.atGroupBox();
            this.txtVoucherNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblVoucherNumber = new atACCFramework.UserControls.atLabel();
            this.GrpProductwise = new atACCFramework.UserControls.atGroupBox();
            this.pnlProduct = new atACCFramework.UserControls.atPanel();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.ChkIMEI = new atACCFramework.UserControls.atCheckBox();
            this.lblBatchName = new atACCFramework.UserControls.atLabel();
            this.txtIMEI = new atACCFramework.UserControls.TextBoxExt();
            this.CmbBatchName = new atACCFramework.UserControls.ComboBoxExt();
            this.chkProductGroup = new atACCFramework.UserControls.atCheckBox();
            this.CmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlPeriod = new atACCFramework.UserControls.atPanel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHead.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSanctionStatus.SuspendLayout();
            this.pnlSearchByAdvanced.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
            this.pnlSearchByCommon.SuspendLayout();
            this.pnlSearchBy.SuspendLayout();
            this.pnlReportFormat.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.GrpAmountwise.SuspendLayout();
            this.GrpPartywise.SuspendLayout();
            this.pnlForDetail.SuspendLayout();
            this.GrpUserTypewise.SuspendLayout();
            this.GrpVoucherNumberwise.SuspendLayout();
            this.GrpProductwise.SuspendLayout();
            this.pnlProduct.SuspendLayout();
            this.pnlPeriod.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlHead
            // 
            resources.ApplyResources(this.pnlHead, "pnlHead");
            this.pnlHead.BackColor = System.Drawing.Color.Transparent;
            this.pnlHead.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHead.Controls.Add(this.lblHeading);
            this.pnlHead.Name = "pnlHead";
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.Color.Transparent;
            this.pnlOptionalBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOptionalBar.Controls.Add(this.pnlSanctionStatus);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchByAdvanced);
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchByCommon);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBy);
            this.pnlOptionalBar.Controls.Add(this.pnlReportFormat);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSanctionStatus
            // 
            this.pnlSanctionStatus.BackColor = System.Drawing.Color.Transparent;
            this.pnlSanctionStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSanctionStatus.Controls.Add(this.rbtAllForSanctionedOrNot);
            this.pnlSanctionStatus.Controls.Add(this.rbtNonSactioned);
            this.pnlSanctionStatus.Controls.Add(this.rbtSanctioned);
            resources.ApplyResources(this.pnlSanctionStatus, "pnlSanctionStatus");
            this.pnlSanctionStatus.Name = "pnlSanctionStatus";
            // 
            // rbtAllForSanctionedOrNot
            // 
            resources.ApplyResources(this.rbtAllForSanctionedOrNot, "rbtAllForSanctionedOrNot");
            this.rbtAllForSanctionedOrNot.Checked = true;
            this.rbtAllForSanctionedOrNot.Name = "rbtAllForSanctionedOrNot";
            this.rbtAllForSanctionedOrNot.TabStop = true;
            this.rbtAllForSanctionedOrNot.UseVisualStyleBackColor = true;
            // 
            // rbtNonSactioned
            // 
            resources.ApplyResources(this.rbtNonSactioned, "rbtNonSactioned");
            this.rbtNonSactioned.Name = "rbtNonSactioned";
            this.rbtNonSactioned.UseVisualStyleBackColor = true;
            // 
            // rbtSanctioned
            // 
            resources.ApplyResources(this.rbtSanctioned, "rbtSanctioned");
            this.rbtSanctioned.Name = "rbtSanctioned";
            this.rbtSanctioned.UseVisualStyleBackColor = true;
            // 
            // pnlSearchByAdvanced
            // 
            this.pnlSearchByAdvanced.BackColor = System.Drawing.Color.Transparent;
            this.pnlSearchByAdvanced.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSearchByAdvanced.Controls.Add(this.rbtVoucherNowise);
            this.pnlSearchByAdvanced.Controls.Add(this.rbtProductwise);
            resources.ApplyResources(this.pnlSearchByAdvanced, "pnlSearchByAdvanced");
            this.pnlSearchByAdvanced.Name = "pnlSearchByAdvanced";
            // 
            // rbtVoucherNowise
            // 
            resources.ApplyResources(this.rbtVoucherNowise, "rbtVoucherNowise");
            this.rbtVoucherNowise.Name = "rbtVoucherNowise";
            this.rbtVoucherNowise.UseVisualStyleBackColor = true;
            this.rbtVoucherNowise.CheckedChanged += new System.EventHandler(this.rbtVoucherNowise_CheckedChanged);
            // 
            // rbtProductwise
            // 
            resources.ApplyResources(this.rbtProductwise, "rbtProductwise");
            this.rbtProductwise.Checked = true;
            this.rbtProductwise.Name = "rbtProductwise";
            this.rbtProductwise.TabStop = true;
            this.rbtProductwise.UseVisualStyleBackColor = true;
            this.rbtProductwise.CheckedChanged += new System.EventHandler(this.rbtProductwise_CheckedChanged);
            // 
            // pnlFormatslist
            // 
            this.pnlFormatslist.BackColor = System.Drawing.Color.Transparent;
            this.pnlFormatslist.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFormatslist.Controls.Add(this.rbtSummarised);
            this.pnlFormatslist.Controls.Add(this.rbtDetailed);
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // rbtSummarised
            // 
            resources.ApplyResources(this.rbtSummarised, "rbtSummarised");
            this.rbtSummarised.Checked = true;
            this.rbtSummarised.Name = "rbtSummarised";
            this.rbtSummarised.TabStop = true;
            this.rbtSummarised.UseVisualStyleBackColor = true;
            this.rbtSummarised.CheckedChanged += new System.EventHandler(this.rbtSummarised_CheckedChanged);
            // 
            // rbtDetailed
            // 
            resources.ApplyResources(this.rbtDetailed, "rbtDetailed");
            this.rbtDetailed.Name = "rbtDetailed";
            this.rbtDetailed.UseVisualStyleBackColor = true;
            this.rbtDetailed.CheckedChanged += new System.EventHandler(this.rbtDetailed_CheckedChanged);
            // 
            // pnlSearchByCommon
            // 
            this.pnlSearchByCommon.BackColor = System.Drawing.Color.Transparent;
            this.pnlSearchByCommon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSearchByCommon.Controls.Add(this.rbtAll);
            this.pnlSearchByCommon.Controls.Add(this.rbtCashPurchase);
            this.pnlSearchByCommon.Controls.Add(this.rbtCreditPurchase);
            resources.ApplyResources(this.pnlSearchByCommon, "pnlSearchByCommon");
            this.pnlSearchByCommon.Name = "pnlSearchByCommon";
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // rbtCashPurchase
            // 
            resources.ApplyResources(this.rbtCashPurchase, "rbtCashPurchase");
            this.rbtCashPurchase.Name = "rbtCashPurchase";
            this.rbtCashPurchase.UseVisualStyleBackColor = true;
            this.rbtCashPurchase.CheckedChanged += new System.EventHandler(this.rbtCashPurchase_CheckedChanged);
            // 
            // rbtCreditPurchase
            // 
            resources.ApplyResources(this.rbtCreditPurchase, "rbtCreditPurchase");
            this.rbtCreditPurchase.Name = "rbtCreditPurchase";
            this.rbtCreditPurchase.UseVisualStyleBackColor = true;
            this.rbtCreditPurchase.CheckedChanged += new System.EventHandler(this.rbtCreditPurchase_CheckedChanged);
            // 
            // pnlSearchBy
            // 
            this.pnlSearchBy.BackColor = System.Drawing.Color.Transparent;
            this.pnlSearchBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSearchBy.Controls.Add(this.lblSearchBy);
            resources.ApplyResources(this.pnlSearchBy, "pnlSearchBy");
            this.pnlSearchBy.Name = "pnlSearchBy";
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // pnlReportFormat
            // 
            resources.ApplyResources(this.pnlReportFormat, "pnlReportFormat");
            this.pnlReportFormat.BackColor = System.Drawing.Color.Transparent;
            this.pnlReportFormat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlReportFormat.Controls.Add(this.lblReportFormat);
            this.pnlReportFormat.Name = "pnlReportFormat";
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.Color.Transparent;
            this.pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMain.Controls.Add(this.ChkPartysVoucherDate);
            this.pnlMain.Controls.Add(this.dtpPartysVoucherDate);
            this.pnlMain.Controls.Add(this.lblPartysVoucherNumber);
            this.pnlMain.Controls.Add(this.txtPartysVoucherNumber);
            this.pnlMain.Controls.Add(this.lblBranchName);
            this.pnlMain.Controls.Add(this.lblAnalysisType);
            this.pnlMain.Controls.Add(this.CmbAnalysisType);
            this.pnlMain.Controls.Add(this.GrpAmountwise);
            this.pnlMain.Controls.Add(this.CmbBranchName);
            this.pnlMain.Controls.Add(this.lblPurchaseType);
            this.pnlMain.Controls.Add(this.lblRemarks);
            this.pnlMain.Controls.Add(this.txtRemarks);
            this.pnlMain.Controls.Add(this.CmbPurchaseType);
            this.pnlMain.Controls.Add(this.lblPurchaseAccount);
            this.pnlMain.Controls.Add(this.GrpPartywise);
            this.pnlMain.Controls.Add(this.CmbPurchaseAccount);
            this.pnlMain.Name = "pnlMain";
            // 
            // ChkPartysVoucherDate
            // 
            resources.ApplyResources(this.ChkPartysVoucherDate, "ChkPartysVoucherDate");
            this.ChkPartysVoucherDate.Name = "ChkPartysVoucherDate";
            this.ChkPartysVoucherDate.UseVisualStyleBackColor = true;
            this.ChkPartysVoucherDate.CheckedChanged += new System.EventHandler(this.ChkPartysVoucherDate_CheckedChanged);
            // 
            // dtpPartysVoucherDate
            // 
            resources.ApplyResources(this.dtpPartysVoucherDate, "dtpPartysVoucherDate");
            this.dtpPartysVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPartysVoucherDate.Name = "dtpPartysVoucherDate";
            // 
            // lblPartysVoucherNumber
            // 
            resources.ApplyResources(this.lblPartysVoucherNumber, "lblPartysVoucherNumber");
            this.lblPartysVoucherNumber.Name = "lblPartysVoucherNumber";
            this.lblPartysVoucherNumber.RequiredField = false;
            // 
            // txtPartysVoucherNumber
            // 
            resources.ApplyResources(this.txtPartysVoucherNumber, "txtPartysVoucherNumber");
            this.txtPartysVoucherNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtPartysVoucherNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPartysVoucherNumber.Format = null;
            this.txtPartysVoucherNumber.isAllowNegative = false;
            this.txtPartysVoucherNumber.isNumeric = false;
            this.txtPartysVoucherNumber.isTouchable = false;
            this.txtPartysVoucherNumber.Name = "txtPartysVoucherNumber";
            this.txtPartysVoucherNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBranchName
            // 
            resources.ApplyResources(this.lblBranchName, "lblBranchName");
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.RequiredField = false;
            // 
            // lblAnalysisType
            // 
            resources.ApplyResources(this.lblAnalysisType, "lblAnalysisType");
            this.lblAnalysisType.Name = "lblAnalysisType";
            this.lblAnalysisType.RequiredField = false;
            // 
            // CmbAnalysisType
            // 
            resources.ApplyResources(this.CmbAnalysisType, "CmbAnalysisType");
            this.CmbAnalysisType.BackColor = System.Drawing.Color.White;
            this.CmbAnalysisType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbAnalysisType.FormattingEnabled = true;
            this.CmbAnalysisType.Name = "CmbAnalysisType";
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
            this.txtAmountTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmountTo.Format = null;
            this.txtAmountTo.isAllowNegative = false;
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
            this.txtAmountFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmountFrom.Format = null;
            this.txtAmountFrom.isAllowNegative = false;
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
            // CmbBranchName
            // 
            resources.ApplyResources(this.CmbBranchName, "CmbBranchName");
            this.CmbBranchName.BackColor = System.Drawing.Color.White;
            this.CmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbBranchName.FormattingEnabled = true;
            this.CmbBranchName.Name = "CmbBranchName";
            // 
            // lblPurchaseType
            // 
            resources.ApplyResources(this.lblPurchaseType, "lblPurchaseType");
            this.lblPurchaseType.Name = "lblPurchaseType";
            this.lblPurchaseType.RequiredField = false;
            // 
            // lblRemarks
            // 
            resources.ApplyResources(this.lblRemarks, "lblRemarks");
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.RequiredField = false;
            // 
            // txtRemarks
            // 
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRemarks.Format = null;
            this.txtRemarks.isAllowNegative = false;
            this.txtRemarks.isNumeric = false;
            this.txtRemarks.isTouchable = false;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // CmbPurchaseType
            // 
            resources.ApplyResources(this.CmbPurchaseType, "CmbPurchaseType");
            this.CmbPurchaseType.BackColor = System.Drawing.Color.White;
            this.CmbPurchaseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbPurchaseType.FormattingEnabled = true;
            this.CmbPurchaseType.Name = "CmbPurchaseType";
            // 
            // lblPurchaseAccount
            // 
            resources.ApplyResources(this.lblPurchaseAccount, "lblPurchaseAccount");
            this.lblPurchaseAccount.Name = "lblPurchaseAccount";
            this.lblPurchaseAccount.RequiredField = false;
            // 
            // GrpPartywise
            // 
            resources.ApplyResources(this.GrpPartywise, "GrpPartywise");
            this.GrpPartywise.BackColor = System.Drawing.Color.Transparent;
            this.GrpPartywise.Controls.Add(this.ChkSupplierGroup);
            this.GrpPartywise.Controls.Add(this.txtSupplier);
            this.GrpPartywise.Controls.Add(this.lblSupplier);
            this.GrpPartywise.Controls.Add(this.CmbSupplierGroup);
            this.GrpPartywise.Controls.Add(this.lblPartyandSupplier);
            this.GrpPartywise.Name = "GrpPartywise";
            this.GrpPartywise.TabStop = false;
            // 
            // ChkSupplierGroup
            // 
            resources.ApplyResources(this.ChkSupplierGroup, "ChkSupplierGroup");
            this.ChkSupplierGroup.Name = "ChkSupplierGroup";
            this.ChkSupplierGroup.UseVisualStyleBackColor = true;
            this.ChkSupplierGroup.CheckedChanged += new System.EventHandler(this.ChkSupplierGroup_CheckedChanged);
            // 
            // txtSupplier
            // 
            resources.ApplyResources(this.txtSupplier, "txtSupplier");
            this.txtSupplier.BackColor = System.Drawing.SystemColors.Window;
            this.txtSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplier.Format = null;
            this.txtSupplier.isAllowNegative = false;
            this.txtSupplier.isNumeric = false;
            this.txtSupplier.isTouchable = false;
            this.txtSupplier.Name = "txtSupplier";
            this.txtSupplier.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblSupplier
            // 
            resources.ApplyResources(this.lblSupplier, "lblSupplier");
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.RequiredField = false;
            // 
            // CmbSupplierGroup
            // 
            resources.ApplyResources(this.CmbSupplierGroup, "CmbSupplierGroup");
            this.CmbSupplierGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbSupplierGroup.FormattingEnabled = true;
            this.CmbSupplierGroup.Name = "CmbSupplierGroup";
            // 
            // lblPartyandSupplier
            // 
            resources.ApplyResources(this.lblPartyandSupplier, "lblPartyandSupplier");
            this.lblPartyandSupplier.Name = "lblPartyandSupplier";
            this.lblPartyandSupplier.RequiredField = false;
            // 
            // CmbPurchaseAccount
            // 
            resources.ApplyResources(this.CmbPurchaseAccount, "CmbPurchaseAccount");
            this.CmbPurchaseAccount.BackColor = System.Drawing.Color.White;
            this.CmbPurchaseAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbPurchaseAccount.FormattingEnabled = true;
            this.CmbPurchaseAccount.Name = "CmbPurchaseAccount";
            // 
            // pnlForDetail
            // 
            resources.ApplyResources(this.pnlForDetail, "pnlForDetail");
            this.pnlForDetail.BackColor = System.Drawing.Color.Transparent;
            this.pnlForDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlForDetail.Controls.Add(this.GrpUserTypewise);
            this.pnlForDetail.Controls.Add(this.GrpVoucherNumberwise);
            this.pnlForDetail.Controls.Add(this.GrpProductwise);
            this.pnlForDetail.Name = "pnlForDetail";
            // 
            // GrpUserTypewise
            // 
            resources.ApplyResources(this.GrpUserTypewise, "GrpUserTypewise");
            this.GrpUserTypewise.BackColor = System.Drawing.Color.Transparent;
            this.GrpUserTypewise.Controls.Add(this.lblUserType4);
            this.GrpUserTypewise.Controls.Add(this.lblUserType2);
            this.GrpUserTypewise.Controls.Add(this.lblUserType3);
            this.GrpUserTypewise.Controls.Add(this.txtUserType4);
            this.GrpUserTypewise.Controls.Add(this.txtUserType2);
            this.GrpUserTypewise.Controls.Add(this.txtUserType3);
            this.GrpUserTypewise.Controls.Add(this.txtUserType1);
            this.GrpUserTypewise.Controls.Add(this.lblUserType1);
            this.GrpUserTypewise.Name = "GrpUserTypewise";
            this.GrpUserTypewise.TabStop = false;
            // 
            // lblUserType4
            // 
            resources.ApplyResources(this.lblUserType4, "lblUserType4");
            this.lblUserType4.Name = "lblUserType4";
            this.lblUserType4.RequiredField = false;
            // 
            // lblUserType2
            // 
            resources.ApplyResources(this.lblUserType2, "lblUserType2");
            this.lblUserType2.Name = "lblUserType2";
            this.lblUserType2.RequiredField = false;
            // 
            // lblUserType3
            // 
            resources.ApplyResources(this.lblUserType3, "lblUserType3");
            this.lblUserType3.Name = "lblUserType3";
            this.lblUserType3.RequiredField = false;
            // 
            // txtUserType4
            // 
            resources.ApplyResources(this.txtUserType4, "txtUserType4");
            this.txtUserType4.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserType4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUserType4.Format = null;
            this.txtUserType4.isAllowNegative = false;
            this.txtUserType4.isNumeric = false;
            this.txtUserType4.isTouchable = false;
            this.txtUserType4.Name = "txtUserType4";
            this.txtUserType4.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtUserType2
            // 
            resources.ApplyResources(this.txtUserType2, "txtUserType2");
            this.txtUserType2.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserType2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUserType2.Format = null;
            this.txtUserType2.isAllowNegative = false;
            this.txtUserType2.isNumeric = false;
            this.txtUserType2.isTouchable = false;
            this.txtUserType2.Name = "txtUserType2";
            this.txtUserType2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtUserType3
            // 
            resources.ApplyResources(this.txtUserType3, "txtUserType3");
            this.txtUserType3.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserType3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUserType3.Format = null;
            this.txtUserType3.isAllowNegative = false;
            this.txtUserType3.isNumeric = false;
            this.txtUserType3.isTouchable = false;
            this.txtUserType3.Name = "txtUserType3";
            this.txtUserType3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtUserType1
            // 
            resources.ApplyResources(this.txtUserType1, "txtUserType1");
            this.txtUserType1.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserType1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUserType1.Format = null;
            this.txtUserType1.isAllowNegative = false;
            this.txtUserType1.isNumeric = false;
            this.txtUserType1.isTouchable = false;
            this.txtUserType1.Name = "txtUserType1";
            this.txtUserType1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblUserType1
            // 
            resources.ApplyResources(this.lblUserType1, "lblUserType1");
            this.lblUserType1.Name = "lblUserType1";
            this.lblUserType1.RequiredField = false;
            // 
            // GrpVoucherNumberwise
            // 
            resources.ApplyResources(this.GrpVoucherNumberwise, "GrpVoucherNumberwise");
            this.GrpVoucherNumberwise.BackColor = System.Drawing.Color.Transparent;
            this.GrpVoucherNumberwise.Controls.Add(this.txtVoucherNumber);
            this.GrpVoucherNumberwise.Controls.Add(this.lblVoucherNumber);
            this.GrpVoucherNumberwise.Name = "GrpVoucherNumberwise";
            this.GrpVoucherNumberwise.TabStop = false;
            // 
            // txtVoucherNumber
            // 
            resources.ApplyResources(this.txtVoucherNumber, "txtVoucherNumber");
            this.txtVoucherNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVoucherNumber.Format = null;
            this.txtVoucherNumber.isAllowNegative = false;
            this.txtVoucherNumber.isNumeric = false;
            this.txtVoucherNumber.isTouchable = false;
            this.txtVoucherNumber.Name = "txtVoucherNumber";
            this.txtVoucherNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblVoucherNumber
            // 
            resources.ApplyResources(this.lblVoucherNumber, "lblVoucherNumber");
            this.lblVoucherNumber.Name = "lblVoucherNumber";
            this.lblVoucherNumber.RequiredField = false;
            // 
            // GrpProductwise
            // 
            resources.ApplyResources(this.GrpProductwise, "GrpProductwise");
            this.GrpProductwise.BackColor = System.Drawing.Color.Transparent;
            this.GrpProductwise.Controls.Add(this.pnlProduct);
            this.GrpProductwise.Controls.Add(this.chkProductGroup);
            this.GrpProductwise.Controls.Add(this.CmbProductGroup);
            this.GrpProductwise.Name = "GrpProductwise";
            this.GrpProductwise.TabStop = false;
            // 
            // pnlProduct
            // 
            resources.ApplyResources(this.pnlProduct, "pnlProduct");
            this.pnlProduct.BackColor = System.Drawing.Color.Transparent;
            this.pnlProduct.Controls.Add(this.txtProductName);
            this.pnlProduct.Controls.Add(this.lblProductName);
            this.pnlProduct.Controls.Add(this.ChkIMEI);
            this.pnlProduct.Controls.Add(this.lblBatchName);
            this.pnlProduct.Controls.Add(this.txtIMEI);
            this.pnlProduct.Controls.Add(this.CmbBatchName);
            this.pnlProduct.Name = "pnlProduct";
            // 
            // txtProductName
            // 
            resources.ApplyResources(this.txtProductName, "txtProductName");
            this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProductName.Format = null;
            this.txtProductName.isAllowNegative = false;
            this.txtProductName.isNumeric = false;
            this.txtProductName.isTouchable = false;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtProductName_KeyUp);
            // 
            // lblProductName
            // 
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
            // 
            // ChkIMEI
            // 
            resources.ApplyResources(this.ChkIMEI, "ChkIMEI");
            this.ChkIMEI.Name = "ChkIMEI";
            this.ChkIMEI.UseVisualStyleBackColor = true;
            this.ChkIMEI.CheckedChanged += new System.EventHandler(this.ChkIMEI_CheckedChanged);
            // 
            // lblBatchName
            // 
            resources.ApplyResources(this.lblBatchName, "lblBatchName");
            this.lblBatchName.Name = "lblBatchName";
            this.lblBatchName.RequiredField = false;
            // 
            // txtIMEI
            // 
            resources.ApplyResources(this.txtIMEI, "txtIMEI");
            this.txtIMEI.BackColor = System.Drawing.SystemColors.Window;
            this.txtIMEI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIMEI.Format = null;
            this.txtIMEI.isAllowNegative = false;
            this.txtIMEI.isNumeric = false;
            this.txtIMEI.isTouchable = false;
            this.txtIMEI.Name = "txtIMEI";
            this.txtIMEI.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // CmbBatchName
            // 
            resources.ApplyResources(this.CmbBatchName, "CmbBatchName");
            this.CmbBatchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbBatchName.FormattingEnabled = true;
            this.CmbBatchName.Name = "CmbBatchName";
            // 
            // chkProductGroup
            // 
            resources.ApplyResources(this.chkProductGroup, "chkProductGroup");
            this.chkProductGroup.Name = "chkProductGroup";
            this.chkProductGroup.UseVisualStyleBackColor = true;
            this.chkProductGroup.CheckedChanged += new System.EventHandler(this.chkProductGroup_CheckedChanged);
            // 
            // CmbProductGroup
            // 
            resources.ApplyResources(this.CmbProductGroup, "CmbProductGroup");
            this.CmbProductGroup.BackColor = System.Drawing.Color.White;
            this.CmbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbProductGroup.FormattingEnabled = true;
            this.CmbProductGroup.Name = "CmbProductGroup";
            // 
            // pnlPeriod
            // 
            resources.ApplyResources(this.pnlPeriod, "pnlPeriod");
            this.pnlPeriod.BackColor = System.Drawing.Color.Transparent;
            this.pnlPeriod.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPeriod.Controls.Add(this.ucrDatePicker);
            this.pnlPeriod.Name = "pnlPeriod";
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            // 
            // frmMaterialReceiptReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlPeriod);
            this.Controls.Add(this.pnlForDetail);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlHead);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmMaterialReceiptReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmPurchaseReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmPurchaseReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmPurchaseReport_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmPurchaseReport_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmPurchaseReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmPurchaseReport_Load);
            this.Controls.SetChildIndex(this.pnlHead, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlForDetail, 0);
            this.Controls.SetChildIndex(this.pnlPeriod, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHead.ResumeLayout(false);
            this.pnlHead.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSanctionStatus.ResumeLayout(false);
            this.pnlSanctionStatus.PerformLayout();
            this.pnlSearchByAdvanced.ResumeLayout(false);
            this.pnlSearchByAdvanced.PerformLayout();
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.pnlSearchByCommon.ResumeLayout(false);
            this.pnlSearchByCommon.PerformLayout();
            this.pnlSearchBy.ResumeLayout(false);
            this.pnlSearchBy.PerformLayout();
            this.pnlReportFormat.ResumeLayout(false);
            this.pnlReportFormat.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.GrpAmountwise.ResumeLayout(false);
            this.GrpAmountwise.PerformLayout();
            this.GrpPartywise.ResumeLayout(false);
            this.GrpPartywise.PerformLayout();
            this.pnlForDetail.ResumeLayout(false);
            this.GrpUserTypewise.ResumeLayout(false);
            this.GrpUserTypewise.PerformLayout();
            this.GrpVoucherNumberwise.ResumeLayout(false);
            this.GrpVoucherNumberwise.PerformLayout();
            this.GrpProductwise.ResumeLayout(false);
            this.GrpProductwise.PerformLayout();
            this.pnlProduct.ResumeLayout(false);
            this.pnlProduct.PerformLayout();
            this.pnlPeriod.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlHead;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchByAdvanced;
        private atACCFramework.UserControls.atRadioButton rbtVoucherNowise;
        private atACCFramework.UserControls.atRadioButton rbtProductwise;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private atACCFramework.UserControls.atRadioButton rbtSummarised;
        private atACCFramework.UserControls.atRadioButton rbtDetailed;
        private atACCFramework.UserControls.atPanel pnlSearchByCommon;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton rbtCashPurchase;
        private atACCFramework.UserControls.atRadioButton rbtCreditPurchase;
        private atACCFramework.UserControls.atPanel pnlSearchBy;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atPanel pnlReportFormat;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox GrpAmountwise;
        private atACCFramework.UserControls.atLabel lblTo;
        private atACCFramework.UserControls.atLabel lblFrom;
        private atACCFramework.UserControls.TextBoxExt txtAmountTo;
        private atACCFramework.UserControls.TextBoxExt txtAmountFrom;
        private atACCFramework.UserControls.atLabel lblPurchaseType;
        private atACCFramework.UserControls.atLabel lblRemarks;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.ComboBoxExt CmbPurchaseType;
        private atACCFramework.UserControls.atLabel lblAnalysisType;
        private atACCFramework.UserControls.ComboBoxExt CmbAnalysisType;
        private atACCFramework.UserControls.atLabel lblPurchaseAccount;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.ComboBoxExt CmbBranchName;
        private atACCFramework.UserControls.atGroupBox GrpPartywise;
        private atACCFramework.UserControls.atCheckBox ChkSupplierGroup;
        private atACCFramework.UserControls.TextBoxExt txtSupplier;
        private atACCFramework.UserControls.atLabel lblSupplier;
        private atACCFramework.UserControls.ComboBoxExt CmbSupplierGroup;
        private atACCFramework.UserControls.ComboBoxExt CmbPurchaseAccount;
        private atACCFramework.UserControls.atPanel pnlForDetail;
        private atACCFramework.UserControls.atGroupBox GrpUserTypewise;
        private atACCFramework.UserControls.atLabel lblUserType4;
        private atACCFramework.UserControls.atLabel lblUserType2;
        private atACCFramework.UserControls.atLabel lblUserType3;
        private atACCFramework.UserControls.TextBoxExt txtUserType4;
        private atACCFramework.UserControls.TextBoxExt txtUserType2;
        private atACCFramework.UserControls.TextBoxExt txtUserType3;
        private atACCFramework.UserControls.TextBoxExt txtUserType1;
        private atACCFramework.UserControls.atLabel lblUserType1;
        private atACCFramework.UserControls.atGroupBox GrpVoucherNumberwise;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNumber;
        private atACCFramework.UserControls.atLabel lblVoucherNumber;
        private atACCFramework.UserControls.atGroupBox GrpProductwise;
        private atACCFramework.UserControls.atPanel pnlProduct;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atLabel lblProductName;
        private atACCFramework.UserControls.atCheckBox ChkIMEI;
        private atACCFramework.UserControls.atLabel lblBatchName;
        private atACCFramework.UserControls.TextBoxExt txtIMEI;
        private atACCFramework.UserControls.ComboBoxExt CmbBatchName;
        private atACCFramework.UserControls.atCheckBox chkProductGroup;
        private atACCFramework.UserControls.ComboBoxExt CmbProductGroup;
        private atACCFramework.UserControls.atPanel pnlPeriod;
        private atACCFramework.UserControls.atLabel lblPartysVoucherNumber;
        private atACCFramework.UserControls.TextBoxExt txtPartysVoucherNumber;
        private atACCFramework.UserControls.atDateTimePicker dtpPartysVoucherDate;
        private atACCFramework.UserControls.atPanel pnlSanctionStatus;
        private atACCFramework.UserControls.atRadioButton rbtNonSactioned;
        private atACCFramework.UserControls.atRadioButton rbtSanctioned;
        private atACCFramework.UserControls.atRadioButton rbtAllForSanctionedOrNot;
        private atACCFramework.UserControls.atLabel lblPartyandSupplier;
        private atACCFramework.UserControls.atCheckBox ChkPartysVoucherDate;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;

    }
}