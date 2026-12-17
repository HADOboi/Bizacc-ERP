namespace atACC.ANI.Transactions
{
    partial class CashAllocationDTLView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CashAllocationDTLView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlGrid = new atACCFramework.UserControls.atPanel();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.lbltotalPayment = new atACCFramework.UserControls.atNumericLabel();
            this.grosscap = new atACCFramework.UserControls.atLabel();
            this.btnAllocate = new atACCFramework.UserControls.atButton();
            this.txtAllocateAmount = new atACCFramework.UserControls.TextBoxExt();
            this.lblAllocationAmount = new atACCFramework.UserControls.atLabel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.bindAllocation = new System.Windows.Forms.BindingSource(this.components);
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.txtsearch = new atACCFramework.UserControls.TextBoxExt();
            this.btnSearch = new atACCFramework.UserControls.atButton();
            this.colAccount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VoucherType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPartyVNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VoucherDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ReturnAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_CreditorDebitNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PreDiscount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Paid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Balance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Discount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Payment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindAllocation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlGrid
            // 
            resources.ApplyResources(this.pnlGrid, "pnlGrid");
            this.pnlGrid.BackColor = System.Drawing.SystemColors.Window;
            this.pnlGrid.Controls.Add(this.dgDetails);
            this.pnlGrid.Name = "pnlGrid";
            // 
            // dgDetails
            // 
            this.dgDetails.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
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
            this.colAccount,
            this.col_VoucherType,
            this.col_VoucherNo,
            this.colPartyVNo,
            this.col_VoucherDate,
            this.col_Amount,
            this.col_ReturnAmount,
            this.col_CreditorDebitNote,
            this.col_PreDiscount,
            this.col_Paid,
            this.col_Balance,
            this.col_Discount,
            this.col_Payment,
            this.col_Select});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            dataGridViewCellStyle11.NullValue = null;
            this.dgDetails.RowsDefaultCellStyle = dataGridViewCellStyle11;
            this.dgDetails.sGridID = null;
            this.dgDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellContentClick);
            this.dgDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellEndEdit);
            this.dgDetails.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellEnter);
            this.dgDetails.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgDetails_EditingControlShowing);
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.lbltotalPayment);
            this.pnlFooter.Controls.Add(this.grosscap);
            this.pnlFooter.Controls.Add(this.btnAllocate);
            this.pnlFooter.Controls.Add(this.txtAllocateAmount);
            this.pnlFooter.Controls.Add(this.lblAllocationAmount);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // lbltotalPayment
            // 
            resources.ApplyResources(this.lbltotalPayment, "lbltotalPayment");
            this.lbltotalPayment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotalPayment.Editable = false;
            this.lbltotalPayment.Edited = false;
            this.lbltotalPayment.ForeColor = System.Drawing.Color.Black;
            this.lbltotalPayment.Format = "N2";
            this.lbltotalPayment.Name = "lbltotalPayment";
            this.lbltotalPayment.RequiredField = false;
            this.lbltotalPayment.UseCompatibleTextRendering = true;
            this.lbltotalPayment.Value = new decimal(new int[] {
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
            this.errPrvdr.SetIconAlignment(this.grosscap, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grosscap.IconAlignment"))));
            this.grosscap.Name = "grosscap";
            this.grosscap.RequiredField = false;
            // 
            // btnAllocate
            // 
            resources.ApplyResources(this.btnAllocate, "btnAllocate");
            this.btnAllocate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAllocate.FlatAppearance.BorderSize = 0;
            this.btnAllocate.ForeColor = System.Drawing.Color.White;
            this.btnAllocate.Name = "btnAllocate";
            this.btnAllocate.UseVisualStyleBackColor = false;
            this.btnAllocate.Click += new System.EventHandler(this.btnAllocate_Click);
            // 
            // txtAllocateAmount
            // 
            this.txtAllocateAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtAllocateAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAllocateAmount.Format = null;
            this.txtAllocateAmount.isAllowNegative = false;
            this.txtAllocateAmount.isAllowSpecialChar = false;
            this.txtAllocateAmount.isNumbersOnly = false;
            this.txtAllocateAmount.isNumeric = true;
            this.txtAllocateAmount.isReverseSign = false;
            this.txtAllocateAmount.isTouchable = false;
            resources.ApplyResources(this.txtAllocateAmount, "txtAllocateAmount");
            this.txtAllocateAmount.Name = "txtAllocateAmount";
            this.txtAllocateAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblAllocationAmount
            // 
            resources.ApplyResources(this.lblAllocationAmount, "lblAllocationAmount");
            this.lblAllocationAmount.Editable = false;
            this.lblAllocationAmount.Edited = false;
            this.lblAllocationAmount.Name = "lblAllocationAmount";
            this.lblAllocationAmount.RequiredField = false;
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // bindAllocation
            // 
            this.bindAllocation.AllowNew = false;
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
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
            // txtsearch
            // 
            this.txtsearch.BackColor = System.Drawing.SystemColors.Window;
            this.txtsearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtsearch, "txtsearch");
            this.txtsearch.Format = null;
            this.txtsearch.isAllowNegative = false;
            this.txtsearch.isAllowSpecialChar = false;
            this.txtsearch.isNumbersOnly = false;
            this.txtsearch.isNumeric = false;
            this.txtsearch.isReverseSign = false;
            this.txtsearch.isTouchable = false;
            this.txtsearch.Name = "txtsearch";
            this.txtsearch.TabStop = false;
            this.txtsearch.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtsearch.TextChanged += new System.EventHandler(this.txtsearch_TextChanged);
            this.txtsearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsearch_KeyDown);
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // colAccount
            // 
            this.colAccount.DataPropertyName = "AccountName";
            resources.ApplyResources(this.colAccount, "colAccount");
            this.colAccount.Name = "colAccount";
            // 
            // col_VoucherType
            // 
            this.col_VoucherType.DataPropertyName = "TransactionChar";
            resources.ApplyResources(this.col_VoucherType, "col_VoucherType");
            this.col_VoucherType.Name = "col_VoucherType";
            this.col_VoucherType.ReadOnly = true;
            // 
            // col_VoucherNo
            // 
            this.col_VoucherNo.DataPropertyName = "VoucherNo";
            resources.ApplyResources(this.col_VoucherNo, "col_VoucherNo");
            this.col_VoucherNo.Name = "col_VoucherNo";
            this.col_VoucherNo.ReadOnly = true;
            // 
            // colPartyVNo
            // 
            this.colPartyVNo.DataPropertyName = "PartyVNo";
            resources.ApplyResources(this.colPartyVNo, "colPartyVNo");
            this.colPartyVNo.Name = "colPartyVNo";
            this.colPartyVNo.ReadOnly = true;
            // 
            // col_VoucherDate
            // 
            this.col_VoucherDate.DataPropertyName = "VoucherDate";
            resources.ApplyResources(this.col_VoucherDate, "col_VoucherDate");
            this.col_VoucherDate.Name = "col_VoucherDate";
            this.col_VoucherDate.ReadOnly = true;
            // 
            // col_Amount
            // 
            this.col_Amount.DataPropertyName = "Amount";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Amount.DefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.col_Amount, "col_Amount");
            this.col_Amount.Name = "col_Amount";
            this.col_Amount.ReadOnly = true;
            // 
            // col_ReturnAmount
            // 
            this.col_ReturnAmount.DataPropertyName = "ReturnAmount";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_ReturnAmount.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.col_ReturnAmount, "col_ReturnAmount");
            this.col_ReturnAmount.Name = "col_ReturnAmount";
            this.col_ReturnAmount.ReadOnly = true;
            // 
            // col_CreditorDebitNote
            // 
            this.col_CreditorDebitNote.DataPropertyName = "CreditNote";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_CreditorDebitNote.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.col_CreditorDebitNote, "col_CreditorDebitNote");
            this.col_CreditorDebitNote.Name = "col_CreditorDebitNote";
            this.col_CreditorDebitNote.ReadOnly = true;
            // 
            // col_PreDiscount
            // 
            this.col_PreDiscount.DataPropertyName = "PreDiscount";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_PreDiscount.DefaultCellStyle = dataGridViewCellStyle6;
            resources.ApplyResources(this.col_PreDiscount, "col_PreDiscount");
            this.col_PreDiscount.Name = "col_PreDiscount";
            this.col_PreDiscount.ReadOnly = true;
            // 
            // col_Paid
            // 
            this.col_Paid.DataPropertyName = "Paid";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Paid.DefaultCellStyle = dataGridViewCellStyle7;
            resources.ApplyResources(this.col_Paid, "col_Paid");
            this.col_Paid.Name = "col_Paid";
            this.col_Paid.ReadOnly = true;
            // 
            // col_Balance
            // 
            this.col_Balance.DataPropertyName = "Balance";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Balance.DefaultCellStyle = dataGridViewCellStyle8;
            resources.ApplyResources(this.col_Balance, "col_Balance");
            this.col_Balance.Name = "col_Balance";
            this.col_Balance.ReadOnly = true;
            // 
            // col_Discount
            // 
            this.col_Discount.DataPropertyName = "Discount";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Discount.DefaultCellStyle = dataGridViewCellStyle9;
            resources.ApplyResources(this.col_Discount, "col_Discount");
            this.col_Discount.Name = "col_Discount";
            // 
            // col_Payment
            // 
            this.col_Payment.DataPropertyName = "Payment";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Payment.DefaultCellStyle = dataGridViewCellStyle10;
            resources.ApplyResources(this.col_Payment, "col_Payment");
            this.col_Payment.Name = "col_Payment";
            // 
            // col_Select
            // 
            this.col_Select.DataPropertyName = "Selected";
            this.col_Select.FillWeight = 75F;
            resources.ApplyResources(this.col_Select, "col_Select");
            this.col_Select.Name = "col_Select";
            // 
            // CashAllocationDTLView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtsearch);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlFooter);
            this.Name = "CashAllocationDTLView";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CashAllocationDTLView_FormClosing);
            this.Load += new System.EventHandler(this.CashAllocationDTLView_Load);
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindAllocation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlGrid;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atGridView dgDetails;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.BindingSource bindAllocation;
		private System.Windows.Forms.ErrorProvider errPrvdr;
		private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.TextBoxExt txtAllocateAmount;
        private atACCFramework.UserControls.atLabel lblAllocationAmount;
        private atACCFramework.UserControls.atButton btnAllocate;
        private atACCFramework.UserControls.atNumericLabel lbltotalPayment;
        private atACCFramework.UserControls.atLabel grosscap;
        private atACCFramework.UserControls.TextBoxExt txtsearch;
        private atACCFramework.UserControls.atButton btnSearch;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherType;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPartyVNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ReturnAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CreditorDebitNote;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PreDiscount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Paid;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Balance;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Discount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Payment;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_Select;
    }
}