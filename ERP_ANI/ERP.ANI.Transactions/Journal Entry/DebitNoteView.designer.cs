namespace atACC.ANI.Transactions
{
	partial class DebitNoteView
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
			if ( disposing && ( components != null ) )
			{
				components.Dispose();
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DebitNoteView));
            this.pnlHeader3 = new atACCFramework.UserControls.atPanel();
            this.lblRefernceBillDate = new atACCFramework.UserControls.atLabel();
            this.lblExRate = new atACCFramework.UserControls.atLabel();
            this.lblReferenceBillNo = new atACCFramework.UserControls.atLabel();
            this.lblCurrency = new atACCFramework.UserControls.atLabel();
            this.btnAllocation = new atACCFramework.UserControls.atButton();
            this.txtReferenceBillNo = new atACCFramework.UserControls.TextBoxExt();
            this.btnAnalysis = new atACCFramework.UserControls.atButton();
            this.txtNote2 = new atACCFramework.UserControls.TextBoxExt();
            this.lblNote2 = new atACCFramework.UserControls.atLabel();
            this.txtNote1 = new atACCFramework.UserControls.TextBoxExt();
            this.lblNote1 = new atACCFramework.UserControls.atLabel();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.dtpReferenceBillDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblRemarks = new atACCFramework.UserControls.atLabel();
            this.cmbParty = new atACCFramework.UserControls.ComboBoxExt();
            this.lblPartyOrSupplier = new atACCFramework.UserControls.atLabel();
            this.txtExRate = new atACCFramework.UserControls.TextBoxExt();
            this.cmbCurrency = new atACCFramework.UserControls.ComboBoxExt();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblStatus = new System.Windows.Forms.Label();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.Col_slno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Account = new atACCFramework.UserControls.DataGridViewComboBoxColumnExt();
            this.col_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_InclusiveAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_OldBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TransactionTypeID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_TransactionID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_TransactionDTLID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_GSTSlabID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_CGSTPerc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_CGSTAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SGSTPerc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SGSTAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_IGSTPerc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_IGSTAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VATPerc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VATSlabID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_VATAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TAX1SlabID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Tax1Perc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Tax1Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TAX2SlabID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Tax2Perc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Tax2Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TAX3SlabID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Tax3Perc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Tax3Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_NetAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Narration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Comments = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.atlblTot = new atACCFramework.UserControls.atLabel();
            this.lblGrandTotal = new atACCFramework.UserControls.atNumericLabel();
            this.bindDebitNoteDTL = new System.Windows.Forms.BindingSource(this.components);
            this.pnlDetails = new atACCFramework.UserControls.atPanel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.pnlTotals = new atACCFramework.UserControls.atPanel();
            this.txtTotalTax = new atACCFramework.UserControls.TextBoxNormal();
            this.lblTotalTax = new atACCFramework.UserControls.TaxLabel();
            this.lblGross = new atACCFramework.UserControls.atNumericLabel();
            this.grosscap = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.pnlHeader3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDebitNoteDTL)).BeginInit();
            this.pnlDetails.SuspendLayout();
            this.pnlTotals.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.atlblTot);
            this.panel1.Controls.Add(this.lblGrandTotal);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.SetChildIndex(this.lblGrandTotal, 0);
            this.panel1.Controls.SetChildIndex(this.atlblTot, 0);
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.atLabel1);
            this.pnlHeader2.Controls.Add(this.atLabel2);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // pnlHeader3
            // 
            resources.ApplyResources(this.pnlHeader3, "pnlHeader3");
            this.pnlHeader3.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeader3.Controls.Add(this.lblRefernceBillDate);
            this.pnlHeader3.Controls.Add(this.lblExRate);
            this.pnlHeader3.Controls.Add(this.lblReferenceBillNo);
            this.pnlHeader3.Controls.Add(this.lblCurrency);
            this.pnlHeader3.Controls.Add(this.btnAllocation);
            this.pnlHeader3.Controls.Add(this.txtReferenceBillNo);
            this.pnlHeader3.Controls.Add(this.btnAnalysis);
            this.pnlHeader3.Controls.Add(this.txtNote2);
            this.pnlHeader3.Controls.Add(this.lblNote2);
            this.pnlHeader3.Controls.Add(this.txtNote1);
            this.pnlHeader3.Controls.Add(this.lblNote1);
            this.pnlHeader3.Controls.Add(this.txtRemarks);
            this.pnlHeader3.Controls.Add(this.dtpReferenceBillDate);
            this.pnlHeader3.Controls.Add(this.lblRemarks);
            this.pnlHeader3.Controls.Add(this.cmbParty);
            this.pnlHeader3.Controls.Add(this.lblPartyOrSupplier);
            this.pnlHeader3.Controls.Add(this.txtExRate);
            this.pnlHeader3.Controls.Add(this.cmbCurrency);
            this.pnlHeader3.Name = "pnlHeader3";
            // 
            // lblRefernceBillDate
            // 
            resources.ApplyResources(this.lblRefernceBillDate, "lblRefernceBillDate");
            this.lblRefernceBillDate.Editable = false;
            this.lblRefernceBillDate.Edited = false;
            this.lblRefernceBillDate.Name = "lblRefernceBillDate";
            this.lblRefernceBillDate.RequiredField = false;
            // 
            // lblExRate
            // 
            resources.ApplyResources(this.lblExRate, "lblExRate");
            this.lblExRate.Editable = false;
            this.lblExRate.Edited = false;
            this.lblExRate.Name = "lblExRate";
            this.lblExRate.RequiredField = false;
            // 
            // lblReferenceBillNo
            // 
            resources.ApplyResources(this.lblReferenceBillNo, "lblReferenceBillNo");
            this.lblReferenceBillNo.Editable = false;
            this.lblReferenceBillNo.Edited = false;
            this.lblReferenceBillNo.Name = "lblReferenceBillNo";
            this.lblReferenceBillNo.RequiredField = false;
            // 
            // lblCurrency
            // 
            resources.ApplyResources(this.lblCurrency, "lblCurrency");
            this.lblCurrency.Editable = false;
            this.lblCurrency.Edited = false;
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.RequiredField = false;
            // 
            // btnAllocation
            // 
            resources.ApplyResources(this.btnAllocation, "btnAllocation");
            this.btnAllocation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAllocation.FlatAppearance.BorderSize = 0;
            this.btnAllocation.ForeColor = System.Drawing.Color.White;
            this.btnAllocation.Name = "btnAllocation";
            this.btnAllocation.TabStop = false;
            this.btnAllocation.UseVisualStyleBackColor = false;
            this.btnAllocation.Click += new System.EventHandler(this.btnAllocation_Click);
            // 
            // txtReferenceBillNo
            // 
            resources.ApplyResources(this.txtReferenceBillNo, "txtReferenceBillNo");
            this.txtReferenceBillNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtReferenceBillNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReferenceBillNo.Format = null;
            this.txtReferenceBillNo.isAllowNegative = false;
            this.txtReferenceBillNo.isAllowSpecialChar = false;
            this.txtReferenceBillNo.isNumbersOnly = false;
            this.txtReferenceBillNo.isNumeric = false;
            this.txtReferenceBillNo.isReverseSign = false;
            this.txtReferenceBillNo.isTouchable = false;
            this.txtReferenceBillNo.Name = "txtReferenceBillNo";
            this.txtReferenceBillNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnAnalysis
            // 
            resources.ApplyResources(this.btnAnalysis, "btnAnalysis");
            this.btnAnalysis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAnalysis.FlatAppearance.BorderSize = 0;
            this.btnAnalysis.ForeColor = System.Drawing.Color.White;
            this.btnAnalysis.Name = "btnAnalysis";
            this.btnAnalysis.TabStop = false;
            this.btnAnalysis.UseVisualStyleBackColor = false;
            this.btnAnalysis.Click += new System.EventHandler(this.btnAnalysis_Click);
            // 
            // txtNote2
            // 
            resources.ApplyResources(this.txtNote2, "txtNote2");
            this.txtNote2.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNote2.Format = null;
            this.txtNote2.isAllowNegative = false;
            this.txtNote2.isAllowSpecialChar = false;
            this.txtNote2.isNumbersOnly = false;
            this.txtNote2.isNumeric = false;
            this.txtNote2.isReverseSign = false;
            this.txtNote2.isTouchable = false;
            this.txtNote2.Name = "txtNote2";
            this.txtNote2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblNote2
            // 
            resources.ApplyResources(this.lblNote2, "lblNote2");
            this.lblNote2.Editable = false;
            this.lblNote2.Edited = false;
            this.lblNote2.Name = "lblNote2";
            this.lblNote2.RequiredField = false;
            // 
            // txtNote1
            // 
            resources.ApplyResources(this.txtNote1, "txtNote1");
            this.txtNote1.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNote1.Format = null;
            this.txtNote1.isAllowNegative = false;
            this.txtNote1.isAllowSpecialChar = false;
            this.txtNote1.isNumbersOnly = false;
            this.txtNote1.isNumeric = false;
            this.txtNote1.isReverseSign = false;
            this.txtNote1.isTouchable = false;
            this.txtNote1.Name = "txtNote1";
            this.txtNote1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblNote1
            // 
            resources.ApplyResources(this.lblNote1, "lblNote1");
            this.lblNote1.Editable = false;
            this.lblNote1.Edited = false;
            this.lblNote1.Name = "lblNote1";
            this.lblNote1.RequiredField = false;
            // 
            // txtRemarks
            // 
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRemarks.Format = null;
            this.txtRemarks.isAllowNegative = false;
            this.txtRemarks.isAllowSpecialChar = false;
            this.txtRemarks.isNumbersOnly = false;
            this.txtRemarks.isNumeric = false;
            this.txtRemarks.isReverseSign = false;
            this.txtRemarks.isTouchable = false;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // dtpReferenceBillDate
            // 
            resources.ApplyResources(this.dtpReferenceBillDate, "dtpReferenceBillDate");
            this.dtpReferenceBillDate.BackColor = System.Drawing.Color.Transparent;
            this.dtpReferenceBillDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpReferenceBillDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtpReferenceBillDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtpReferenceBillDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtpReferenceBillDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpReferenceBillDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtpReferenceBillDate.Checked = true;
            this.dtpReferenceBillDate.DisableCheckingFinancialPeriod = false;
            this.dtpReferenceBillDate.DisbaleDateTimeFormat = false;
            this.dtpReferenceBillDate.DisbaleShortDateTimeFormat = false;
            this.dtpReferenceBillDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReferenceBillDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpReferenceBillDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpReferenceBillDate.Name = "dtpReferenceBillDate";
            this.dtpReferenceBillDate.Value = new System.DateTime(2019, 5, 24, 17, 36, 1, 510);
            // 
            // lblRemarks
            // 
            resources.ApplyResources(this.lblRemarks, "lblRemarks");
            this.lblRemarks.Editable = false;
            this.lblRemarks.Edited = false;
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.RequiredField = false;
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
            this.cmbParty.SelectedValueChanged += new System.EventHandler(this.cmbParty_SelectedValueChanged);
            // 
            // lblPartyOrSupplier
            // 
            resources.ApplyResources(this.lblPartyOrSupplier, "lblPartyOrSupplier");
            this.lblPartyOrSupplier.Editable = false;
            this.lblPartyOrSupplier.Edited = false;
            this.lblPartyOrSupplier.Name = "lblPartyOrSupplier";
            this.lblPartyOrSupplier.RequiredField = false;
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
            this.txtExRate.Value2 = new decimal(new int[] {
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
            this.cmbCurrency.SelectedValueChanged += new System.EventHandler(this.cmbCurrency_SelectedValueChanged);
            // 
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.BackColor = System.Drawing.Color.Transparent;
            this.txtVoucherNo.DataSource = null;
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.SelectedIndex = -1;
            this.txtVoucherNo.SelectedItem = null;
            this.txtVoucherNo.TabStop = false;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // dtVoucherDate
            // 
            this.dtVoucherDate.BackColor = System.Drawing.Color.Transparent;
            this.dtVoucherDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtVoucherDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtVoucherDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtVoucherDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtVoucherDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtVoucherDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtVoucherDate.Checked = true;
            resources.ApplyResources(this.dtVoucherDate, "dtVoucherDate");
            this.dtVoucherDate.DisableCheckingFinancialPeriod = false;
            this.dtVoucherDate.DisbaleDateTimeFormat = false;
            this.dtVoucherDate.DisbaleShortDateTimeFormat = false;
            this.dtVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtVoucherDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtVoucherDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtVoucherDate.Name = "dtVoucherDate";
            this.dtVoucherDate.TabStop = false;
            this.dtVoucherDate.Value = new System.DateTime(2019, 5, 24, 17, 36, 1, 513);
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.ForeColor = System.Drawing.Color.Crimson;
            this.lblStatus.Name = "lblStatus";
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
            this.col_Amount,
            this.col_InclusiveAmount,
            this.col_OldBalance,
            this.col_TransactionTypeID,
            this.col_TransactionID,
            this.col_TransactionDTLID,
            this.col_ProductID,
            this.col_ProductName,
            this.col_GSTSlabID,
            this.col_CGSTPerc,
            this.col_CGSTAmount,
            this.col_SGSTPerc,
            this.col_SGSTAmount,
            this.col_IGSTPerc,
            this.col_IGSTAmount,
            this.col_VATPerc,
            this.col_VATSlabID,
            this.col_VATAmount,
            this.col_TAX1SlabID,
            this.col_Tax1Perc,
            this.col_Tax1Amount,
            this.col_TAX2SlabID,
            this.col_Tax2Perc,
            this.col_Tax2Amount,
            this.col_TAX3SlabID,
            this.col_Tax3Perc,
            this.col_Tax3Amount,
            this.col_NetAmount,
            this.col_Narration,
            this.col_Comments});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.sGridID = null;
            this.dgDetails.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgDetails_CellBeginEdit);
            this.dgDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellEndEdit);
            this.dgDetails.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellEnter);
            this.dgDetails.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgDetails_DataError);
            this.dgDetails.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgDetails_EditingControlShowing);
            this.dgDetails.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgDetails_RowsAdded);
            this.dgDetails.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgDetails_RowsRemoved);
            // 
            // Col_slno
            // 
            this.Col_slno.DataPropertyName = "SlNo";
            this.Col_slno.FillWeight = 46.19289F;
            resources.ApplyResources(this.Col_slno, "Col_slno");
            this.Col_slno.Name = "Col_slno";
            this.Col_slno.ReadOnly = true;
            // 
            // Col_Account
            // 
            this.Col_Account.DataPropertyName = "FK_AccountID";
            this.Col_Account.FillWeight = 172.8512F;
            this.Col_Account.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.Col_Account, "Col_Account");
            this.Col_Account.Name = "Col_Account";
            this.Col_Account.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_Amount
            // 
            this.col_Amount.DataPropertyName = "Amount";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Amount.DefaultCellStyle = dataGridViewCellStyle3;
            this.col_Amount.FillWeight = 96.19118F;
            resources.ApplyResources(this.col_Amount, "col_Amount");
            this.col_Amount.Name = "col_Amount";
            // 
            // col_InclusiveAmount
            // 
            this.col_InclusiveAmount.DataPropertyName = "InclusiveAmount";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_InclusiveAmount.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.col_InclusiveAmount, "col_InclusiveAmount");
            this.col_InclusiveAmount.Name = "col_InclusiveAmount";
            // 
            // col_OldBalance
            // 
            this.col_OldBalance.DataPropertyName = "OldBalance";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_OldBalance.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.col_OldBalance, "col_OldBalance");
            this.col_OldBalance.Name = "col_OldBalance";
            // 
            // col_TransactionTypeID
            // 
            this.col_TransactionTypeID.DataPropertyName = "FK_MVTransactionTypeID";
            this.col_TransactionTypeID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_TransactionTypeID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_TransactionTypeID, "col_TransactionTypeID");
            this.col_TransactionTypeID.Name = "col_TransactionTypeID";
            // 
            // col_TransactionID
            // 
            this.col_TransactionID.DataPropertyName = "FK_TransactionID";
            this.col_TransactionID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_TransactionID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_TransactionID, "col_TransactionID");
            this.col_TransactionID.Name = "col_TransactionID";
            this.col_TransactionID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_TransactionID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_TransactionDTLID
            // 
            this.col_TransactionDTLID.DataPropertyName = "FK_TransactionDTLID";
            resources.ApplyResources(this.col_TransactionDTLID, "col_TransactionDTLID");
            this.col_TransactionDTLID.Name = "col_TransactionDTLID";
            // 
            // col_ProductID
            // 
            this.col_ProductID.DataPropertyName = "FK_ProductID";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_ProductID.DefaultCellStyle = dataGridViewCellStyle6;
            resources.ApplyResources(this.col_ProductID, "col_ProductID");
            this.col_ProductID.Name = "col_ProductID";
            // 
            // col_ProductName
            // 
            this.col_ProductName.DataPropertyName = "ProductName";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.col_ProductName.DefaultCellStyle = dataGridViewCellStyle7;
            resources.ApplyResources(this.col_ProductName, "col_ProductName");
            this.col_ProductName.Name = "col_ProductName";
            // 
            // col_GSTSlabID
            // 
            this.col_GSTSlabID.DataPropertyName = "FK_GSTSlabID";
            this.col_GSTSlabID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_GSTSlabID, "col_GSTSlabID");
            this.col_GSTSlabID.Name = "col_GSTSlabID";
            this.col_GSTSlabID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_GSTSlabID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_CGSTPerc
            // 
            this.col_CGSTPerc.DataPropertyName = "CGSTPerc";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_CGSTPerc.DefaultCellStyle = dataGridViewCellStyle8;
            resources.ApplyResources(this.col_CGSTPerc, "col_CGSTPerc");
            this.col_CGSTPerc.Name = "col_CGSTPerc";
            // 
            // col_CGSTAmount
            // 
            this.col_CGSTAmount.DataPropertyName = "CGSTAmount";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_CGSTAmount.DefaultCellStyle = dataGridViewCellStyle9;
            resources.ApplyResources(this.col_CGSTAmount, "col_CGSTAmount");
            this.col_CGSTAmount.Name = "col_CGSTAmount";
            this.col_CGSTAmount.ReadOnly = true;
            // 
            // col_SGSTPerc
            // 
            this.col_SGSTPerc.DataPropertyName = "SGSTPerc";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_SGSTPerc.DefaultCellStyle = dataGridViewCellStyle10;
            resources.ApplyResources(this.col_SGSTPerc, "col_SGSTPerc");
            this.col_SGSTPerc.Name = "col_SGSTPerc";
            // 
            // col_SGSTAmount
            // 
            this.col_SGSTAmount.DataPropertyName = "SGSTAmount";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_SGSTAmount.DefaultCellStyle = dataGridViewCellStyle11;
            resources.ApplyResources(this.col_SGSTAmount, "col_SGSTAmount");
            this.col_SGSTAmount.Name = "col_SGSTAmount";
            this.col_SGSTAmount.ReadOnly = true;
            // 
            // col_IGSTPerc
            // 
            this.col_IGSTPerc.DataPropertyName = "IGSTPerc";
            resources.ApplyResources(this.col_IGSTPerc, "col_IGSTPerc");
            this.col_IGSTPerc.Name = "col_IGSTPerc";
            // 
            // col_IGSTAmount
            // 
            this.col_IGSTAmount.DataPropertyName = "IGSTAmount";
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_IGSTAmount.DefaultCellStyle = dataGridViewCellStyle12;
            resources.ApplyResources(this.col_IGSTAmount, "col_IGSTAmount");
            this.col_IGSTAmount.Name = "col_IGSTAmount";
            this.col_IGSTAmount.ReadOnly = true;
            // 
            // col_VATPerc
            // 
            this.col_VATPerc.DataPropertyName = "VATPerc";
            resources.ApplyResources(this.col_VATPerc, "col_VATPerc");
            this.col_VATPerc.Name = "col_VATPerc";
            // 
            // col_VATSlabID
            // 
            this.col_VATSlabID.DataPropertyName = "FK_VATSlabID";
            this.col_VATSlabID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_VATSlabID, "col_VATSlabID");
            this.col_VATSlabID.Name = "col_VATSlabID";
            this.col_VATSlabID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_VATSlabID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_VATAmount
            // 
            this.col_VATAmount.DataPropertyName = "VATAmount";
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_VATAmount.DefaultCellStyle = dataGridViewCellStyle13;
            resources.ApplyResources(this.col_VATAmount, "col_VATAmount");
            this.col_VATAmount.Name = "col_VATAmount";
            this.col_VATAmount.ReadOnly = true;
            // 
            // col_TAX1SlabID
            // 
            this.col_TAX1SlabID.DataPropertyName = "FK_TAX1SlabID";
            this.col_TAX1SlabID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_TAX1SlabID, "col_TAX1SlabID");
            this.col_TAX1SlabID.Name = "col_TAX1SlabID";
            this.col_TAX1SlabID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_TAX1SlabID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_Tax1Perc
            // 
            this.col_Tax1Perc.DataPropertyName = "Tax1Perc";
            resources.ApplyResources(this.col_Tax1Perc, "col_Tax1Perc");
            this.col_Tax1Perc.Name = "col_Tax1Perc";
            // 
            // col_Tax1Amount
            // 
            this.col_Tax1Amount.DataPropertyName = "Tax1Amount";
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Tax1Amount.DefaultCellStyle = dataGridViewCellStyle14;
            resources.ApplyResources(this.col_Tax1Amount, "col_Tax1Amount");
            this.col_Tax1Amount.Name = "col_Tax1Amount";
            this.col_Tax1Amount.ReadOnly = true;
            // 
            // col_TAX2SlabID
            // 
            this.col_TAX2SlabID.DataPropertyName = "FK_TAX2SlabID";
            this.col_TAX2SlabID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_TAX2SlabID, "col_TAX2SlabID");
            this.col_TAX2SlabID.Name = "col_TAX2SlabID";
            this.col_TAX2SlabID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_TAX2SlabID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_Tax2Perc
            // 
            this.col_Tax2Perc.DataPropertyName = "Tax2Perc";
            resources.ApplyResources(this.col_Tax2Perc, "col_Tax2Perc");
            this.col_Tax2Perc.Name = "col_Tax2Perc";
            // 
            // col_Tax2Amount
            // 
            this.col_Tax2Amount.DataPropertyName = "Tax2Amount";
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Tax2Amount.DefaultCellStyle = dataGridViewCellStyle15;
            resources.ApplyResources(this.col_Tax2Amount, "col_Tax2Amount");
            this.col_Tax2Amount.Name = "col_Tax2Amount";
            this.col_Tax2Amount.ReadOnly = true;
            // 
            // col_TAX3SlabID
            // 
            this.col_TAX3SlabID.DataPropertyName = "FK_TAX3SlabID";
            this.col_TAX3SlabID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_TAX3SlabID, "col_TAX3SlabID");
            this.col_TAX3SlabID.Name = "col_TAX3SlabID";
            this.col_TAX3SlabID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_TAX3SlabID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_Tax3Perc
            // 
            this.col_Tax3Perc.DataPropertyName = "Tax3Perc";
            resources.ApplyResources(this.col_Tax3Perc, "col_Tax3Perc");
            this.col_Tax3Perc.Name = "col_Tax3Perc";
            // 
            // col_Tax3Amount
            // 
            this.col_Tax3Amount.DataPropertyName = "Tax3Amount";
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Tax3Amount.DefaultCellStyle = dataGridViewCellStyle16;
            resources.ApplyResources(this.col_Tax3Amount, "col_Tax3Amount");
            this.col_Tax3Amount.Name = "col_Tax3Amount";
            this.col_Tax3Amount.ReadOnly = true;
            // 
            // col_NetAmount
            // 
            this.col_NetAmount.DataPropertyName = "NetAmount";
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_NetAmount.DefaultCellStyle = dataGridViewCellStyle17;
            resources.ApplyResources(this.col_NetAmount, "col_NetAmount");
            this.col_NetAmount.Name = "col_NetAmount";
            this.col_NetAmount.ReadOnly = true;
            // 
            // col_Narration
            // 
            this.col_Narration.DataPropertyName = "Narration";
            this.col_Narration.FillWeight = 96.19118F;
            resources.ApplyResources(this.col_Narration, "col_Narration");
            this.col_Narration.Name = "col_Narration";
            // 
            // col_Comments
            // 
            this.col_Comments.DataPropertyName = "Comments";
            this.col_Comments.FillWeight = 96.19118F;
            resources.ApplyResources(this.col_Comments, "col_Comments");
            this.col_Comments.Name = "col_Comments";
            // 
            // atlblTot
            // 
            resources.ApplyResources(this.atlblTot, "atlblTot");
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
            // pnlDetails
            // 
            resources.ApplyResources(this.pnlDetails, "pnlDetails");
            this.pnlDetails.BackColor = System.Drawing.SystemColors.Window;
            this.pnlDetails.Controls.Add(this.dgDetails);
            this.pnlDetails.Controls.Add(this.atPanel1);
            this.pnlDetails.Name = "pnlDetails";
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.Name = "atPanel1";
            // 
            // pnlTotals
            // 
            resources.ApplyResources(this.pnlTotals, "pnlTotals");
            this.pnlTotals.BackColor = System.Drawing.SystemColors.Window;
            this.pnlTotals.Controls.Add(this.txtTotalTax);
            this.pnlTotals.Controls.Add(this.lblTotalTax);
            this.pnlTotals.Controls.Add(this.lblGross);
            this.pnlTotals.Controls.Add(this.grosscap);
            this.pnlTotals.Controls.Add(this.lblStatus);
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
            // DebitNoteView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlHeader3);
            this.Controls.Add(this.pnlDetails);
            this.Controls.Add(this.pnlTotals);
            this.Name = "DebitNoteView";
            this.NewRecord = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.DebitNoteView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.DebitNoteView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.DebitNoteView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.DebitNoteView_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.DebitNoteView_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.DebitNoteView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.DebitNoteView_atDelete);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.DebitNoteView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.DebitNoteView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.DebitNoteView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.DebitNoteView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.DebitNoteView_atBeforeSearch);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DebitNoteView_KeyDown);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlTotals, 0);
            this.Controls.SetChildIndex(this.pnlDetails, 0);
            this.Controls.SetChildIndex(this.pnlHeader3, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlHeader3.ResumeLayout(false);
            this.pnlHeader3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDebitNoteDTL)).EndInit();
            this.pnlDetails.ResumeLayout(false);
            this.pnlTotals.ResumeLayout(false);
            this.pnlTotals.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

		private atACCFramework.UserControls.TextBoxExt txtExRate;
        private atACCFramework.UserControls.ComboBoxExt cmbCurrency;
		private atACCFramework.UserControls.TextBoxExt txtRemarks;
		private atACCFramework.UserControls.atLabel lblRemarks;
		private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel atLabel2;
		private atACCFramework.UserControls.atLabel atLabel1;
		private atACCFramework.UserControls.atGridView dgDetails;
		private atACCFramework.UserControls.ComboBoxExt cmbParty;
		private atACCFramework.UserControls.atLabel lblPartyOrSupplier;
		private atACCFramework.UserControls.atDateTimePicker dtpReferenceBillDate;
        private atACCFramework.UserControls.TextBoxExt txtReferenceBillNo;
		private System.Windows.Forms.BindingSource bindDebitNoteDTL;
		private atACCFramework.UserControls.atPanel pnlHeader3;
		private atACCFramework.UserControls.TextBoxExt txtNote2;
		private atACCFramework.UserControls.atLabel lblNote2;
		private atACCFramework.UserControls.TextBoxExt txtNote1;
		private atACCFramework.UserControls.atLabel lblNote1;
		private System.Windows.Forms.Label lblStatus;
		private atACCFramework.UserControls.atLabel atlblTot;
		private atACCFramework.UserControls.atNumericLabel lblGrandTotal;
		private atACCFramework.UserControls.atButton btnAnalysis;
		private atACCFramework.UserControls.atPanel pnlDetails;
		private atACCFramework.UserControls.atPanel atPanel1;
		private atACCFramework.UserControls.atPanel pnlTotals;
		private atACCFramework.UserControls.atButton btnAllocation;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblRefernceBillDate;
        private atACCFramework.UserControls.atLabel lblExRate;
        private atACCFramework.UserControls.atLabel lblReferenceBillNo;
        private atACCFramework.UserControls.atLabel lblCurrency;
		private atACCFramework.UserControls.TextBoxNormal txtTotalTax;
		private atACCFramework.UserControls.TaxLabel lblTotalTax;
		private atACCFramework.UserControls.atNumericLabel lblGross;
		private atACCFramework.UserControls.atLabel grosscap;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_slno;
        private atACCFramework.UserControls.DataGridViewComboBoxColumnExt Col_Account;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_InclusiveAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_OldBalance;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_TransactionTypeID;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_TransactionID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_TransactionDTLID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ProductID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ProductName;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_GSTSlabID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CGSTPerc;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CGSTAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SGSTPerc;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SGSTAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_IGSTPerc;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_IGSTAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VATPerc;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_VATSlabID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VATAmount;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_TAX1SlabID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Tax1Perc;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Tax1Amount;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_TAX2SlabID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Tax2Perc;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Tax2Amount;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_TAX3SlabID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Tax3Perc;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Tax3Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_NetAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Narration;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Comments;
    }
}