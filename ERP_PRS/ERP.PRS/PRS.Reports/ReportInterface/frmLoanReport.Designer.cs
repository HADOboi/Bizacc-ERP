namespace atACC.Payroll
{
    partial class frmLoanReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLoanReport));
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBy = new atACCFramework.UserControls.atPanel();
            this.rbtVoucherNo = new atACCFramework.UserControls.atRadioButton();
            this.rbtOfficialDetials = new atACCFramework.UserControls.atRadioButton();
            this.rbtEmployee = new atACCFramework.UserControls.atRadioButton();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.FlowLayoutPanel();
            this.grpEmployee = new atACCFramework.UserControls.atGroupBox();
            this.lblEmployeeName = new System.Windows.Forms.Label();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.grpOfficialDetails = new atACCFramework.UserControls.atGroupBox();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.lblWorkShift = new atACCFramework.UserControls.atLabel();
            this.cmbWorkShift = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSalaryFrequency = new atACCFramework.UserControls.atLabel();
            this.lblAppointedAs = new atACCFramework.UserControls.atLabel();
            this.cmbSalaryFreequency = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbAppointedAs = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbCategory = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblDesignation = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.lblEmployeeType = new System.Windows.Forms.Label();
            this.cmbDesignation = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbDepartment = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserRole = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbEmployeeType = new atACCFramework.UserControls.ComboBoxExt();
            this.grpVoucherNo = new atACCFramework.UserControls.atGroupBox();
            this.lblVoucherNo = new System.Windows.Forms.Label();
            this.txtVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBy.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpEmployee.SuspendLayout();
            this.grpOfficialDetails.SuspendLayout();
            this.grpVoucherNo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            this.errProvider.SetIconAlignment(this.pnlBottom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlBottom.IconAlignment"))));
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHeading);
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBy);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchBy
            // 
            this.pnlSearchBy.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBy.Controls.Add(this.rbtVoucherNo);
            this.pnlSearchBy.Controls.Add(this.rbtOfficialDetials);
            this.pnlSearchBy.Controls.Add(this.rbtEmployee);
            this.pnlSearchBy.Controls.Add(this.atLabel1);
            this.pnlSearchBy.Controls.Add(this.btnSeperator2);
            this.pnlSearchBy.Controls.Add(this.btnSeperator1);
            resources.ApplyResources(this.pnlSearchBy, "pnlSearchBy");
            this.errProvider.SetIconAlignment(this.pnlSearchBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBy.IconAlignment"))));
            this.pnlSearchBy.Name = "pnlSearchBy";
            // 
            // rbtVoucherNo
            // 
            resources.ApplyResources(this.rbtVoucherNo, "rbtVoucherNo");
            this.errProvider.SetIconAlignment(this.rbtVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtVoucherNo.IconAlignment"))));
            this.rbtVoucherNo.Name = "rbtVoucherNo";
            this.rbtVoucherNo.UseVisualStyleBackColor = true;
            this.rbtVoucherNo.CheckedChanged += new System.EventHandler(this.rbtVoucherNo_CheckedChanged);
            // 
            // rbtOfficialDetials
            // 
            resources.ApplyResources(this.rbtOfficialDetials, "rbtOfficialDetials");
            this.errProvider.SetIconAlignment(this.rbtOfficialDetials, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtOfficialDetials.IconAlignment"))));
            this.rbtOfficialDetials.Name = "rbtOfficialDetials";
            this.rbtOfficialDetials.UseVisualStyleBackColor = true;
            this.rbtOfficialDetials.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // rbtEmployee
            // 
            resources.ApplyResources(this.rbtEmployee, "rbtEmployee");
            this.rbtEmployee.Checked = true;
            this.errProvider.SetIconAlignment(this.rbtEmployee, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtEmployee.IconAlignment"))));
            this.rbtEmployee.Name = "rbtEmployee";
            this.rbtEmployee.TabStop = true;
            this.rbtEmployee.UseVisualStyleBackColor = true;
            this.rbtEmployee.CheckedChanged += new System.EventHandler(this.rbtEmployee_CheckedChanged);
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errProvider.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.errProvider.SetIconAlignment(this.btnSeperator2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator2.IconAlignment"))));
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // btnSeperator1
            // 
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.errProvider.SetIconAlignment(this.btnSeperator1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator1.IconAlignment"))));
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator0, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator0.IconAlignment"))));
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Controls.Add(this.grpEmployee);
            this.pnlMain.Controls.Add(this.grpOfficialDetails);
            this.pnlMain.Controls.Add(this.grpVoucherNo);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpEmployee
            // 
            this.grpEmployee.BackColor = System.Drawing.Color.Transparent;
            this.grpEmployee.Controls.Add(this.lblEmployeeName);
            this.grpEmployee.Controls.Add(this.txtName);
            this.errProvider.SetIconAlignment(this.grpEmployee, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpEmployee.IconAlignment"))));
            resources.ApplyResources(this.grpEmployee, "grpEmployee");
            this.grpEmployee.Name = "grpEmployee";
            this.grpEmployee.TabStop = false;
            // 
            // lblEmployeeName
            // 
            resources.ApplyResources(this.lblEmployeeName, "lblEmployeeName");
            this.errProvider.SetIconAlignment(this.lblEmployeeName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmployeeName.IconAlignment"))));
            this.lblEmployeeName.Name = "lblEmployeeName";
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Format = null;
            this.errProvider.SetIconAlignment(this.txtName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtName.IconAlignment"))));
            this.txtName.isAllowNegative = false;
            this.txtName.isAllowSpecialChar = false;
            this.txtName.isNumbersOnly = false;
            this.txtName.isNumeric = false;
            this.txtName.isTouchable = false;
            this.txtName.Name = "txtName";
            this.txtName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtName_KeyPress);
            // 
            // grpOfficialDetails
            // 
            this.grpOfficialDetails.BackColor = System.Drawing.Color.Transparent;
            this.grpOfficialDetails.Controls.Add(this.lblBranch);
            this.grpOfficialDetails.Controls.Add(this.cmbBranch);
            this.grpOfficialDetails.Controls.Add(this.lblWorkShift);
            this.grpOfficialDetails.Controls.Add(this.cmbWorkShift);
            this.grpOfficialDetails.Controls.Add(this.lblSalaryFrequency);
            this.grpOfficialDetails.Controls.Add(this.lblAppointedAs);
            this.grpOfficialDetails.Controls.Add(this.cmbSalaryFreequency);
            this.grpOfficialDetails.Controls.Add(this.cmbAppointedAs);
            this.grpOfficialDetails.Controls.Add(this.cmbCategory);
            this.grpOfficialDetails.Controls.Add(this.lblCategory);
            this.grpOfficialDetails.Controls.Add(this.lblDesignation);
            this.grpOfficialDetails.Controls.Add(this.lblDepartment);
            this.grpOfficialDetails.Controls.Add(this.lblUserRole);
            this.grpOfficialDetails.Controls.Add(this.lblEmployeeType);
            this.grpOfficialDetails.Controls.Add(this.cmbDesignation);
            this.grpOfficialDetails.Controls.Add(this.cmbDepartment);
            this.grpOfficialDetails.Controls.Add(this.cmbUserRole);
            this.grpOfficialDetails.Controls.Add(this.cmbEmployeeType);
            this.errProvider.SetIconAlignment(this.grpOfficialDetails, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpOfficialDetails.IconAlignment"))));
            resources.ApplyResources(this.grpOfficialDetails, "grpOfficialDetails");
            this.grpOfficialDetails.Name = "grpOfficialDetails";
            this.grpOfficialDetails.TabStop = false;
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.errProvider.SetIconAlignment(this.lblBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBranch.IconAlignment"))));
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
            // 
            // cmbBranch
            // 
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBranch.IconAlignment"))));
            this.cmbBranch.Name = "cmbBranch";
            // 
            // lblWorkShift
            // 
            resources.ApplyResources(this.lblWorkShift, "lblWorkShift");
            this.errProvider.SetIconAlignment(this.lblWorkShift, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblWorkShift.IconAlignment"))));
            this.lblWorkShift.Name = "lblWorkShift";
            this.lblWorkShift.RequiredField = false;
            // 
            // cmbWorkShift
            // 
            this.cmbWorkShift.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbWorkShift.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbWorkShift.DropDownHeight = 300;
            this.cmbWorkShift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbWorkShift, "cmbWorkShift");
            this.cmbWorkShift.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbWorkShift, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbWorkShift.IconAlignment"))));
            this.cmbWorkShift.Name = "cmbWorkShift";
            // 
            // lblSalaryFrequency
            // 
            resources.ApplyResources(this.lblSalaryFrequency, "lblSalaryFrequency");
            this.errProvider.SetIconAlignment(this.lblSalaryFrequency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSalaryFrequency.IconAlignment"))));
            this.lblSalaryFrequency.Name = "lblSalaryFrequency";
            this.lblSalaryFrequency.RequiredField = false;
            // 
            // lblAppointedAs
            // 
            resources.ApplyResources(this.lblAppointedAs, "lblAppointedAs");
            this.errProvider.SetIconAlignment(this.lblAppointedAs, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAppointedAs.IconAlignment"))));
            this.lblAppointedAs.Name = "lblAppointedAs";
            this.lblAppointedAs.RequiredField = false;
            // 
            // cmbSalaryFreequency
            // 
            this.cmbSalaryFreequency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalaryFreequency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalaryFreequency.DropDownHeight = 300;
            this.cmbSalaryFreequency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbSalaryFreequency, "cmbSalaryFreequency");
            this.cmbSalaryFreequency.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbSalaryFreequency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbSalaryFreequency.IconAlignment"))));
            this.cmbSalaryFreequency.Name = "cmbSalaryFreequency";
            // 
            // cmbAppointedAs
            // 
            this.cmbAppointedAs.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAppointedAs.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAppointedAs.DropDownHeight = 300;
            this.cmbAppointedAs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbAppointedAs, "cmbAppointedAs");
            this.cmbAppointedAs.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAppointedAs, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAppointedAs.IconAlignment"))));
            this.cmbAppointedAs.Name = "cmbAppointedAs";
            // 
            // cmbCategory
            // 
            this.cmbCategory.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCategory.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCategory.DropDownHeight = 300;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbCategory, "cmbCategory");
            this.cmbCategory.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbCategory, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbCategory.IconAlignment"))));
            this.cmbCategory.Name = "cmbCategory";
            // 
            // lblCategory
            // 
            resources.ApplyResources(this.lblCategory, "lblCategory");
            this.errProvider.SetIconAlignment(this.lblCategory, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCategory.IconAlignment"))));
            this.lblCategory.Name = "lblCategory";
            // 
            // lblDesignation
            // 
            resources.ApplyResources(this.lblDesignation, "lblDesignation");
            this.errProvider.SetIconAlignment(this.lblDesignation, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDesignation.IconAlignment"))));
            this.lblDesignation.Name = "lblDesignation";
            // 
            // lblDepartment
            // 
            resources.ApplyResources(this.lblDepartment, "lblDepartment");
            this.errProvider.SetIconAlignment(this.lblDepartment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDepartment.IconAlignment"))));
            this.lblDepartment.Name = "lblDepartment";
            // 
            // lblUserRole
            // 
            resources.ApplyResources(this.lblUserRole, "lblUserRole");
            this.errProvider.SetIconAlignment(this.lblUserRole, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserRole.IconAlignment"))));
            this.lblUserRole.Name = "lblUserRole";
            // 
            // lblEmployeeType
            // 
            resources.ApplyResources(this.lblEmployeeType, "lblEmployeeType");
            this.errProvider.SetIconAlignment(this.lblEmployeeType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmployeeType.IconAlignment"))));
            this.lblEmployeeType.Name = "lblEmployeeType";
            // 
            // cmbDesignation
            // 
            this.cmbDesignation.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDesignation.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDesignation.DropDownHeight = 300;
            this.cmbDesignation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbDesignation, "cmbDesignation");
            this.cmbDesignation.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbDesignation, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbDesignation.IconAlignment"))));
            this.cmbDesignation.Name = "cmbDesignation";
            // 
            // cmbDepartment
            // 
            this.cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDepartment.DropDownHeight = 300;
            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbDepartment, "cmbDepartment");
            this.cmbDepartment.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbDepartment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbDepartment.IconAlignment"))));
            this.cmbDepartment.Name = "cmbDepartment";
            // 
            // cmbUserRole
            // 
            this.cmbUserRole.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserRole.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserRole.DropDownHeight = 300;
            this.cmbUserRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbUserRole, "cmbUserRole");
            this.cmbUserRole.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbUserRole, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbUserRole.IconAlignment"))));
            this.cmbUserRole.Name = "cmbUserRole";
            // 
            // cmbEmployeeType
            // 
            this.cmbEmployeeType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmployeeType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmployeeType.DropDownHeight = 300;
            this.cmbEmployeeType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbEmployeeType, "cmbEmployeeType");
            this.cmbEmployeeType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbEmployeeType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbEmployeeType.IconAlignment"))));
            this.cmbEmployeeType.Name = "cmbEmployeeType";
            // 
            // grpVoucherNo
            // 
            this.grpVoucherNo.BackColor = System.Drawing.Color.Transparent;
            this.grpVoucherNo.Controls.Add(this.lblVoucherNo);
            this.grpVoucherNo.Controls.Add(this.txtVoucherNo);
            this.errProvider.SetIconAlignment(this.grpVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpVoucherNo.IconAlignment"))));
            resources.ApplyResources(this.grpVoucherNo, "grpVoucherNo");
            this.grpVoucherNo.Name = "grpVoucherNo";
            this.grpVoucherNo.TabStop = false;
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.errProvider.SetIconAlignment(this.lblVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherNo.IconAlignment"))));
            this.lblVoucherNo.Name = "lblVoucherNo";
            // 
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVoucherNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtVoucherNo.IconAlignment"))));
            this.txtVoucherNo.isAllowNegative = false;
            this.txtVoucherNo.isAllowSpecialChar = false;
            this.txtVoucherNo.isNumbersOnly = false;
            this.txtVoucherNo.isNumeric = false;
            this.txtVoucherNo.isTouchable = false;
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // ucrDatePicker
            // 
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 428);
            this.errProvider.SetIconAlignment(this.ucrDatePicker, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ucrDatePicker.IconAlignment"))));
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 430);
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errProvider.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // frmLoanReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmLoanReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmLoanReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmLoanReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmLoanReport_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmLoanReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmLoanReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchBy.ResumeLayout(false);
            this.pnlSearchBy.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpEmployee.ResumeLayout(false);
            this.grpEmployee.PerformLayout();
            this.grpOfficialDetails.ResumeLayout(false);
            this.grpOfficialDetails.PerformLayout();
            this.grpVoucherNo.ResumeLayout(false);
            this.grpVoucherNo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBy;
        private atACCFramework.UserControls.atRadioButton rbtOfficialDetials;
        private atACCFramework.UserControls.atRadioButton rbtEmployee;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.FlowLayoutPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpEmployee;
        private System.Windows.Forms.Label lblEmployeeName;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.atGroupBox grpOfficialDetails;
        private System.Windows.Forms.Label lblEmployeeType;
        private atACCFramework.UserControls.ComboBoxExt cmbDesignation;
        private atACCFramework.UserControls.ComboBoxExt cmbDepartment;
        private atACCFramework.UserControls.ComboBoxExt cmbUserRole;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployeeType;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Label lblDesignation;
        private atACCFramework.UserControls.ComboBoxExt cmbCategory;
        private System.Windows.Forms.Label lblCategory;
        private atACCFramework.UserControls.ComboBoxExt cmbSalaryFreequency;
        private atACCFramework.UserControls.ComboBoxExt cmbAppointedAs;
        private atACCFramework.UserControls.atLabel lblAppointedAs;
        private atACCFramework.UserControls.ComboBoxExt cmbWorkShift;
        private atACCFramework.UserControls.atLabel lblSalaryFrequency;
        private atACCFramework.UserControls.atLabel lblWorkShift;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atGroupBox grpVoucherNo;
        private System.Windows.Forms.Label lblVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNo;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atRadioButton rbtVoucherNo;
    }
}