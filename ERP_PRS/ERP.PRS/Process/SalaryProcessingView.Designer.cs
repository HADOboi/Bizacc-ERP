namespace atACC.Payroll
{
    partial class SalaryProcessingView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalaryProcessingView));
            this.cmbSalaryPeriod = new atACCFramework.UserControls.ComboBoxExt();
            this.dtProcessingDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblProcessingDate = new atACCFramework.UserControls.atLabel();
            this.cmbPM = new atACCFramework.UserControls.ComboBoxExt();
            this.lblEmpHr = new atACCFramework.UserControls.atLabel();
            this.lblSalaryPeriod = new atACCFramework.UserControls.atLabel();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.lblDepartment = new atACCFramework.UserControls.atLabel();
            this.cmbDepartment = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDesignation = new atACCFramework.UserControls.atLabel();
            this.cmbDesignation = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCategory = new atACCFramework.UserControls.atLabel();
            this.cmbCategory = new atACCFramework.UserControls.ComboBoxExt();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.lblEmployeeType = new atACCFramework.UserControls.atLabel();
            this.cmbEmployeeType = new atACCFramework.UserControls.ComboBoxExt();
            this.btnAdd = new atACCFramework.UserControls.atButton();
            this.dgvEmployeeDTL = new atACCFramework.UserControls.atGridView();
            this.col_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Employee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_EmployeeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TotalEarning = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_TotalDeduction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_NetAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlCommon = new atACCFramework.UserControls.atPanel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.btnNewPeriod = new atACCFramework.UserControls.atButton();
            this.gvDeductions = new atACCFramework.UserControls.atGridView();
            this.ColComponentDed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ValueDed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gvEarnings = new atACCFramework.UserControls.atGridView();
            this.ColComponentEr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ValueErn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.lblCompSalaryEmployee = new atACCFramework.UserControls.atLabel();
            this.txtTotalAmount = new atACCFramework.UserControls.TextBoxExt();
            this.lblTotalAmount = new atACCFramework.UserControls.atLabel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.bindEmployeeDTL = new System.Windows.Forms.BindingSource(this.components);
            this.lblGrandTotal = new atACCFramework.UserControls.atNumericLabel();
            this.atlblTot = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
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
            // panel1
            // 
            this.panel1.Controls.Add(this.lblGrandTotal);
            this.panel1.Controls.Add(this.lblStatus);
            this.panel1.Controls.Add(this.atlblTot);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.SetChildIndex(this.atlblTot, 0);
            this.panel1.Controls.SetChildIndex(this.lblStatus, 0);
            this.panel1.Controls.SetChildIndex(this.lblGrandTotal, 0);
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblProcessingDate);
            this.pnlHeader2.Controls.Add(this.dtProcessingDate);
            // 
            // cmbSalaryPeriod
            // 
            this.cmbSalaryPeriod.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalaryPeriod.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalaryPeriod.DropDownHeight = 300;
            this.cmbSalaryPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbSalaryPeriod, "cmbSalaryPeriod");
            this.cmbSalaryPeriod.FormattingEnabled = true;
            this.cmbSalaryPeriod.Name = "cmbSalaryPeriod";
            // 
            // dtProcessingDate
            // 
            this.dtProcessingDate.BackColor = System.Drawing.Color.Transparent;
            this.dtProcessingDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtProcessingDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtProcessingDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtProcessingDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtProcessingDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtProcessingDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtProcessingDate.Checked = true;
            resources.ApplyResources(this.dtProcessingDate, "dtProcessingDate");
            this.dtProcessingDate.DisableCheckingFinancialPeriod = false;
            this.dtProcessingDate.DisbaleDateTimeFormat = true;
            this.dtProcessingDate.DisbaleShortDateTimeFormat = false;
            this.dtProcessingDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtProcessingDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtProcessingDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtProcessingDate.Name = "dtProcessingDate";
            this.dtProcessingDate.Value = new System.DateTime(2019, 5, 18, 12, 49, 16, 211);
            // 
            // lblProcessingDate
            // 
            resources.ApplyResources(this.lblProcessingDate, "lblProcessingDate");
            this.lblProcessingDate.Editable = false;
            this.lblProcessingDate.Edited = false;
            this.lblProcessingDate.Name = "lblProcessingDate";
            this.lblProcessingDate.RequiredField = false;
            // 
            // cmbPM
            // 
            this.cmbPM.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPM.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPM.DropDownHeight = 300;
            this.cmbPM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbPM, "cmbPM");
            this.cmbPM.FormattingEnabled = true;
            this.cmbPM.Name = "cmbPM";
            // 
            // lblEmpHr
            // 
            resources.ApplyResources(this.lblEmpHr, "lblEmpHr");
            this.lblEmpHr.Editable = false;
            this.lblEmpHr.Edited = false;
            this.lblEmpHr.Name = "lblEmpHr";
            this.lblEmpHr.RequiredField = false;
            // 
            // lblSalaryPeriod
            // 
            resources.ApplyResources(this.lblSalaryPeriod, "lblSalaryPeriod");
            this.lblSalaryPeriod.Editable = false;
            this.lblSalaryPeriod.Edited = false;
            this.lblSalaryPeriod.Name = "lblSalaryPeriod";
            this.lblSalaryPeriod.RequiredField = false;
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.lblVoucherNo.Editable = false;
            this.lblVoucherNo.Edited = false;
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // lblDepartment
            // 
            resources.ApplyResources(this.lblDepartment, "lblDepartment");
            this.lblDepartment.Editable = false;
            this.lblDepartment.Edited = false;
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.RequiredField = false;
            // 
            // cmbDepartment
            // 
            this.cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDepartment.DropDownHeight = 300;
            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbDepartment, "cmbDepartment");
            this.cmbDepartment.FormattingEnabled = true;
            this.cmbDepartment.Name = "cmbDepartment";
            // 
            // lblDesignation
            // 
            resources.ApplyResources(this.lblDesignation, "lblDesignation");
            this.lblDesignation.Editable = false;
            this.lblDesignation.Edited = false;
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.RequiredField = false;
            // 
            // cmbDesignation
            // 
            this.cmbDesignation.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDesignation.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDesignation.DropDownHeight = 300;
            this.cmbDesignation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbDesignation, "cmbDesignation");
            this.cmbDesignation.FormattingEnabled = true;
            this.cmbDesignation.Name = "cmbDesignation";
            // 
            // lblCategory
            // 
            resources.ApplyResources(this.lblCategory, "lblCategory");
            this.lblCategory.Editable = false;
            this.lblCategory.Edited = false;
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.RequiredField = false;
            // 
            // cmbCategory
            // 
            this.cmbCategory.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCategory.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCategory.DropDownHeight = 300;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbCategory, "cmbCategory");
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Name = "cmbCategory";
            // 
            // lblEmployee
            // 
            resources.ApplyResources(this.lblEmployee, "lblEmployee");
            this.lblEmployee.Editable = false;
            this.lblEmployee.Edited = false;
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.RequiredField = false;
            // 
            // lblEmployeeType
            // 
            resources.ApplyResources(this.lblEmployeeType, "lblEmployeeType");
            this.lblEmployeeType.Editable = false;
            this.lblEmployeeType.Edited = false;
            this.lblEmployeeType.Name = "lblEmployeeType";
            this.lblEmployeeType.RequiredField = false;
            // 
            // cmbEmployeeType
            // 
            this.cmbEmployeeType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmployeeType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmployeeType.DropDownHeight = 300;
            this.cmbEmployeeType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbEmployeeType, "cmbEmployeeType");
            this.cmbEmployeeType.FormattingEnabled = true;
            this.cmbEmployeeType.Name = "cmbEmployeeType";
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAdd.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnAdd, "btnAdd");
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dgvEmployeeDTL
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvEmployeeDTL.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgvEmployeeDTL, "dgvEmployeeDTL");
            this.dgvEmployeeDTL.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvEmployeeDTL.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvEmployeeDTL.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvEmployeeDTL.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_id,
            this.col_Employee,
            this.col_EmployeeID,
            this.col_TotalEarning,
            this.col_TotalDeduction,
            this.col_NetAmount});
            this.dgvEmployeeDTL.EnableHeadersVisualStyles = false;
            this.dgvEmployeeDTL.EnterKeyNavigation = false;
            this.dgvEmployeeDTL.LastKey = System.Windows.Forms.Keys.None;
            this.dgvEmployeeDTL.Name = "dgvEmployeeDTL";
            this.dgvEmployeeDTL.ReadOnly = true;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvEmployeeDTL.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvEmployeeDTL.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvEmployeeDTL.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployeeDTL.sGridID = null;
            this.dgvEmployeeDTL.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmployeeDTL_CellEnter);
            this.dgvEmployeeDTL.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmployeeDTL_CellValueChanged);
            this.dgvEmployeeDTL.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgvEmployeeDTL_RowsRemoved);
            // 
            // col_id
            // 
            this.col_id.DataPropertyName = "id";
            resources.ApplyResources(this.col_id, "col_id");
            this.col_id.Name = "col_id";
            this.col_id.ReadOnly = true;
            // 
            // col_Employee
            // 
            this.col_Employee.DataPropertyName = "EmployeeName";
            resources.ApplyResources(this.col_Employee, "col_Employee");
            this.col_Employee.Name = "col_Employee";
            this.col_Employee.ReadOnly = true;
            // 
            // col_EmployeeID
            // 
            this.col_EmployeeID.DataPropertyName = "FK_EmployeeID";
            resources.ApplyResources(this.col_EmployeeID, "col_EmployeeID");
            this.col_EmployeeID.Name = "col_EmployeeID";
            this.col_EmployeeID.ReadOnly = true;
            // 
            // col_TotalEarning
            // 
            this.col_TotalEarning.DataPropertyName = "TotalEarning";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_TotalEarning.DefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.col_TotalEarning, "col_TotalEarning");
            this.col_TotalEarning.Name = "col_TotalEarning";
            this.col_TotalEarning.ReadOnly = true;
            // 
            // col_TotalDeduction
            // 
            this.col_TotalDeduction.DataPropertyName = "TotalDeduction";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_TotalDeduction.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.col_TotalDeduction, "col_TotalDeduction");
            this.col_TotalDeduction.Name = "col_TotalDeduction";
            this.col_TotalDeduction.ReadOnly = true;
            // 
            // col_NetAmount
            // 
            this.col_NetAmount.DataPropertyName = "NetPay";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_NetAmount.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.col_NetAmount, "col_NetAmount");
            this.col_NetAmount.Name = "col_NetAmount";
            this.col_NetAmount.ReadOnly = true;
            // 
            // pnlCommon
            // 
            this.pnlCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCommon.Controls.Add(this.txtName);
            this.pnlCommon.Controls.Add(this.btnNewPeriod);
            this.pnlCommon.Controls.Add(this.dgvEmployeeDTL);
            this.pnlCommon.Controls.Add(this.gvDeductions);
            this.pnlCommon.Controls.Add(this.gvEarnings);
            this.pnlCommon.Controls.Add(this.btnSeperator1);
            this.pnlCommon.Controls.Add(this.lblCompSalaryEmployee);
            this.pnlCommon.Controls.Add(this.txtTotalAmount);
            this.pnlCommon.Controls.Add(this.lblTotalAmount);
            this.pnlCommon.Controls.Add(this.cmbCategory);
            this.pnlCommon.Controls.Add(this.btnAdd);
            this.pnlCommon.Controls.Add(this.lblEmployeeType);
            this.pnlCommon.Controls.Add(this.cmbEmployeeType);
            this.pnlCommon.Controls.Add(this.cmbDepartment);
            this.pnlCommon.Controls.Add(this.lblDesignation);
            this.pnlCommon.Controls.Add(this.lblEmployee);
            this.pnlCommon.Controls.Add(this.cmbDesignation);
            this.pnlCommon.Controls.Add(this.lblDepartment);
            this.pnlCommon.Controls.Add(this.lblSalaryPeriod);
            this.pnlCommon.Controls.Add(this.lblCategory);
            this.pnlCommon.Controls.Add(this.cmbPM);
            this.pnlCommon.Controls.Add(this.cmbSalaryPeriod);
            this.pnlCommon.Controls.Add(this.lblEmpHr);
            resources.ApplyResources(this.pnlCommon, "pnlCommon");
            this.pnlCommon.Name = "pnlCommon";
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Format = null;
            this.txtName.isAllowNegative = false;
            this.txtName.isAllowSpecialChar = false;
            this.txtName.isNumbersOnly = false;
            this.txtName.isNumeric = false;
            this.txtName.isReverseSign = false;
            this.txtName.isTouchable = false;
            this.txtName.Name = "txtName";
            this.txtName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtName.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtName_KeyPress);
            // 
            // btnNewPeriod
            // 
            resources.ApplyResources(this.btnNewPeriod, "btnNewPeriod");
            this.btnNewPeriod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewPeriod.FlatAppearance.BorderSize = 0;
            this.btnNewPeriod.ForeColor = System.Drawing.Color.White;
            this.btnNewPeriod.Name = "btnNewPeriod";
            this.btnNewPeriod.TabStop = false;
            this.btnNewPeriod.Tag = "";
            this.btnNewPeriod.UseVisualStyleBackColor = false;
            this.btnNewPeriod.Click += new System.EventHandler(this.btnNewPeriod_Click);
            // 
            // gvDeductions
            // 
            this.gvDeductions.AllowUserToOrderColumns = true;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gvDeductions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.gvDeductions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvDeductions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            resources.ApplyResources(this.gvDeductions, "gvDeductions");
            this.gvDeductions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gvDeductions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColComponentDed,
            this.col_ValueDed});
            this.gvDeductions.EnableHeadersVisualStyles = false;
            this.gvDeductions.EnterKeyNavigation = false;
            this.gvDeductions.LastKey = System.Windows.Forms.Keys.None;
            this.gvDeductions.Name = "gvDeductions";
            this.gvDeductions.ReadOnly = true;
            this.gvDeductions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvDeductions.sGridID = null;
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
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_ValueDed.DefaultCellStyle = dataGridViewCellStyle9;
            this.col_ValueDed.FillWeight = 50F;
            resources.ApplyResources(this.col_ValueDed, "col_ValueDed");
            this.col_ValueDed.Name = "col_ValueDed";
            this.col_ValueDed.ReadOnly = true;
            // 
            // gvEarnings
            // 
            this.gvEarnings.AllowUserToOrderColumns = true;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gvEarnings.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            this.gvEarnings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvEarnings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            resources.ApplyResources(this.gvEarnings, "gvEarnings");
            this.gvEarnings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gvEarnings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColComponentEr,
            this.col_ValueErn});
            this.gvEarnings.EnableHeadersVisualStyles = false;
            this.gvEarnings.EnterKeyNavigation = false;
            this.gvEarnings.LastKey = System.Windows.Forms.Keys.None;
            this.gvEarnings.Name = "gvEarnings";
            this.gvEarnings.ReadOnly = true;
            this.gvEarnings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvEarnings.sGridID = null;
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
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_ValueErn.DefaultCellStyle = dataGridViewCellStyle12;
            this.col_ValueErn.FillWeight = 50F;
            resources.ApplyResources(this.col_ValueErn, "col_ValueErn");
            this.col_ValueErn.Name = "col_ValueErn";
            this.col_ValueErn.ReadOnly = true;
            // 
            // btnSeperator1
            // 
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // lblCompSalaryEmployee
            // 
            resources.ApplyResources(this.lblCompSalaryEmployee, "lblCompSalaryEmployee");
            this.lblCompSalaryEmployee.Editable = false;
            this.lblCompSalaryEmployee.Edited = false;
            this.lblCompSalaryEmployee.Name = "lblCompSalaryEmployee";
            this.lblCompSalaryEmployee.RequiredField = false;
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtTotalAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtTotalAmount, "txtTotalAmount");
            this.txtTotalAmount.Format = null;
            this.txtTotalAmount.isAllowNegative = false;
            this.txtTotalAmount.isAllowSpecialChar = true;
            this.txtTotalAmount.isNumbersOnly = false;
            this.txtTotalAmount.isNumeric = true;
            this.txtTotalAmount.isReverseSign = false;
            this.txtTotalAmount.isTouchable = false;
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtTotalAmount.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblTotalAmount
            // 
            resources.ApplyResources(this.lblTotalAmount, "lblTotalAmount");
            this.lblTotalAmount.Editable = false;
            this.lblTotalAmount.Edited = false;
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.RequiredField = false;
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.ForeColor = System.Drawing.Color.Crimson;
            this.lblStatus.Name = "lblStatus";
            // 
            // lblGrandTotal
            // 
            resources.ApplyResources(this.lblGrandTotal, "lblGrandTotal");
            this.lblGrandTotal.BackColor = System.Drawing.SystemColors.Window;
            this.lblGrandTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrandTotal.Editable = false;
            this.lblGrandTotal.Edited = false;
            this.lblGrandTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.lblGrandTotal.Format = "";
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
            this.atlblTot.Editable = false;
            this.atlblTot.Edited = false;
            this.atlblTot.Name = "atlblTot";
            this.atlblTot.RequiredField = false;
            // 
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.BackColor = System.Drawing.Color.Transparent;
            this.txtVoucherNo.DataSource = null;
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.SelectedIndex = -1;
            this.txtVoucherNo.SelectedItem = null;
            this.txtVoucherNo.TabStop = false;
            // 
            // SalaryProcessingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCommon);
            this.Name = "SalaryProcessingView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.SalaryProcessingView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.SalaryProcessingView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.SalaryProcessingView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.SalaryProcessingView_atNewClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.SalaryProcessingView_atDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.SalaryProcessingView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.SalaryProcessingView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.SalaryProcessingView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.SalaryProcessingView_atBeforeSearch);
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
        private atACCFramework.UserControls.ComboBoxExt cmbSalaryPeriod;
        private atACCFramework.UserControls.atDateTimePicker dtProcessingDate;
        private atACCFramework.UserControls.atLabel lblProcessingDate;
        private atACCFramework.UserControls.ComboBoxExt cmbPM;
        private atACCFramework.UserControls.atLabel lblEmpHr;
        private atACCFramework.UserControls.atLabel lblSalaryPeriod;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atLabel lblDepartment;
        private atACCFramework.UserControls.ComboBoxExt cmbDepartment;
        private atACCFramework.UserControls.atLabel lblDesignation;
        private atACCFramework.UserControls.ComboBoxExt cmbDesignation;
        private atACCFramework.UserControls.atLabel lblCategory;
        private atACCFramework.UserControls.ComboBoxExt cmbCategory;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private atACCFramework.UserControls.atLabel lblEmployeeType;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployeeType;
        private atACCFramework.UserControls.atButton btnAdd;
        public atACCFramework.UserControls.atGridView dgvEmployeeDTL;
        private atACCFramework.UserControls.atPanel pnlCommon;
        private System.Windows.Forms.BindingSource bindEmployeeDTL;
        private atACCFramework.UserControls.atNumericLabel lblGrandTotal;
        private atACCFramework.UserControls.atLabel atlblTot;
        private atACCFramework.UserControls.TextBoxExt txtTotalAmount;
        private atACCFramework.UserControls.atLabel lblTotalAmount;
        public atACCFramework.UserControls.atGridView gvDeductions;
        public atACCFramework.UserControls.atGridView gvEarnings;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atLabel lblCompSalaryEmployee;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private System.Windows.Forms.Label lblStatus;
        private atACCFramework.UserControls.atButton btnNewPeriod;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Employee;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_EmployeeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_TotalEarning;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_TotalDeduction;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_NetAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColComponentDed;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ValueDed;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColComponentEr;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ValueErn;
    }
}