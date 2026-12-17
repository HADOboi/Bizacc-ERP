namespace atACC.ADM.Tools
{
    partial class DocumentReminderView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DocumentReminderView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgDetails = new System.Windows.Forms.DataGridView();
            this.atgradPanel = new atACCFramework.UserControls.atGradientPanel();
            this.lblUsrCap = new System.Windows.Forms.Label();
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
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.atgradPanel.SuspendLayout();
            this.SuspendLayout();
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
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.EnableHeadersVisualStyles = false;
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
            this.dgDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellContentClick);
            this.dgDetails.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellDoubleClick);
            // 
            // atgradPanel
            // 
            this.atgradPanel.AllowMultiSelect = false;
            this.atgradPanel.Angle = 110F;
            this.atgradPanel.BackColor = System.Drawing.Color.SteelBlue;
            this.atgradPanel.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(145)))), ((int)(((byte)(235)))));
            this.atgradPanel.Controls.Add(this.lblUsrCap);
            this.atgradPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.atgradPanel, "atgradPanel");
            this.atgradPanel.Name = "atgradPanel";
            this.atgradPanel.Selected = false;
            this.atgradPanel.TextAdjestmentHeight = 0;
            this.atgradPanel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.atgradPanel.TopColor = System.Drawing.Color.LightSkyBlue;
            // 
            // lblUsrCap
            // 
            this.lblUsrCap.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.lblUsrCap, "lblUsrCap");
            this.lblUsrCap.ForeColor = System.Drawing.Color.White;
            this.lblUsrCap.Name = "lblUsrCap";
            // 
            // ColSlNo
            // 
            this.ColSlNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ColSlNo.DataPropertyName = "SerialNumber";
            resources.ApplyResources(this.ColSlNo, "ColSlNo");
            this.ColSlNo.Name = "ColSlNo";
            this.ColSlNo.ReadOnly = true;
            // 
            // colLedgerName
            // 
            this.colLedgerName.DataPropertyName = "LedgerName";
            resources.ApplyResources(this.colLedgerName, "colLedgerName");
            this.colLedgerName.Name = "colLedgerName";
            this.colLedgerName.ReadOnly = true;
            // 
            // colDocumentName
            // 
            this.colDocumentName.DataPropertyName = "DocumentName";
            dataGridViewCellStyle3.NullValue = null;
            this.colDocumentName.DefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.colDocumentName, "colDocumentName");
            this.colDocumentName.Name = "colDocumentName";
            this.colDocumentName.ReadOnly = true;
            // 
            // ColDocumentNumber
            // 
            this.ColDocumentNumber.DataPropertyName = "DocumentNumber";
            resources.ApplyResources(this.ColDocumentNumber, "ColDocumentNumber");
            this.ColDocumentNumber.Name = "ColDocumentNumber";
            this.ColDocumentNumber.ReadOnly = true;
            // 
            // ColIssueDate
            // 
            this.ColIssueDate.DataPropertyName = "IssueDate";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ColIssueDate.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.ColIssueDate, "ColIssueDate");
            this.ColIssueDate.Name = "ColIssueDate";
            this.ColIssueDate.ReadOnly = true;
            // 
            // ColExpiryDate
            // 
            this.ColExpiryDate.DataPropertyName = "ExpiryDate";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ColExpiryDate.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.ColExpiryDate, "ColExpiryDate");
            this.ColExpiryDate.Name = "ColExpiryDate";
            this.ColExpiryDate.ReadOnly = true;
            // 
            // Col_DueDays
            // 
            this.Col_DueDays.DataPropertyName = "DueDays";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Col_DueDays.DefaultCellStyle = dataGridViewCellStyle6;
            this.Col_DueDays.FillWeight = 50F;
            resources.ApplyResources(this.Col_DueDays, "Col_DueDays");
            this.Col_DueDays.Name = "Col_DueDays";
            this.Col_DueDays.ReadOnly = true;
            // 
            // ColRemarks
            // 
            this.ColRemarks.DataPropertyName = "Remarks";
            resources.ApplyResources(this.ColRemarks, "ColRemarks");
            this.ColRemarks.Name = "ColRemarks";
            this.ColRemarks.ReadOnly = true;
            this.ColRemarks.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // ColID
            // 
            this.ColID.DataPropertyName = "id";
            resources.ApplyResources(this.ColID, "ColID");
            this.ColID.Name = "ColID";
            this.ColID.ReadOnly = true;
            // 
            // ColTransactionType
            // 
            this.ColTransactionType.DataPropertyName = "TransactionType";
            resources.ApplyResources(this.ColTransactionType, "ColTransactionType");
            this.ColTransactionType.Name = "ColTransactionType";
            this.ColTransactionType.ReadOnly = true;
            // 
            // ColView
            // 
            this.ColView.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            resources.ApplyResources(this.ColView, "ColView");
            this.ColView.Name = "ColView";
            this.ColView.ReadOnly = true;
            this.ColView.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColView.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // DocumentReminderView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.dgDetails);
            this.Controls.Add(this.atgradPanel);
            this.Name = "DocumentReminderView";
            this.Load += new System.EventHandler(this.DocumentReminderView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.atgradPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgDetails;
        private atACCFramework.UserControls.atGradientPanel atgradPanel;
        public System.Windows.Forms.Label lblUsrCap;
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