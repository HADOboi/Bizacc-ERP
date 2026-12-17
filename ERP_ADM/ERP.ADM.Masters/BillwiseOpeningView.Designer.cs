namespace atACC.ADM.Masters
{
    partial class BillwiseOpeningView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BillwiseOpeningView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.lblAccountNameCap = new atACCFramework.UserControls.atLabel();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.totqtycap = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.lblDebitCredit = new atACCFramework.UserControls.atLabel();
            this.pnlTotals = new atACCFramework.UserControls.atPanel();
            this.lblBalanceAmount = new atACCFramework.UserControls.atNumericLabel();
            this.lblBillAmount = new atACCFramework.UserControls.atNumericLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.bindBillwise = new System.Windows.Forms.BindingSource(this.components);
            this.colTransaction = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colVoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVoucherDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.colBillAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalanceAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDebitCredit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            this.pnlTotals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindBillwise)).BeginInit();
            this.SuspendLayout();
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.lblName.Name = "lblName";
            this.lblName.RequiredField = false;
            // 
            // lblAccountNameCap
            // 
            resources.ApplyResources(this.lblAccountNameCap, "lblAccountNameCap");
            this.lblAccountNameCap.Name = "lblAccountNameCap";
            this.lblAccountNameCap.RequiredField = false;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOK);
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // dgDetails
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTransaction,
            this.colVoucherNo,
            this.colVoucherDate,
            this.colBillAmount,
            this.colBalanceAmount,
            this.colDebitCredit});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgDetails.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellEndEdit);
            this.dgDetails.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgDetails_CellValidating);
            this.dgDetails.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgDetails_EditingControlShowing);
            this.dgDetails.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgDetails_RowsRemoved);
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            // 
            // totqtycap
            // 
            resources.ApplyResources(this.totqtycap, "totqtycap");
            this.errPrvdr.SetIconAlignment(this.totqtycap, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("totqtycap.IconAlignment"))));
            this.totqtycap.Name = "totqtycap";
            this.totqtycap.RequiredField = false;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errPrvdr.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // lblDebitCredit
            // 
            resources.ApplyResources(this.lblDebitCredit, "lblDebitCredit");
            this.errPrvdr.SetIconAlignment(this.lblDebitCredit, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDebitCredit.IconAlignment"))));
            this.lblDebitCredit.Name = "lblDebitCredit";
            this.lblDebitCredit.RequiredField = false;
            // 
            // pnlTotals
            // 
            this.pnlTotals.BackColor = System.Drawing.SystemColors.Window;
            this.pnlTotals.Controls.Add(this.lblDebitCredit);
            this.pnlTotals.Controls.Add(this.lblBalanceAmount);
            this.pnlTotals.Controls.Add(this.atLabel1);
            this.pnlTotals.Controls.Add(this.lblBillAmount);
            this.pnlTotals.Controls.Add(this.totqtycap);
            resources.ApplyResources(this.pnlTotals, "pnlTotals");
            this.pnlTotals.Name = "pnlTotals";
            // 
            // lblBalanceAmount
            // 
            resources.ApplyResources(this.lblBalanceAmount, "lblBalanceAmount");
            this.lblBalanceAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBalanceAmount.ForeColor = System.Drawing.Color.Black;
            this.lblBalanceAmount.Format = "N2";
            this.lblBalanceAmount.Name = "lblBalanceAmount";
            this.lblBalanceAmount.RequiredField = false;
            this.lblBalanceAmount.UseCompatibleTextRendering = true;
            this.lblBalanceAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBillAmount
            // 
            resources.ApplyResources(this.lblBillAmount, "lblBillAmount");
            this.lblBillAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBillAmount.ForeColor = System.Drawing.Color.Black;
            this.lblBillAmount.Format = "N2";
            this.lblBillAmount.Name = "lblBillAmount";
            this.lblBillAmount.RequiredField = false;
            this.lblBillAmount.UseCompatibleTextRendering = true;
            this.lblBillAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // colTransaction
            // 
            this.colTransaction.DataPropertyName = "FK_TransactionTypeID";
            this.colTransaction.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colTransaction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colTransaction, "colTransaction");
            this.colTransaction.Name = "colTransaction";
            this.colTransaction.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colTransaction.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colVoucherNo
            // 
            this.colVoucherNo.DataPropertyName = "VoucherNo";
            resources.ApplyResources(this.colVoucherNo, "colVoucherNo");
            this.colVoucherNo.Name = "colVoucherNo";
            // 
            // colVoucherDate
            // 
            this.colVoucherDate.DataPropertyName = "VoucherDate";
            resources.ApplyResources(this.colVoucherDate, "colVoucherDate");
            this.colVoucherDate.Name = "colVoucherDate";
            this.colVoucherDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colVoucherDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colBillAmount
            // 
            this.colBillAmount.DataPropertyName = "BillAmount";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N2";
            dataGridViewCellStyle3.NullValue = null;
            this.colBillAmount.DefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.colBillAmount, "colBillAmount");
            this.colBillAmount.Name = "colBillAmount";
            // 
            // colBalanceAmount
            // 
            this.colBalanceAmount.DataPropertyName = "BalanceAmount";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N2";
            dataGridViewCellStyle4.NullValue = null;
            this.colBalanceAmount.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.colBalanceAmount, "colBalanceAmount");
            this.colBalanceAmount.Name = "colBalanceAmount";
            // 
            // colDebitCredit
            // 
            this.colDebitCredit.DataPropertyName = "DebitCredit";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colDebitCredit.DefaultCellStyle = dataGridViewCellStyle5;
            this.colDebitCredit.FillWeight = 70F;
            resources.ApplyResources(this.colDebitCredit, "colDebitCredit");
            this.colDebitCredit.Name = "colDebitCredit";
            this.colDebitCredit.ReadOnly = true;
            // 
            // BillwiseOpeningView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblAccountNameCap);
            this.Controls.Add(this.dgDetails);
            this.Controls.Add(this.pnlTotals);
            this.Controls.Add(this.pnlFooter);
            this.Name = "BillwiseOpeningView";
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            this.pnlTotals.ResumeLayout(false);
            this.pnlTotals.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindBillwise)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atGridView dgDetails;
        private System.Windows.Forms.BindingSource bindBillwise;
        private System.Windows.Forms.ErrorProvider errPrvdr;
        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.atLabel lblAccountNameCap;
        private atACCFramework.UserControls.atPanel pnlTotals;
        private atACCFramework.UserControls.atNumericLabel lblBalanceAmount;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atNumericLabel lblBillAmount;
        private atACCFramework.UserControls.atLabel totqtycap;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atButton btnCancel;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel lblDebitCredit;
        private System.Windows.Forms.DataGridViewComboBoxColumn colTransaction;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVoucherNo;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn colVoucherDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBillAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBalanceAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDebitCredit;
    }
}