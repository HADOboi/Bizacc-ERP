namespace PDTUpdate
{
    partial class ReadingsView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnClose = new System.Windows.Forms.Button();
            this.dgReadings = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPDTVoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDepot = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCaption = new System.Windows.Forms.Label();
            this.btnSaveOS = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pbar = new System.Windows.Forms.ProgressBar();
            this.lblstatus = new System.Windows.Forms.Label();
            this.lblDelete = new System.Windows.Forms.Label();
            this.dtpAsOn = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbLoginBranch = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.lblDeleteSelected = new System.Windows.Forms.Label();
            this.chkAutoRefresh = new System.Windows.Forms.CheckBox();
            this.lblTime = new System.Windows.Forms.Label();
            this.btnUpdateSelected = new System.Windows.Forms.Button();
            this.chkSetRemainingZero = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgSummaryReading = new System.Windows.Forms.DataGridView();
            this.btnRefreshSummary = new System.Windows.Forms.Button();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTimeSummary = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgReadings)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgSummaryReading)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 14F);
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(969, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(30, 36);
            this.btnClose.TabIndex = 22;
            this.btnClose.TabStop = false;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // dgReadings
            // 
            this.dgReadings.AllowUserToAddRows = false;
            this.dgReadings.AllowUserToDeleteRows = false;
            this.dgReadings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgReadings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgReadings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colPDTVoucherNo,
            this.colDate,
            this.colDepot,
            this.colProduct,
            this.colUnit,
            this.colQty,
            this.colVNo});
            this.dgReadings.EnableHeadersVisualStyles = false;
            this.dgReadings.Location = new System.Drawing.Point(12, 43);
            this.dgReadings.Name = "dgReadings";
            this.dgReadings.RowHeadersVisible = false;
            this.dgReadings.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9F);
            this.dgReadings.Size = new System.Drawing.Size(976, 201);
            this.dgReadings.TabIndex = 23;
            // 
            // colId
            // 
            this.colId.DataPropertyName = "id";
            this.colId.FillWeight = 50F;
            this.colId.HeaderText = "Id";
            this.colId.Name = "colId";
            // 
            // colPDTVoucherNo
            // 
            this.colPDTVoucherNo.DataPropertyName = "PDTVoucherNo";
            this.colPDTVoucherNo.HeaderText = "PDT VNo";
            this.colPDTVoucherNo.Name = "colPDTVoucherNo";
            // 
            // colDate
            // 
            this.colDate.DataPropertyName = "Date";
            this.colDate.FillWeight = 110F;
            this.colDate.HeaderText = "Date";
            this.colDate.Name = "colDate";
            // 
            // colDepot
            // 
            this.colDepot.DataPropertyName = "Depot";
            this.colDepot.FillWeight = 120F;
            this.colDepot.HeaderText = "Depot";
            this.colDepot.Name = "colDepot";
            // 
            // colProduct
            // 
            this.colProduct.DataPropertyName = "Product";
            this.colProduct.FillWeight = 200F;
            this.colProduct.HeaderText = "Product";
            this.colProduct.Name = "colProduct";
            // 
            // colUnit
            // 
            this.colUnit.DataPropertyName = "Unit";
            this.colUnit.FillWeight = 75F;
            this.colUnit.HeaderText = "Unit";
            this.colUnit.Name = "colUnit";
            // 
            // colQty
            // 
            this.colQty.DataPropertyName = "Qty";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N2";
            this.colQty.DefaultCellStyle = dataGridViewCellStyle1;
            this.colQty.FillWeight = 75F;
            this.colQty.HeaderText = "Qty";
            this.colQty.Name = "colQty";
            // 
            // colVNo
            // 
            this.colVNo.DataPropertyName = "VNo";
            this.colVNo.FillWeight = 75F;
            this.colVNo.HeaderText = "VNo";
            this.colVNo.Name = "colVNo";
            // 
            // lblCaption
            // 
            this.lblCaption.AutoSize = true;
            this.lblCaption.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCaption.Location = new System.Drawing.Point(12, 5);
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.Size = new System.Drawing.Size(135, 26);
            this.lblCaption.TabIndex = 24;
            this.lblCaption.Text = "PDT Readings";
            // 
            // btnSaveOS
            // 
            this.btnSaveOS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSaveOS.FlatAppearance.BorderSize = 0;
            this.btnSaveOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveOS.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveOS.ForeColor = System.Drawing.Color.White;
            this.btnSaveOS.Location = new System.Drawing.Point(189, 299);
            this.btnSaveOS.Name = "btnSaveOS";
            this.btnSaveOS.Size = new System.Drawing.Size(178, 43);
            this.btnSaveOS.TabIndex = 42;
            this.btnSaveOS.Text = "Create Opening Stock";
            this.btnSaveOS.UseVisualStyleBackColor = false;
            this.btnSaveOS.Click += new System.EventHandler(this.btnSaveOS_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(373, 299);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(106, 43);
            this.btnRefresh.TabIndex = 43;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pbar
            // 
            this.pbar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbar.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.pbar.Location = new System.Drawing.Point(491, 320);
            this.pbar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pbar.Name = "pbar";
            this.pbar.Size = new System.Drawing.Size(497, 22);
            this.pbar.TabIndex = 44;
            this.pbar.Visible = false;
            // 
            // lblstatus
            // 
            this.lblstatus.AutoSize = true;
            this.lblstatus.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstatus.Location = new System.Drawing.Point(966, 472);
            this.lblstatus.Name = "lblstatus";
            this.lblstatus.Size = new System.Drawing.Size(16, 18);
            this.lblstatus.TabIndex = 45;
            this.lblstatus.Text = "--";
            this.lblstatus.Visible = false;
            // 
            // lblDelete
            // 
            this.lblDelete.AutoSize = true;
            this.lblDelete.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDelete.Location = new System.Drawing.Point(925, 248);
            this.lblDelete.Name = "lblDelete";
            this.lblDelete.Size = new System.Drawing.Size(63, 18);
            this.lblDelete.TabIndex = 46;
            this.lblDelete.Text = "Delete All";
            this.lblDelete.Click += new System.EventHandler(this.lblDelete_Click);
            // 
            // dtpAsOn
            // 
            this.dtpAsOn.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dtpAsOn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAsOn.Location = new System.Drawing.Point(384, 249);
            this.dtpAsOn.Name = "dtpAsOn";
            this.dtpAsOn.Size = new System.Drawing.Size(138, 25);
            this.dtpAsOn.TabIndex = 47;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(335, 254);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 18);
            this.label1.TabIndex = 48;
            this.label1.Text = "As On";
            // 
            // cmbLoginBranch
            // 
            this.cmbLoginBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoginBranch.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbLoginBranch.FormattingEnabled = true;
            this.cmbLoginBranch.Location = new System.Drawing.Point(60, 248);
            this.cmbLoginBranch.Name = "cmbLoginBranch";
            this.cmbLoginBranch.Size = new System.Drawing.Size(241, 26);
            this.cmbLoginBranch.TabIndex = 49;
            this.cmbLoginBranch.SelectedValueChanged += new System.EventHandler(this.cmbLoginBranch_SelectedValueChanged);
            this.cmbLoginBranch.Click += new System.EventHandler(this.cmbLoginBranch_Click);
            this.cmbLoginBranch.Leave += new System.EventHandler(this.cmbLoginBranch_Leave);
            this.cmbLoginBranch.MouseUp += new System.Windows.Forms.MouseEventHandler(this.cmbLoginBranch_MouseUp);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.label5.Location = new System.Drawing.Point(14, 254);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(40, 18);
            this.label5.TabIndex = 50;
            this.label5.Text = "Depo";
            // 
            // timer
            // 
            this.timer.Interval = 1000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // lblDeleteSelected
            // 
            this.lblDeleteSelected.AutoSize = true;
            this.lblDeleteSelected.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeleteSelected.Location = new System.Drawing.Point(784, 249);
            this.lblDeleteSelected.Name = "lblDeleteSelected";
            this.lblDeleteSelected.Size = new System.Drawing.Size(99, 18);
            this.lblDeleteSelected.TabIndex = 51;
            this.lblDeleteSelected.Text = "Delete Selected";
            this.lblDeleteSelected.Click += new System.EventHandler(this.lblDeleteSelected_Click);
            // 
            // chkAutoRefresh
            // 
            this.chkAutoRefresh.AutoSize = true;
            this.chkAutoRefresh.Checked = true;
            this.chkAutoRefresh.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoRefresh.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAutoRefresh.Location = new System.Drawing.Point(491, 298);
            this.chkAutoRefresh.Name = "chkAutoRefresh";
            this.chkAutoRefresh.Size = new System.Drawing.Size(104, 22);
            this.chkAutoRefresh.TabIndex = 52;
            this.chkAutoRefresh.Text = "Auto Refresh";
            this.chkAutoRefresh.UseVisualStyleBackColor = true;
            this.chkAutoRefresh.CheckedChanged += new System.EventHandler(this.chkAutoRefresh_CheckedChanged);
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime.ForeColor = System.Drawing.Color.Green;
            this.lblTime.Location = new System.Drawing.Point(601, 299);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(41, 18);
            this.lblTime.TabIndex = 53;
            this.lblTime.Text = "Time";
            // 
            // btnUpdateSelected
            // 
            this.btnUpdateSelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnUpdateSelected.FlatAppearance.BorderSize = 0;
            this.btnUpdateSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateSelected.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateSelected.ForeColor = System.Drawing.Color.White;
            this.btnUpdateSelected.Location = new System.Drawing.Point(10, 299);
            this.btnUpdateSelected.Name = "btnUpdateSelected";
            this.btnUpdateSelected.Size = new System.Drawing.Size(173, 43);
            this.btnUpdateSelected.TabIndex = 54;
            this.btnUpdateSelected.Text = "Update Data";
            this.btnUpdateSelected.UseVisualStyleBackColor = false;
            this.btnUpdateSelected.Click += new System.EventHandler(this.btnUpdateSelected_Click);
            // 
            // chkSetRemainingZero
            // 
            this.chkSetRemainingZero.AutoSize = true;
            this.chkSetRemainingZero.Checked = true;
            this.chkSetRemainingZero.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSetRemainingZero.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSetRemainingZero.Location = new System.Drawing.Point(538, 250);
            this.chkSetRemainingZero.Name = "chkSetRemainingZero";
            this.chkSetRemainingZero.Size = new System.Drawing.Size(211, 22);
            this.chkSetRemainingZero.TabIndex = 55;
            this.chkSetRemainingZero.Text = "Set remaining products to zero";
            this.chkSetRemainingZero.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblTimeSummary);
            this.groupBox1.Controls.Add(this.btnRefreshSummary);
            this.groupBox1.Controls.Add(this.dgSummaryReading);
            this.groupBox1.Controls.Add(this.txtSearch);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Open Sans", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(10, 358);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(972, 287);
            this.groupBox1.TabIndex = 56;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Summary";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 253);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Search";
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Location = new System.Drawing.Point(87, 250);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(294, 28);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyUp);
            // 
            // dgSummaryReading
            // 
            this.dgSummaryReading.AllowUserToAddRows = false;
            this.dgSummaryReading.AllowUserToDeleteRows = false;
            this.dgSummaryReading.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgSummaryReading.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgSummaryReading.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn7});
            this.dgSummaryReading.EnableHeadersVisualStyles = false;
            this.dgSummaryReading.Location = new System.Drawing.Point(7, 28);
            this.dgSummaryReading.Name = "dgSummaryReading";
            this.dgSummaryReading.ReadOnly = true;
            this.dgSummaryReading.RowHeadersVisible = false;
            this.dgSummaryReading.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 10F);
            this.dgSummaryReading.Size = new System.Drawing.Size(959, 212);
            this.dgSummaryReading.TabIndex = 24;
            // 
            // btnRefreshSummary
            // 
            this.btnRefreshSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnRefreshSummary.FlatAppearance.BorderSize = 0;
            this.btnRefreshSummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshSummary.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshSummary.ForeColor = System.Drawing.Color.White;
            this.btnRefreshSummary.Location = new System.Drawing.Point(387, 248);
            this.btnRefreshSummary.Name = "btnRefreshSummary";
            this.btnRefreshSummary.Size = new System.Drawing.Size(98, 32);
            this.btnRefreshSummary.TabIndex = 44;
            this.btnRefreshSummary.Text = "Refresh [F5]";
            this.btnRefreshSummary.UseVisualStyleBackColor = false;
            this.btnRefreshSummary.Click += new System.EventHandler(this.btnRefreshSummary_Click);
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Name";
            this.dataGridViewTextBoxColumn5.FillWeight = 500F;
            this.dataGridViewTextBoxColumn5.HeaderText = "Name";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Code";
            this.dataGridViewTextBoxColumn4.FillWeight = 120F;
            this.dataGridViewTextBoxColumn4.HeaderText = "Code";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Qty";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Format = "N2";
            this.dataGridViewTextBoxColumn7.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewTextBoxColumn7.FillWeight = 75F;
            this.dataGridViewTextBoxColumn7.HeaderText = "Qty";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // lblTimeSummary
            // 
            this.lblTimeSummary.AutoSize = true;
            this.lblTimeSummary.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeSummary.ForeColor = System.Drawing.Color.Green;
            this.lblTimeSummary.Location = new System.Drawing.Point(494, 254);
            this.lblTimeSummary.Name = "lblTimeSummary";
            this.lblTimeSummary.Size = new System.Drawing.Size(49, 22);
            this.lblTimeSummary.TabIndex = 54;
            this.lblTimeSummary.Text = "Time";
            // 
            // ReadingsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.chkSetRemainingZero);
            this.Controls.Add(this.btnUpdateSelected);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.chkAutoRefresh);
            this.Controls.Add(this.lblDeleteSelected);
            this.Controls.Add(this.cmbLoginBranch);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpAsOn);
            this.Controls.Add(this.lblDelete);
            this.Controls.Add(this.lblstatus);
            this.Controls.Add(this.pbar);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnSaveOS);
            this.Controls.Add(this.lblCaption);
            this.Controls.Add(this.dgReadings);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "ReadingsView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Readings";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ReadingsView_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgReadings)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgSummaryReading)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridView dgReadings;
        private System.Windows.Forms.Label lblCaption;
        private System.Windows.Forms.Button btnSaveOS;
        private System.Windows.Forms.Button btnRefresh;
        public System.Windows.Forms.ProgressBar pbar;
        public System.Windows.Forms.Label lblstatus;
        public System.Windows.Forms.Label lblDelete;
        private System.Windows.Forms.DateTimePicker dtpAsOn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbLoginBranch;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Timer timer;
        public System.Windows.Forms.Label lblDeleteSelected;
        private System.Windows.Forms.CheckBox chkAutoRefresh;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Button btnUpdateSelected;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPDTVoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepot;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVNo;
        private System.Windows.Forms.CheckBox chkSetRemainingZero;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnRefreshSummary;
        private System.Windows.Forms.DataGridView dgSummaryReading;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.Label lblTimeSummary;
    }
}