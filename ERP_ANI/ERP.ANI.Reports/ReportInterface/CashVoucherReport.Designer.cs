namespace atACC.ANI.Reports
{
    partial class CashVoucherReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CashVoucherReport));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.rbtAllForSanctionedOrNot = new atACCFramework.UserControls.atRadioButton();
            this.rbtNotSanctioned = new atACCFramework.UserControls.atRadioButton();
            this.rbtSanctioned = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtAccountGroup = new atACCFramework.UserControls.atRadioButton();
            this.rbtAccountLedger = new atACCFramework.UserControls.atRadioButton();
            this.rbtCashReceipt = new atACCFramework.UserControls.atRadioButton();
            this.rbtCashPayment = new atACCFramework.UserControls.atRadioButton();
            this.rbtDetailed = new atACCFramework.UserControls.atRadioButton();
            this.rbtSummarised = new atACCFramework.UserControls.atRadioButton();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.GrpAmountwise = new atACCFramework.UserControls.atGroupBox();
            this.lblTo = new atACCFramework.UserControls.atLabel();
            this.lblFrom = new atACCFramework.UserControls.atLabel();
            this.txtAmountTo = new atACCFramework.UserControls.TextBoxExt();
            this.txtAmountFrom = new atACCFramework.UserControls.TextBoxExt();
            this.grpCommon = new atACCFramework.UserControls.atGroupBox();
            this.cmbCashier = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCashier = new atACCFramework.UserControls.atLabel();
            this.lblTransactionType = new atACCFramework.UserControls.atLabel();
            this.lblVoucherNumber = new atACCFramework.UserControls.atLabel();
            this.cmbTransactionType = new atACCFramework.UserControls.ComboBoxExt();
            this.txtVoucherNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblAnalysisType = new atACCFramework.UserControls.atLabel();
            this.cmbAnalysisType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCashAccount = new atACCFramework.UserControls.atLabel();
            this.cmbCashAccount = new atACCFramework.UserControls.ComboBoxExt();
            this.grpLedger = new atACCFramework.UserControls.atGroupBox();
            this.lblAccountGroup = new atACCFramework.UserControls.atLabel();
            this.cmbAccountGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblAccountLedger = new atACCFramework.UserControls.atLabel();
            this.cmbAccountLedger = new atACCFramework.UserControls.ComboBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlCurrencyCriteria = new atACCFramework.UserControls.atPanel();
            this.rbtTransaction = new atACCFramework.UserControls.atRadioButton();
            this.lblCurrency = new atACCFramework.UserControls.atLabel();
            this.button2 = new System.Windows.Forms.Button();
            this.rbtCompany = new atACCFramework.UserControls.atRadioButton();
            this.button3 = new System.Windows.Forms.Button();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.atPanel2 = new atACCFramework.UserControls.atPanel();
            this.pnlSearchCriteria = new atACCFramework.UserControls.atPanel();
            this.btnSeperator5 = new System.Windows.Forms.Button();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.rbtDetailed_2 = new atACCFramework.UserControls.atRadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.GrpAmountwise.SuspendLayout();
            this.grpCommon.SuspendLayout();
            this.grpLedger.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlCurrencyCriteria.SuspendLayout();
            this.atPanel1.SuspendLayout();
            this.atPanel2.SuspendLayout();
            this.pnlSearchCriteria.SuspendLayout();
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
            // rbtAllForSanctionedOrNot
            // 
            resources.ApplyResources(this.rbtAllForSanctionedOrNot, "rbtAllForSanctionedOrNot");
            this.rbtAllForSanctionedOrNot.Checked = true;
            this.rbtAllForSanctionedOrNot.Name = "rbtAllForSanctionedOrNot";
            this.rbtAllForSanctionedOrNot.TabStop = true;
            this.rbtAllForSanctionedOrNot.UseVisualStyleBackColor = true;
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
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            // 
            // rbtAccountGroup
            // 
            resources.ApplyResources(this.rbtAccountGroup, "rbtAccountGroup");
            this.rbtAccountGroup.Name = "rbtAccountGroup";
            this.rbtAccountGroup.UseVisualStyleBackColor = true;
            this.rbtAccountGroup.CheckedChanged += new System.EventHandler(this.rbtAccountGroup_CheckedChanged);
            // 
            // rbtAccountLedger
            // 
            resources.ApplyResources(this.rbtAccountLedger, "rbtAccountLedger");
            this.rbtAccountLedger.Name = "rbtAccountLedger";
            this.rbtAccountLedger.UseVisualStyleBackColor = true;
            this.rbtAccountLedger.CheckedChanged += new System.EventHandler(this.rbtAccountLedger_CheckedChanged);
            // 
            // rbtCashReceipt
            // 
            resources.ApplyResources(this.rbtCashReceipt, "rbtCashReceipt");
            this.rbtCashReceipt.Checked = true;
            this.rbtCashReceipt.Name = "rbtCashReceipt";
            this.rbtCashReceipt.TabStop = true;
            this.rbtCashReceipt.UseVisualStyleBackColor = true;
            this.rbtCashReceipt.CheckedChanged += new System.EventHandler(this.rbtCashReceipt_CheckedChanged);
            // 
            // rbtCashPayment
            // 
            resources.ApplyResources(this.rbtCashPayment, "rbtCashPayment");
            this.rbtCashPayment.Name = "rbtCashPayment";
            this.rbtCashPayment.UseVisualStyleBackColor = true;
            // 
            // rbtDetailed
            // 
            resources.ApplyResources(this.rbtDetailed, "rbtDetailed");
            this.rbtDetailed.Name = "rbtDetailed";
            this.rbtDetailed.UseVisualStyleBackColor = true;
            this.rbtDetailed.CheckedChanged += new System.EventHandler(this.rbtDetailed_CheckedChanged);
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.GrpAmountwise);
            this.pnlMain.Controls.Add(this.grpCommon);
            this.pnlMain.Controls.Add(this.grpLedger);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Name = "pnlMain";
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
            this.lblTo.Editable = false;
            this.lblTo.Edited = false;
            resources.ApplyResources(this.lblTo, "lblTo");
            this.lblTo.Name = "lblTo";
            this.lblTo.RequiredField = false;
            // 
            // lblFrom
            // 
            this.lblFrom.Editable = false;
            this.lblFrom.Edited = false;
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
            this.txtAmountTo.isReverseSign = false;
            this.txtAmountTo.isTouchable = false;
            this.txtAmountTo.Name = "txtAmountTo";
            this.txtAmountTo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAmountTo.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtAmountFrom
            // 
            this.txtAmountFrom.BackColor = System.Drawing.SystemColors.Window;
            this.txtAmountFrom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtAmountFrom, "txtAmountFrom");
            this.txtAmountFrom.Format = null;
            this.txtAmountFrom.isAllowNegative = false;
            this.txtAmountFrom.isAllowSpecialChar = false;
            this.txtAmountFrom.isNumbersOnly = false;
            this.txtAmountFrom.isNumeric = true;
            this.txtAmountFrom.isReverseSign = false;
            this.txtAmountFrom.isTouchable = false;
            this.txtAmountFrom.Name = "txtAmountFrom";
            this.txtAmountFrom.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAmountFrom.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // grpCommon
            // 
            resources.ApplyResources(this.grpCommon, "grpCommon");
            this.grpCommon.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon.Controls.Add(this.cmbCashier);
            this.grpCommon.Controls.Add(this.lblCashier);
            this.grpCommon.Controls.Add(this.lblTransactionType);
            this.grpCommon.Controls.Add(this.lblVoucherNumber);
            this.grpCommon.Controls.Add(this.cmbTransactionType);
            this.grpCommon.Controls.Add(this.txtVoucherNumber);
            this.grpCommon.Controls.Add(this.lblAnalysisType);
            this.grpCommon.Controls.Add(this.cmbAnalysisType);
            this.grpCommon.Controls.Add(this.lblBranchName);
            this.grpCommon.Controls.Add(this.cmbBranchName);
            this.grpCommon.Controls.Add(this.lblCashAccount);
            this.grpCommon.Controls.Add(this.cmbCashAccount);
            this.grpCommon.Name = "grpCommon";
            this.grpCommon.TabStop = false;
            // 
            // cmbCashier
            // 
            resources.ApplyResources(this.cmbCashier, "cmbCashier");
            this.cmbCashier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCashier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCashier.DropDownHeight = 300;
            this.cmbCashier.FormattingEnabled = true;
            this.cmbCashier.Name = "cmbCashier";
            // 
            // lblCashier
            // 
            resources.ApplyResources(this.lblCashier, "lblCashier");
            this.lblCashier.Editable = false;
            this.lblCashier.Edited = false;
            this.lblCashier.Name = "lblCashier";
            this.lblCashier.RequiredField = false;
            // 
            // lblTransactionType
            // 
            resources.ApplyResources(this.lblTransactionType, "lblTransactionType");
            this.lblTransactionType.Editable = false;
            this.lblTransactionType.Edited = false;
            this.lblTransactionType.Name = "lblTransactionType";
            this.lblTransactionType.RequiredField = false;
            // 
            // lblVoucherNumber
            // 
            resources.ApplyResources(this.lblVoucherNumber, "lblVoucherNumber");
            this.lblVoucherNumber.Editable = false;
            this.lblVoucherNumber.Edited = false;
            this.lblVoucherNumber.Name = "lblVoucherNumber";
            this.lblVoucherNumber.RequiredField = false;
            // 
            // cmbTransactionType
            // 
            this.cmbTransactionType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTransactionType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTransactionType.DropDownHeight = 300;
            this.cmbTransactionType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbTransactionType, "cmbTransactionType");
            this.cmbTransactionType.FormattingEnabled = true;
            this.cmbTransactionType.Name = "cmbTransactionType";
            // 
            // txtVoucherNumber
            // 
            resources.ApplyResources(this.txtVoucherNumber, "txtVoucherNumber");
            this.txtVoucherNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVoucherNumber.Format = null;
            this.txtVoucherNumber.isAllowNegative = false;
            this.txtVoucherNumber.isAllowSpecialChar = false;
            this.txtVoucherNumber.isNumbersOnly = false;
            this.txtVoucherNumber.isNumeric = false;
            this.txtVoucherNumber.isReverseSign = false;
            this.txtVoucherNumber.isTouchable = false;
            this.txtVoucherNumber.Name = "txtVoucherNumber";
            this.txtVoucherNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtVoucherNumber.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            this.cmbBranchName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranchName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranchName.DropDownHeight = 300;
            this.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbBranchName, "cmbBranchName");
            this.cmbBranchName.FormattingEnabled = true;
            this.cmbBranchName.Name = "cmbBranchName";
            // 
            // lblCashAccount
            // 
            resources.ApplyResources(this.lblCashAccount, "lblCashAccount");
            this.lblCashAccount.Editable = false;
            this.lblCashAccount.Edited = false;
            this.lblCashAccount.Name = "lblCashAccount";
            this.lblCashAccount.RequiredField = false;
            // 
            // cmbCashAccount
            // 
            this.cmbCashAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCashAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCashAccount.DropDownHeight = 300;
            resources.ApplyResources(this.cmbCashAccount, "cmbCashAccount");
            this.cmbCashAccount.FormattingEnabled = true;
            this.cmbCashAccount.Name = "cmbCashAccount";
            // 
            // grpLedger
            // 
            resources.ApplyResources(this.grpLedger, "grpLedger");
            this.grpLedger.BackColor = System.Drawing.Color.Transparent;
            this.grpLedger.Controls.Add(this.lblAccountGroup);
            this.grpLedger.Controls.Add(this.cmbAccountGroup);
            this.grpLedger.Controls.Add(this.lblAccountLedger);
            this.grpLedger.Controls.Add(this.cmbAccountLedger);
            this.grpLedger.Name = "grpLedger";
            this.grpLedger.TabStop = false;
            // 
            // lblAccountGroup
            // 
            resources.ApplyResources(this.lblAccountGroup, "lblAccountGroup");
            this.lblAccountGroup.Editable = false;
            this.lblAccountGroup.Edited = false;
            this.lblAccountGroup.Name = "lblAccountGroup";
            this.lblAccountGroup.RequiredField = false;
            // 
            // cmbAccountGroup
            // 
            this.cmbAccountGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAccountGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAccountGroup.DropDownHeight = 300;
            resources.ApplyResources(this.cmbAccountGroup, "cmbAccountGroup");
            this.cmbAccountGroup.FormattingEnabled = true;
            this.cmbAccountGroup.Name = "cmbAccountGroup";
            // 
            // lblAccountLedger
            // 
            resources.ApplyResources(this.lblAccountLedger, "lblAccountLedger");
            this.lblAccountLedger.Editable = false;
            this.lblAccountLedger.Edited = false;
            this.lblAccountLedger.Name = "lblAccountLedger";
            this.lblAccountLedger.RequiredField = false;
            // 
            // cmbAccountLedger
            // 
            this.cmbAccountLedger.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAccountLedger.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAccountLedger.DropDownHeight = 300;
            resources.ApplyResources(this.cmbAccountLedger, "cmbAccountLedger");
            this.cmbAccountLedger.FormattingEnabled = true;
            this.cmbAccountLedger.Name = "cmbAccountLedger";
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 0);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 997);
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.rbtDetailed_2);
            this.pnlOptionalBar.Controls.Add(this.pnlCurrencyCriteria);
            this.pnlOptionalBar.Controls.Add(this.atPanel1);
            this.pnlOptionalBar.Controls.Add(this.rbtDetailed);
            this.pnlOptionalBar.Controls.Add(this.rbtSummarised);
            this.pnlOptionalBar.Controls.Add(this.atPanel2);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchCriteria);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator3);
            this.pnlOptionalBar.Controls.Add(this.atLabel2);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator1);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlCurrencyCriteria
            // 
            this.pnlCurrencyCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCurrencyCriteria.Controls.Add(this.rbtTransaction);
            this.pnlCurrencyCriteria.Controls.Add(this.lblCurrency);
            this.pnlCurrencyCriteria.Controls.Add(this.button2);
            this.pnlCurrencyCriteria.Controls.Add(this.rbtCompany);
            this.pnlCurrencyCriteria.Controls.Add(this.button3);
            resources.ApplyResources(this.pnlCurrencyCriteria, "pnlCurrencyCriteria");
            this.pnlCurrencyCriteria.Name = "pnlCurrencyCriteria";
            // 
            // rbtTransaction
            // 
            resources.ApplyResources(this.rbtTransaction, "rbtTransaction");
            this.rbtTransaction.Name = "rbtTransaction";
            this.rbtTransaction.UseVisualStyleBackColor = true;
            // 
            // lblCurrency
            // 
            resources.ApplyResources(this.lblCurrency, "lblCurrency");
            this.lblCurrency.Editable = false;
            this.lblCurrency.Edited = false;
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.RequiredField = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.LightGray;
            this.button2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button2, "button2");
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // rbtCompany
            // 
            resources.ApplyResources(this.rbtCompany, "rbtCompany");
            this.rbtCompany.Checked = true;
            this.rbtCompany.Name = "rbtCompany";
            this.rbtCompany.TabStop = true;
            this.rbtCompany.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.LightGray;
            this.button3.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button3, "button3");
            this.button3.Name = "button3";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.rbtCashReceipt);
            this.atPanel1.Controls.Add(this.rbtCashPayment);
            this.atPanel1.Controls.Add(this.btnSeperator2);
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.Name = "atPanel1";
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // atPanel2
            // 
            this.atPanel2.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel2.Controls.Add(this.rbtNotSanctioned);
            this.atPanel2.Controls.Add(this.rbtSanctioned);
            this.atPanel2.Controls.Add(this.rbtAllForSanctionedOrNot);
            resources.ApplyResources(this.atPanel2, "atPanel2");
            this.atPanel2.Name = "atPanel2";
            // 
            // pnlSearchCriteria
            // 
            this.pnlSearchCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchCriteria.Controls.Add(this.rbtAccountGroup);
            this.pnlSearchCriteria.Controls.Add(this.rbtAll);
            this.pnlSearchCriteria.Controls.Add(this.rbtAccountLedger);
            this.pnlSearchCriteria.Controls.Add(this.btnSeperator5);
            this.pnlSearchCriteria.Controls.Add(this.btnSeperator4);
            this.pnlSearchCriteria.Controls.Add(this.atLabel1);
            resources.ApplyResources(this.pnlSearchCriteria, "pnlSearchCriteria");
            this.pnlSearchCriteria.Name = "pnlSearchCriteria";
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
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // btnSeperator3
            // 
            this.btnSeperator3.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator3.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator3, "btnSeperator3");
            this.btnSeperator3.Name = "btnSeperator3";
            this.btnSeperator3.UseVisualStyleBackColor = false;
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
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
            // rbtDetailed_2
            // 
            resources.ApplyResources(this.rbtDetailed_2, "rbtDetailed_2");
            this.rbtDetailed_2.Name = "rbtDetailed_2";
            this.rbtDetailed_2.UseVisualStyleBackColor = true;
            this.rbtDetailed_2.CheckedChanged += new System.EventHandler(this.rbtDetailed_CheckedChanged);
            // 
            // CashVoucherReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "CashVoucherReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.CashVoucherReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.CashVoucherReport_atDesignClick);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.CashVoucherReport_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.CashVoucherReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.CashVoucherReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.GrpAmountwise.ResumeLayout(false);
            this.GrpAmountwise.PerformLayout();
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.grpLedger.ResumeLayout(false);
            this.grpLedger.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlCurrencyCriteria.ResumeLayout(false);
            this.pnlCurrencyCriteria.PerformLayout();
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            this.atPanel2.ResumeLayout(false);
            this.atPanel2.PerformLayout();
            this.pnlSearchCriteria.ResumeLayout(false);
            this.pnlSearchCriteria.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atRadioButton rbtDetailed;
        private atACCFramework.UserControls.atRadioButton rbtSummarised;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atLabel lblVoucherNumber;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNumber;
        private atACCFramework.UserControls.atRadioButton rbtAccountLedger;
        private atACCFramework.UserControls.atRadioButton rbtCashReceipt;
        private atACCFramework.UserControls.atRadioButton rbtCashPayment;
        private atACCFramework.UserControls.atGroupBox grpLedger;
        private atACCFramework.UserControls.atGroupBox grpCommon;
        private atACCFramework.UserControls.atLabel lblCashAccount;
        private atACCFramework.UserControls.ComboBoxExt cmbCashAccount;
        private atACCFramework.UserControls.atLabel lblAccountGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbAccountGroup;
        private atACCFramework.UserControls.atLabel lblAccountLedger;
        private atACCFramework.UserControls.ComboBoxExt cmbAccountLedger;
        private atACCFramework.UserControls.atRadioButton rbtAccountGroup;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton rbtAllForSanctionedOrNot;
        private atACCFramework.UserControls.atRadioButton rbtNotSanctioned;
        private atACCFramework.UserControls.atRadioButton rbtSanctioned;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
        private atACCFramework.UserControls.atLabel lblAnalysisType;
        private atACCFramework.UserControls.ComboBoxExt cmbAnalysisType;
        private atACCFramework.UserControls.atGroupBox GrpAmountwise;
        private atACCFramework.UserControls.atLabel lblTo;
        private atACCFramework.UserControls.atLabel lblFrom;
        private atACCFramework.UserControls.TextBoxExt txtAmountTo;
        private atACCFramework.UserControls.TextBoxExt txtAmountFrom;
        private atACCFramework.UserControls.ComboBoxExt cmbTransactionType;
        private atACCFramework.UserControls.atLabel lblTransactionType;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel atPanel2;
        private atACCFramework.UserControls.atPanel pnlSearchCriteria;
        private System.Windows.Forms.Button btnSeperator5;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.Button btnSeperator3;
        private atACCFramework.UserControls.atLabel atLabel2;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atPanel pnlCurrencyCriteria;
        private atACCFramework.UserControls.atRadioButton rbtTransaction;
        private atACCFramework.UserControls.atLabel lblCurrency;
        private System.Windows.Forms.Button button2;
        private atACCFramework.UserControls.atRadioButton rbtCompany;
        private System.Windows.Forms.Button button3;
        private atACCFramework.UserControls.ComboBoxExt cmbCashier;
        private atACCFramework.UserControls.atLabel lblCashier;
        private atACCFramework.UserControls.atRadioButton rbtDetailed_2;
    }
}