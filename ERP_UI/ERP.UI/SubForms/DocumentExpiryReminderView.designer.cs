namespace atACC.UI.SubForms
{
    partial class DocumentExpiryReminderView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnl = new System.Windows.Forms.Panel();
            this.dgDetails = new System.Windows.Forms.DataGridView();
            this.lblLogin = new atACCFramework.UserControls.atLabel();
            this.btnSepearator1 = new System.Windows.Forms.Button();
            this.ColSlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLedgerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocumentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDocumentNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColIssueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColExpiryDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_DueDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTransactionType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColView = new System.Windows.Forms.DataGridViewButtonColumn();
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
            this.dgDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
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
            this.ColSlNo,
            this.colLedgerName,
            this.colDocumentName,
            this.ColDocumentNumber,
            this.ColIssueDate,
            this.ColExpiryDate,
            this.Col_DueDays,
            this.ColRemarks,
            this.ColID,
            this.ColTransactionType,
            this.ColView});
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgDetails.DefaultCellStyle = dataGridViewCellStyle7;
            this.dgDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.Location = new System.Drawing.Point(0, 0);
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.ReadOnly = true;
            this.dgDetails.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Open Sans", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgDetails.RowHeadersVisible = false;
            this.dgDetails.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgDetails.Size = new System.Drawing.Size(976, 551);
            this.dgDetails.TabIndex = 33;
            this.dgDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellContentClick);
            this.dgDetails.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellDoubleClick);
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
            this.lblLogin.Size = new System.Drawing.Size(184, 28);
            this.lblLogin.TabIndex = 167;
            this.lblLogin.Text = "Document Expiry";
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
            // ColSlNo
            // 
            this.ColSlNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ColSlNo.DataPropertyName = "SerialNumber";
            this.ColSlNo.HeaderText = "Sl.No";
            this.ColSlNo.Name = "ColSlNo";
            this.ColSlNo.ReadOnly = true;
            this.ColSlNo.Width = 50;
            // 
            // colLedgerName
            // 
            this.colLedgerName.DataPropertyName = "LedgerName";
            this.colLedgerName.FillWeight = 150F;
            this.colLedgerName.HeaderText = "Document Type";
            this.colLedgerName.Name = "colLedgerName";
            this.colLedgerName.ReadOnly = true;
            // 
            // colDocumentName
            // 
            this.colDocumentName.DataPropertyName = "DocumentName";
            dataGridViewCellStyle3.NullValue = null;
            this.colDocumentName.DefaultCellStyle = dataGridViewCellStyle3;
            this.colDocumentName.FillWeight = 150F;
            this.colDocumentName.HeaderText = "Document Name";
            this.colDocumentName.Name = "colDocumentName";
            this.colDocumentName.ReadOnly = true;
            // 
            // ColDocumentNumber
            // 
            this.ColDocumentNumber.DataPropertyName = "DocumentNumber";
            this.ColDocumentNumber.FillWeight = 150F;
            this.ColDocumentNumber.HeaderText = "Document No.";
            this.ColDocumentNumber.Name = "ColDocumentNumber";
            this.ColDocumentNumber.ReadOnly = true;
            // 
            // ColIssueDate
            // 
            this.ColIssueDate.DataPropertyName = "IssueDate";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.Format = "dd-MM-yyyy";
            this.ColIssueDate.DefaultCellStyle = dataGridViewCellStyle4;
            this.ColIssueDate.HeaderText = "Issue Date";
            this.ColIssueDate.Name = "ColIssueDate";
            this.ColIssueDate.ReadOnly = true;
            // 
            // ColExpiryDate
            // 
            this.ColExpiryDate.DataPropertyName = "ExpiryDate";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.Format = "dd-MM-yyyy";
            this.ColExpiryDate.DefaultCellStyle = dataGridViewCellStyle5;
            this.ColExpiryDate.HeaderText = "Expiry Date";
            this.ColExpiryDate.Name = "ColExpiryDate";
            this.ColExpiryDate.ReadOnly = true;
            // 
            // Col_DueDays
            // 
            this.Col_DueDays.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Col_DueDays.DataPropertyName = "DueDays";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Col_DueDays.DefaultCellStyle = dataGridViewCellStyle6;
            this.Col_DueDays.HeaderText = "Due Days";
            this.Col_DueDays.Name = "Col_DueDays";
            this.Col_DueDays.ReadOnly = true;
            this.Col_DueDays.Width = 80;
            // 
            // ColRemarks
            // 
            this.ColRemarks.DataPropertyName = "Remarks";
            this.ColRemarks.HeaderText = "Remarks";
            this.ColRemarks.Name = "ColRemarks";
            this.ColRemarks.ReadOnly = true;
            this.ColRemarks.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColRemarks.Visible = false;
            // 
            // ColID
            // 
            this.ColID.DataPropertyName = "id";
            this.ColID.HeaderText = "ID";
            this.ColID.Name = "ColID";
            this.ColID.ReadOnly = true;
            this.ColID.Visible = false;
            // 
            // ColTransactionType
            // 
            this.ColTransactionType.DataPropertyName = "TransactionType";
            this.ColTransactionType.HeaderText = "TransactionType";
            this.ColTransactionType.Name = "ColTransactionType";
            this.ColTransactionType.ReadOnly = true;
            this.ColTransactionType.Visible = false;
            // 
            // ColView
            // 
            this.ColView.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ColView.HeaderText = "View";
            this.ColView.Name = "ColView";
            this.ColView.ReadOnly = true;
            this.ColView.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColView.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ColView.Width = 50;
            // 
            // DocumentExpiryReminderView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.btnSepearator1);
            this.Controls.Add(this.pnl);
            this.Controls.Add(this.btnClose);
            this.Name = "DocumentExpiryReminderView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DocumentExpiryReminderView";
            this.Shown += new System.EventHandler(this.DocumentExpiryReminderView_Shown);
            this.pnl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnl;
        private atACCFramework.UserControls.atLabel lblLogin;
        private System.Windows.Forms.Button btnSepearator1;
        private System.Windows.Forms.DataGridView dgDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColSlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLedgerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocumentName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDocumentNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColIssueDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColExpiryDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_DueDays;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColRemarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTransactionType;
        private System.Windows.Forms.DataGridViewButtonColumn ColView;
    }
}