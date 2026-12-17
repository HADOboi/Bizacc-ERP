namespace atACC.ANI.Transactions.WAC_Return
{
    partial class WACReturnAdjustment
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.dgAdjustment = new atACCFramework.UserControls.atGridView();
            this.col_AddorLess = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Account = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Party = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_VoucherDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_DueDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Currency = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_ExRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbltotal = new atACCFramework.UserControls.atNumericLabel();
            this.lbltot = new atACCFramework.UserControls.atLabel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgAdjustment)).BeginInit();
            this.atPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // atLabel5
            // 
            this.atLabel5.AutoSize = true;
            this.atLabel5.Font = new System.Drawing.Font("Open Sans", 14.25F);
            this.atLabel5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel5.Location = new System.Drawing.Point(10, 10);
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            this.atLabel5.Size = new System.Drawing.Size(231, 26);
            this.atLabel5.TabIndex = 6;
            this.atLabel5.Text = "WAC Return Adjustment";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 14F);
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(856, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(28, 34);
            this.btnClose.TabIndex = 7;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // dgAdjustment
            // 
            this.dgAdjustment.AllowUserToOrderColumns = true;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgAdjustment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgAdjustment.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgAdjustment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgAdjustment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgAdjustment.ColumnHeadersHeight = 40;
            this.dgAdjustment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgAdjustment.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_AddorLess,
            this.col_Account,
            this.col_Value,
            this.col_Party,
            this.col_VoucherDate,
            this.col_DueDays,
            this.col_Currency,
            this.col_ExRate});
            this.dgAdjustment.EnableHeadersVisualStyles = false;
            this.dgAdjustment.EnterKeyNavigation = false;
            this.dgAdjustment.LastKey = System.Windows.Forms.Keys.None;
            this.dgAdjustment.Location = new System.Drawing.Point(3, 47);
            this.dgAdjustment.Name = "dgAdjustment";
            this.dgAdjustment.Size = new System.Drawing.Size(880, 293);
            this.dgAdjustment.TabIndex = 8;
            // 
            // col_AddorLess
            // 
            this.col_AddorLess.DataPropertyName = "FK_MVAddorLess";
            this.col_AddorLess.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_AddorLess.FillWeight = 7.730165F;
            this.col_AddorLess.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.col_AddorLess.HeaderText = "Add/Less";
            this.col_AddorLess.Name = "col_AddorLess";
            // 
            // col_Account
            // 
            this.col_Account.DataPropertyName = "FK_AccountID";
            this.col_Account.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_Account.FillWeight = 40.02251F;
            this.col_Account.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.col_Account.HeaderText = "Account";
            this.col_Account.Name = "col_Account";
            // 
            // col_Value
            // 
            this.col_Value.DataPropertyName = "Value";
            this.col_Value.FillWeight = 13.16101F;
            this.col_Value.HeaderText = "Value";
            this.col_Value.Name = "col_Value";
            this.col_Value.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Value.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // col_Party
            // 
            this.col_Party.DataPropertyName = "FK_CashorPartyID";
            this.col_Party.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_Party.FillWeight = 20.30457F;
            this.col_Party.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.col_Party.HeaderText = "Party";
            this.col_Party.Name = "col_Party";
            this.col_Party.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Party.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_VoucherDate
            // 
            this.col_VoucherDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.col_VoucherDate.DataPropertyName = "VoucherDate";
            this.col_VoucherDate.FillWeight = 657.868F;
            this.col_VoucherDate.HeaderText = "Voucher Date";
            this.col_VoucherDate.Name = "col_VoucherDate";
            this.col_VoucherDate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.col_VoucherDate.Width = 200;
            // 
            // col_DueDays
            // 
            this.col_DueDays.DataPropertyName = "DueDays";
            this.col_DueDays.FillWeight = 20.30457F;
            this.col_DueDays.HeaderText = "Due Days";
            this.col_DueDays.Name = "col_DueDays";
            // 
            // col_Currency
            // 
            this.col_Currency.DataPropertyName = "FK_CurrencyHDRID";
            this.col_Currency.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_Currency.FillWeight = 20.30457F;
            this.col_Currency.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.col_Currency.HeaderText = "Currency";
            this.col_Currency.Name = "col_Currency";
            this.col_Currency.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Currency.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_ExRate
            // 
            this.col_ExRate.DataPropertyName = "ExRate";
            this.col_ExRate.FillWeight = 20.30457F;
            this.col_ExRate.HeaderText = "Ex.Rate";
            this.col_ExRate.Name = "col_ExRate";
            // 
            // lbltotal
            // 
            this.lbltotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotal.Font = new System.Drawing.Font("Open Sans", 11.25F);
            this.lbltotal.ForeColor = System.Drawing.Color.Black;
            this.lbltotal.Format = "N2";
            this.lbltotal.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbltotal.Location = new System.Drawing.Point(755, 343);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.RequiredField = false;
            this.lbltotal.Size = new System.Drawing.Size(128, 27);
            this.lbltotal.TabIndex = 10;
            this.lbltotal.Text = "0.00";
            this.lbltotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbltotal.UseCompatibleTextRendering = true;
            this.lbltotal.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lbltot
            // 
            this.lbltot.AutoSize = true;
            this.lbltot.Font = new System.Drawing.Font("Open Sans", 11.25F);
            this.lbltot.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbltot.Location = new System.Drawing.Point(702, 346);
            this.lbltot.Name = "lbltot";
            this.lbltot.RequiredField = false;
            this.lbltot.Size = new System.Drawing.Size(43, 20);
            this.lbltot.TabIndex = 9;
            this.lbltot.Text = "Total";
            this.lbltot.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.btnCancel);
            this.atPanel1.Controls.Add(this.btnOK);
            this.atPanel1.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atPanel1.ForeColor = System.Drawing.Color.White;
            this.atPanel1.Location = new System.Drawing.Point(2, 378);
            this.atPanel1.Name = "atPanel1";
            this.atPanel1.Size = new System.Drawing.Size(881, 40);
            this.atPanel1.TabIndex = 11;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnCancel.Location = new System.Drawing.Point(782, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(93, 35);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Clear";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOK.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnOK.Location = new System.Drawing.Point(686, 3);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(93, 35);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.UseVisualStyleBackColor = false;
            // 
            // WACReturnAdjustment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(886, 420);
            this.Controls.Add(this.atPanel1);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.lbltot);
            this.Controls.Add(this.dgAdjustment);
            this.Controls.Add(this.atLabel5);
            this.Controls.Add(this.btnClose);
            this.Name = "WACReturnAdjustment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WACReturnAdjustment";
            ((System.ComponentModel.ISupportInitialize)(this.dgAdjustment)).EndInit();
            this.atPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel atLabel5;
        private System.Windows.Forms.Button btnClose;
        public atACCFramework.UserControls.atGridView dgAdjustment;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_AddorLess;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Account;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Value;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Party;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_DueDays;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Currency;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ExRate;
        public atACCFramework.UserControls.atNumericLabel lbltotal;
        private atACCFramework.UserControls.atLabel lbltot;
        private atACCFramework.UserControls.atPanel atPanel1;
        public atACCFramework.UserControls.atButton btnCancel;
        public atACCFramework.UserControls.atButton btnOK;
    }
}