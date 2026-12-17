namespace atACC.UI.SubForms
{
    partial class BatchExpiryReminderView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnl = new System.Windows.Forms.Panel();
            this.dgDetails = new System.Windows.Forms.DataGridView();
            this.colslno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBranch = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBatchName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colManufDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colExpiryDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPurchaseRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalesRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaystoExpire = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colstock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblLogin = new atACCFramework.UserControls.atLabel();
            this.btnSepearator1 = new System.Windows.Forms.Button();
            this.pnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 14F);
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(971, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(28, 34);
            this.btnClose.TabIndex = 165;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnl
            // 
            this.pnl.Controls.Add(this.dgDetails);
            this.pnl.Location = new System.Drawing.Point(12, 37);
            this.pnl.Name = "pnl";
            this.pnl.Size = new System.Drawing.Size(976, 551);
            this.pnl.TabIndex = 166;
            // 
            // dgDetails
            // 
            this.dgDetails.AllowUserToAddRows = false;
            this.dgDetails.AllowUserToDeleteRows = false;
            this.dgDetails.AllowUserToResizeColumns = false;
            this.dgDetails.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colslno,
            this.colBranch,
            this.colPname,
            this.colcode,
            this.colBatchName,
            this.colManufDate,
            this.colExpiryDate,
            this.colPurchaseRate,
            this.colSalesRate,
            this.colDaystoExpire,
            this.colstock});
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgDetails.DefaultCellStyle = dataGridViewCellStyle10;
            this.dgDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.Location = new System.Drawing.Point(0, 0);
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.ReadOnly = true;
            this.dgDetails.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dgDetails.RowHeadersVisible = false;
            this.dgDetails.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgDetails.Size = new System.Drawing.Size(976, 551);
            this.dgDetails.TabIndex = 34;
            // 
            // colslno
            // 
            this.colslno.DataPropertyName = "slno";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colslno.DefaultCellStyle = dataGridViewCellStyle3;
            this.colslno.FillWeight = 55.02063F;
            this.colslno.HeaderText = "Sl.No";
            this.colslno.Name = "colslno";
            this.colslno.ReadOnly = true;
            this.colslno.Width = 40;
            // 
            // colBranch
            // 
            this.colBranch.DataPropertyName = "Branch";
            this.colBranch.HeaderText = "Branch";
            this.colBranch.Name = "colBranch";
            this.colBranch.ReadOnly = true;
            // 
            // colPname
            // 
            this.colPname.DataPropertyName = "Name";
            this.colPname.FillWeight = 164.5589F;
            this.colPname.HeaderText = "Product Name";
            this.colPname.Name = "colPname";
            this.colPname.ReadOnly = true;
            this.colPname.Width = 250;
            // 
            // colcode
            // 
            this.colcode.DataPropertyName = "Code";
            this.colcode.FillWeight = 81.92319F;
            this.colcode.HeaderText = "Code";
            this.colcode.Name = "colcode";
            this.colcode.ReadOnly = true;
            // 
            // colBatchName
            // 
            this.colBatchName.DataPropertyName = "BatchName";
            this.colBatchName.FillWeight = 123.5974F;
            this.colBatchName.HeaderText = "Batch";
            this.colBatchName.Name = "colBatchName";
            this.colBatchName.ReadOnly = true;
            this.colBatchName.Width = 130;
            // 
            // colManufDate
            // 
            this.colManufDate.DataPropertyName = "ManufDate";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "d";
            dataGridViewCellStyle4.NullValue = null;
            this.colManufDate.DefaultCellStyle = dataGridViewCellStyle4;
            this.colManufDate.FillWeight = 87.54185F;
            this.colManufDate.HeaderText = "Man. Date";
            this.colManufDate.Name = "colManufDate";
            this.colManufDate.ReadOnly = true;
            // 
            // colExpiryDate
            // 
            this.colExpiryDate.DataPropertyName = "ExpiryDate";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Format = "d";
            dataGridViewCellStyle5.NullValue = null;
            this.colExpiryDate.DefaultCellStyle = dataGridViewCellStyle5;
            this.colExpiryDate.FillWeight = 115.4009F;
            this.colExpiryDate.HeaderText = "Exp. Date";
            this.colExpiryDate.Name = "colExpiryDate";
            this.colExpiryDate.ReadOnly = true;
            // 
            // colPurchaseRate
            // 
            this.colPurchaseRate.DataPropertyName = "PurchaseRate";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N2";
            dataGridViewCellStyle6.NullValue = null;
            this.colPurchaseRate.DefaultCellStyle = dataGridViewCellStyle6;
            this.colPurchaseRate.HeaderText = "Purchase Rate";
            this.colPurchaseRate.Name = "colPurchaseRate";
            this.colPurchaseRate.ReadOnly = true;
            this.colPurchaseRate.Visible = false;
            this.colPurchaseRate.Width = 75;
            // 
            // colSalesRate
            // 
            this.colSalesRate.DataPropertyName = "SalesRate";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "N2";
            dataGridViewCellStyle7.NullValue = null;
            this.colSalesRate.DefaultCellStyle = dataGridViewCellStyle7;
            this.colSalesRate.HeaderText = "Sales Rate";
            this.colSalesRate.Name = "colSalesRate";
            this.colSalesRate.ReadOnly = true;
            this.colSalesRate.Visible = false;
            // 
            // colDaystoExpire
            // 
            this.colDaystoExpire.DataPropertyName = "DaystoExpire";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colDaystoExpire.DefaultCellStyle = dataGridViewCellStyle8;
            this.colDaystoExpire.FillWeight = 83.08633F;
            this.colDaystoExpire.HeaderText = "Days";
            this.colDaystoExpire.Name = "colDaystoExpire";
            this.colDaystoExpire.ReadOnly = true;
            this.colDaystoExpire.Width = 75;
            // 
            // colstock
            // 
            this.colstock.DataPropertyName = "Stock";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colstock.DefaultCellStyle = dataGridViewCellStyle9;
            this.colstock.FillWeight = 88.87076F;
            this.colstock.HeaderText = "Stock";
            this.colstock.Name = "colstock";
            this.colstock.ReadOnly = true;
            this.colstock.Width = 80;
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.BackColor = System.Drawing.Color.Transparent;
            this.lblLogin.Editable = false;
            this.lblLogin.Edited = false;
            this.lblLogin.Font = new System.Drawing.Font("Open Sans SemiBold", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblLogin.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblLogin.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblLogin.Location = new System.Drawing.Point(7, 3);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.RequiredField = false;
            this.lblLogin.Size = new System.Drawing.Size(137, 28);
            this.lblLogin.TabIndex = 167;
            this.lblLogin.Text = "Batch Expiry";
            // 
            // btnSepearator1
            // 
            this.btnSepearator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSepearator1.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSepearator1.FlatAppearance.BorderSize = 0;
            this.btnSepearator1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSepearator1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSepearator1.Location = new System.Drawing.Point(12, 34);
            this.btnSepearator1.Name = "btnSepearator1";
            this.btnSepearator1.Size = new System.Drawing.Size(319, 1);
            this.btnSepearator1.TabIndex = 168;
            this.btnSepearator1.UseVisualStyleBackColor = false;
            // 
            // BatchExpiryReminderView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.btnSepearator1);
            this.Controls.Add(this.pnl);
            this.Controls.Add(this.btnClose);
            this.Name = "BatchExpiryReminderView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BatchExpiryReminderView";
            this.Shown += new System.EventHandler(this.BatchExpiryReminderView_Shown);
            this.pnl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnl;
        private System.Windows.Forms.DataGridView dgDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn colslno;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBranch;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPname;
        private System.Windows.Forms.DataGridViewTextBoxColumn colcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatchName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colManufDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExpiryDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchaseRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaystoExpire;
        private System.Windows.Forms.DataGridViewTextBoxColumn colstock;
        private atACCFramework.UserControls.atLabel lblLogin;
        private System.Windows.Forms.Button btnSepearator1;
    }
}