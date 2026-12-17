namespace atACC.ANI.Transactions.WAC_Return
{
    partial class WACReturnMappingView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dgVouchers = new atACCFramework.UserControls.atGridView();
            this.col_Vno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PartysName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PartysVno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PartysVDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_GrandTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Remarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.txtFilterHDR = new atACCFramework.UserControls.TextBoxExt();
            this.lblSearchCriteria = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgVouchers)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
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
            this.btnClose.Location = new System.Drawing.Point(890, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(28, 34);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Open Sans", 14.25F);
            this.lblHeading.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblHeading.Location = new System.Drawing.Point(10, 10);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            this.lblHeading.Size = new System.Drawing.Size(234, 26);
            this.lblHeading.TabIndex = 7;
            this.lblHeading.Text = "Against Purchase Invoice";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.splitContainer1.Location = new System.Drawing.Point(3, 47);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dgVouchers);
            this.splitContainer1.Panel1.Controls.Add(this.txtFilterHDR);
            this.splitContainer1.Panel1.Controls.Add(this.lblSearchCriteria);
            this.splitContainer1.Panel1.Controls.Add(this.lblSearch);
            this.splitContainer1.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.splitContainer1.Panel2Collapsed = true;
            this.splitContainer1.Panel2MinSize = 0;
            this.splitContainer1.Size = new System.Drawing.Size(913, 394);
            this.splitContainer1.SplitterDistance = 365;
            this.splitContainer1.TabIndex = 9;
            // 
            // dgVouchers
            // 
            this.dgVouchers.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgVouchers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgVouchers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgVouchers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVouchers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgVouchers.ColumnHeadersHeight = 40;
            this.dgVouchers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgVouchers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Vno,
            this.col_VDate,
            this.Column1,
            this.col_PartysName,
            this.col_PartysVno,
            this.col_PartysVDate,
            this.col_GrandTotal,
            this.col_Remarks,
            this.col_Select});
            this.dgVouchers.EnableHeadersVisualStyles = false;
            this.dgVouchers.EnterKeyNavigation = false;
            this.dgVouchers.LastKey = System.Windows.Forms.Keys.None;
            this.dgVouchers.Location = new System.Drawing.Point(0, 33);
            this.dgVouchers.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgVouchers.Name = "dgVouchers";
            this.dgVouchers.Size = new System.Drawing.Size(913, 358);
            this.dgVouchers.TabIndex = 8;
            // 
            // col_Vno
            // 
            this.col_Vno.DataPropertyName = "VoucherNo";
            this.col_Vno.FillWeight = 61.40381F;
            this.col_Vno.HeaderText = "Voucher No";
            this.col_Vno.Name = "col_Vno";
            this.col_Vno.ReadOnly = true;
            // 
            // col_VDate
            // 
            this.col_VDate.DataPropertyName = "VoucherDate";
            this.col_VDate.FillWeight = 101.7711F;
            this.col_VDate.HeaderText = "Voucher Date";
            this.col_VDate.Name = "col_VDate";
            this.col_VDate.ReadOnly = true;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "LedgerName";
            this.Column1.HeaderText = "Cash/Supplier";
            this.Column1.Name = "Column1";
            // 
            // col_PartysName
            // 
            this.col_PartysName.DataPropertyName = "PartysName";
            this.col_PartysName.FillWeight = 168.8268F;
            this.col_PartysName.HeaderText = "Party Name";
            this.col_PartysName.Name = "col_PartysName";
            this.col_PartysName.ReadOnly = true;
            // 
            // col_PartysVno
            // 
            this.col_PartysVno.DataPropertyName = "PartysVno";
            this.col_PartysVno.FillWeight = 101.7711F;
            this.col_PartysVno.HeaderText = "Party\'s Voucher No";
            this.col_PartysVno.Name = "col_PartysVno";
            this.col_PartysVno.ReadOnly = true;
            // 
            // col_PartysVDate
            // 
            this.col_PartysVDate.DataPropertyName = "PartyVoucherDate";
            this.col_PartysVDate.FillWeight = 101.7711F;
            this.col_PartysVDate.HeaderText = "Party\'s Voucher Date";
            this.col_PartysVDate.Name = "col_PartysVDate";
            this.col_PartysVDate.ReadOnly = true;
            // 
            // col_GrandTotal
            // 
            this.col_GrandTotal.DataPropertyName = "GrandTotal";
            this.col_GrandTotal.FillWeight = 101.7711F;
            this.col_GrandTotal.HeaderText = "Grand Total";
            this.col_GrandTotal.Name = "col_GrandTotal";
            this.col_GrandTotal.ReadOnly = true;
            // 
            // col_Remarks
            // 
            this.col_Remarks.DataPropertyName = "Remarks";
            this.col_Remarks.FillWeight = 101.7711F;
            this.col_Remarks.HeaderText = "Remarks";
            this.col_Remarks.Name = "col_Remarks";
            this.col_Remarks.ReadOnly = true;
            // 
            // col_Select
            // 
            this.col_Select.DataPropertyName = "Selected";
            this.col_Select.FillWeight = 60.9137F;
            this.col_Select.HeaderText = "Select";
            this.col_Select.Name = "col_Select";
            this.col_Select.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Select.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // txtFilterHDR
            // 
            this.txtFilterHDR.BackColor = System.Drawing.SystemColors.Window;
            this.txtFilterHDR.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterHDR.Format = null;
            this.txtFilterHDR.isAllowNegative = false;
            this.txtFilterHDR.isAllowSpecialChar = false;
            this.txtFilterHDR.isNumeric = false;
            this.txtFilterHDR.isTouchable = false;
            this.txtFilterHDR.Location = new System.Drawing.Point(83, 10);
            this.txtFilterHDR.Name = "txtFilterHDR";
            this.txtFilterHDR.Size = new System.Drawing.Size(300, 18);
            this.txtFilterHDR.TabIndex = 7;
            this.txtFilterHDR.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtFilterHDR.WaterMark = null;
            // 
            // lblSearchCriteria
            // 
            this.lblSearchCriteria.AutoSize = true;
            this.lblSearchCriteria.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSearchCriteria.Location = new System.Drawing.Point(409, 9);
            this.lblSearchCriteria.Name = "lblSearchCriteria";
            this.lblSearchCriteria.Size = new System.Drawing.Size(406, 18);
            this.lblSearchCriteria.TabIndex = 6;
            this.lblSearchCriteria.Text = "( Filter By Voucher Number, Party Name, Party\'s Voucher Number )";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(23, 10);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(54, 18);
            this.lblSearch.TabIndex = 5;
            this.lblSearch.Text = "Search :";
            // 
            // pnlFooter
            // 
            this.pnlFooter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Location = new System.Drawing.Point(3, 444);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(913, 43);
            this.pnlFooter.TabIndex = 10;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(816, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(93, 35);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOK.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Location = new System.Drawing.Point(719, 3);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(93, 35);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.UseVisualStyleBackColor = false;
            // 
            // WACReturnMappingView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(918, 490);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Name = "WACReturnMappingView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WACReturnMappingView";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgVouchers)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private atACCFramework.UserControls.atGridView dgVouchers;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Vno;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PartysName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PartysVno;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PartysVDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_GrandTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Remarks;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_Select;
        private atACCFramework.UserControls.TextBoxExt txtFilterHDR;
        private System.Windows.Forms.Label lblSearchCriteria;
        private System.Windows.Forms.Label lblSearch;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
    }
}