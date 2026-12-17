namespace atACC.ANI.Transactions
{
    partial class FindInvoicesView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FindInvoicesView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label3 = new System.Windows.Forms.Label();
            this.dtTo = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dtFrom = new System.Windows.Forms.DateTimePicker();
            this.txtItemSearch = new atACCFramework.UserControls.TextBoxExt();
            this.dgDetail = new System.Windows.Forms.DataGridView();
            this.bs = new System.Windows.Forms.BindingSource(this.components);
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.pcSearch = new System.Windows.Forms.PictureBox();
            this.colVoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVoucherDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PartyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Table = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_BillAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcSearch)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // dtTo
            // 
            resources.ApplyResources(this.dtTo, "dtTo");
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTo.Name = "dtTo";
            this.dtTo.ValueChanged += new System.EventHandler(this.dtTo_ValueChanged);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // dtFrom
            // 
            resources.ApplyResources(this.dtFrom, "dtFrom");
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.ValueChanged += new System.EventHandler(this.dtFrom_ValueChanged);
            // 
            // txtItemSearch
            // 
            this.txtItemSearch.BackColor = System.Drawing.SystemColors.Window;
            this.txtItemSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtItemSearch, "txtItemSearch");
            this.txtItemSearch.Format = null;
            this.txtItemSearch.isAllowNegative = false;
            this.txtItemSearch.isAllowSpecialChar = false;
            this.txtItemSearch.isNumbersOnly = false;
            this.txtItemSearch.isNumeric = false;
            this.txtItemSearch.isTouchable = true;
            this.txtItemSearch.Name = "txtItemSearch";
            this.txtItemSearch.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtItemSearch.TextChanged += new System.EventHandler(this.txtItemSearch_TextChanged);
            // 
            // dgDetail
            // 
            this.dgDetail.AllowUserToAddRows = false;
            this.dgDetail.AllowUserToDeleteRows = false;
            this.dgDetail.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            this.dgDetail.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgDetail.BackgroundColor = System.Drawing.Color.Silver;
            this.dgDetail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.dgDetail, "dgDetail");
            this.dgDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colVoucherNo,
            this.colVoucherDate,
            this.colParty,
            this.col_PartyName,
            this.col_Table,
            this.col_BillAmount});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgDetail.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgDetail.EnableHeadersVisualStyles = false;
            this.dgDetail.Name = "dgDetail";
            this.dgDetail.RowHeadersVisible = false;
            this.dgDetail.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgDetail.RowTemplate.Height = 35;
            this.dgDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgDetail.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgDetail_MouseDoubleClick);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.DarkGray;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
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
            // pcSearch
            // 
            resources.ApplyResources(this.pcSearch, "pcSearch");
            this.pcSearch.Name = "pcSearch";
            this.pcSearch.TabStop = false;
            // 
            // colVoucherNo
            // 
            this.colVoucherNo.DataPropertyName = "VoucherNo";
            this.colVoucherNo.FillWeight = 88.83249F;
            resources.ApplyResources(this.colVoucherNo, "colVoucherNo");
            this.colVoucherNo.Name = "colVoucherNo";
            this.colVoucherNo.ReadOnly = true;
            // 
            // colVoucherDate
            // 
            this.colVoucherDate.DataPropertyName = "VoucherDate";
            this.colVoucherDate.FillWeight = 102.7919F;
            resources.ApplyResources(this.colVoucherDate, "colVoucherDate");
            this.colVoucherDate.Name = "colVoucherDate";
            this.colVoucherDate.ReadOnly = true;
            // 
            // colParty
            // 
            this.colParty.DataPropertyName = "CashorParty";
            this.colParty.FillWeight = 102.7919F;
            resources.ApplyResources(this.colParty, "colParty");
            this.colParty.Name = "colParty";
            this.colParty.ReadOnly = true;
            // 
            // col_PartyName
            // 
            this.col_PartyName.DataPropertyName = "PartyName";
            this.col_PartyName.FillWeight = 102.7919F;
            resources.ApplyResources(this.col_PartyName, "col_PartyName");
            this.col_PartyName.Name = "col_PartyName";
            this.col_PartyName.ReadOnly = true;
            // 
            // col_Table
            // 
            this.col_Table.DataPropertyName = "TableName";
            resources.ApplyResources(this.col_Table, "col_Table");
            this.col_Table.Name = "col_Table";
            // 
            // col_BillAmount
            // 
            this.col_BillAmount.DataPropertyName = "BillAmount";
            this.col_BillAmount.FillWeight = 102.7919F;
            resources.ApplyResources(this.col_BillAmount, "col_BillAmount");
            this.col_BillAmount.Name = "col_BillAmount";
            this.col_BillAmount.ReadOnly = true;
            // 
            // FindInvoicesView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pcSearch);
            this.Controls.Add(this.txtItemSearch);
            this.Controls.Add(this.dtTo);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.dgDetail);
            this.Controls.Add(this.dtFrom);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnOK);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FindInvoicesView";
            this.Load += new System.EventHandler(this.FindInvoicesView_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FindInvoicesView_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgDetail;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtTo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtFrom;
        private atACCFramework.UserControls.TextBoxExt txtItemSearch;
        private System.Windows.Forms.BindingSource bs;
        private System.Windows.Forms.Button btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.PictureBox pcSearch;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVoucherDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PartyName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Table;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_BillAmount;
    }
}