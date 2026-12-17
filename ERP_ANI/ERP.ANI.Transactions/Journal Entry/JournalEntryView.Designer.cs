namespace atACC.ANI.Transactions
{
    partial class JournalEntryView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(JournalEntryView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtJournalNo = new atACCFramework.UserControls.atUpDown();
            this.btnAnalysis = new atACCFramework.UserControls.atButton();
            this.txtExRate = new atACCFramework.UserControls.TextBoxExt();
            this.lblCurrency = new atACCFramework.UserControls.atLabel();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.lblRemarks = new atACCFramework.UserControls.atLabel();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.chkAllowCashAcc = new atACCFramework.UserControls.atCheckBox();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.cmbCurrency = new atACCFramework.UserControls.ComboBoxExt();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.btnAddAccount = new atACCFramework.UserControls.atButton();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.atLabel7 = new atACCFramework.UserControls.atLabel();
            this.atLabel8 = new atACCFramework.UserControls.atLabel();
            this.lbltotdebit = new atACCFramework.UserControls.atNumericLabel();
            this.lbltotcredit = new atACCFramework.UserControls.atNumericLabel();
            this.lbltotDiff = new atACCFramework.UserControls.atNumericLabel();
            this.bindJournalEntryDTL = new System.Windows.Forms.BindingSource(this.components);
            this.pnlHeader3 = new atACCFramework.UserControls.atPanel();
            this.lblExRate = new atACCFramework.UserControls.atLabel();
            this.pnlGrid = new atACCFramework.UserControls.atPanel();
            this.lblCancelledStatus = new System.Windows.Forms.Label();
            this.Col_slno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Account = new atACCFramework.UserControls.DataGridViewComboBoxColumnExt();
            this.col_Debit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Credit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Comments = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_DueDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindJournalEntryDTL)).BeginInit();
            this.pnlHeader3.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.txtJournalNo);
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // txtJournalNo
            // 
            resources.ApplyResources(this.txtJournalNo, "txtJournalNo");
            this.txtJournalNo.BackColor = System.Drawing.Color.Transparent;
            this.txtJournalNo.DataSource = null;
            this.errProvider.SetIconAlignment(this.txtJournalNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtJournalNo.IconAlignment"))));
            this.txtJournalNo.Name = "txtJournalNo";
            this.txtJournalNo.SelectedIndex = -1;
            this.txtJournalNo.SelectedItem = null;
            this.txtJournalNo.TabStop = false;
            // 
            // btnAnalysis
            // 
            resources.ApplyResources(this.btnAnalysis, "btnAnalysis");
            this.btnAnalysis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAnalysis.FlatAppearance.BorderSize = 0;
            this.btnAnalysis.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnAnalysis, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnAnalysis.IconAlignment"))));
            this.btnAnalysis.Name = "btnAnalysis";
            this.btnAnalysis.TabStop = false;
            this.btnAnalysis.UseVisualStyleBackColor = false;
            this.btnAnalysis.Click += new System.EventHandler(this.btnAnalysis_Click);
            // 
            // txtExRate
            // 
            this.txtExRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtExRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtExRate.Format = null;
            this.errProvider.SetIconAlignment(this.txtExRate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtExRate.IconAlignment"))));
            this.txtExRate.isAllowNegative = false;
            this.txtExRate.isAllowSpecialChar = false;
            this.txtExRate.isNumbersOnly = false;
            this.txtExRate.isNumeric = true;
            this.txtExRate.isReverseSign = false;
            this.txtExRate.isTouchable = false;
            resources.ApplyResources(this.txtExRate, "txtExRate");
            this.txtExRate.Name = "txtExRate";
            this.txtExRate.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtExRate.Enter += new System.EventHandler(this.txtExRate_Enter);
            this.txtExRate.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtExRate_KeyUp);
            // 
            // lblCurrency
            // 
            resources.ApplyResources(this.lblCurrency, "lblCurrency");
            this.lblCurrency.Editable = false;
            this.lblCurrency.Edited = false;
            this.errProvider.SetIconAlignment(this.lblCurrency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCurrency.IconAlignment"))));
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.RequiredField = false;
            // 
            // txtRemarks
            // 
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRemarks.Format = null;
            this.errProvider.SetIconAlignment(this.txtRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtRemarks.IconAlignment"))));
            this.txtRemarks.isAllowNegative = false;
            this.txtRemarks.isAllowSpecialChar = false;
            this.txtRemarks.isNumbersOnly = false;
            this.txtRemarks.isNumeric = false;
            this.txtRemarks.isReverseSign = false;
            this.txtRemarks.isTouchable = false;
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblRemarks
            // 
            resources.ApplyResources(this.lblRemarks, "lblRemarks");
            this.lblRemarks.Editable = false;
            this.lblRemarks.Edited = false;
            this.errProvider.SetIconAlignment(this.lblRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRemarks.IconAlignment"))));
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.RequiredField = false;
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
            this.errProvider.SetIconAlignment(this.dtVoucherDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtVoucherDate.IconAlignment"))));
            this.dtVoucherDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtVoucherDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtVoucherDate.Name = "dtVoucherDate";
            this.dtVoucherDate.TabStop = false;
            this.dtVoucherDate.Value = new System.DateTime(2019, 5, 24, 17, 40, 59, 975);
            // 
            // lblVoucherDate
            // 
            resources.ApplyResources(this.lblVoucherDate, "lblVoucherDate");
            this.lblVoucherDate.Editable = false;
            this.lblVoucherDate.Edited = false;
            this.errProvider.SetIconAlignment(this.lblVoucherDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherDate.IconAlignment"))));
            this.lblVoucherDate.Name = "lblVoucherDate";
            this.lblVoucherDate.RequiredField = false;
            // 
            // chkAllowCashAcc
            // 
            resources.ApplyResources(this.chkAllowCashAcc, "chkAllowCashAcc");
            this.errProvider.SetIconAlignment(this.chkAllowCashAcc, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkAllowCashAcc.IconAlignment"))));
            this.chkAllowCashAcc.Name = "chkAllowCashAcc";
            this.chkAllowCashAcc.UseVisualStyleBackColor = true;
            this.chkAllowCashAcc.CheckedChanged += new System.EventHandler(this.chkAllowCashAcc_CheckedChanged);
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.lblVoucherNo.Editable = false;
            this.lblVoucherNo.Edited = false;
            this.errProvider.SetIconAlignment(this.lblVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherNo.IconAlignment"))));
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // cmbCurrency
            // 
            this.cmbCurrency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCurrency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCurrency.DropDownHeight = 300;
            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbCurrency, "cmbCurrency");
            this.cmbCurrency.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbCurrency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbCurrency.IconAlignment"))));
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.SelectedIndexChanged += new System.EventHandler(this.cmbCurrency_SelectedIndexChanged);
            // 
            // dgDetails
            // 
            this.dgDetails.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_slno,
            this.Col_Account,
            this.col_Debit,
            this.col_Credit,
            this.col_Comments,
            this.col_DueDays});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.errProvider.SetIconAlignment(this.dgDetails, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgDetails.IconAlignment"))));
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgDetails.sGridID = null;
            this.dgDetails.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgDetails_CellBeginEdit);
            this.dgDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellEndEdit);
            this.dgDetails.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgDetails_CellValidating);
            this.dgDetails.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgDetails_DataError);
            this.dgDetails.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgDetails_EditingControlShowing);
            this.dgDetails.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgDetails_RowsRemoved);
            this.dgDetails.RowValidating += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgDetails_RowValidating);
            // 
            // btnAddAccount
            // 
            resources.ApplyResources(this.btnAddAccount, "btnAddAccount");
            this.btnAddAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAddAccount.FlatAppearance.BorderSize = 0;
            this.btnAddAccount.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnAddAccount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnAddAccount.IconAlignment"))));
            this.btnAddAccount.Name = "btnAddAccount";
            this.btnAddAccount.UseVisualStyleBackColor = false;
            this.btnAddAccount.Click += new System.EventHandler(this.btnAddAccount_Click);
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.atLabel4.Editable = false;
            this.atLabel4.Edited = false;
            this.errProvider.SetIconAlignment(this.atLabel4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel4.IconAlignment"))));
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // atLabel7
            // 
            resources.ApplyResources(this.atLabel7, "atLabel7");
            this.atLabel7.Editable = false;
            this.atLabel7.Edited = false;
            this.errProvider.SetIconAlignment(this.atLabel7, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel7.IconAlignment"))));
            this.atLabel7.Name = "atLabel7";
            this.atLabel7.RequiredField = false;
            // 
            // atLabel8
            // 
            resources.ApplyResources(this.atLabel8, "atLabel8");
            this.atLabel8.Editable = false;
            this.atLabel8.Edited = false;
            this.errProvider.SetIconAlignment(this.atLabel8, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel8.IconAlignment"))));
            this.atLabel8.Name = "atLabel8";
            this.atLabel8.RequiredField = false;
            // 
            // lbltotdebit
            // 
            resources.ApplyResources(this.lbltotdebit, "lbltotdebit");
            this.lbltotdebit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotdebit.Editable = false;
            this.lbltotdebit.Edited = false;
            this.lbltotdebit.ForeColor = System.Drawing.Color.Black;
            this.lbltotdebit.Format = "N2";
            this.errProvider.SetIconAlignment(this.lbltotdebit, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lbltotdebit.IconAlignment"))));
            this.lbltotdebit.Name = "lbltotdebit";
            this.lbltotdebit.RequiredField = false;
            this.lbltotdebit.UseCompatibleTextRendering = true;
            this.lbltotdebit.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lbltotcredit
            // 
            resources.ApplyResources(this.lbltotcredit, "lbltotcredit");
            this.lbltotcredit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotcredit.Editable = false;
            this.lbltotcredit.Edited = false;
            this.lbltotcredit.ForeColor = System.Drawing.Color.Black;
            this.lbltotcredit.Format = "N2";
            this.errProvider.SetIconAlignment(this.lbltotcredit, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lbltotcredit.IconAlignment"))));
            this.lbltotcredit.Name = "lbltotcredit";
            this.lbltotcredit.RequiredField = false;
            this.lbltotcredit.UseCompatibleTextRendering = true;
            this.lbltotcredit.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lbltotDiff
            // 
            resources.ApplyResources(this.lbltotDiff, "lbltotDiff");
            this.lbltotDiff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotDiff.Editable = false;
            this.lbltotDiff.Edited = false;
            this.lbltotDiff.ForeColor = System.Drawing.Color.Black;
            this.lbltotDiff.Format = "N2";
            this.errProvider.SetIconAlignment(this.lbltotDiff, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lbltotDiff.IconAlignment"))));
            this.lbltotDiff.Name = "lbltotDiff";
            this.lbltotDiff.RequiredField = false;
            this.lbltotDiff.UseCompatibleTextRendering = true;
            this.lbltotDiff.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // pnlHeader3
            // 
            resources.ApplyResources(this.pnlHeader3, "pnlHeader3");
            this.pnlHeader3.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeader3.Controls.Add(this.chkAllowCashAcc);
            this.pnlHeader3.Controls.Add(this.lblExRate);
            this.pnlHeader3.Controls.Add(this.txtExRate);
            this.pnlHeader3.Controls.Add(this.btnAnalysis);
            this.pnlHeader3.Controls.Add(this.lblRemarks);
            this.pnlHeader3.Controls.Add(this.txtRemarks);
            this.pnlHeader3.Controls.Add(this.lblCurrency);
            this.pnlHeader3.Controls.Add(this.cmbCurrency);
            this.pnlHeader3.Name = "pnlHeader3";
            // 
            // lblExRate
            // 
            resources.ApplyResources(this.lblExRate, "lblExRate");
            this.lblExRate.Editable = false;
            this.lblExRate.Edited = false;
            this.lblExRate.Name = "lblExRate";
            this.lblExRate.RequiredField = false;
            // 
            // pnlGrid
            // 
            resources.ApplyResources(this.pnlGrid, "pnlGrid");
            this.pnlGrid.BackColor = System.Drawing.SystemColors.Window;
            this.pnlGrid.Controls.Add(this.dgDetails);
            this.pnlGrid.Name = "pnlGrid";
            // 
            // lblCancelledStatus
            // 
            resources.ApplyResources(this.lblCancelledStatus, "lblCancelledStatus");
            this.lblCancelledStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblCancelledStatus.ForeColor = System.Drawing.Color.Crimson;
            this.lblCancelledStatus.Name = "lblCancelledStatus";
            // 
            // Col_slno
            // 
            this.Col_slno.DataPropertyName = "SlNo";
            this.Col_slno.FillWeight = 25.48885F;
            resources.ApplyResources(this.Col_slno, "Col_slno");
            this.Col_slno.Name = "Col_slno";
            this.Col_slno.ReadOnly = true;
            // 
            // Col_Account
            // 
            this.Col_Account.DataPropertyName = "FK_AccountID";
            this.Col_Account.FillWeight = 147.7505F;
            this.Col_Account.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.Col_Account, "Col_Account");
            this.Col_Account.Name = "Col_Account";
            this.Col_Account.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_Debit
            // 
            this.col_Debit.DataPropertyName = "Debit";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Debit.DefaultCellStyle = dataGridViewCellStyle3;
            this.col_Debit.FillWeight = 80F;
            resources.ApplyResources(this.col_Debit, "col_Debit");
            this.col_Debit.Name = "col_Debit";
            // 
            // col_Credit
            // 
            this.col_Credit.DataPropertyName = "Credit";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Credit.DefaultCellStyle = dataGridViewCellStyle4;
            this.col_Credit.FillWeight = 80F;
            resources.ApplyResources(this.col_Credit, "col_Credit");
            this.col_Credit.Name = "col_Credit";
            // 
            // col_Comments
            // 
            this.col_Comments.DataPropertyName = "Comments";
            this.col_Comments.FillWeight = 85F;
            resources.ApplyResources(this.col_Comments, "col_Comments");
            this.col_Comments.Name = "col_Comments";
            // 
            // col_DueDays
            // 
            this.col_DueDays.DataPropertyName = "DueDays";
            this.col_DueDays.FillWeight = 50F;
            resources.ApplyResources(this.col_DueDays, "col_DueDays");
            this.col_DueDays.Name = "col_DueDays";
            this.col_DueDays.ReadOnly = true;
            // 
            // JournalEntryView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.lblCancelledStatus);
            this.Controls.Add(this.pnlHeader3);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.btnAddAccount);
            this.Controls.Add(this.lbltotcredit);
            this.Controls.Add(this.lbltotDiff);
            this.Controls.Add(this.lbltotdebit);
            this.Controls.Add(this.atLabel8);
            this.Controls.Add(this.atLabel7);
            this.Controls.Add(this.atLabel4);
            this.Name = "JournalEntryView";
            this.NewRecord = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.JournalEntryView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.JournalEntryView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.JournalEntryView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.JournalEntryView_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.JournalEntryView_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.JournalEntryView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.JournalEntryView_atDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.JournalEntryView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.JournalEntryView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.JournalEntryView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.JournalEntryView_atBeforeSearch);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.JournalEntryView_KeyDown);
            this.Controls.SetChildIndex(this.atLabel4, 0);
            this.Controls.SetChildIndex(this.atLabel7, 0);
            this.Controls.SetChildIndex(this.atLabel8, 0);
            this.Controls.SetChildIndex(this.lbltotdebit, 0);
            this.Controls.SetChildIndex(this.lbltotDiff, 0);
            this.Controls.SetChildIndex(this.lbltotcredit, 0);
            this.Controls.SetChildIndex(this.btnAddAccount, 0);
            this.Controls.SetChildIndex(this.pnlGrid, 0);
            this.Controls.SetChildIndex(this.pnlHeader3, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.lblCancelledStatus, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindJournalEntryDTL)).EndInit();
            this.pnlHeader3.ResumeLayout(false);
            this.pnlHeader3.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atCheckBox chkAllowCashAcc;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.atLabel lblRemarks;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.atGridView dgDetails;
        private atACCFramework.UserControls.atButton btnAddAccount;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atLabel lblCurrency;
		private atACCFramework.UserControls.ComboBoxExt cmbCurrency;
        private atACCFramework.UserControls.TextBoxExt txtExRate;
        private System.Windows.Forms.BindingSource bindJournalEntryDTL;
        private atACCFramework.UserControls.atLabel atLabel7;
        private atACCFramework.UserControls.atLabel atLabel8;
        private atACCFramework.UserControls.atNumericLabel lbltotdebit;
        private atACCFramework.UserControls.atNumericLabel lbltotcredit;
        private atACCFramework.UserControls.atNumericLabel lbltotDiff;
		private atACCFramework.UserControls.atButton btnAnalysis;
        private atACCFramework.UserControls.atUpDown txtJournalNo;
        private atACCFramework.UserControls.atPanel pnlHeader3;
        private atACCFramework.UserControls.atLabel lblExRate;
        private atACCFramework.UserControls.atPanel pnlGrid;
        private System.Windows.Forms.Label lblCancelledStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_slno;
        private atACCFramework.UserControls.DataGridViewComboBoxColumnExt Col_Account;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Debit;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Credit;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Comments;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_DueDays;
    }
}