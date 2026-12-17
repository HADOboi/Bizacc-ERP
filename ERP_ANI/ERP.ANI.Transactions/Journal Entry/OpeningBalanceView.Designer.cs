namespace atACC.ANI.Transactions
{
    partial class OpeningBalanceView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OpeningBalanceView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.btnAnalysis = new atACCFramework.UserControls.atButton();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.btnAddAccount = new atACCFramework.UserControls.atButton();
            this.lblTotalDebit = new atACCFramework.UserControls.atLabel();
            this.bindOpeningBalanceDTL = new System.Windows.Forms.BindingSource();
            this.lbltotdebit = new atACCFramework.UserControls.atNumericLabel();
            this.lbltotcredit = new atACCFramework.UserControls.atNumericLabel();
            this.pnlHeader3 = new atACCFramework.UserControls.atPanel();
            this.pnlGrid = new atACCFramework.UserControls.atPanel();
            this.llTotalCredit = new atACCFramework.UserControls.atLabel();
            this.lblCancelledStatus = new System.Windows.Forms.Label();
            this.col_slno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Account = new atACCFramework.UserControls.DataGridViewComboBoxColumnExt();
            this.col_Debit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Credit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Comments = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Currency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ExRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindOpeningBalanceDTL)).BeginInit();
            this.pnlHeader3.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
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
            // lblVoucherDate
            // 
            resources.ApplyResources(this.lblVoucherDate, "lblVoucherDate");
            this.lblVoucherDate.Editable = false;
            this.lblVoucherDate.Edited = false;
            this.lblVoucherDate.Name = "lblVoucherDate";
            this.lblVoucherDate.RequiredField = false;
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
            this.dtVoucherDate.Value = new System.DateTime(2019, 5, 22, 9, 52, 48, 509);
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.lblVoucherNo.Editable = false;
            this.lblVoucherNo.Edited = false;
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // dgDetails
            // 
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
            this.col_slno,
            this.col_Account,
            this.col_Debit,
            this.col_Credit,
            this.col_Comments,
            this.col_Currency,
            this.col_ExRate});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.sGridID = null;
            this.dgDetails.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgDetails_CellBeginEdit);
            this.dgDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellEndEdit);
            this.dgDetails.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgDetails_CellValidating);
            this.dgDetails.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellValueChanged);
            this.dgDetails.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgDetails_DataError);
            this.dgDetails.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgDetails_EditingControlShowing);
            this.dgDetails.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgDetails_RowsRemoved);
            // 
            // btnAddAccount
            // 
            resources.ApplyResources(this.btnAddAccount, "btnAddAccount");
            this.btnAddAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAddAccount.FlatAppearance.BorderSize = 0;
            this.btnAddAccount.ForeColor = System.Drawing.Color.White;
            this.btnAddAccount.Name = "btnAddAccount";
            this.btnAddAccount.UseVisualStyleBackColor = false;
            this.btnAddAccount.Click += new System.EventHandler(this.btnAddAccount_Click);
            // 
            // lblTotalDebit
            // 
            resources.ApplyResources(this.lblTotalDebit, "lblTotalDebit");
            this.lblTotalDebit.Editable = false;
            this.lblTotalDebit.Edited = false;
            this.lblTotalDebit.Name = "lblTotalDebit";
            this.lblTotalDebit.RequiredField = false;
            // 
            // lbltotdebit
            // 
            resources.ApplyResources(this.lbltotdebit, "lbltotdebit");
            this.lbltotdebit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotdebit.Editable = false;
            this.lbltotdebit.Edited = false;
            this.lbltotdebit.ForeColor = System.Drawing.Color.Black;
            this.lbltotdebit.Format = "N2";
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
            this.lbltotcredit.Name = "lbltotcredit";
            this.lbltotcredit.RequiredField = false;
            this.lbltotcredit.UseCompatibleTextRendering = true;
            this.lbltotcredit.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // pnlHeader3
            // 
            resources.ApplyResources(this.pnlHeader3, "pnlHeader3");
            this.pnlHeader3.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeader3.Controls.Add(this.btnAnalysis);
            this.pnlHeader3.Name = "pnlHeader3";
            // 
            // pnlGrid
            // 
            resources.ApplyResources(this.pnlGrid, "pnlGrid");
            this.pnlGrid.BackColor = System.Drawing.SystemColors.Window;
            this.pnlGrid.Controls.Add(this.dgDetails);
            this.pnlGrid.Name = "pnlGrid";
            // 
            // llTotalCredit
            // 
            resources.ApplyResources(this.llTotalCredit, "llTotalCredit");
            this.llTotalCredit.Editable = false;
            this.llTotalCredit.Edited = false;
            this.llTotalCredit.Name = "llTotalCredit";
            this.llTotalCredit.RequiredField = false;
            // 
            // lblCancelledStatus
            // 
            resources.ApplyResources(this.lblCancelledStatus, "lblCancelledStatus");
            this.lblCancelledStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblCancelledStatus.ForeColor = System.Drawing.Color.Crimson;
            this.lblCancelledStatus.Name = "lblCancelledStatus";
            // 
            // col_slno
            // 
            this.col_slno.DataPropertyName = "SlNo";
            this.col_slno.FillWeight = 44.10213F;
            resources.ApplyResources(this.col_slno, "col_slno");
            this.col_slno.Name = "col_slno";
            this.col_slno.ReadOnly = true;
            // 
            // col_Account
            // 
            this.col_Account.DataPropertyName = "FK_AccountID";
            this.col_Account.FillWeight = 243.6548F;
            this.col_Account.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_Account, "col_Account");
            this.col_Account.Name = "col_Account";
            this.col_Account.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_Debit
            // 
            this.col_Debit.DataPropertyName = "Debit";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Debit.DefaultCellStyle = dataGridViewCellStyle3;
            this.col_Debit.FillWeight = 78.06077F;
            resources.ApplyResources(this.col_Debit, "col_Debit");
            this.col_Debit.Name = "col_Debit";
            // 
            // col_Credit
            // 
            this.col_Credit.DataPropertyName = "Credit";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Credit.DefaultCellStyle = dataGridViewCellStyle4;
            this.col_Credit.FillWeight = 78.06077F;
            resources.ApplyResources(this.col_Credit, "col_Credit");
            this.col_Credit.Name = "col_Credit";
            // 
            // col_Comments
            // 
            this.col_Comments.DataPropertyName = "Comments";
            this.col_Comments.FillWeight = 78.06077F;
            resources.ApplyResources(this.col_Comments, "col_Comments");
            this.col_Comments.Name = "col_Comments";
            // 
            // col_Currency
            // 
            this.col_Currency.DataPropertyName = "Currency";
            resources.ApplyResources(this.col_Currency, "col_Currency");
            this.col_Currency.Name = "col_Currency";
            this.col_Currency.ReadOnly = true;
            this.col_Currency.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // col_ExRate
            // 
            this.col_ExRate.DataPropertyName = "ExRate";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_ExRate.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.col_ExRate, "col_ExRate");
            this.col_ExRate.Name = "col_ExRate";
            this.col_ExRate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // OpeningBalanceView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblCancelledStatus);
            this.Controls.Add(this.llTotalCredit);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlHeader3);
            this.Controls.Add(this.lbltotcredit);
            this.Controls.Add(this.lbltotdebit);
            this.Controls.Add(this.lblTotalDebit);
            this.Controls.Add(this.btnAddAccount);
            this.Name = "OpeningBalanceView";
            this.NewRecord = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.OpeningBalanceView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.OpeningBalanceView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.OpeningBalanceView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.OpeningBalanceView_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.OpeningBalanceView_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.OpeningBalanceView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.OpeningBalanceView_atDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.OpeningBalanceView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.OpeningBalanceView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.OpeningBalanceView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.OpeningBalanceView_atBeforeSearch);
            this.Load += new System.EventHandler(this.OpeningBalanceView_Load);
            this.Shown += new System.EventHandler(this.OpeningBalanceView_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OpeningBalanceView_KeyDown);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.btnAddAccount, 0);
            this.Controls.SetChildIndex(this.lblTotalDebit, 0);
            this.Controls.SetChildIndex(this.lbltotdebit, 0);
            this.Controls.SetChildIndex(this.lbltotcredit, 0);
            this.Controls.SetChildIndex(this.pnlHeader3, 0);
            this.Controls.SetChildIndex(this.pnlGrid, 0);
            this.Controls.SetChildIndex(this.llTotalCredit, 0);
            this.Controls.SetChildIndex(this.lblCancelledStatus, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindOpeningBalanceDTL)).EndInit();
            this.pnlHeader3.ResumeLayout(false);
            this.pnlGrid.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atGridView dgDetails;
        private atACCFramework.UserControls.atButton btnAddAccount;
        private atACCFramework.UserControls.atLabel lblTotalDebit;
        private System.Windows.Forms.BindingSource bindOpeningBalanceDTL;
        private atACCFramework.UserControls.atNumericLabel lbltotdebit;
        private atACCFramework.UserControls.atNumericLabel lbltotcredit;
		private atACCFramework.UserControls.atButton btnAnalysis;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.atPanel pnlHeader3;
        private atACCFramework.UserControls.atPanel pnlGrid;
        private atACCFramework.UserControls.atLabel llTotalCredit;
        private System.Windows.Forms.Label lblCancelledStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_slno;
        private atACCFramework.UserControls.DataGridViewComboBoxColumnExt col_Account;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Debit;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Credit;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Comments;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Currency;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ExRate;
    }
}