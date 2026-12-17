namespace atACC.ANI.Transactions
{
    partial class BankReconciliationView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BankReconciliationView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new atACCFramework.UserControls.atPanel();
            this.chkOtherTransaction = new atACCFramework.UserControls.atCheckBox();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.pnlSelected1 = new atACCFramework.UserControls.atGradientPanel();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.radChequeDate = new atACCFramework.UserControls.atRadioButton();
            this.radTransactionDate = new atACCFramework.UserControls.atRadioButton();
            this.lblOpening = new atACCFramework.UserControls.atNumericLabel();
            this.pnlSelected = new atACCFramework.UserControls.atGradientPanel();
            this.radPayments = new atACCFramework.UserControls.atRadioButton();
            this.radReceipts = new atACCFramework.UserControls.atRadioButton();
            this.lblTo = new atACCFramework.UserControls.atLabel();
            this.radAll = new atACCFramework.UserControls.atRadioButton();
            this.dtTo = new atACCFramework.UserControls.atDateTimePicker();
            this.lblFrom = new atACCFramework.UserControls.atLabel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.chkAllParty = new atACCFramework.UserControls.atCheckBox();
            this.dtFrom = new atACCFramework.UserControls.atDateTimePicker();
            this.chkAll = new atACCFramework.UserControls.atCheckBox();
            this.btnShow = new atACCFramework.UserControls.atButton();
            this.txtBalanceBankStatement = new atACCFramework.UserControls.TextBoxExt();
            this.lblBalanceAsPerBankStatement = new atACCFramework.UserControls.atLabel();
            this.lblOpeningBalanceAsOn = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbParty = new atACCFramework.UserControls.ComboBoxExt();
            this.lblPartyOrSupplier = new atACCFramework.UserControls.atLabel();
            this.cmbBank = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBank = new atACCFramework.UserControls.atLabel();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.lblReconciliationDifference = new atACCFramework.UserControls.atNumericLabel();
            this.lblTotalClearedAmount = new atACCFramework.UserControls.atNumericLabel();
            this.lblBalanceasPerBankBookAmount = new atACCFramework.UserControls.atNumericLabel();
            this.lblOtherTransactionsAmount = new atACCFramework.UserControls.atNumericLabel();
            this.pnlFooter2 = new atACCFramework.UserControls.atPanel();
            this.btnPrint = new atACCFramework.UserControls.atButton();
            this.chkPrintWhileSaving = new atACCFramework.UserControls.atCheckBox();
            this.btnSave = new atACCFramework.UserControls.atButton();
            this.lblBankReconciliationDifference = new atACCFramework.UserControls.atLabel();
            this.lblTotalBounced = new atACCFramework.UserControls.atLabel();
            this.lblCleared = new atACCFramework.UserControls.atLabel();
            this.lblTotalCleared = new atACCFramework.UserControls.atLabel();
            this.lblClearedAmount = new atACCFramework.UserControls.atLabel();
            this.lblNonCleared = new atACCFramework.UserControls.atLabel();
            this.lblTotalNonCleared = new atACCFramework.UserControls.atLabel();
            this.lblBalanceAsPerBankBook = new atACCFramework.UserControls.atLabel();
            this.lblBounced = new atACCFramework.UserControls.atLabel();
            this.lblOtherTransactions = new atACCFramework.UserControls.atLabel();
            this.pnlGrid = new atACCFramework.UserControls.atPanel();
            this.dgVouchers = new atACCFramework.UserControls.atGridView();
            this.colChequeNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChequeDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colVoucherType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubmittedDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.col_ClearingDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.col_BouncedDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.errPvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.bindVouchers = new System.Windows.Forms.BindingSource(this.components);
            this.pnlHeader.SuspendLayout();
            this.atPanel1.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.pnlFooter2.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgVouchers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPvdr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindVouchers)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeader.Controls.Add(this.chkOtherTransaction);
            this.pnlHeader.Controls.Add(this.atPanel1);
            this.pnlHeader.Controls.Add(this.pnlSelected);
            this.pnlHeader.Controls.Add(this.radPayments);
            this.pnlHeader.Controls.Add(this.radReceipts);
            this.pnlHeader.Controls.Add(this.lblTo);
            this.pnlHeader.Controls.Add(this.radAll);
            this.pnlHeader.Controls.Add(this.dtTo);
            this.pnlHeader.Controls.Add(this.lblFrom);
            this.pnlHeader.Controls.Add(this.btnSeperator2);
            this.pnlHeader.Controls.Add(this.chkAllParty);
            this.pnlHeader.Controls.Add(this.dtFrom);
            this.pnlHeader.Controls.Add(this.chkAll);
            this.pnlHeader.Controls.Add(this.btnShow);
            this.pnlHeader.Controls.Add(this.txtBalanceBankStatement);
            this.pnlHeader.Controls.Add(this.lblBalanceAsPerBankStatement);
            this.pnlHeader.Controls.Add(this.cmbStatus);
            this.pnlHeader.Controls.Add(this.lblStatus);
            this.pnlHeader.Controls.Add(this.cmbParty);
            this.pnlHeader.Controls.Add(this.lblPartyOrSupplier);
            this.pnlHeader.Controls.Add(this.cmbBank);
            this.pnlHeader.Controls.Add(this.lblBank);
            this.pnlHeader.Name = "pnlHeader";
            // 
            // chkOtherTransaction
            // 
            resources.ApplyResources(this.chkOtherTransaction, "chkOtherTransaction");
            this.chkOtherTransaction.Checked = true;
            this.chkOtherTransaction.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOtherTransaction.Name = "chkOtherTransaction";
            this.chkOtherTransaction.UseVisualStyleBackColor = true;
            this.chkOtherTransaction.CheckedChanged += new System.EventHandler(this.chkOtherTransaction_CheckedChanged);
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.pnlSelected1);
            this.atPanel1.Controls.Add(this.btnSeperator3);
            this.atPanel1.Controls.Add(this.radChequeDate);
            this.atPanel1.Controls.Add(this.radTransactionDate);
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.Name = "atPanel1";
            // 
            // pnlSelected1
            // 
            this.pnlSelected1.AllowMultiSelect = false;
            this.pnlSelected1.Angle = 0F;
            this.pnlSelected1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.pnlSelected1.BottomColor = System.Drawing.Color.Empty;
            resources.ApplyResources(this.pnlSelected1, "pnlSelected1");
            this.pnlSelected1.Name = "pnlSelected1";
            this.pnlSelected1.Selected = false;
            this.pnlSelected1.TextAdjestmentHeight = 0;
            this.pnlSelected1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlSelected1.TopColor = System.Drawing.Color.Empty;
            // 
            // btnSeperator3
            // 
            resources.ApplyResources(this.btnSeperator3, "btnSeperator3");
            this.btnSeperator3.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator3.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator3.FlatAppearance.BorderSize = 0;
            this.btnSeperator3.Name = "btnSeperator3";
            this.btnSeperator3.UseVisualStyleBackColor = false;
            // 
            // radChequeDate
            // 
            resources.ApplyResources(this.radChequeDate, "radChequeDate");
            this.radChequeDate.Name = "radChequeDate";
            this.radChequeDate.UseVisualStyleBackColor = true;
            // 
            // radTransactionDate
            // 
            resources.ApplyResources(this.radTransactionDate, "radTransactionDate");
            this.radTransactionDate.Checked = true;
            this.radTransactionDate.Name = "radTransactionDate";
            this.radTransactionDate.TabStop = true;
            this.radTransactionDate.UseVisualStyleBackColor = true;
            this.radTransactionDate.CheckedChanged += new System.EventHandler(this.radTransactionDate_CheckedChanged);
            // 
            // lblOpening
            // 
            resources.ApplyResources(this.lblOpening, "lblOpening");
            this.lblOpening.Editable = false;
            this.lblOpening.Edited = false;
            this.lblOpening.ForeColor = System.Drawing.Color.Black;
            this.lblOpening.Format = "N2";
            this.lblOpening.Name = "lblOpening";
            this.lblOpening.RequiredField = false;
            this.lblOpening.UseCompatibleTextRendering = true;
            this.lblOpening.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // pnlSelected
            // 
            this.pnlSelected.AllowMultiSelect = false;
            this.pnlSelected.Angle = 0F;
            this.pnlSelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.pnlSelected.BottomColor = System.Drawing.Color.Empty;
            resources.ApplyResources(this.pnlSelected, "pnlSelected");
            this.pnlSelected.Name = "pnlSelected";
            this.pnlSelected.Selected = false;
            this.pnlSelected.TextAdjestmentHeight = 0;
            this.pnlSelected.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlSelected.TopColor = System.Drawing.Color.Empty;
            // 
            // radPayments
            // 
            resources.ApplyResources(this.radPayments, "radPayments");
            this.radPayments.Name = "radPayments";
            this.radPayments.TabStop = true;
            this.radPayments.UseVisualStyleBackColor = true;
            this.radPayments.CheckedChanged += new System.EventHandler(this.radPayments_CheckedChanged);
            // 
            // radReceipts
            // 
            resources.ApplyResources(this.radReceipts, "radReceipts");
            this.radReceipts.Name = "radReceipts";
            this.radReceipts.TabStop = true;
            this.radReceipts.UseVisualStyleBackColor = true;
            this.radReceipts.CheckedChanged += new System.EventHandler(this.radReceipts_CheckedChanged);
            // 
            // lblTo
            // 
            resources.ApplyResources(this.lblTo, "lblTo");
            this.lblTo.Editable = false;
            this.lblTo.Edited = false;
            this.lblTo.Name = "lblTo";
            this.lblTo.RequiredField = false;
            // 
            // radAll
            // 
            resources.ApplyResources(this.radAll, "radAll");
            this.radAll.Checked = true;
            this.radAll.Name = "radAll";
            this.radAll.TabStop = true;
            this.radAll.UseVisualStyleBackColor = true;
            this.radAll.CheckedChanged += new System.EventHandler(this.radAll_CheckedChanged);
            // 
            // dtTo
            // 
            this.dtTo.BackColor = System.Drawing.Color.Transparent;
            this.dtTo.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtTo.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtTo.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtTo.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtTo.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtTo.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtTo.Checked = true;
            resources.ApplyResources(this.dtTo, "dtTo");
            this.dtTo.DisableCheckingFinancialPeriod = false;
            this.dtTo.DisbaleDateTimeFormat = false;
            this.dtTo.DisbaleShortDateTimeFormat = false;
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtTo.Name = "dtTo";
            this.dtTo.Value = new System.DateTime(2019, 8, 3, 15, 19, 26, 174);
            // 
            // lblFrom
            // 
            resources.ApplyResources(this.lblFrom, "lblFrom");
            this.lblFrom.Editable = false;
            this.lblFrom.Edited = false;
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.RequiredField = false;
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // chkAllParty
            // 
            resources.ApplyResources(this.chkAllParty, "chkAllParty");
            this.chkAllParty.Checked = true;
            this.chkAllParty.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAllParty.Name = "chkAllParty";
            this.chkAllParty.UseVisualStyleBackColor = true;
            this.chkAllParty.CheckedChanged += new System.EventHandler(this.chkAllParty_CheckedChanged);
            // 
            // dtFrom
            // 
            this.dtFrom.BackColor = System.Drawing.Color.Transparent;
            this.dtFrom.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtFrom.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtFrom.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtFrom.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtFrom.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtFrom.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtFrom.Checked = true;
            resources.ApplyResources(this.dtFrom, "dtFrom");
            this.dtFrom.DisableCheckingFinancialPeriod = false;
            this.dtFrom.DisbaleDateTimeFormat = false;
            this.dtFrom.DisbaleShortDateTimeFormat = false;
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Value = new System.DateTime(2019, 8, 3, 15, 19, 26, 174);
            // 
            // chkAll
            // 
            resources.ApplyResources(this.chkAll, "chkAll");
            this.chkAll.Checked = true;
            this.chkAll.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAll.Name = "chkAll";
            this.chkAll.UseVisualStyleBackColor = true;
            this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
            // 
            // btnShow
            // 
            resources.ApplyResources(this.btnShow, "btnShow");
            this.btnShow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnShow.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnShow.FlatAppearance.BorderSize = 0;
            this.btnShow.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnShow.ForeColor = System.Drawing.Color.White;
            this.btnShow.Name = "btnShow";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // txtBalanceBankStatement
            // 
            resources.ApplyResources(this.txtBalanceBankStatement, "txtBalanceBankStatement");
            this.txtBalanceBankStatement.BackColor = System.Drawing.SystemColors.Window;
            this.txtBalanceBankStatement.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBalanceBankStatement.Format = null;
            this.txtBalanceBankStatement.isAllowNegative = false;
            this.txtBalanceBankStatement.isAllowSpecialChar = false;
            this.txtBalanceBankStatement.isNumbersOnly = false;
            this.txtBalanceBankStatement.isNumeric = true;
            this.txtBalanceBankStatement.isReverseSign = false;
            this.txtBalanceBankStatement.isTouchable = false;
            this.txtBalanceBankStatement.Name = "txtBalanceBankStatement";
            this.txtBalanceBankStatement.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtBalanceBankStatement.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBalanceAsPerBankStatement
            // 
            resources.ApplyResources(this.lblBalanceAsPerBankStatement, "lblBalanceAsPerBankStatement");
            this.lblBalanceAsPerBankStatement.Editable = false;
            this.lblBalanceAsPerBankStatement.Edited = false;
            this.lblBalanceAsPerBankStatement.Name = "lblBalanceAsPerBankStatement";
            this.lblBalanceAsPerBankStatement.RequiredField = false;
            // 
            // lblOpeningBalanceAsOn
            // 
            resources.ApplyResources(this.lblOpeningBalanceAsOn, "lblOpeningBalanceAsOn");
            this.lblOpeningBalanceAsOn.Editable = false;
            this.lblOpeningBalanceAsOn.Edited = false;
            this.lblOpeningBalanceAsOn.Name = "lblOpeningBalanceAsOn";
            this.lblOpeningBalanceAsOn.RequiredField = false;
            // 
            // cmbStatus
            // 
            resources.ApplyResources(this.cmbStatus, "cmbStatus");
            this.cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbStatus.DropDownHeight = 300;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.Editable = false;
            this.lblStatus.Edited = false;
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // cmbParty
            // 
            resources.ApplyResources(this.cmbParty, "cmbParty");
            this.cmbParty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbParty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbParty.DropDownHeight = 300;
            this.cmbParty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbParty.FormattingEnabled = true;
            this.cmbParty.Name = "cmbParty";
            this.cmbParty.SelectedIndexChanged += new System.EventHandler(this.cmbParty_SelectedIndexChanged);
            // 
            // lblPartyOrSupplier
            // 
            resources.ApplyResources(this.lblPartyOrSupplier, "lblPartyOrSupplier");
            this.lblPartyOrSupplier.Editable = false;
            this.lblPartyOrSupplier.Edited = false;
            this.lblPartyOrSupplier.Name = "lblPartyOrSupplier";
            this.lblPartyOrSupplier.RequiredField = false;
            // 
            // cmbBank
            // 
            resources.ApplyResources(this.cmbBank, "cmbBank");
            this.cmbBank.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBank.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBank.DropDownHeight = 300;
            this.cmbBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBank.FormattingEnabled = true;
            this.cmbBank.Name = "cmbBank";
            this.cmbBank.SelectedIndexChanged += new System.EventHandler(this.cmbBank_SelectedIndexChanged);
            this.cmbBank.SelectedValueChanged += new System.EventHandler(this.cmbBank_SelectedValueChanged);
            // 
            // lblBank
            // 
            resources.ApplyResources(this.lblBank, "lblBank");
            this.lblBank.Editable = false;
            this.lblBank.Edited = false;
            this.lblBank.Name = "lblBank";
            this.lblBank.RequiredField = false;
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.lblReconciliationDifference);
            this.pnlFooter.Controls.Add(this.lblTotalClearedAmount);
            this.pnlFooter.Controls.Add(this.lblOpening);
            this.pnlFooter.Controls.Add(this.lblBalanceasPerBankBookAmount);
            this.pnlFooter.Controls.Add(this.lblOtherTransactionsAmount);
            this.pnlFooter.Controls.Add(this.pnlFooter2);
            this.pnlFooter.Controls.Add(this.lblBankReconciliationDifference);
            this.pnlFooter.Controls.Add(this.lblTotalBounced);
            this.pnlFooter.Controls.Add(this.lblCleared);
            this.pnlFooter.Controls.Add(this.lblTotalCleared);
            this.pnlFooter.Controls.Add(this.lblClearedAmount);
            this.pnlFooter.Controls.Add(this.lblNonCleared);
            this.pnlFooter.Controls.Add(this.lblTotalNonCleared);
            this.pnlFooter.Controls.Add(this.lblBalanceAsPerBankBook);
            this.pnlFooter.Controls.Add(this.lblBounced);
            this.pnlFooter.Controls.Add(this.lblOtherTransactions);
            this.pnlFooter.Controls.Add(this.lblOpeningBalanceAsOn);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // lblReconciliationDifference
            // 
            resources.ApplyResources(this.lblReconciliationDifference, "lblReconciliationDifference");
            this.lblReconciliationDifference.Editable = false;
            this.lblReconciliationDifference.Edited = false;
            this.lblReconciliationDifference.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.lblReconciliationDifference.Format = "N2";
            this.lblReconciliationDifference.Name = "lblReconciliationDifference";
            this.lblReconciliationDifference.RequiredField = false;
            this.lblReconciliationDifference.UseCompatibleTextRendering = true;
            this.lblReconciliationDifference.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblTotalClearedAmount
            // 
            resources.ApplyResources(this.lblTotalClearedAmount, "lblTotalClearedAmount");
            this.lblTotalClearedAmount.Editable = false;
            this.lblTotalClearedAmount.Edited = false;
            this.lblTotalClearedAmount.ForeColor = System.Drawing.Color.Black;
            this.lblTotalClearedAmount.Format = "N2";
            this.lblTotalClearedAmount.Name = "lblTotalClearedAmount";
            this.lblTotalClearedAmount.RequiredField = false;
            this.lblTotalClearedAmount.UseCompatibleTextRendering = true;
            this.lblTotalClearedAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBalanceasPerBankBookAmount
            // 
            resources.ApplyResources(this.lblBalanceasPerBankBookAmount, "lblBalanceasPerBankBookAmount");
            this.lblBalanceasPerBankBookAmount.Editable = false;
            this.lblBalanceasPerBankBookAmount.Edited = false;
            this.lblBalanceasPerBankBookAmount.ForeColor = System.Drawing.Color.Black;
            this.lblBalanceasPerBankBookAmount.Format = "N2";
            this.lblBalanceasPerBankBookAmount.Name = "lblBalanceasPerBankBookAmount";
            this.lblBalanceasPerBankBookAmount.RequiredField = false;
            this.lblBalanceasPerBankBookAmount.UseCompatibleTextRendering = true;
            this.lblBalanceasPerBankBookAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblOtherTransactionsAmount
            // 
            resources.ApplyResources(this.lblOtherTransactionsAmount, "lblOtherTransactionsAmount");
            this.lblOtherTransactionsAmount.Editable = false;
            this.lblOtherTransactionsAmount.Edited = false;
            this.lblOtherTransactionsAmount.ForeColor = System.Drawing.Color.Black;
            this.lblOtherTransactionsAmount.Format = "N2";
            this.lblOtherTransactionsAmount.Name = "lblOtherTransactionsAmount";
            this.lblOtherTransactionsAmount.RequiredField = false;
            this.lblOtherTransactionsAmount.UseCompatibleTextRendering = true;
            this.lblOtherTransactionsAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // pnlFooter2
            // 
            resources.ApplyResources(this.pnlFooter2, "pnlFooter2");
            this.pnlFooter2.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter2.Controls.Add(this.btnPrint);
            this.pnlFooter2.Controls.Add(this.chkPrintWhileSaving);
            this.pnlFooter2.Controls.Add(this.btnSave);
            this.pnlFooter2.Name = "pnlFooter2";
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // chkPrintWhileSaving
            // 
            resources.ApplyResources(this.chkPrintWhileSaving, "chkPrintWhileSaving");
            this.chkPrintWhileSaving.Name = "chkPrintWhileSaving";
            this.chkPrintWhileSaving.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblBankReconciliationDifference
            // 
            resources.ApplyResources(this.lblBankReconciliationDifference, "lblBankReconciliationDifference");
            this.lblBankReconciliationDifference.Editable = false;
            this.lblBankReconciliationDifference.Edited = false;
            this.lblBankReconciliationDifference.Name = "lblBankReconciliationDifference";
            this.lblBankReconciliationDifference.RequiredField = false;
            // 
            // lblTotalBounced
            // 
            this.lblTotalBounced.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalBounced.Editable = false;
            this.lblTotalBounced.Edited = false;
            resources.ApplyResources(this.lblTotalBounced, "lblTotalBounced");
            this.lblTotalBounced.Name = "lblTotalBounced";
            this.lblTotalBounced.RequiredField = false;
            // 
            // lblCleared
            // 
            this.lblCleared.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCleared.Editable = false;
            this.lblCleared.Edited = false;
            resources.ApplyResources(this.lblCleared, "lblCleared");
            this.lblCleared.Name = "lblCleared";
            this.lblCleared.RequiredField = false;
            // 
            // lblTotalCleared
            // 
            this.lblTotalCleared.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalCleared.Editable = false;
            this.lblTotalCleared.Edited = false;
            resources.ApplyResources(this.lblTotalCleared, "lblTotalCleared");
            this.lblTotalCleared.Name = "lblTotalCleared";
            this.lblTotalCleared.RequiredField = false;
            // 
            // lblClearedAmount
            // 
            this.lblClearedAmount.Editable = false;
            this.lblClearedAmount.Edited = false;
            resources.ApplyResources(this.lblClearedAmount, "lblClearedAmount");
            this.lblClearedAmount.Name = "lblClearedAmount";
            this.lblClearedAmount.RequiredField = false;
            // 
            // lblNonCleared
            // 
            this.lblNonCleared.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblNonCleared.Editable = false;
            this.lblNonCleared.Edited = false;
            resources.ApplyResources(this.lblNonCleared, "lblNonCleared");
            this.lblNonCleared.Name = "lblNonCleared";
            this.lblNonCleared.RequiredField = false;
            // 
            // lblTotalNonCleared
            // 
            this.lblTotalNonCleared.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalNonCleared.Editable = false;
            this.lblTotalNonCleared.Edited = false;
            resources.ApplyResources(this.lblTotalNonCleared, "lblTotalNonCleared");
            this.lblTotalNonCleared.Name = "lblTotalNonCleared";
            this.lblTotalNonCleared.RequiredField = false;
            // 
            // lblBalanceAsPerBankBook
            // 
            this.lblBalanceAsPerBankBook.Editable = false;
            this.lblBalanceAsPerBankBook.Edited = false;
            resources.ApplyResources(this.lblBalanceAsPerBankBook, "lblBalanceAsPerBankBook");
            this.lblBalanceAsPerBankBook.Name = "lblBalanceAsPerBankBook";
            this.lblBalanceAsPerBankBook.RequiredField = false;
            // 
            // lblBounced
            // 
            this.lblBounced.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBounced.Editable = false;
            this.lblBounced.Edited = false;
            resources.ApplyResources(this.lblBounced, "lblBounced");
            this.lblBounced.Name = "lblBounced";
            this.lblBounced.RequiredField = false;
            // 
            // lblOtherTransactions
            // 
            this.lblOtherTransactions.Editable = false;
            this.lblOtherTransactions.Edited = false;
            resources.ApplyResources(this.lblOtherTransactions, "lblOtherTransactions");
            this.lblOtherTransactions.Name = "lblOtherTransactions";
            this.lblOtherTransactions.RequiredField = false;
            // 
            // pnlGrid
            // 
            resources.ApplyResources(this.pnlGrid, "pnlGrid");
            this.pnlGrid.BackColor = System.Drawing.SystemColors.Window;
            this.pnlGrid.Controls.Add(this.dgVouchers);
            this.pnlGrid.Name = "pnlGrid";
            // 
            // dgVouchers
            // 
            this.dgVouchers.AllowUserToAddRows = false;
            this.dgVouchers.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgVouchers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgVouchers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVouchers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.dgVouchers, "dgVouchers");
            this.dgVouchers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgVouchers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colChequeNo,
            this.colParty,
            this.colChequeDate,
            this.colAmount,
            this.colStatus,
            this.colVoucherType,
            this.colVoucherNo,
            this.colSubmittedDate,
            this.col_ClearingDate,
            this.col_BouncedDate});
            this.dgVouchers.EnableHeadersVisualStyles = false;
            this.dgVouchers.EnterKeyNavigation = false;
            this.dgVouchers.LastKey = System.Windows.Forms.Keys.None;
            this.dgVouchers.Name = "dgVouchers";
            this.dgVouchers.sGridID = null;
            this.dgVouchers.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgVouchers_CellBeginEdit);
            this.dgVouchers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgVouchers_CellContentClick);
            this.dgVouchers.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgVouchers_CellEndEdit);
            this.dgVouchers.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgVouchers_CellValidating);
            // 
            // colChequeNo
            // 
            this.colChequeNo.DataPropertyName = "ChequeNo";
            this.colChequeNo.FillWeight = 76.14214F;
            resources.ApplyResources(this.colChequeNo, "colChequeNo");
            this.colChequeNo.Name = "colChequeNo";
            this.colChequeNo.ReadOnly = true;
            // 
            // colParty
            // 
            this.colParty.DataPropertyName = "PartyName";
            resources.ApplyResources(this.colParty, "colParty");
            this.colParty.Name = "colParty";
            // 
            // colChequeDate
            // 
            this.colChequeDate.DataPropertyName = "Chequedate";
            this.colChequeDate.FillWeight = 104.7716F;
            resources.ApplyResources(this.colChequeDate, "colChequeDate");
            this.colChequeDate.Name = "colChequeDate";
            this.colChequeDate.ReadOnly = true;
            // 
            // colAmount
            // 
            this.colAmount.DataPropertyName = "DcmAmount";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N2";
            dataGridViewCellStyle3.NullValue = null;
            this.colAmount.DefaultCellStyle = dataGridViewCellStyle3;
            this.colAmount.FillWeight = 104.7716F;
            resources.ApplyResources(this.colAmount, "colAmount");
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.DataPropertyName = "Istatus";
            this.colStatus.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colStatus.FillWeight = 104.7716F;
            this.colStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colStatus, "colStatus");
            this.colStatus.Name = "colStatus";
            // 
            // colVoucherType
            // 
            this.colVoucherType.DataPropertyName = "Vouchertype";
            this.colVoucherType.FillWeight = 104.7716F;
            resources.ApplyResources(this.colVoucherType, "colVoucherType");
            this.colVoucherType.Name = "colVoucherType";
            this.colVoucherType.ReadOnly = true;
            // 
            // colVoucherNo
            // 
            this.colVoucherNo.DataPropertyName = "Voucherno";
            this.colVoucherNo.FillWeight = 104.7716F;
            resources.ApplyResources(this.colVoucherNo, "colVoucherNo");
            this.colVoucherNo.Name = "colVoucherNo";
            this.colVoucherNo.ReadOnly = true;
            // 
            // colSubmittedDate
            // 
            this.colSubmittedDate.DataPropertyName = "SubmittedDate";
            resources.ApplyResources(this.colSubmittedDate, "colSubmittedDate");
            this.colSubmittedDate.Name = "colSubmittedDate";
            // 
            // col_ClearingDate
            // 
            this.col_ClearingDate.DataPropertyName = "ClearingDate";
            resources.ApplyResources(this.col_ClearingDate, "col_ClearingDate");
            this.col_ClearingDate.Name = "col_ClearingDate";
            // 
            // col_BouncedDate
            // 
            this.col_BouncedDate.DataPropertyName = "BouncedDate";
            resources.ApplyResources(this.col_BouncedDate, "col_BouncedDate");
            this.col_BouncedDate.Name = "col_BouncedDate";
            // 
            // errPvdr
            // 
            this.errPvdr.ContainerControl = this;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // bindVouchers
            // 
            this.bindVouchers.AllowNew = false;
            // 
            // BankReconciliationView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.lblHeading);
            this.KeyPreview = true;
            this.Name = "BankReconciliationView";
            this.Activated += new System.EventHandler(this.BankReconciliationView_Activated);
            this.Load += new System.EventHandler(this.BankReconciliationView_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.BankReconciliationView_KeyDown);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.pnlFooter2.ResumeLayout(false);
            this.pnlFooter2.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgVouchers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPvdr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindVouchers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlHeader;
        private atACCFramework.UserControls.atCheckBox chkAll;
        private atACCFramework.UserControls.atButton btnShow;
        private atACCFramework.UserControls.TextBoxExt txtBalanceBankStatement;
        private atACCFramework.UserControls.atLabel lblBalanceAsPerBankStatement;
        private atACCFramework.UserControls.atLabel lblOpeningBalanceAsOn;
        private atACCFramework.UserControls.atDateTimePicker dtTo;
        private atACCFramework.UserControls.atLabel lblTo;
        private atACCFramework.UserControls.atDateTimePicker dtFrom;
        private atACCFramework.UserControls.atLabel lblFrom;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.atRadioButton radPayments;
        private atACCFramework.UserControls.atRadioButton radReceipts;
        private atACCFramework.UserControls.atRadioButton radAll;
        private atACCFramework.UserControls.ComboBoxExt cmbParty;
        private atACCFramework.UserControls.atLabel lblPartyOrSupplier;
        private atACCFramework.UserControls.ComboBoxExt cmbBank;
        private atACCFramework.UserControls.atLabel lblBank;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atLabel lblCleared;
        private atACCFramework.UserControls.atPanel pnlFooter2;
        private atACCFramework.UserControls.atButton btnPrint;
        private atACCFramework.UserControls.atButton btnSave;
        private atACCFramework.UserControls.atCheckBox chkPrintWhileSaving;
        private atACCFramework.UserControls.atLabel lblBankReconciliationDifference;
        private atACCFramework.UserControls.atLabel lblClearedAmount;
        private atACCFramework.UserControls.atLabel lblBalanceAsPerBankBook;
        private atACCFramework.UserControls.atLabel lblOtherTransactions;
        private atACCFramework.UserControls.atLabel lblTotalBounced;
        private atACCFramework.UserControls.atLabel lblBounced;
        private atACCFramework.UserControls.atLabel lblTotalNonCleared;
        private atACCFramework.UserControls.atLabel lblNonCleared;
        private atACCFramework.UserControls.atLabel lblTotalCleared;
        private atACCFramework.UserControls.atPanel pnlGrid;
        private System.Windows.Forms.BindingSource bindVouchers;
        private atACCFramework.UserControls.atCheckBox chkAllParty;
        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atGradientPanel pnlSelected;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atNumericLabel lblReconciliationDifference;
        private atACCFramework.UserControls.atNumericLabel lblTotalClearedAmount;
        private atACCFramework.UserControls.atNumericLabel lblBalanceasPerBankBookAmount;
        private atACCFramework.UserControls.atNumericLabel lblOtherTransactionsAmount;
        private atACCFramework.UserControls.atNumericLabel lblOpening;
        public System.Windows.Forms.ErrorProvider errPvdr;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atRadioButton radChequeDate;
        private atACCFramework.UserControls.atRadioButton radTransactionDate;
        private System.Windows.Forms.Button btnSeperator3;
        private atACCFramework.UserControls.atGradientPanel pnlSelected1;
        private atACCFramework.UserControls.atGridView dgVouchers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChequeNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChequeDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.DataGridViewComboBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVoucherType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVoucherNo;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn colSubmittedDate;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn col_ClearingDate;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn col_BouncedDate;
        private atACCFramework.UserControls.atCheckBox chkOtherTransaction;
    }
}