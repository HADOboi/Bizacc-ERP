namespace atACC.ANI.Transactions.WAC.SubForms
{
    partial class WACAdjustment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WACAdjustment));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnClose = new System.Windows.Forms.Button();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.lbltotal = new atACCFramework.UserControls.atNumericLabel();
            this.lbltot = new atACCFramework.UserControls.atLabel();
            this.dgAdjustment = new atACCFramework.UserControls.atGridView();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.bindAdjustment = new System.Windows.Forms.BindingSource(this.components);
            this.lblNetTotal = new atACCFramework.UserControls.atNumericLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.col_AddorLess = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Account = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_InclusiveValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VATSlab = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_VATPerc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VATAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_NetAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Party = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_RefVoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VoucherDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.col_DueDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Currency = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_ExRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgAdjustment)).BeginInit();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindAdjustment)).BeginInit();
            this.SuspendLayout();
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
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Editable = false;
            this.atLabel5.Edited = false;
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // lbltotal
            // 
            resources.ApplyResources(this.lbltotal, "lbltotal");
            this.lbltotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotal.Editable = false;
            this.lbltotal.Edited = false;
            this.lbltotal.ForeColor = System.Drawing.Color.Black;
            this.lbltotal.Format = "N2";
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.RequiredField = false;
            this.lbltotal.UseCompatibleTextRendering = true;
            this.lbltotal.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lbltot
            // 
            resources.ApplyResources(this.lbltot, "lbltot");
            this.lbltot.Editable = false;
            this.lbltot.Edited = false;
            this.lbltot.Name = "lbltot";
            this.lbltot.RequiredField = false;
            // 
            // dgAdjustment
            // 
            this.dgAdjustment.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgAdjustment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgAdjustment, "dgAdjustment");
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgAdjustment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgAdjustment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgAdjustment.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_AddorLess,
            this.col_Account,
            this.col_Value,
            this.col_InclusiveValue,
            this.col_VATSlab,
            this.col_VATPerc,
            this.col_VATAmount,
            this.col_NetAmount,
            this.col_Party,
            this.col_RefVoucherNo,
            this.col_VoucherDate,
            this.col_DueDays,
            this.col_Currency,
            this.col_ExRate});
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgAdjustment.DefaultCellStyle = dataGridViewCellStyle7;
            this.dgAdjustment.EnableHeadersVisualStyles = false;
            this.dgAdjustment.EnterKeyNavigation = false;
            this.dgAdjustment.LastKey = System.Windows.Forms.Keys.None;
            this.dgAdjustment.Name = "dgAdjustment";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgAdjustment.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgAdjustment.sGridID = null;
            this.dgAdjustment.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgAdjustment_CellEndEdit);
            this.dgAdjustment.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgAdjustment_CellValidating);
            this.dgAdjustment.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgAdjustment_DataError);
            this.dgAdjustment.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgAdjustment_EditingControlShowing);
            this.dgAdjustment.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgAdjustment_RowsRemoved);
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.ForeColor = System.Drawing.Color.White;
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // bindAdjustment
            // 
            this.bindAdjustment.AddingNew += new System.ComponentModel.AddingNewEventHandler(this.bindAdjustment_AddingNew);
            // 
            // lblNetTotal
            // 
            resources.ApplyResources(this.lblNetTotal, "lblNetTotal");
            this.lblNetTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblNetTotal.Editable = false;
            this.lblNetTotal.Edited = false;
            this.lblNetTotal.ForeColor = System.Drawing.Color.Black;
            this.lblNetTotal.Format = "N2";
            this.lblNetTotal.Name = "lblNetTotal";
            this.lblNetTotal.RequiredField = false;
            this.lblNetTotal.UseCompatibleTextRendering = true;
            this.lblNetTotal.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // col_AddorLess
            // 
            this.col_AddorLess.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.col_AddorLess.DataPropertyName = "FK_MVAddorLess";
            this.col_AddorLess.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_AddorLess.FillWeight = 7.730165F;
            this.col_AddorLess.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_AddorLess, "col_AddorLess");
            this.col_AddorLess.Name = "col_AddorLess";
            // 
            // col_Account
            // 
            this.col_Account.DataPropertyName = "FK_AccountID";
            this.col_Account.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_Account.FillWeight = 40.02251F;
            this.col_Account.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_Account, "col_Account");
            this.col_Account.Name = "col_Account";
            // 
            // col_Value
            // 
            this.col_Value.DataPropertyName = "Value";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Value.DefaultCellStyle = dataGridViewCellStyle3;
            this.col_Value.FillWeight = 13.16101F;
            resources.ApplyResources(this.col_Value, "col_Value");
            this.col_Value.Name = "col_Value";
            this.col_Value.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Value.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // col_InclusiveValue
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_InclusiveValue.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.col_InclusiveValue, "col_InclusiveValue");
            this.col_InclusiveValue.Name = "col_InclusiveValue";
            // 
            // col_VATSlab
            // 
            this.col_VATSlab.DataPropertyName = "FK_VATSlabID";
            this.col_VATSlab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_VATSlab, "col_VATSlab");
            this.col_VATSlab.Name = "col_VATSlab";
            this.col_VATSlab.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_VATSlab.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_VATPerc
            // 
            this.col_VATPerc.DataPropertyName = "VATPerc";
            resources.ApplyResources(this.col_VATPerc, "col_VATPerc");
            this.col_VATPerc.Name = "col_VATPerc";
            // 
            // col_VATAmount
            // 
            this.col_VATAmount.DataPropertyName = "VATAmount";
            resources.ApplyResources(this.col_VATAmount, "col_VATAmount");
            this.col_VATAmount.Name = "col_VATAmount";
            // 
            // col_NetAmount
            // 
            this.col_NetAmount.DataPropertyName = "NetAmount";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_NetAmount.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.col_NetAmount, "col_NetAmount");
            this.col_NetAmount.Name = "col_NetAmount";
            this.col_NetAmount.ReadOnly = true;
            // 
            // col_Party
            // 
            this.col_Party.DataPropertyName = "FK_CashorPartyID";
            this.col_Party.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_Party.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_Party, "col_Party");
            this.col_Party.Name = "col_Party";
            this.col_Party.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Party.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_RefVoucherNo
            // 
            this.col_RefVoucherNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.col_RefVoucherNo.DataPropertyName = "ReferenceVoucherNo";
            resources.ApplyResources(this.col_RefVoucherNo, "col_RefVoucherNo");
            this.col_RefVoucherNo.Name = "col_RefVoucherNo";
            // 
            // col_VoucherDate
            // 
            this.col_VoucherDate.DataPropertyName = "VoucherDate";
            resources.ApplyResources(this.col_VoucherDate, "col_VoucherDate");
            this.col_VoucherDate.Name = "col_VoucherDate";
            this.col_VoucherDate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.col_VoucherDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_DueDays
            // 
            this.col_DueDays.DataPropertyName = "DueDays";
            this.col_DueDays.FillWeight = 20.30457F;
            resources.ApplyResources(this.col_DueDays, "col_DueDays");
            this.col_DueDays.Name = "col_DueDays";
            // 
            // col_Currency
            // 
            this.col_Currency.DataPropertyName = "FK_CurrencyHDRID";
            this.col_Currency.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_Currency.FillWeight = 20.30457F;
            this.col_Currency.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_Currency, "col_Currency");
            this.col_Currency.Name = "col_Currency";
            this.col_Currency.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Currency.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_ExRate
            // 
            this.col_ExRate.DataPropertyName = "ExRate";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_ExRate.DefaultCellStyle = dataGridViewCellStyle6;
            this.col_ExRate.FillWeight = 20.30457F;
            resources.ApplyResources(this.col_ExRate, "col_ExRate");
            this.col_ExRate.Name = "col_ExRate";
            // 
            // WACAdjustment
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblNetTotal);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.lbltot);
            this.Controls.Add(this.dgAdjustment);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.atLabel5);
            this.Controls.Add(this.btnClose);
            this.Name = "WACAdjustment";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.WACAdjustment_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dgAdjustment)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bindAdjustment)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.atLabel lbltot;
        public atACCFramework.UserControls.atGridView dgAdjustment;
        private atACCFramework.UserControls.atPanel pnlFooter;
        public atACCFramework.UserControls.atButton btnCancel;
        public atACCFramework.UserControls.atButton btnOK;
        public atACCFramework.UserControls.atNumericLabel lbltotal;
        private System.Windows.Forms.BindingSource bindAdjustment;
        public atACCFramework.UserControls.atNumericLabel lblNetTotal;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_AddorLess;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Account;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Value;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_InclusiveValue;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_VATSlab;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VATPerc;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VATAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_NetAmount;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Party;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_RefVoucherNo;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn col_VoucherDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_DueDays;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Currency;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ExRate;
    }
}