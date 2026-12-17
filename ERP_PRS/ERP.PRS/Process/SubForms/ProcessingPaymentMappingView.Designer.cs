namespace atACC.Payroll
{
    partial class ProcessingPaymentMappingView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProcessingPaymentMappingView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.txtFilterHDR = new atACCFramework.UserControls.TextBoxExt();
            this.lblSearchCriteriaHDR = new System.Windows.Forms.Label();
            this.lblSearchHDR = new System.Windows.Forms.Label();
            this.dgVouchers = new atACCFramework.UserControls.atGridView();
            this.txtFilterDTL = new atACCFramework.UserControls.TextBoxExt();
            this.lblSearchCriteriaDTL = new System.Windows.Forms.Label();
            this.lblSearchDTL = new System.Windows.Forms.Label();
            this.chkAll = new atACCFramework.UserControls.atCheckBox();
            this.dgEmployeeDtl = new atACCFramework.UserControls.atGridView();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.bindHdr = new System.Windows.Forms.BindingSource(this.components);
            this.bindDtl = new System.Windows.Forms.BindingSource(this.components);
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.colHdr_ProcessID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHdr_Vno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHdr_ProcessDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHdr_Period = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHdr_HR = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHdr_GrandTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHdr_Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colDtl_ProcessID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDtl_ProcessEmplDtlID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDtl_EmployeeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDtl_EmployeeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDtl_NetAmt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDtl_Paid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDtl_Balance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDtl_PaymentAmt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDtl_Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgVouchers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgEmployeeDtl)).BeginInit();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindHdr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDtl)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            resources.ApplyResources(this.splitContainer1, "splitContainer1");
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            resources.ApplyResources(this.splitContainer1.Panel1, "splitContainer1.Panel1");
            this.splitContainer1.Panel1.Controls.Add(this.txtFilterHDR);
            this.splitContainer1.Panel1.Controls.Add(this.lblSearchCriteriaHDR);
            this.splitContainer1.Panel1.Controls.Add(this.lblSearchHDR);
            this.splitContainer1.Panel1.Controls.Add(this.dgVouchers);
            // 
            // splitContainer1.Panel2
            // 
            resources.ApplyResources(this.splitContainer1.Panel2, "splitContainer1.Panel2");
            this.splitContainer1.Panel2.Controls.Add(this.txtFilterDTL);
            this.splitContainer1.Panel2.Controls.Add(this.lblSearchCriteriaDTL);
            this.splitContainer1.Panel2.Controls.Add(this.lblSearchDTL);
            this.splitContainer1.Panel2.Controls.Add(this.chkAll);
            this.splitContainer1.Panel2.Controls.Add(this.dgEmployeeDtl);
            // 
            // txtFilterHDR
            // 
            resources.ApplyResources(this.txtFilterHDR, "txtFilterHDR");
            this.txtFilterHDR.BackColor = System.Drawing.SystemColors.Window;
            this.txtFilterHDR.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterHDR.Format = null;
            this.txtFilterHDR.isAllowNegative = false;
            this.txtFilterHDR.isAllowSpecialChar = false;
            this.txtFilterHDR.isNumbersOnly = false;
            this.txtFilterHDR.isNumeric = false;
            this.txtFilterHDR.isTouchable = false;
            this.txtFilterHDR.Name = "txtFilterHDR";
            this.txtFilterHDR.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtFilterHDR.TextChanged += new System.EventHandler(this.txtFilterHDR_TextChanged);
            // 
            // lblSearchCriteriaHDR
            // 
            resources.ApplyResources(this.lblSearchCriteriaHDR, "lblSearchCriteriaHDR");
            this.lblSearchCriteriaHDR.Name = "lblSearchCriteriaHDR";
            // 
            // lblSearchHDR
            // 
            resources.ApplyResources(this.lblSearchHDR, "lblSearchHDR");
            this.lblSearchHDR.Name = "lblSearchHDR";
            // 
            // dgVouchers
            // 
            resources.ApplyResources(this.dgVouchers, "dgVouchers");
            this.dgVouchers.AllowUserToAddRows = false;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgVouchers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dgVouchers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVouchers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dgVouchers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgVouchers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHdr_ProcessID,
            this.colHdr_Vno,
            this.colHdr_ProcessDate,
            this.colHdr_Period,
            this.colHdr_HR,
            this.colHdr_GrandTotal,
            this.colHdr_Select});
            this.dgVouchers.EnableHeadersVisualStyles = false;
            this.dgVouchers.EnterKeyNavigation = false;
            this.dgVouchers.LastKey = System.Windows.Forms.Keys.None;
            this.dgVouchers.Name = "dgVouchers";
            this.dgVouchers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgVouchers_CellContentClick);
            this.dgVouchers.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgVouchers_CellMouseUp);
            this.dgVouchers.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgVouchers_CellValueChanged);
            // 
            // txtFilterDTL
            // 
            resources.ApplyResources(this.txtFilterDTL, "txtFilterDTL");
            this.txtFilterDTL.BackColor = System.Drawing.SystemColors.Window;
            this.txtFilterDTL.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterDTL.Format = null;
            this.txtFilterDTL.isAllowNegative = false;
            this.txtFilterDTL.isAllowSpecialChar = false;
            this.txtFilterDTL.isNumbersOnly = false;
            this.txtFilterDTL.isNumeric = false;
            this.txtFilterDTL.isTouchable = false;
            this.txtFilterDTL.Name = "txtFilterDTL";
            this.txtFilterDTL.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtFilterDTL.TextChanged += new System.EventHandler(this.txtFilterDTL_TextChanged);
            // 
            // lblSearchCriteriaDTL
            // 
            resources.ApplyResources(this.lblSearchCriteriaDTL, "lblSearchCriteriaDTL");
            this.lblSearchCriteriaDTL.Name = "lblSearchCriteriaDTL";
            // 
            // lblSearchDTL
            // 
            resources.ApplyResources(this.lblSearchDTL, "lblSearchDTL");
            this.lblSearchDTL.Name = "lblSearchDTL";
            // 
            // chkAll
            // 
            resources.ApplyResources(this.chkAll, "chkAll");
            this.chkAll.Name = "chkAll";
            this.chkAll.UseVisualStyleBackColor = true;
            this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
            // 
            // dgEmployeeDtl
            // 
            resources.ApplyResources(this.dgEmployeeDtl, "dgEmployeeDtl");
            this.dgEmployeeDtl.AllowUserToAddRows = false;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgEmployeeDtl.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle13;
            this.dgEmployeeDtl.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgEmployeeDtl.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
            this.dgEmployeeDtl.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgEmployeeDtl.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDtl_ProcessID,
            this.colDtl_ProcessEmplDtlID,
            this.colDtl_EmployeeID,
            this.colDtl_EmployeeName,
            this.colDtl_NetAmt,
            this.colDtl_Paid,
            this.colDtl_Balance,
            this.colDtl_PaymentAmt,
            this.colDtl_Select});
            this.dgEmployeeDtl.EnableHeadersVisualStyles = false;
            this.dgEmployeeDtl.EnterKeyNavigation = false;
            this.dgEmployeeDtl.LastKey = System.Windows.Forms.Keys.None;
            this.dgEmployeeDtl.Name = "dgEmployeeDtl";
            this.dgEmployeeDtl.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgProducts_CellContentClick);
            this.dgEmployeeDtl.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgProducts_CellMouseUp);
            this.dgEmployeeDtl.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgProducts_CellValidating);
            this.dgEmployeeDtl.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgProducts_CellValueChanged);
            this.dgEmployeeDtl.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgEmployeeDtl_EditingControlShowing);
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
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
            // bindHdr
            // 
            this.bindHdr.AllowNew = false;
            // 
            // bindDtl
            // 
            this.bindDtl.AllowNew = false;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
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
            // colHdr_ProcessID
            // 
            this.colHdr_ProcessID.DataPropertyName = "ProcessID";
            resources.ApplyResources(this.colHdr_ProcessID, "colHdr_ProcessID");
            this.colHdr_ProcessID.Name = "colHdr_ProcessID";
            // 
            // colHdr_Vno
            // 
            this.colHdr_Vno.DataPropertyName = "VoucherNo";
            this.colHdr_Vno.FillWeight = 61.40381F;
            resources.ApplyResources(this.colHdr_Vno, "colHdr_Vno");
            this.colHdr_Vno.Name = "colHdr_Vno";
            this.colHdr_Vno.ReadOnly = true;
            // 
            // colHdr_ProcessDate
            // 
            this.colHdr_ProcessDate.DataPropertyName = "ProcessDate";
            this.colHdr_ProcessDate.FillWeight = 101.7711F;
            resources.ApplyResources(this.colHdr_ProcessDate, "colHdr_ProcessDate");
            this.colHdr_ProcessDate.Name = "colHdr_ProcessDate";
            this.colHdr_ProcessDate.ReadOnly = true;
            // 
            // colHdr_Period
            // 
            this.colHdr_Period.DataPropertyName = "Period";
            this.colHdr_Period.FillWeight = 168.8268F;
            resources.ApplyResources(this.colHdr_Period, "colHdr_Period");
            this.colHdr_Period.Name = "colHdr_Period";
            this.colHdr_Period.ReadOnly = true;
            // 
            // colHdr_HR
            // 
            this.colHdr_HR.DataPropertyName = "HR";
            this.colHdr_HR.FillWeight = 101.7711F;
            resources.ApplyResources(this.colHdr_HR, "colHdr_HR");
            this.colHdr_HR.Name = "colHdr_HR";
            this.colHdr_HR.ReadOnly = true;
            // 
            // colHdr_GrandTotal
            // 
            this.colHdr_GrandTotal.DataPropertyName = "GrandTotal";
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colHdr_GrandTotal.DefaultCellStyle = dataGridViewCellStyle12;
            this.colHdr_GrandTotal.FillWeight = 101.7711F;
            resources.ApplyResources(this.colHdr_GrandTotal, "colHdr_GrandTotal");
            this.colHdr_GrandTotal.Name = "colHdr_GrandTotal";
            this.colHdr_GrandTotal.ReadOnly = true;
            // 
            // colHdr_Select
            // 
            this.colHdr_Select.DataPropertyName = "Selected";
            this.colHdr_Select.FillWeight = 60.9137F;
            resources.ApplyResources(this.colHdr_Select, "colHdr_Select");
            this.colHdr_Select.Name = "colHdr_Select";
            this.colHdr_Select.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colHdr_Select.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colDtl_ProcessID
            // 
            this.colDtl_ProcessID.DataPropertyName = "ProcessID";
            this.colDtl_ProcessID.FillWeight = 68.88615F;
            resources.ApplyResources(this.colDtl_ProcessID, "colDtl_ProcessID");
            this.colDtl_ProcessID.Name = "colDtl_ProcessID";
            this.colDtl_ProcessID.ReadOnly = true;
            // 
            // colDtl_ProcessEmplDtlID
            // 
            this.colDtl_ProcessEmplDtlID.DataPropertyName = "ProcessEmplDtlID";
            this.colDtl_ProcessEmplDtlID.FillWeight = 80.4698F;
            resources.ApplyResources(this.colDtl_ProcessEmplDtlID, "colDtl_ProcessEmplDtlID");
            this.colDtl_ProcessEmplDtlID.Name = "colDtl_ProcessEmplDtlID";
            this.colDtl_ProcessEmplDtlID.ReadOnly = true;
            // 
            // colDtl_EmployeeID
            // 
            this.colDtl_EmployeeID.DataPropertyName = "EmployeeID";
            this.colDtl_EmployeeID.FillWeight = 167.7019F;
            resources.ApplyResources(this.colDtl_EmployeeID, "colDtl_EmployeeID");
            this.colDtl_EmployeeID.Name = "colDtl_EmployeeID";
            this.colDtl_EmployeeID.ReadOnly = true;
            // 
            // colDtl_EmployeeName
            // 
            this.colDtl_EmployeeName.DataPropertyName = "EmployeeName";
            this.colDtl_EmployeeName.FillWeight = 104.4773F;
            resources.ApplyResources(this.colDtl_EmployeeName, "colDtl_EmployeeName");
            this.colDtl_EmployeeName.Name = "colDtl_EmployeeName";
            this.colDtl_EmployeeName.ReadOnly = true;
            // 
            // colDtl_NetAmt
            // 
            this.colDtl_NetAmt.DataPropertyName = "NetAmt";
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDtl_NetAmt.DefaultCellStyle = dataGridViewCellStyle15;
            this.colDtl_NetAmt.FillWeight = 84.4134F;
            resources.ApplyResources(this.colDtl_NetAmt, "colDtl_NetAmt");
            this.colDtl_NetAmt.Name = "colDtl_NetAmt";
            this.colDtl_NetAmt.ReadOnly = true;
            // 
            // colDtl_Paid
            // 
            this.colDtl_Paid.DataPropertyName = "Paid";
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDtl_Paid.DefaultCellStyle = dataGridViewCellStyle16;
            this.colDtl_Paid.FillWeight = 104.4773F;
            resources.ApplyResources(this.colDtl_Paid, "colDtl_Paid");
            this.colDtl_Paid.Name = "colDtl_Paid";
            this.colDtl_Paid.ReadOnly = true;
            // 
            // colDtl_Balance
            // 
            this.colDtl_Balance.DataPropertyName = "Balance";
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDtl_Balance.DefaultCellStyle = dataGridViewCellStyle17;
            this.colDtl_Balance.FillWeight = 104.4773F;
            resources.ApplyResources(this.colDtl_Balance, "colDtl_Balance");
            this.colDtl_Balance.Name = "colDtl_Balance";
            this.colDtl_Balance.ReadOnly = true;
            // 
            // colDtl_PaymentAmt
            // 
            this.colDtl_PaymentAmt.DataPropertyName = "PaymentAmount";
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDtl_PaymentAmt.DefaultCellStyle = dataGridViewCellStyle18;
            resources.ApplyResources(this.colDtl_PaymentAmt, "colDtl_PaymentAmt");
            this.colDtl_PaymentAmt.Name = "colDtl_PaymentAmt";
            // 
            // colDtl_Select
            // 
            this.colDtl_Select.DataPropertyName = "Selected";
            this.colDtl_Select.FillWeight = 76.14214F;
            resources.ApplyResources(this.colDtl_Select, "colDtl_Select");
            this.colDtl_Select.Name = "colDtl_Select";
            this.colDtl_Select.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colDtl_Select.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // ProcessingPaymentMappingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.pnlFooter);
            this.Name = "ProcessingPaymentMappingView";
            this.Load += new System.EventHandler(this.ProcessingPaymentMappingView_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgVouchers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgEmployeeDtl)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bindHdr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDtl)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private atACCFramework.UserControls.atGridView dgVouchers;
        private atACCFramework.UserControls.atGridView dgEmployeeDtl;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.BindingSource bindHdr;
        private System.Windows.Forms.BindingSource bindDtl;
        private atACCFramework.UserControls.atCheckBox chkAll;
        private System.Windows.Forms.Label lblSearchCriteriaHDR;
        private System.Windows.Forms.Label lblSearchHDR;
        private System.Windows.Forms.Label lblSearchCriteriaDTL;
        private System.Windows.Forms.Label lblSearchDTL;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.TextBoxExt txtFilterHDR;
        private atACCFramework.UserControls.TextBoxExt txtFilterDTL;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHdr_ProcessID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHdr_Vno;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHdr_ProcessDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHdr_Period;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHdr_HR;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHdr_GrandTotal;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colHdr_Select;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDtl_ProcessID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDtl_ProcessEmplDtlID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDtl_EmployeeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDtl_EmployeeName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDtl_NetAmt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDtl_Paid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDtl_Balance;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDtl_PaymentAmt;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colDtl_Select;
    }
}