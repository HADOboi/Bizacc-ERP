namespace atACC.ANI.Transactions
{
    partial class BankReceiptView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle30 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle25 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle26 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle27 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle28 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle29 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BankReceiptView));
            this.pnlHeader3 = new atACCFramework.UserControls.atPanel();
            this.btnGroupAllocation = new atACCFramework.UserControls.atButton();
            this.cmbAccountGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblAccountGroup = new atACCFramework.UserControls.atLabel();
            this.btnSearch = new atACCFramework.UserControls.atButton();
            this.lblMobileReceiptVoucherNo = new atACCFramework.UserControls.atLabel();
            this.lblMobileReceiptNo = new atACCFramework.UserControls.atLabel();
            this.btnNewCashier = new atACCFramework.UserControls.atButton();
            this.cmbCashier = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCashier = new atACCFramework.UserControls.atLabel();
            this.btnAnalysis = new atACCFramework.UserControls.atButton();
            this.lblComments = new atACCFramework.UserControls.atLabel();
            this.txtExRate = new atACCFramework.UserControls.TextBoxExt();
            this.lblExRate = new atACCFramework.UserControls.atLabel();
            this.txtComments = new atACCFramework.UserControls.TextBoxExt();
            this.cmbCurrency = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbReceiptType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCurrency = new atACCFramework.UserControls.atLabel();
            this.cmbBankAccount = new atACCFramework.UserControls.ComboBoxExt();
            this.lblReceiptType = new atACCFramework.UserControls.atLabel();
            this.lblBankAccount = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.pnlDetail = new atACCFramework.UserControls.atPanel();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.col_SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Account = new atACCFramework.UserControls.DataGridViewComboBoxColumnExt();
            this.col_Narration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Ramarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_OldBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_InclusiveAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Discount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_GSTSlab = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_VATSlab = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_TAX1Slab = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_TAX2Slab = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Tax3Slab = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_CGSTPercentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_CGSTAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SGSTPercentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SGSTAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_IGSTPercentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_IGSTAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VATPercentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VATAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Tax1Percentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TAX1Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Tax2Percentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TAX2Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Tax3Percentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TAX3Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_InstrumentType = new atACCFramework.UserControls.DataGridViewComboBoxColumnExt();
            this.col_InstrumentNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_InstrumentDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.colInstStatus = new atACCFramework.UserControls.DataGridViewComboBoxColumnExt();
            this.col_CardType = new atACCFramework.UserControls.DataGridViewComboBoxColumnExt();
            this.colSubmittedDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.col_NetAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_AllocationButton = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlTotals = new atACCFramework.UserControls.atPanel();
            this.txtTotalTax = new atACCFramework.UserControls.TextBoxNormal();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblTotalTax = new atACCFramework.UserControls.TaxLabel();
            this.lblGross = new atACCFramework.UserControls.atNumericLabel();
            this.grosscap = new atACCFramework.UserControls.atLabel();
            this.atlblTot = new atACCFramework.UserControls.atLabel();
            this.lblGrandTotal = new atACCFramework.UserControls.atNumericLabel();
            this.bindBankVoucherDTL = new System.Windows.Forms.BindingSource(this.components);
            this.chkAdvance = new atACCFramework.UserControls.atCheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.pnlHeader3.SuspendLayout();
            this.pnlDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.pnlTotals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindBankVoucherDTL)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblGrandTotal);
            this.panel1.Controls.Add(this.atlblTot);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.SetChildIndex(this.atlblTot, 0);
            this.panel1.Controls.SetChildIndex(this.lblGrandTotal, 0);
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
            // 
            // pnlHeader3
            // 
            resources.ApplyResources(this.pnlHeader3, "pnlHeader3");
            this.pnlHeader3.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeader3.Controls.Add(this.chkAdvance);
            this.pnlHeader3.Controls.Add(this.btnGroupAllocation);
            this.pnlHeader3.Controls.Add(this.cmbAccountGroup);
            this.pnlHeader3.Controls.Add(this.lblAccountGroup);
            this.pnlHeader3.Controls.Add(this.btnSearch);
            this.pnlHeader3.Controls.Add(this.lblMobileReceiptVoucherNo);
            this.pnlHeader3.Controls.Add(this.lblMobileReceiptNo);
            this.pnlHeader3.Controls.Add(this.btnNewCashier);
            this.pnlHeader3.Controls.Add(this.cmbCashier);
            this.pnlHeader3.Controls.Add(this.lblCashier);
            this.pnlHeader3.Controls.Add(this.btnAnalysis);
            this.pnlHeader3.Controls.Add(this.lblComments);
            this.pnlHeader3.Controls.Add(this.txtExRate);
            this.pnlHeader3.Controls.Add(this.lblExRate);
            this.pnlHeader3.Controls.Add(this.txtComments);
            this.pnlHeader3.Controls.Add(this.cmbCurrency);
            this.pnlHeader3.Controls.Add(this.cmbReceiptType);
            this.pnlHeader3.Controls.Add(this.lblCurrency);
            this.pnlHeader3.Controls.Add(this.cmbBankAccount);
            this.pnlHeader3.Controls.Add(this.lblReceiptType);
            this.pnlHeader3.Controls.Add(this.lblBankAccount);
            this.pnlHeader3.Name = "pnlHeader3";
            // 
            // btnGroupAllocation
            // 
            resources.ApplyResources(this.btnGroupAllocation, "btnGroupAllocation");
            this.btnGroupAllocation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnGroupAllocation.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnGroupAllocation.FlatAppearance.BorderSize = 0;
            this.btnGroupAllocation.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnGroupAllocation.ForeColor = System.Drawing.Color.White;
            this.btnGroupAllocation.Name = "btnGroupAllocation";
            this.btnGroupAllocation.TabStop = false;
            this.btnGroupAllocation.UseVisualStyleBackColor = false;
            this.btnGroupAllocation.Click += new System.EventHandler(this.btnGroupAllocation_Click);
            // 
            // cmbAccountGroup
            // 
            resources.ApplyResources(this.cmbAccountGroup, "cmbAccountGroup");
            this.cmbAccountGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAccountGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAccountGroup.DropDownHeight = 300;
            this.cmbAccountGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAccountGroup.FormattingEnabled = true;
            this.cmbAccountGroup.Name = "cmbAccountGroup";
            // 
            // lblAccountGroup
            // 
            resources.ApplyResources(this.lblAccountGroup, "lblAccountGroup");
            this.lblAccountGroup.Editable = false;
            this.lblAccountGroup.Edited = false;
            this.lblAccountGroup.Name = "lblAccountGroup";
            this.lblAccountGroup.RequiredField = false;
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.TabStop = false;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblMobileReceiptVoucherNo
            // 
            this.lblMobileReceiptVoucherNo.Editable = false;
            this.lblMobileReceiptVoucherNo.Edited = false;
            resources.ApplyResources(this.lblMobileReceiptVoucherNo, "lblMobileReceiptVoucherNo");
            this.lblMobileReceiptVoucherNo.Name = "lblMobileReceiptVoucherNo";
            this.lblMobileReceiptVoucherNo.RequiredField = false;
            // 
            // lblMobileReceiptNo
            // 
            resources.ApplyResources(this.lblMobileReceiptNo, "lblMobileReceiptNo");
            this.lblMobileReceiptNo.Editable = false;
            this.lblMobileReceiptNo.Edited = false;
            this.lblMobileReceiptNo.Name = "lblMobileReceiptNo";
            this.lblMobileReceiptNo.RequiredField = false;
            // 
            // btnNewCashier
            // 
            resources.ApplyResources(this.btnNewCashier, "btnNewCashier");
            this.btnNewCashier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewCashier.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnNewCashier.FlatAppearance.BorderSize = 0;
            this.btnNewCashier.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnNewCashier.ForeColor = System.Drawing.Color.White;
            this.btnNewCashier.Name = "btnNewCashier";
            this.btnNewCashier.TabStop = false;
            this.btnNewCashier.Tag = "";
            this.btnNewCashier.UseVisualStyleBackColor = false;
            this.btnNewCashier.Click += new System.EventHandler(this.btnNewCashier_Click);
            // 
            // cmbCashier
            // 
            resources.ApplyResources(this.cmbCashier, "cmbCashier");
            this.cmbCashier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCashier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCashier.DropDownHeight = 300;
            this.cmbCashier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCashier.FormattingEnabled = true;
            this.cmbCashier.Name = "cmbCashier";
            this.cmbCashier.SelectedIndexChanged += new System.EventHandler(this.cmbCashier_SelectedIndexChanged);
            // 
            // lblCashier
            // 
            resources.ApplyResources(this.lblCashier, "lblCashier");
            this.lblCashier.Editable = false;
            this.lblCashier.Edited = false;
            this.lblCashier.Name = "lblCashier";
            this.lblCashier.RequiredField = false;
            // 
            // btnAnalysis
            // 
            resources.ApplyResources(this.btnAnalysis, "btnAnalysis");
            this.btnAnalysis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAnalysis.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAnalysis.FlatAppearance.BorderSize = 0;
            this.btnAnalysis.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnAnalysis.ForeColor = System.Drawing.Color.White;
            this.btnAnalysis.Name = "btnAnalysis";
            this.btnAnalysis.TabStop = false;
            this.btnAnalysis.UseVisualStyleBackColor = false;
            this.btnAnalysis.Click += new System.EventHandler(this.btnAnalysis_Click);
            // 
            // lblComments
            // 
            resources.ApplyResources(this.lblComments, "lblComments");
            this.lblComments.Editable = false;
            this.lblComments.Edited = false;
            this.lblComments.Name = "lblComments";
            this.lblComments.RequiredField = false;
            // 
            // txtExRate
            // 
            resources.ApplyResources(this.txtExRate, "txtExRate");
            this.txtExRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtExRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtExRate.Format = null;
            this.txtExRate.isAllowNegative = false;
            this.txtExRate.isAllowSpecialChar = false;
            this.txtExRate.isNumbersOnly = false;
            this.txtExRate.isNumeric = true;
            this.txtExRate.isReverseSign = false;
            this.txtExRate.isTouchable = false;
            this.txtExRate.Name = "txtExRate";
            this.txtExRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtExRate.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtExRate.Enter += new System.EventHandler(this.txtExRate_Enter);
            this.txtExRate.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtExRate_KeyUp);
            // 
            // lblExRate
            // 
            resources.ApplyResources(this.lblExRate, "lblExRate");
            this.lblExRate.Editable = false;
            this.lblExRate.Edited = false;
            this.lblExRate.Name = "lblExRate";
            this.lblExRate.RequiredField = false;
            // 
            // txtComments
            // 
            resources.ApplyResources(this.txtComments, "txtComments");
            this.txtComments.BackColor = System.Drawing.SystemColors.Window;
            this.txtComments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtComments.Format = null;
            this.txtComments.isAllowNegative = false;
            this.txtComments.isAllowSpecialChar = false;
            this.txtComments.isNumbersOnly = false;
            this.txtComments.isNumeric = false;
            this.txtComments.isReverseSign = false;
            this.txtComments.isTouchable = false;
            this.txtComments.Name = "txtComments";
            this.txtComments.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtComments.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbCurrency
            // 
            resources.ApplyResources(this.cmbCurrency, "cmbCurrency");
            this.cmbCurrency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCurrency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCurrency.DropDownHeight = 300;
            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCurrency.FormattingEnabled = true;
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.SelectedIndexChanged += new System.EventHandler(this.cmbCurrency_SelectedIndexChanged);
            // 
            // cmbReceiptType
            // 
            resources.ApplyResources(this.cmbReceiptType, "cmbReceiptType");
            this.cmbReceiptType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbReceiptType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbReceiptType.DropDownHeight = 300;
            this.cmbReceiptType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReceiptType.FormattingEnabled = true;
            this.cmbReceiptType.Name = "cmbReceiptType";
            this.cmbReceiptType.SelectedIndexChanged += new System.EventHandler(this.cmbReceiptType_SelectedIndexChanged);
            // 
            // lblCurrency
            // 
            resources.ApplyResources(this.lblCurrency, "lblCurrency");
            this.lblCurrency.Editable = false;
            this.lblCurrency.Edited = false;
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.RequiredField = false;
            // 
            // cmbBankAccount
            // 
            resources.ApplyResources(this.cmbBankAccount, "cmbBankAccount");
            this.cmbBankAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBankAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBankAccount.DropDownHeight = 300;
            this.cmbBankAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBankAccount.FormattingEnabled = true;
            this.cmbBankAccount.Name = "cmbBankAccount";
            // 
            // lblReceiptType
            // 
            resources.ApplyResources(this.lblReceiptType, "lblReceiptType");
            this.lblReceiptType.Editable = false;
            this.lblReceiptType.Edited = false;
            this.lblReceiptType.Name = "lblReceiptType";
            this.lblReceiptType.RequiredField = false;
            // 
            // lblBankAccount
            // 
            resources.ApplyResources(this.lblBankAccount, "lblBankAccount");
            this.lblBankAccount.Editable = false;
            this.lblBankAccount.Edited = false;
            this.lblBankAccount.Name = "lblBankAccount";
            this.lblBankAccount.RequiredField = false;
            // 
            // txtVoucherNo
            // 
            this.txtVoucherNo.BackColor = System.Drawing.Color.Transparent;
            this.txtVoucherNo.DataSource = null;
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.SelectedIndex = -1;
            this.txtVoucherNo.SelectedItem = null;
            this.txtVoucherNo.TabStop = false;
            // 
            // lblVoucherDate
            // 
            resources.ApplyResources(this.lblVoucherDate, "lblVoucherDate");
            this.lblVoucherDate.Editable = false;
            this.lblVoucherDate.Edited = false;
            this.lblVoucherDate.Name = "lblVoucherDate";
            this.lblVoucherDate.RequiredField = false;
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.lblVoucherNo.Editable = false;
            this.lblVoucherNo.Edited = false;
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // dtVoucherDate
            // 
            resources.ApplyResources(this.dtVoucherDate, "dtVoucherDate");
            this.dtVoucherDate.BackColor = System.Drawing.Color.Transparent;
            this.dtVoucherDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtVoucherDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtVoucherDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtVoucherDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtVoucherDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtVoucherDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtVoucherDate.Checked = true;
            this.dtVoucherDate.DisableCheckingFinancialPeriod = false;
            this.dtVoucherDate.DisbaleDateTimeFormat = false;
            this.dtVoucherDate.DisbaleShortDateTimeFormat = false;
            this.dtVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtVoucherDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtVoucherDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtVoucherDate.Name = "dtVoucherDate";
            this.dtVoucherDate.TabStop = false;
            this.dtVoucherDate.Value = new System.DateTime(2019, 5, 25, 14, 37, 52, 177);
            this.dtVoucherDate.ValueChanged += new System.EventHandler(this.dtVoucherDate_ValueChanged);
            // 
            // pnlDetail
            // 
            resources.ApplyResources(this.pnlDetail, "pnlDetail");
            this.pnlDetail.BackColor = System.Drawing.SystemColors.Window;
            this.pnlDetail.Controls.Add(this.dgDetails);
            this.pnlDetail.Name = "pnlDetail";
            // 
            // dgDetails
            // 
            dataGridViewCellStyle21.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle21;
            dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle22.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle22.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle22.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle22.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle22.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle22.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle22;
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_SlNo,
            this.col_Account,
            this.col_Narration,
            this.col_Ramarks,
            this.col_OldBalance,
            this.col_Amount,
            this.col_InclusiveAmount,
            this.col_Discount,
            this.col_GSTSlab,
            this.col_VATSlab,
            this.col_TAX1Slab,
            this.col_TAX2Slab,
            this.col_Tax3Slab,
            this.col_CGSTPercentage,
            this.col_CGSTAmount,
            this.col_SGSTPercentage,
            this.col_SGSTAmount,
            this.col_IGSTPercentage,
            this.col_IGSTAmount,
            this.col_VATPercentage,
            this.col_VATAmount,
            this.col_Tax1Percentage,
            this.col_TAX1Amount,
            this.col_Tax2Percentage,
            this.col_TAX2Amount,
            this.col_Tax3Percentage,
            this.col_TAX3Amount,
            this.col_InstrumentType,
            this.col_InstrumentNo,
            this.col_InstrumentDate,
            this.colInstStatus,
            this.col_CardType,
            this.colSubmittedDate,
            this.col_NetAmount,
            this.col_AllocationButton});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            dataGridViewCellStyle30.NullValue = null;
            this.dgDetails.RowsDefaultCellStyle = dataGridViewCellStyle30;
            this.dgDetails.sGridID = null;
            this.dgDetails.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgDetails_CellBeginEdit);
            this.dgDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellContentClick);
            this.dgDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellEndEdit);
            this.dgDetails.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellEnter);
            this.dgDetails.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgDetails_CellValidating);
            this.dgDetails.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellValueChanged);
            this.dgDetails.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgDetails_EditingControlShowing);
            this.dgDetails.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgDetails_RowsAdded);
            this.dgDetails.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgDetails_RowsRemoved);
            // 
            // col_SlNo
            // 
            this.col_SlNo.FillWeight = 38.81987F;
            resources.ApplyResources(this.col_SlNo, "col_SlNo");
            this.col_SlNo.Name = "col_SlNo";
            this.col_SlNo.ReadOnly = true;
            // 
            // col_Account
            // 
            this.col_Account.DataPropertyName = "FK_AccountID";
            this.col_Account.FillWeight = 134.8594F;
            this.col_Account.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_Account, "col_Account");
            this.col_Account.Name = "col_Account";
            this.col_Account.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_Narration
            // 
            this.col_Narration.DataPropertyName = "Narration";
            this.col_Narration.FillWeight = 49.56083F;
            resources.ApplyResources(this.col_Narration, "col_Narration");
            this.col_Narration.Name = "col_Narration";
            // 
            // col_Ramarks
            // 
            this.col_Ramarks.DataPropertyName = "Remarks";
            this.col_Ramarks.FillWeight = 49.56083F;
            resources.ApplyResources(this.col_Ramarks, "col_Ramarks");
            this.col_Ramarks.Name = "col_Ramarks";
            // 
            // col_OldBalance
            // 
            this.col_OldBalance.DataPropertyName = "OldBalance";
            dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_OldBalance.DefaultCellStyle = dataGridViewCellStyle23;
            this.col_OldBalance.FillWeight = 49.56083F;
            resources.ApplyResources(this.col_OldBalance, "col_OldBalance");
            this.col_OldBalance.Name = "col_OldBalance";
            this.col_OldBalance.ReadOnly = true;
            // 
            // col_Amount
            // 
            this.col_Amount.DataPropertyName = "Amount";
            dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Amount.DefaultCellStyle = dataGridViewCellStyle24;
            this.col_Amount.FillWeight = 49.56083F;
            resources.ApplyResources(this.col_Amount, "col_Amount");
            this.col_Amount.Name = "col_Amount";
            // 
            // col_InclusiveAmount
            // 
            this.col_InclusiveAmount.DataPropertyName = "InclusiveAmount";
            dataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_InclusiveAmount.DefaultCellStyle = dataGridViewCellStyle25;
            this.col_InclusiveAmount.FillWeight = 49.56083F;
            resources.ApplyResources(this.col_InclusiveAmount, "col_InclusiveAmount");
            this.col_InclusiveAmount.Name = "col_InclusiveAmount";
            // 
            // col_Discount
            // 
            this.col_Discount.DataPropertyName = "Discount";
            dataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Discount.DefaultCellStyle = dataGridViewCellStyle26;
            this.col_Discount.FillWeight = 58.74397F;
            resources.ApplyResources(this.col_Discount, "col_Discount");
            this.col_Discount.Name = "col_Discount";
            // 
            // col_GSTSlab
            // 
            this.col_GSTSlab.DataPropertyName = "FK_GSTSlabID";
            dataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_GSTSlab.DefaultCellStyle = dataGridViewCellStyle27;
            this.col_GSTSlab.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_GSTSlab.FillWeight = 57.94364F;
            this.col_GSTSlab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_GSTSlab, "col_GSTSlab");
            this.col_GSTSlab.Name = "col_GSTSlab";
            // 
            // col_VATSlab
            // 
            this.col_VATSlab.DataPropertyName = "FK_VATSlabID";
            dataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_VATSlab.DefaultCellStyle = dataGridViewCellStyle28;
            this.col_VATSlab.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_VATSlab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_VATSlab, "col_VATSlab");
            this.col_VATSlab.Name = "col_VATSlab";
            // 
            // col_TAX1Slab
            // 
            this.col_TAX1Slab.DataPropertyName = "FK_TAX1SlabID";
            this.col_TAX1Slab.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_TAX1Slab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_TAX1Slab, "col_TAX1Slab");
            this.col_TAX1Slab.Name = "col_TAX1Slab";
            // 
            // col_TAX2Slab
            // 
            this.col_TAX2Slab.DataPropertyName = "FK_TAX2SlabID";
            this.col_TAX2Slab.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_TAX2Slab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_TAX2Slab, "col_TAX2Slab");
            this.col_TAX2Slab.Name = "col_TAX2Slab";
            // 
            // col_Tax3Slab
            // 
            this.col_Tax3Slab.DataPropertyName = "FK_TAX3SlabID";
            this.col_Tax3Slab.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_Tax3Slab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_Tax3Slab, "col_Tax3Slab");
            this.col_Tax3Slab.Name = "col_Tax3Slab";
            // 
            // col_CGSTPercentage
            // 
            this.col_CGSTPercentage.DataPropertyName = "CGSTPercentage";
            resources.ApplyResources(this.col_CGSTPercentage, "col_CGSTPercentage");
            this.col_CGSTPercentage.Name = "col_CGSTPercentage";
            this.col_CGSTPercentage.ReadOnly = true;
            // 
            // col_CGSTAmount
            // 
            this.col_CGSTAmount.DataPropertyName = "CGSTAmount";
            resources.ApplyResources(this.col_CGSTAmount, "col_CGSTAmount");
            this.col_CGSTAmount.Name = "col_CGSTAmount";
            this.col_CGSTAmount.ReadOnly = true;
            // 
            // col_SGSTPercentage
            // 
            this.col_SGSTPercentage.DataPropertyName = "SGSTPercentage";
            resources.ApplyResources(this.col_SGSTPercentage, "col_SGSTPercentage");
            this.col_SGSTPercentage.Name = "col_SGSTPercentage";
            this.col_SGSTPercentage.ReadOnly = true;
            // 
            // col_SGSTAmount
            // 
            this.col_SGSTAmount.DataPropertyName = "SGSTAmount";
            resources.ApplyResources(this.col_SGSTAmount, "col_SGSTAmount");
            this.col_SGSTAmount.Name = "col_SGSTAmount";
            this.col_SGSTAmount.ReadOnly = true;
            // 
            // col_IGSTPercentage
            // 
            this.col_IGSTPercentage.DataPropertyName = "IGSTPercentage";
            resources.ApplyResources(this.col_IGSTPercentage, "col_IGSTPercentage");
            this.col_IGSTPercentage.Name = "col_IGSTPercentage";
            this.col_IGSTPercentage.ReadOnly = true;
            // 
            // col_IGSTAmount
            // 
            this.col_IGSTAmount.DataPropertyName = "IGSTAmount";
            resources.ApplyResources(this.col_IGSTAmount, "col_IGSTAmount");
            this.col_IGSTAmount.Name = "col_IGSTAmount";
            this.col_IGSTAmount.ReadOnly = true;
            // 
            // col_VATPercentage
            // 
            this.col_VATPercentage.DataPropertyName = "VATPercentage";
            resources.ApplyResources(this.col_VATPercentage, "col_VATPercentage");
            this.col_VATPercentage.Name = "col_VATPercentage";
            this.col_VATPercentage.ReadOnly = true;
            // 
            // col_VATAmount
            // 
            this.col_VATAmount.DataPropertyName = "VATAmount";
            resources.ApplyResources(this.col_VATAmount, "col_VATAmount");
            this.col_VATAmount.Name = "col_VATAmount";
            this.col_VATAmount.ReadOnly = true;
            // 
            // col_Tax1Percentage
            // 
            this.col_Tax1Percentage.DataPropertyName = "TAX1Percentage";
            resources.ApplyResources(this.col_Tax1Percentage, "col_Tax1Percentage");
            this.col_Tax1Percentage.Name = "col_Tax1Percentage";
            this.col_Tax1Percentage.ReadOnly = true;
            // 
            // col_TAX1Amount
            // 
            this.col_TAX1Amount.DataPropertyName = "TAX1Amount";
            resources.ApplyResources(this.col_TAX1Amount, "col_TAX1Amount");
            this.col_TAX1Amount.Name = "col_TAX1Amount";
            this.col_TAX1Amount.ReadOnly = true;
            // 
            // col_Tax2Percentage
            // 
            this.col_Tax2Percentage.DataPropertyName = "TAX2Percentage";
            resources.ApplyResources(this.col_Tax2Percentage, "col_Tax2Percentage");
            this.col_Tax2Percentage.Name = "col_Tax2Percentage";
            this.col_Tax2Percentage.ReadOnly = true;
            // 
            // col_TAX2Amount
            // 
            this.col_TAX2Amount.DataPropertyName = "TAX2Amount";
            resources.ApplyResources(this.col_TAX2Amount, "col_TAX2Amount");
            this.col_TAX2Amount.Name = "col_TAX2Amount";
            this.col_TAX2Amount.ReadOnly = true;
            // 
            // col_Tax3Percentage
            // 
            this.col_Tax3Percentage.DataPropertyName = "TAX3Percentage";
            resources.ApplyResources(this.col_Tax3Percentage, "col_Tax3Percentage");
            this.col_Tax3Percentage.Name = "col_Tax3Percentage";
            this.col_Tax3Percentage.ReadOnly = true;
            // 
            // col_TAX3Amount
            // 
            this.col_TAX3Amount.DataPropertyName = "TAX3Amount";
            resources.ApplyResources(this.col_TAX3Amount, "col_TAX3Amount");
            this.col_TAX3Amount.Name = "col_TAX3Amount";
            this.col_TAX3Amount.ReadOnly = true;
            // 
            // col_InstrumentType
            // 
            this.col_InstrumentType.DataPropertyName = "FK_MVInstrumentType";
            this.col_InstrumentType.FillWeight = 57.9357F;
            this.col_InstrumentType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_InstrumentType, "col_InstrumentType");
            this.col_InstrumentType.Name = "col_InstrumentType";
            this.col_InstrumentType.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_InstrumentNo
            // 
            this.col_InstrumentNo.DataPropertyName = "InstrumentNo";
            this.col_InstrumentNo.FillWeight = 57.9357F;
            resources.ApplyResources(this.col_InstrumentNo, "col_InstrumentNo");
            this.col_InstrumentNo.Name = "col_InstrumentNo";
            // 
            // col_InstrumentDate
            // 
            this.col_InstrumentDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.col_InstrumentDate.DataPropertyName = "InstrumentDate";
            this.col_InstrumentDate.FillWeight = 730.9645F;
            resources.ApplyResources(this.col_InstrumentDate, "col_InstrumentDate");
            this.col_InstrumentDate.Name = "col_InstrumentDate";
            // 
            // colInstStatus
            // 
            this.colInstStatus.DataPropertyName = "InstrumentStatus";
            this.colInstStatus.FillWeight = 57.9357F;
            this.colInstStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colInstStatus, "colInstStatus");
            this.colInstStatus.Name = "colInstStatus";
            this.colInstStatus.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_CardType
            // 
            this.col_CardType.DataPropertyName = "FK_MVCardType";
            this.col_CardType.FillWeight = 57.9357F;
            this.col_CardType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_CardType, "col_CardType");
            this.col_CardType.Name = "col_CardType";
            this.col_CardType.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // colSubmittedDate
            // 
            this.colSubmittedDate.DataPropertyName = "SubmittedDate";
            resources.ApplyResources(this.colSubmittedDate, "colSubmittedDate");
            this.colSubmittedDate.Name = "colSubmittedDate";
            // 
            // col_NetAmount
            // 
            this.col_NetAmount.DataPropertyName = "NetAmount";
            dataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_NetAmount.DefaultCellStyle = dataGridViewCellStyle29;
            this.col_NetAmount.FillWeight = 49.56083F;
            resources.ApplyResources(this.col_NetAmount, "col_NetAmount");
            this.col_NetAmount.Name = "col_NetAmount";
            this.col_NetAmount.ReadOnly = true;
            // 
            // col_AllocationButton
            // 
            this.col_AllocationButton.FillWeight = 49.56083F;
            resources.ApplyResources(this.col_AllocationButton, "col_AllocationButton");
            this.col_AllocationButton.Name = "col_AllocationButton";
            this.col_AllocationButton.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_AllocationButton.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.col_AllocationButton.Text = "";
            // 
            // pnlTotals
            // 
            resources.ApplyResources(this.pnlTotals, "pnlTotals");
            this.pnlTotals.BackColor = System.Drawing.SystemColors.Window;
            this.pnlTotals.Controls.Add(this.txtTotalTax);
            this.pnlTotals.Controls.Add(this.lblStatus);
            this.pnlTotals.Controls.Add(this.lblTotalTax);
            this.pnlTotals.Controls.Add(this.lblGross);
            this.pnlTotals.Controls.Add(this.grosscap);
            this.pnlTotals.Name = "pnlTotals";
            // 
            // txtTotalTax
            // 
            resources.ApplyResources(this.txtTotalTax, "txtTotalTax");
            this.txtTotalTax.BackColor = System.Drawing.SystemColors.Window;
            this.txtTotalTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTotalTax.Format = null;
            this.txtTotalTax.isAllowNegative = true;
            this.txtTotalTax.isAllowSpecialChar = false;
            this.txtTotalTax.isNumeric = true;
            this.txtTotalTax.isTouchable = false;
            this.txtTotalTax.Name = "txtTotalTax";
            this.txtTotalTax.ReadOnly = true;
            this.txtTotalTax.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.ForeColor = System.Drawing.Color.Crimson;
            this.lblStatus.Name = "lblStatus";
            // 
            // lblTotalTax
            // 
            resources.ApplyResources(this.lblTotalTax, "lblTotalTax");
            this.lblTotalTax.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblTotalTax.DisabledLinkColor = System.Drawing.Color.Red;
            this.lblTotalTax.Format = null;
            this.lblTotalTax.lblAddnlTax = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.lblTotalTax.lblCGST = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.lblTotalTax.lblExciseDuty = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.lblTotalTax.lblIGST = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.lblTotalTax.lblSGST = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.lblTotalTax.lblTax1 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.lblTotalTax.lblTax2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.lblTotalTax.lblTax3 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.lblTotalTax.lblVAT = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.lblTotalTax.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lblTotalTax.LinkColor = System.Drawing.Color.Black;
            this.lblTotalTax.Name = "lblTotalTax";
            this.lblTotalTax.TabStop = true;
            this.lblTotalTax.VisitedLinkColor = System.Drawing.Color.Blue;
            // 
            // lblGross
            // 
            resources.ApplyResources(this.lblGross, "lblGross");
            this.lblGross.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGross.Editable = false;
            this.lblGross.Edited = false;
            this.lblGross.ForeColor = System.Drawing.Color.Black;
            this.lblGross.Format = "N2";
            this.lblGross.Name = "lblGross";
            this.lblGross.RequiredField = false;
            this.lblGross.UseCompatibleTextRendering = true;
            this.lblGross.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // grosscap
            // 
            resources.ApplyResources(this.grosscap, "grosscap");
            this.grosscap.Editable = false;
            this.grosscap.Edited = false;
            this.errProvider.SetIconAlignment(this.grosscap, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grosscap.IconAlignment"))));
            this.grosscap.Name = "grosscap";
            this.grosscap.RequiredField = false;
            // 
            // atlblTot
            // 
            resources.ApplyResources(this.atlblTot, "atlblTot");
            this.atlblTot.BackColor = System.Drawing.Color.Transparent;
            this.atlblTot.Editable = false;
            this.atlblTot.Edited = false;
            this.atlblTot.Name = "atlblTot";
            this.atlblTot.RequiredField = false;
            // 
            // lblGrandTotal
            // 
            resources.ApplyResources(this.lblGrandTotal, "lblGrandTotal");
            this.lblGrandTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrandTotal.Editable = false;
            this.lblGrandTotal.Edited = false;
            this.lblGrandTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.lblGrandTotal.Format = "N2";
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.RequiredField = false;
            this.lblGrandTotal.UseCompatibleTextRendering = true;
            this.lblGrandTotal.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // chkAdvance
            // 
            resources.ApplyResources(this.chkAdvance, "chkAdvance");
            this.chkAdvance.Name = "chkAdvance";
            this.chkAdvance.UseVisualStyleBackColor = true;
            // 
            // BankReceiptView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlHeader3);
            this.Controls.Add(this.pnlDetail);
            this.Controls.Add(this.pnlTotals);
            this.Name = "BankReceiptView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.CashReceiptView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.CashVoucherView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.CashVoucherView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.CashReceiptView_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.BankReceiptView_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.BankReceiptView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.CashReceiptView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.BankReceiptView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.BankReceiptView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.CashReceiptView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.BankReceiptView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.CashReceiptView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.CashReceiptView_atBeforeSearch);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CashReceiptView_KeyDown);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlTotals, 0);
            this.Controls.SetChildIndex(this.pnlDetail, 0);
            this.Controls.SetChildIndex(this.pnlHeader3, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlHeader3.ResumeLayout(false);
            this.pnlHeader3.PerformLayout();
            this.pnlDetail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.pnlTotals.ResumeLayout(false);
            this.pnlTotals.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindBankVoucherDTL)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlHeader3;
        private atACCFramework.UserControls.TextBoxExt txtExRate;
        private atACCFramework.UserControls.atLabel lblExRate;
        private atACCFramework.UserControls.ComboBoxExt cmbCurrency;
        private atACCFramework.UserControls.atLabel lblCurrency;
        private atACCFramework.UserControls.ComboBoxExt cmbBankAccount;
        private atACCFramework.UserControls.atLabel lblBankAccount;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.ComboBoxExt cmbReceiptType;
        private atACCFramework.UserControls.atLabel lblReceiptType;
        private atACCFramework.UserControls.atLabel lblComments;
        private atACCFramework.UserControls.TextBoxExt txtComments;
        private atACCFramework.UserControls.atPanel pnlDetail;
        private atACCFramework.UserControls.atPanel pnlTotals;
        private atACCFramework.UserControls.atGridView dgDetails;
        private atACCFramework.UserControls.atButton btnAnalysis;
        private atACCFramework.UserControls.atNumericLabel lblGross;
        private atACCFramework.UserControls.atLabel grosscap;
        private atACCFramework.UserControls.atLabel atlblTot;
        private atACCFramework.UserControls.atNumericLabel lblGrandTotal;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.BindingSource bindBankVoucherDTL;
        private atACCFramework.UserControls.ComboBoxExt cmbCashier;
        private atACCFramework.UserControls.atLabel lblCashier;
        private atACCFramework.UserControls.atButton btnNewCashier;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.TextBoxNormal txtTotalTax;
        private atACCFramework.UserControls.TaxLabel lblTotalTax;
        private atACCFramework.UserControls.atLabel lblMobileReceiptVoucherNo;
        private atACCFramework.UserControls.atLabel lblMobileReceiptNo;
        private atACCFramework.UserControls.atButton btnSearch;
        private atACCFramework.UserControls.atButton btnGroupAllocation;
        private atACCFramework.UserControls.ComboBoxExt cmbAccountGroup;
        private atACCFramework.UserControls.atLabel lblAccountGroup;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SlNo;
        private atACCFramework.UserControls.DataGridViewComboBoxColumnExt col_Account;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Narration;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Ramarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_OldBalance;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_InclusiveAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Discount;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_GSTSlab;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_VATSlab;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_TAX1Slab;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_TAX2Slab;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Tax3Slab;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CGSTPercentage;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CGSTAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SGSTPercentage;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SGSTAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_IGSTPercentage;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_IGSTAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VATPercentage;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VATAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Tax1Percentage;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_TAX1Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Tax2Percentage;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_TAX2Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Tax3Percentage;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_TAX3Amount;
        private atACCFramework.UserControls.DataGridViewComboBoxColumnExt col_InstrumentType;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_InstrumentNo;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn col_InstrumentDate;
        private atACCFramework.UserControls.DataGridViewComboBoxColumnExt colInstStatus;
        private atACCFramework.UserControls.DataGridViewComboBoxColumnExt col_CardType;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn colSubmittedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_NetAmount;
        private System.Windows.Forms.DataGridViewButtonColumn col_AllocationButton;
        private atACCFramework.UserControls.atCheckBox chkAdvance;
    }
}