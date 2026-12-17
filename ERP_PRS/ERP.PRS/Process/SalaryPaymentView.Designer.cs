namespace atACC.Payroll
{
    partial class SalaryPaymentView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalaryPaymentView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle25 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle26 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dtPaymentDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblPaymentDate = new atACCFramework.UserControls.atLabel();
            this.lblEmpHr = new atACCFramework.UserControls.atLabel();
            this.lblSalaryPeriod = new atACCFramework.UserControls.atLabel();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.lblBankCashAccount = new atACCFramework.UserControls.atLabel();
            this.cmbBankCashAccount = new atACCFramework.UserControls.ComboBoxExt();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.cmbEmployee = new atACCFramework.UserControls.ComboBoxExt();
            this.lblMode = new atACCFramework.UserControls.atLabel();
            this.cmbMode = new atACCFramework.UserControls.ComboBoxExt();
            this.btnSelect = new atACCFramework.UserControls.atButton();
            this.dgvEmployeeDTL = new atACCFramework.UserControls.atGridView();
            this.pnlCommon = new atACCFramework.UserControls.atPanel();
            this.txtHR = new atACCFramework.UserControls.TextBoxExt();
            this.txtPeriod = new atACCFramework.UserControls.TextBoxExt();
            this.txtProcessVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.txtIFSCCode = new atACCFramework.UserControls.TextBoxExt();
            this.lblIFSCCode = new atACCFramework.UserControls.atLabel();
            this.gvDeductions = new atACCFramework.UserControls.atGridView();
            this.ColComponentDed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ValueDed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gvEarnings = new atACCFramework.UserControls.atGridView();
            this.ColComponentEr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ValueErn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.lblCompSalaryEmployee = new atACCFramework.UserControls.atLabel();
            this.txtBankAccountNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblBankAcountNo = new atACCFramework.UserControls.atLabel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.bindEmployeeDTL = new System.Windows.Forms.BindingSource(this.components);
            this.lblGrandTotal = new atACCFramework.UserControls.atNumericLabel();
            this.atlblTot = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.col_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ProcEmpDtlID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_EmployeeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Employee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TotalEarnig = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TotalDeduction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_NetAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Payment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployeeDTL)).BeginInit();
            this.pnlCommon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvDeductions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvEarnings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindEmployeeDTL)).BeginInit();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.Add(this.lblStatus);
            this.panel1.Controls.Add(this.lblGrandTotal);
            this.panel1.Controls.Add(this.atlblTot);
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            this.panel1.Controls.SetChildIndex(this.atlblTot, 0);
            this.panel1.Controls.SetChildIndex(this.lblGrandTotal, 0);
            this.panel1.Controls.SetChildIndex(this.lblStatus, 0);
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblPaymentDate);
            this.pnlHeader2.Controls.Add(this.dtPaymentDate);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // dtPaymentDate
            // 
            resources.ApplyResources(this.dtPaymentDate, "dtPaymentDate");
            this.dtPaymentDate.BackColor = System.Drawing.Color.Transparent;
            this.dtPaymentDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtPaymentDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtPaymentDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtPaymentDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtPaymentDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtPaymentDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtPaymentDate.Checked = true;
            this.dtPaymentDate.DisbaleDateTimeFormat = true;
            this.errProvider.SetError(this.dtPaymentDate, resources.GetString("dtPaymentDate.Error"));
            this.dtPaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtPaymentDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtPaymentDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtPaymentDate, ((int)(resources.GetObject("dtPaymentDate.IconPadding"))));
            this.dtPaymentDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtPaymentDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtPaymentDate.Name = "dtPaymentDate";
            this.dtPaymentDate.Value = new System.DateTime(2019, 5, 18, 12, 49, 16, 211);
            // 
            // lblPaymentDate
            // 
            resources.ApplyResources(this.lblPaymentDate, "lblPaymentDate");
            this.errProvider.SetError(this.lblPaymentDate, resources.GetString("lblPaymentDate.Error"));
            this.errProvider.SetIconAlignment(this.lblPaymentDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPaymentDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblPaymentDate, ((int)(resources.GetObject("lblPaymentDate.IconPadding"))));
            this.lblPaymentDate.Name = "lblPaymentDate";
            this.lblPaymentDate.RequiredField = false;
            // 
            // lblEmpHr
            // 
            resources.ApplyResources(this.lblEmpHr, "lblEmpHr");
            this.errProvider.SetError(this.lblEmpHr, resources.GetString("lblEmpHr.Error"));
            this.errProvider.SetIconAlignment(this.lblEmpHr, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmpHr.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmpHr, ((int)(resources.GetObject("lblEmpHr.IconPadding"))));
            this.lblEmpHr.Name = "lblEmpHr";
            this.lblEmpHr.RequiredField = false;
            // 
            // lblSalaryPeriod
            // 
            resources.ApplyResources(this.lblSalaryPeriod, "lblSalaryPeriod");
            this.errProvider.SetError(this.lblSalaryPeriod, resources.GetString("lblSalaryPeriod.Error"));
            this.errProvider.SetIconAlignment(this.lblSalaryPeriod, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSalaryPeriod.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSalaryPeriod, ((int)(resources.GetObject("lblSalaryPeriod.IconPadding"))));
            this.lblSalaryPeriod.Name = "lblSalaryPeriod";
            this.lblSalaryPeriod.RequiredField = false;
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.errProvider.SetError(this.lblVoucherNo, resources.GetString("lblVoucherNo.Error"));
            this.errProvider.SetIconAlignment(this.lblVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblVoucherNo, ((int)(resources.GetObject("lblVoucherNo.IconPadding"))));
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // lblBankCashAccount
            // 
            resources.ApplyResources(this.lblBankCashAccount, "lblBankCashAccount");
            this.errProvider.SetError(this.lblBankCashAccount, resources.GetString("lblBankCashAccount.Error"));
            this.errProvider.SetIconAlignment(this.lblBankCashAccount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBankCashAccount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBankCashAccount, ((int)(resources.GetObject("lblBankCashAccount.IconPadding"))));
            this.lblBankCashAccount.Name = "lblBankCashAccount";
            this.lblBankCashAccount.RequiredField = false;
            // 
            // cmbBankCashAccount
            // 
            resources.ApplyResources(this.cmbBankCashAccount, "cmbBankCashAccount");
            this.cmbBankCashAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBankCashAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBankCashAccount.DropDownHeight = 300;
            this.cmbBankCashAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBankCashAccount, resources.GetString("cmbBankCashAccount.Error"));
            this.cmbBankCashAccount.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBankCashAccount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBankCashAccount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBankCashAccount, ((int)(resources.GetObject("cmbBankCashAccount.IconPadding"))));
            this.cmbBankCashAccount.Name = "cmbBankCashAccount";
            // 
            // lblEmployee
            // 
            resources.ApplyResources(this.lblEmployee, "lblEmployee");
            this.errProvider.SetError(this.lblEmployee, resources.GetString("lblEmployee.Error"));
            this.errProvider.SetIconAlignment(this.lblEmployee, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmployee.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmployee, ((int)(resources.GetObject("lblEmployee.IconPadding"))));
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.RequiredField = false;
            // 
            // cmbEmployee
            // 
            resources.ApplyResources(this.cmbEmployee, "cmbEmployee");
            this.cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmployee.DropDownHeight = 300;
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbEmployee, resources.GetString("cmbEmployee.Error"));
            this.cmbEmployee.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbEmployee, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbEmployee.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbEmployee, ((int)(resources.GetObject("cmbEmployee.IconPadding"))));
            this.cmbEmployee.Name = "cmbEmployee";
            // 
            // lblMode
            // 
            resources.ApplyResources(this.lblMode, "lblMode");
            this.errProvider.SetError(this.lblMode, resources.GetString("lblMode.Error"));
            this.errProvider.SetIconAlignment(this.lblMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMode, ((int)(resources.GetObject("lblMode.IconPadding"))));
            this.lblMode.Name = "lblMode";
            this.lblMode.RequiredField = false;
            // 
            // cmbMode
            // 
            resources.ApplyResources(this.cmbMode, "cmbMode");
            this.cmbMode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbMode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbMode.DropDownHeight = 300;
            this.cmbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbMode, resources.GetString("cmbMode.Error"));
            this.cmbMode.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbMode, ((int)(resources.GetObject("cmbMode.IconPadding"))));
            this.cmbMode.Name = "cmbMode";
            this.cmbMode.SelectedValueChanged += new System.EventHandler(this.cmbMode_SelectedValueChanged);
            // 
            // btnSelect
            // 
            resources.ApplyResources(this.btnSelect, "btnSelect");
            this.btnSelect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnSelect, resources.GetString("btnSelect.Error"));
            this.btnSelect.FlatAppearance.BorderSize = 0;
            this.btnSelect.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnSelect, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSelect.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSelect, ((int)(resources.GetObject("btnSelect.IconPadding"))));
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.UseVisualStyleBackColor = false;
            this.btnSelect.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dgvEmployeeDTL
            // 
            resources.ApplyResources(this.dgvEmployeeDTL, "dgvEmployeeDTL");
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvEmployeeDTL.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle14;
            this.dgvEmployeeDTL.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle15.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvEmployeeDTL.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle15;
            this.dgvEmployeeDTL.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvEmployeeDTL.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_id,
            this.col_ProcEmpDtlID,
            this.col_EmployeeID,
            this.col_Employee,
            this.col_TotalEarnig,
            this.col_TotalDeduction,
            this.col_NetAmount,
            this.col_Payment});
            this.dgvEmployeeDTL.EnableHeadersVisualStyles = false;
            this.dgvEmployeeDTL.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgvEmployeeDTL, resources.GetString("dgvEmployeeDTL.Error"));
            this.errProvider.SetIconAlignment(this.dgvEmployeeDTL, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgvEmployeeDTL.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgvEmployeeDTL, ((int)(resources.GetObject("dgvEmployeeDTL.IconPadding"))));
            this.dgvEmployeeDTL.LastKey = System.Windows.Forms.Keys.None;
            this.dgvEmployeeDTL.Name = "dgvEmployeeDTL";
            dataGridViewCellStyle20.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvEmployeeDTL.RowsDefaultCellStyle = dataGridViewCellStyle20;
            this.dgvEmployeeDTL.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvEmployeeDTL.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvEmployeeDTL.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmployeeDTL_CellEnter);
            this.dgvEmployeeDTL.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgvEmployeeDTL_RowsRemoved);
            // 
            // pnlCommon
            // 
            resources.ApplyResources(this.pnlCommon, "pnlCommon");
            this.pnlCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCommon.Controls.Add(this.txtHR);
            this.pnlCommon.Controls.Add(this.txtPeriod);
            this.pnlCommon.Controls.Add(this.txtProcessVoucherNo);
            this.pnlCommon.Controls.Add(this.atLabel1);
            this.pnlCommon.Controls.Add(this.txtIFSCCode);
            this.pnlCommon.Controls.Add(this.lblIFSCCode);
            this.pnlCommon.Controls.Add(this.dgvEmployeeDTL);
            this.pnlCommon.Controls.Add(this.gvDeductions);
            this.pnlCommon.Controls.Add(this.gvEarnings);
            this.pnlCommon.Controls.Add(this.btnSeperator1);
            this.pnlCommon.Controls.Add(this.lblCompSalaryEmployee);
            this.pnlCommon.Controls.Add(this.txtBankAccountNo);
            this.pnlCommon.Controls.Add(this.lblBankAcountNo);
            this.pnlCommon.Controls.Add(this.cmbBankCashAccount);
            this.pnlCommon.Controls.Add(this.btnSelect);
            this.pnlCommon.Controls.Add(this.lblMode);
            this.pnlCommon.Controls.Add(this.cmbMode);
            this.pnlCommon.Controls.Add(this.lblEmployee);
            this.pnlCommon.Controls.Add(this.cmbEmployee);
            this.pnlCommon.Controls.Add(this.lblSalaryPeriod);
            this.pnlCommon.Controls.Add(this.lblBankCashAccount);
            this.pnlCommon.Controls.Add(this.lblEmpHr);
            this.errProvider.SetError(this.pnlCommon, resources.GetString("pnlCommon.Error"));
            this.errProvider.SetIconAlignment(this.pnlCommon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlCommon.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlCommon, ((int)(resources.GetObject("pnlCommon.IconPadding"))));
            this.pnlCommon.Name = "pnlCommon";
            // 
            // txtHR
            // 
            resources.ApplyResources(this.txtHR, "txtHR");
            this.txtHR.BackColor = System.Drawing.SystemColors.Window;
            this.txtHR.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtHR, resources.GetString("txtHR.Error"));
            this.txtHR.Format = null;
            this.errProvider.SetIconAlignment(this.txtHR, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtHR.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtHR, ((int)(resources.GetObject("txtHR.IconPadding"))));
            this.txtHR.isAllowNegative = false;
            this.txtHR.isAllowSpecialChar = true;
            this.txtHR.isNumbersOnly = false;
            this.txtHR.isNumeric = false;
            this.txtHR.isTouchable = false;
            this.txtHR.Name = "txtHR";
            this.txtHR.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtPeriod
            // 
            resources.ApplyResources(this.txtPeriod, "txtPeriod");
            this.txtPeriod.BackColor = System.Drawing.SystemColors.Window;
            this.txtPeriod.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtPeriod, resources.GetString("txtPeriod.Error"));
            this.txtPeriod.Format = null;
            this.errProvider.SetIconAlignment(this.txtPeriod, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtPeriod.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtPeriod, ((int)(resources.GetObject("txtPeriod.IconPadding"))));
            this.txtPeriod.isAllowNegative = false;
            this.txtPeriod.isAllowSpecialChar = true;
            this.txtPeriod.isNumbersOnly = false;
            this.txtPeriod.isNumeric = false;
            this.txtPeriod.isTouchable = false;
            this.txtPeriod.Name = "txtPeriod";
            this.txtPeriod.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtProcessVoucherNo
            // 
            resources.ApplyResources(this.txtProcessVoucherNo, "txtProcessVoucherNo");
            this.txtProcessVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtProcessVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtProcessVoucherNo, resources.GetString("txtProcessVoucherNo.Error"));
            this.txtProcessVoucherNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtProcessVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtProcessVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtProcessVoucherNo, ((int)(resources.GetObject("txtProcessVoucherNo.IconPadding"))));
            this.txtProcessVoucherNo.isAllowNegative = false;
            this.txtProcessVoucherNo.isAllowSpecialChar = true;
            this.txtProcessVoucherNo.isNumbersOnly = false;
            this.txtProcessVoucherNo.isNumeric = false;
            this.txtProcessVoucherNo.isTouchable = false;
            this.txtProcessVoucherNo.Name = "txtProcessVoucherNo";
            this.txtProcessVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errProvider.SetError(this.atLabel1, resources.GetString("atLabel1.Error"));
            this.errProvider.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel1, ((int)(resources.GetObject("atLabel1.IconPadding"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // txtIFSCCode
            // 
            resources.ApplyResources(this.txtIFSCCode, "txtIFSCCode");
            this.txtIFSCCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtIFSCCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtIFSCCode, resources.GetString("txtIFSCCode.Error"));
            this.txtIFSCCode.Format = null;
            this.errProvider.SetIconAlignment(this.txtIFSCCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtIFSCCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtIFSCCode, ((int)(resources.GetObject("txtIFSCCode.IconPadding"))));
            this.txtIFSCCode.isAllowNegative = false;
            this.txtIFSCCode.isAllowSpecialChar = true;
            this.txtIFSCCode.isNumbersOnly = false;
            this.txtIFSCCode.isNumeric = false;
            this.txtIFSCCode.isTouchable = false;
            this.txtIFSCCode.Name = "txtIFSCCode";
            this.txtIFSCCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblIFSCCode
            // 
            resources.ApplyResources(this.lblIFSCCode, "lblIFSCCode");
            this.errProvider.SetError(this.lblIFSCCode, resources.GetString("lblIFSCCode.Error"));
            this.errProvider.SetIconAlignment(this.lblIFSCCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblIFSCCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblIFSCCode, ((int)(resources.GetObject("lblIFSCCode.IconPadding"))));
            this.lblIFSCCode.Name = "lblIFSCCode";
            this.lblIFSCCode.RequiredField = false;
            // 
            // gvDeductions
            // 
            resources.ApplyResources(this.gvDeductions, "gvDeductions");
            this.gvDeductions.AllowUserToOrderColumns = true;
            dataGridViewCellStyle21.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle21.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gvDeductions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle21;
            this.gvDeductions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle22.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle22.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle22.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle22.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle22.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle22.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvDeductions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle22;
            this.gvDeductions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gvDeductions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColComponentDed,
            this.col_ValueDed});
            this.gvDeductions.EnableHeadersVisualStyles = false;
            this.gvDeductions.EnterKeyNavigation = false;
            this.errProvider.SetError(this.gvDeductions, resources.GetString("gvDeductions.Error"));
            this.errProvider.SetIconAlignment(this.gvDeductions, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("gvDeductions.IconAlignment"))));
            this.errProvider.SetIconPadding(this.gvDeductions, ((int)(resources.GetObject("gvDeductions.IconPadding"))));
            this.gvDeductions.LastKey = System.Windows.Forms.Keys.None;
            this.gvDeductions.Name = "gvDeductions";
            this.gvDeductions.ReadOnly = true;
            this.gvDeductions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // ColComponentDed
            // 
            this.ColComponentDed.DataPropertyName = "ComponentName";
            resources.ApplyResources(this.ColComponentDed, "ColComponentDed");
            this.ColComponentDed.Name = "ColComponentDed";
            this.ColComponentDed.ReadOnly = true;
            this.ColComponentDed.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_ValueDed
            // 
            this.col_ValueDed.DataPropertyName = "ComponentValue";
            dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_ValueDed.DefaultCellStyle = dataGridViewCellStyle23;
            this.col_ValueDed.FillWeight = 50F;
            resources.ApplyResources(this.col_ValueDed, "col_ValueDed");
            this.col_ValueDed.Name = "col_ValueDed";
            this.col_ValueDed.ReadOnly = true;
            // 
            // gvEarnings
            // 
            resources.ApplyResources(this.gvEarnings, "gvEarnings");
            this.gvEarnings.AllowUserToOrderColumns = true;
            dataGridViewCellStyle24.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle24.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gvEarnings.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle24;
            this.gvEarnings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle25.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle25.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle25.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle25.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle25.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle25.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvEarnings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle25;
            this.gvEarnings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gvEarnings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColComponentEr,
            this.col_ValueErn});
            this.gvEarnings.EnableHeadersVisualStyles = false;
            this.gvEarnings.EnterKeyNavigation = false;
            this.errProvider.SetError(this.gvEarnings, resources.GetString("gvEarnings.Error"));
            this.errProvider.SetIconAlignment(this.gvEarnings, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("gvEarnings.IconAlignment"))));
            this.errProvider.SetIconPadding(this.gvEarnings, ((int)(resources.GetObject("gvEarnings.IconPadding"))));
            this.gvEarnings.LastKey = System.Windows.Forms.Keys.None;
            this.gvEarnings.Name = "gvEarnings";
            this.gvEarnings.ReadOnly = true;
            this.gvEarnings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // ColComponentEr
            // 
            this.ColComponentEr.DataPropertyName = "ComponentName";
            resources.ApplyResources(this.ColComponentEr, "ColComponentEr");
            this.ColComponentEr.Name = "ColComponentEr";
            this.ColComponentEr.ReadOnly = true;
            this.ColComponentEr.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_ValueErn
            // 
            this.col_ValueErn.DataPropertyName = "ComponentValue";
            dataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_ValueErn.DefaultCellStyle = dataGridViewCellStyle26;
            this.col_ValueErn.FillWeight = 50F;
            resources.ApplyResources(this.col_ValueErn, "col_ValueErn");
            this.col_ValueErn.Name = "col_ValueErn";
            this.col_ValueErn.ReadOnly = true;
            // 
            // btnSeperator1
            // 
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator1, resources.GetString("btnSeperator1.Error"));
            this.btnSeperator1.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator1, ((int)(resources.GetObject("btnSeperator1.IconPadding"))));
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // lblCompSalaryEmployee
            // 
            resources.ApplyResources(this.lblCompSalaryEmployee, "lblCompSalaryEmployee");
            this.errProvider.SetError(this.lblCompSalaryEmployee, resources.GetString("lblCompSalaryEmployee.Error"));
            this.errProvider.SetIconAlignment(this.lblCompSalaryEmployee, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCompSalaryEmployee.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCompSalaryEmployee, ((int)(resources.GetObject("lblCompSalaryEmployee.IconPadding"))));
            this.lblCompSalaryEmployee.Name = "lblCompSalaryEmployee";
            this.lblCompSalaryEmployee.RequiredField = false;
            // 
            // txtBankAccountNo
            // 
            resources.ApplyResources(this.txtBankAccountNo, "txtBankAccountNo");
            this.txtBankAccountNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtBankAccountNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtBankAccountNo, resources.GetString("txtBankAccountNo.Error"));
            this.txtBankAccountNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtBankAccountNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtBankAccountNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtBankAccountNo, ((int)(resources.GetObject("txtBankAccountNo.IconPadding"))));
            this.txtBankAccountNo.isAllowNegative = false;
            this.txtBankAccountNo.isAllowSpecialChar = true;
            this.txtBankAccountNo.isNumbersOnly = false;
            this.txtBankAccountNo.isNumeric = false;
            this.txtBankAccountNo.isTouchable = false;
            this.txtBankAccountNo.Name = "txtBankAccountNo";
            this.txtBankAccountNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBankAcountNo
            // 
            resources.ApplyResources(this.lblBankAcountNo, "lblBankAcountNo");
            this.errProvider.SetError(this.lblBankAcountNo, resources.GetString("lblBankAcountNo.Error"));
            this.errProvider.SetIconAlignment(this.lblBankAcountNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBankAcountNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBankAcountNo, ((int)(resources.GetObject("lblBankAcountNo.IconPadding"))));
            this.lblBankAcountNo.Name = "lblBankAcountNo";
            this.lblBankAcountNo.RequiredField = false;
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.lblStatus, resources.GetString("lblStatus.Error"));
            this.lblStatus.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblStatus, ((int)(resources.GetObject("lblStatus.IconPadding"))));
            this.lblStatus.Name = "lblStatus";
            // 
            // lblGrandTotal
            // 
            resources.ApplyResources(this.lblGrandTotal, "lblGrandTotal");
            this.lblGrandTotal.BackColor = System.Drawing.SystemColors.Window;
            this.lblGrandTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.lblGrandTotal, resources.GetString("lblGrandTotal.Error"));
            this.lblGrandTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.lblGrandTotal.Format = "N2";
            this.errProvider.SetIconAlignment(this.lblGrandTotal, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGrandTotal.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblGrandTotal, ((int)(resources.GetObject("lblGrandTotal.IconPadding"))));
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.RequiredField = false;
            this.lblGrandTotal.UseCompatibleTextRendering = true;
            this.lblGrandTotal.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atlblTot
            // 
            resources.ApplyResources(this.atlblTot, "atlblTot");
            this.atlblTot.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.atlblTot, resources.GetString("atlblTot.Error"));
            this.errProvider.SetIconAlignment(this.atlblTot, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atlblTot.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atlblTot, ((int)(resources.GetObject("atlblTot.IconPadding"))));
            this.atlblTot.Name = "atlblTot";
            this.atlblTot.RequiredField = false;
            // 
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.BackColor = System.Drawing.Color.Transparent;
            this.txtVoucherNo.DataSource = null;
            this.errProvider.SetError(this.txtVoucherNo, resources.GetString("txtVoucherNo.Error"));
            this.errProvider.SetIconAlignment(this.txtVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtVoucherNo, ((int)(resources.GetObject("txtVoucherNo.IconPadding"))));
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.SelectedIndex = -1;
            this.txtVoucherNo.SelectedItem = null;
            this.txtVoucherNo.TabStop = false;
            // 
            // col_id
            // 
            this.col_id.DataPropertyName = "id";
            resources.ApplyResources(this.col_id, "col_id");
            this.col_id.Name = "col_id";
            // 
            // col_ProcEmpDtlID
            // 
            this.col_ProcEmpDtlID.DataPropertyName = "FK_SalaryProcessingEmployeeDTLID";
            resources.ApplyResources(this.col_ProcEmpDtlID, "col_ProcEmpDtlID");
            this.col_ProcEmpDtlID.Name = "col_ProcEmpDtlID";
            // 
            // col_EmployeeID
            // 
            this.col_EmployeeID.DataPropertyName = "FK_EmployeeID";
            resources.ApplyResources(this.col_EmployeeID, "col_EmployeeID");
            this.col_EmployeeID.Name = "col_EmployeeID";
            // 
            // col_Employee
            // 
            this.col_Employee.DataPropertyName = "EmployeeName";
            resources.ApplyResources(this.col_Employee, "col_Employee");
            this.col_Employee.Name = "col_Employee";
            this.col_Employee.ReadOnly = true;
            // 
            // col_TotalEarnig
            // 
            this.col_TotalEarnig.DataPropertyName = "TotalEarning";
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_TotalEarnig.DefaultCellStyle = dataGridViewCellStyle16;
            resources.ApplyResources(this.col_TotalEarnig, "col_TotalEarnig");
            this.col_TotalEarnig.Name = "col_TotalEarnig";
            this.col_TotalEarnig.ReadOnly = true;
            // 
            // col_TotalDeduction
            // 
            this.col_TotalDeduction.DataPropertyName = "TotalDeduction";
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_TotalDeduction.DefaultCellStyle = dataGridViewCellStyle17;
            resources.ApplyResources(this.col_TotalDeduction, "col_TotalDeduction");
            this.col_TotalDeduction.Name = "col_TotalDeduction";
            this.col_TotalDeduction.ReadOnly = true;
            // 
            // col_NetAmount
            // 
            this.col_NetAmount.DataPropertyName = "NetAmount";
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_NetAmount.DefaultCellStyle = dataGridViewCellStyle18;
            resources.ApplyResources(this.col_NetAmount, "col_NetAmount");
            this.col_NetAmount.Name = "col_NetAmount";
            this.col_NetAmount.ReadOnly = true;
            // 
            // col_Payment
            // 
            this.col_Payment.DataPropertyName = "PaymentAmount";
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Payment.DefaultCellStyle = dataGridViewCellStyle19;
            resources.ApplyResources(this.col_Payment, "col_Payment");
            this.col_Payment.Name = "col_Payment";
            this.col_Payment.ReadOnly = true;
            // 
            // SalaryPaymentView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCommon);
            this.Name = "SalaryPaymentView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.SalaryPaymentView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.SalaryPaymentView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.SalaryPaymentView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.SalaryPaymentView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.SalaryPaymentView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.SalaryPaymentView_atDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.SalaryPaymentView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.SalaryPaymentView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.SalaryPaymentView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.SalaryPaymentView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlCommon, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployeeDTL)).EndInit();
            this.pnlCommon.ResumeLayout(false);
            this.pnlCommon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvDeductions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvEarnings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindEmployeeDTL)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private atACCFramework.UserControls.atDateTimePicker dtPaymentDate;
        private atACCFramework.UserControls.atLabel lblPaymentDate;
        private atACCFramework.UserControls.atLabel lblEmpHr;
        private atACCFramework.UserControls.atLabel lblSalaryPeriod;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atLabel lblBankCashAccount;
        private atACCFramework.UserControls.ComboBoxExt cmbBankCashAccount;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployee;
        private atACCFramework.UserControls.atLabel lblMode;
        private atACCFramework.UserControls.ComboBoxExt cmbMode;
        private atACCFramework.UserControls.atButton btnSelect;
        public atACCFramework.UserControls.atGridView dgvEmployeeDTL;
        private atACCFramework.UserControls.atPanel pnlCommon;
        private System.Windows.Forms.BindingSource bindEmployeeDTL;
        private atACCFramework.UserControls.atNumericLabel lblGrandTotal;
        private atACCFramework.UserControls.atLabel atlblTot;
        private atACCFramework.UserControls.TextBoxExt txtBankAccountNo;
        private atACCFramework.UserControls.atLabel lblBankAcountNo;
        public atACCFramework.UserControls.atGridView gvDeductions;
        public atACCFramework.UserControls.atGridView gvEarnings;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atLabel lblCompSalaryEmployee;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColComponentDed;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ValueDed;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColComponentEr;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ValueErn;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private System.Windows.Forms.Label lblStatus;
        private atACCFramework.UserControls.TextBoxExt txtIFSCCode;
        private atACCFramework.UserControls.atLabel lblIFSCCode;
        private atACCFramework.UserControls.TextBoxExt txtProcessVoucherNo;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtHR;
        private atACCFramework.UserControls.TextBoxExt txtPeriod;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ProcEmpDtlID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_EmployeeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Employee;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_TotalEarnig;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_TotalDeduction;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_NetAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Payment;
    }
}