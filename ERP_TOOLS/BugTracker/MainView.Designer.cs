namespace BugTracker
{
    partial class MainView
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainView));
			this.button1 = new System.Windows.Forms.Button();
			this.dgBugs = new System.Windows.Forms.DataGridView();
			this.col_SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colTester = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colDeveloperName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.panel1 = new System.Windows.Forms.Panel();
			this.btnStatusReport = new System.Windows.Forms.Button();
			this.chkAll = new System.Windows.Forms.CheckBox();
			this.cmbStatus = new System.Windows.Forms.ComboBox();
			this.label3 = new System.Windows.Forms.Label();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.dtTo = new System.Windows.Forms.DateTimePicker();
			this.label2 = new System.Windows.Forms.Label();
			this.dtFrom = new System.Windows.Forms.DateTimePicker();
			this.btnRefresh = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.txtSearch = new System.Windows.Forms.TextBox();
			this.bindBugs = new System.Windows.Forms.BindingSource(this.components);
			((System.ComponentModel.ISupportInitialize)(this.dgBugs)).BeginInit();
			this.panel1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.bindBugs)).BeginInit();
			this.SuspendLayout();
			// 
			// button1
			// 
			this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.button1.Location = new System.Drawing.Point(12, 18);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(92, 27);
			this.button1.TabIndex = 0;
			this.button1.Text = "New Bug";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// dgBugs
			// 
			this.dgBugs.AllowUserToAddRows = false;
			this.dgBugs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgBugs.ColumnHeadersHeight = 35;
			this.dgBugs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.dgBugs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_SlNo,
            this.id,
            this.colTester,
            this.colDeveloperName,
            this.colDescription,
            this.colDate,
            this.colStatus,
            this.colRemarks});
			this.dgBugs.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgBugs.Location = new System.Drawing.Point(0, 82);
			this.dgBugs.Name = "dgBugs";
			dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.dgBugs.RowsDefaultCellStyle = dataGridViewCellStyle1;
			this.dgBugs.Size = new System.Drawing.Size(1024, 440);
			this.dgBugs.TabIndex = 1;
			this.dgBugs.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgBugs_MouseDoubleClick);
			// 
			// col_SlNo
			// 
			this.col_SlNo.FillWeight = 40.54493F;
			this.col_SlNo.HeaderText = "Sl No";
			this.col_SlNo.Name = "col_SlNo";
			// 
			// id
			// 
			this.id.DataPropertyName = "Id";
			this.id.FillWeight = 61.53252F;
			this.id.HeaderText = "Bug ID";
			this.id.Name = "id";
			this.id.ReadOnly = true;
			// 
			// colTester
			// 
			this.colTester.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.colTester.DataPropertyName = "TesterName";
			this.colTester.FillWeight = 70F;
			this.colTester.HeaderText = "Tester";
			this.colTester.Name = "colTester";
			this.colTester.ReadOnly = true;
			this.colTester.Width = 50;
			// 
			// colDeveloperName
			// 
			this.colDeveloperName.DataPropertyName = "DeveloperName";
			this.colDeveloperName.FillWeight = 71.39185F;
			this.colDeveloperName.HeaderText = "Developer";
			this.colDeveloperName.Name = "colDeveloperName";
			this.colDeveloperName.ReadOnly = true;
			// 
			// colDescription
			// 
			this.colDescription.DataPropertyName = "BugDescription";
			this.colDescription.FillWeight = 264.8179F;
			this.colDescription.HeaderText = "Description";
			this.colDescription.Name = "colDescription";
			this.colDescription.ReadOnly = true;
			// 
			// colDate
			// 
			this.colDate.DataPropertyName = "Bugdate";
			this.colDate.FillWeight = 96.90607F;
			this.colDate.HeaderText = "Bug Date";
			this.colDate.Name = "colDate";
			this.colDate.ReadOnly = true;
			// 
			// colStatus
			// 
			this.colStatus.DataPropertyName = "BugStatus";
			this.colStatus.FillWeight = 81.21828F;
			this.colStatus.HeaderText = "Bug Status";
			this.colStatus.Name = "colStatus";
			this.colStatus.ReadOnly = true;
			// 
			// colRemarks
			// 
			this.colRemarks.DataPropertyName = "Remarks";
			this.colRemarks.FillWeight = 111.1729F;
			this.colRemarks.HeaderText = "Remarks";
			this.colRemarks.Name = "colRemarks";
			this.colRemarks.ReadOnly = true;
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.btnStatusReport);
			this.panel1.Controls.Add(this.chkAll);
			this.panel1.Controls.Add(this.cmbStatus);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Controls.Add(this.groupBox1);
			this.panel1.Controls.Add(this.btnRefresh);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.txtSearch);
			this.panel1.Controls.Add(this.button1);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(1024, 82);
			this.panel1.TabIndex = 2;
			// 
			// btnStatusReport
			// 
			this.btnStatusReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnStatusReport.Location = new System.Drawing.Point(110, 17);
			this.btnStatusReport.Name = "btnStatusReport";
			this.btnStatusReport.Size = new System.Drawing.Size(92, 27);
			this.btnStatusReport.TabIndex = 8;
			this.btnStatusReport.Text = "Report";
			this.btnStatusReport.UseVisualStyleBackColor = true;
			this.btnStatusReport.Click += new System.EventHandler(this.btnStatusReport_Click);
			// 
			// chkAll
			// 
			this.chkAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.chkAll.AutoSize = true;
			this.chkAll.Checked = true;
			this.chkAll.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.chkAll.Location = new System.Drawing.Point(926, 26);
			this.chkAll.Name = "chkAll";
			this.chkAll.Size = new System.Drawing.Size(39, 19);
			this.chkAll.TabIndex = 7;
			this.chkAll.Text = "All";
			this.chkAll.UseVisualStyleBackColor = true;
			this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
			// 
			// cmbStatus
			// 
			this.cmbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbStatus.Enabled = false;
			this.cmbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cmbStatus.FormattingEnabled = true;
			this.cmbStatus.Location = new System.Drawing.Point(744, 22);
			this.cmbStatus.Name = "cmbStatus";
			this.cmbStatus.Size = new System.Drawing.Size(172, 24);
			this.cmbStatus.TabIndex = 6;
			this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(696, 26);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(41, 15);
			this.label3.TabIndex = 5;
			this.label3.Text = "Status";
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.dtTo);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.dtFrom);
			this.groupBox1.Location = new System.Drawing.Point(313, 8);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(371, 42);
			this.groupBox1.TabIndex = 4;
			this.groupBox1.TabStop = false;
			// 
			// dtTo
			// 
			this.dtTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtTo.Location = new System.Drawing.Point(183, 15);
			this.dtTo.Name = "dtTo";
			this.dtTo.Size = new System.Drawing.Size(144, 22);
			this.dtTo.TabIndex = 4;
			this.dtTo.ValueChanged += new System.EventHandler(this.dtTo_ValueChanged);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(157, 18);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(20, 13);
			this.label2.TabIndex = 3;
			this.label2.Text = "To";
			// 
			// dtFrom
			// 
			this.dtFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtFrom.Location = new System.Drawing.Point(7, 14);
			this.dtFrom.Name = "dtFrom";
			this.dtFrom.Size = new System.Drawing.Size(144, 22);
			this.dtFrom.TabIndex = 0;
			this.dtFrom.ValueChanged += new System.EventHandler(this.dtFrom_ValueChanged);
			// 
			// btnRefresh
			// 
			this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnRefresh.Location = new System.Drawing.Point(208, 17);
			this.btnRefresh.Name = "btnRefresh";
			this.btnRefresh.Size = new System.Drawing.Size(92, 27);
			this.btnRefresh.TabIndex = 3;
			this.btnRefresh.Text = "&Refresh";
			this.btnRefresh.UseVisualStyleBackColor = true;
			this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(16, 61);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(46, 15);
			this.label1.TabIndex = 2;
			this.label1.Text = "Search";
			// 
			// txtSearch
			// 
			this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtSearch.Location = new System.Drawing.Point(63, 56);
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.Size = new System.Drawing.Size(958, 21);
			this.txtSearch.TabIndex = 1;
			this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
			// 
			// bindBugs
			// 
			this.bindBugs.AllowNew = false;
			// 
			// MainView
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1024, 522);
			this.Controls.Add(this.dgBugs);
			this.Controls.Add(this.panel1);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "MainView";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Bug Tracker";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.Load += new System.EventHandler(this.MainView_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgBugs)).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.bindBugs)).EndInit();
			this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dgBugs;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.BindingSource bindBugs;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DateTimePicker dtTo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtFrom;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chkAll;
		private System.Windows.Forms.ComboBox cmbStatus;
		private System.Windows.Forms.DataGridViewTextBoxColumn col_SlNo;
		private System.Windows.Forms.DataGridViewTextBoxColumn id;
		private System.Windows.Forms.DataGridViewTextBoxColumn colTester;
		private System.Windows.Forms.DataGridViewTextBoxColumn colDeveloperName;
		private System.Windows.Forms.DataGridViewTextBoxColumn colDescription;
		private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
		private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
		private System.Windows.Forms.DataGridViewTextBoxColumn colRemarks;
		private System.Windows.Forms.Button btnStatusReport;
    }
}