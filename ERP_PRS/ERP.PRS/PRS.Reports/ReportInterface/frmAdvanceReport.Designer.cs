namespace atACC.Payroll
{
    partial class frmAdvanceReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAdvanceReport));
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
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.errProvider.SetError(this.pnlBottom, resources.GetString("pnlBottom.Error"));
            this.errProvider.SetIconAlignment(this.pnlBottom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlBottom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlBottom, ((int)(resources.GetObject("pnlBottom.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.lblHeading);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBy);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchBy
            // 
            resources.ApplyResources(this.pnlSearchBy, "pnlSearchBy");
            this.pnlSearchBy.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBy.Controls.Add(this.rbtVoucherNo);
            this.pnlSearchBy.Controls.Add(this.rbtOfficialDetials);
            this.pnlSearchBy.Controls.Add(this.rbtEmployee);
            this.pnlSearchBy.Controls.Add(this.atLabel1);
            this.pnlSearchBy.Controls.Add(this.btnSeperator2);
            this.pnlSearchBy.Controls.Add(this.btnSeperator1);
            this.errProvider.SetError(this.pnlSearchBy, resources.GetString("pnlSearchBy.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBy, ((int)(resources.GetObject("pnlSearchBy.IconPadding"))));
            this.pnlSearchBy.Name = "pnlSearchBy";
            // 
            // rbtVoucherNo
            // 
            resources.ApplyResources(this.rbtVoucherNo, "rbtVoucherNo");
            this.errProvider.SetError(this.rbtVoucherNo, resources.GetString("rbtVoucherNo.Error"));
            this.errProvider.SetIconAlignment(this.rbtVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtVoucherNo, ((int)(resources.GetObject("rbtVoucherNo.IconPadding"))));
            this.rbtVoucherNo.Name = "rbtVoucherNo";
            this.rbtVoucherNo.UseVisualStyleBackColor = true;
            this.rbtVoucherNo.CheckedChanged += new System.EventHandler(this.rbtVoucherNo_CheckedChanged);
            // 
            // rbtOfficialDetials
            // 
            resources.ApplyResources(this.rbtOfficialDetials, "rbtOfficialDetials");
            this.errProvider.SetError(this.rbtOfficialDetials, resources.GetString("rbtOfficialDetials.Error"));
            this.errProvider.SetIconAlignment(this.rbtOfficialDetials, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtOfficialDetials.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtOfficialDetials, ((int)(resources.GetObject("rbtOfficialDetials.IconPadding"))));
            this.rbtOfficialDetials.Name = "rbtOfficialDetials";
            this.rbtOfficialDetials.UseVisualStyleBackColor = true;
            this.rbtOfficialDetials.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // rbtEmployee
            // 
            resources.ApplyResources(this.rbtEmployee, "rbtEmployee");
            this.rbtEmployee.Checked = true;
            this.errProvider.SetError(this.rbtEmployee, resources.GetString("rbtEmployee.Error"));
            this.errProvider.SetIconAlignment(this.rbtEmployee, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtEmployee.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtEmployee, ((int)(resources.GetObject("rbtEmployee.IconPadding"))));
            this.rbtEmployee.Name = "rbtEmployee";
            this.rbtEmployee.TabStop = true;
            this.rbtEmployee.UseVisualStyleBackColor = true;
            this.rbtEmployee.CheckedChanged += new System.EventHandler(this.rbtEmployee_CheckedChanged);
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
            // btnSeperator2
            // 
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator2, resources.GetString("btnSeperator2.Error"));
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator2, ((int)(resources.GetObject("btnSeperator2.IconPadding"))));
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // btnSeperator1
            // 
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator1, resources.GetString("btnSeperator1.Error"));
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator1, ((int)(resources.GetObject("btnSeperator1.IconPadding"))));
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator0, resources.GetString("btnSeperator0.Error"));
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator0, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator0.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator0, ((int)(resources.GetObject("btnSeperator0.IconPadding"))));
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
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpEmployee
            // 
            resources.ApplyResources(this.grpEmployee, "grpEmployee");
            this.grpEmployee.BackColor = System.Drawing.Color.Transparent;
            this.grpEmployee.Controls.Add(this.lblEmployeeName);
            this.grpEmployee.Controls.Add(this.txtName);
            this.errProvider.SetError(this.grpEmployee, resources.GetString("grpEmployee.Error"));
            this.errProvider.SetIconAlignment(this.grpEmployee, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpEmployee.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpEmployee, ((int)(resources.GetObject("grpEmployee.IconPadding"))));
            this.grpEmployee.Name = "grpEmployee";
            this.grpEmployee.TabStop = false;
            // 
            // lblEmployeeName
            // 
            resources.ApplyResources(this.lblEmployeeName, "lblEmployeeName");
            this.errProvider.SetError(this.lblEmployeeName, resources.GetString("lblEmployeeName.Error"));
            this.errProvider.SetIconAlignment(this.lblEmployeeName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmployeeName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmployeeName, ((int)(resources.GetObject("lblEmployeeName.IconPadding"))));
            this.lblEmployeeName.Name = "lblEmployeeName";
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtName, resources.GetString("txtName.Error"));
            this.txtName.Format = null;
            this.errProvider.SetIconAlignment(this.txtName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtName, ((int)(resources.GetObject("txtName.IconPadding"))));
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
            resources.ApplyResources(this.grpOfficialDetails, "grpOfficialDetails");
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
            this.errProvider.SetError(this.grpOfficialDetails, resources.GetString("grpOfficialDetails.Error"));
            this.errProvider.SetIconAlignment(this.grpOfficialDetails, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpOfficialDetails.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpOfficialDetails, ((int)(resources.GetObject("grpOfficialDetails.IconPadding"))));
            this.grpOfficialDetails.Name = "grpOfficialDetails";
            this.grpOfficialDetails.TabStop = false;
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.errProvider.SetError(this.lblBranch, resources.GetString("lblBranch.Error"));
            this.errProvider.SetIconAlignment(this.lblBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBranch, ((int)(resources.GetObject("lblBranch.IconPadding"))));
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
            // 
            // cmbBranch
            // 
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBranch, resources.GetString("cmbBranch.Error"));
            this.cmbBranch.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBranch, ((int)(resources.GetObject("cmbBranch.IconPadding"))));
            this.cmbBranch.Name = "cmbBranch";
            // 
            // lblWorkShift
            // 
            resources.ApplyResources(this.lblWorkShift, "lblWorkShift");
            this.errProvider.SetError(this.lblWorkShift, resources.GetString("lblWorkShift.Error"));
            this.errProvider.SetIconAlignment(this.lblWorkShift, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblWorkShift.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblWorkShift, ((int)(resources.GetObject("lblWorkShift.IconPadding"))));
            this.lblWorkShift.Name = "lblWorkShift";
            this.lblWorkShift.RequiredField = false;
            // 
            // cmbWorkShift
            // 
            resources.ApplyResources(this.cmbWorkShift, "cmbWorkShift");
            this.cmbWorkShift.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbWorkShift.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbWorkShift.DropDownHeight = 300;
            this.cmbWorkShift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbWorkShift, resources.GetString("cmbWorkShift.Error"));
            this.cmbWorkShift.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbWorkShift, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbWorkShift.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbWorkShift, ((int)(resources.GetObject("cmbWorkShift.IconPadding"))));
            this.cmbWorkShift.Name = "cmbWorkShift";
            // 
            // lblSalaryFrequency
            // 
            resources.ApplyResources(this.lblSalaryFrequency, "lblSalaryFrequency");
            this.errProvider.SetError(this.lblSalaryFrequency, resources.GetString("lblSalaryFrequency.Error"));
            this.errProvider.SetIconAlignment(this.lblSalaryFrequency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSalaryFrequency.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSalaryFrequency, ((int)(resources.GetObject("lblSalaryFrequency.IconPadding"))));
            this.lblSalaryFrequency.Name = "lblSalaryFrequency";
            this.lblSalaryFrequency.RequiredField = false;
            // 
            // lblAppointedAs
            // 
            resources.ApplyResources(this.lblAppointedAs, "lblAppointedAs");
            this.errProvider.SetError(this.lblAppointedAs, resources.GetString("lblAppointedAs.Error"));
            this.errProvider.SetIconAlignment(this.lblAppointedAs, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAppointedAs.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAppointedAs, ((int)(resources.GetObject("lblAppointedAs.IconPadding"))));
            this.lblAppointedAs.Name = "lblAppointedAs";
            this.lblAppointedAs.RequiredField = false;
            // 
            // cmbSalaryFreequency
            // 
            resources.ApplyResources(this.cmbSalaryFreequency, "cmbSalaryFreequency");
            this.cmbSalaryFreequency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalaryFreequency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalaryFreequency.DropDownHeight = 300;
            this.cmbSalaryFreequency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbSalaryFreequency, resources.GetString("cmbSalaryFreequency.Error"));
            this.cmbSalaryFreequency.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbSalaryFreequency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbSalaryFreequency.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbSalaryFreequency, ((int)(resources.GetObject("cmbSalaryFreequency.IconPadding"))));
            this.cmbSalaryFreequency.Name = "cmbSalaryFreequency";
            // 
            // cmbAppointedAs
            // 
            resources.ApplyResources(this.cmbAppointedAs, "cmbAppointedAs");
            this.cmbAppointedAs.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAppointedAs.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAppointedAs.DropDownHeight = 300;
            this.cmbAppointedAs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbAppointedAs, resources.GetString("cmbAppointedAs.Error"));
            this.cmbAppointedAs.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAppointedAs, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAppointedAs.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAppointedAs, ((int)(resources.GetObject("cmbAppointedAs.IconPadding"))));
            this.cmbAppointedAs.Name = "cmbAppointedAs";
            // 
            // cmbCategory
            // 
            resources.ApplyResources(this.cmbCategory, "cmbCategory");
            this.cmbCategory.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCategory.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCategory.DropDownHeight = 300;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbCategory, resources.GetString("cmbCategory.Error"));
            this.cmbCategory.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbCategory, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbCategory.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbCategory, ((int)(resources.GetObject("cmbCategory.IconPadding"))));
            this.cmbCategory.Name = "cmbCategory";
            // 
            // lblCategory
            // 
            resources.ApplyResources(this.lblCategory, "lblCategory");
            this.errProvider.SetError(this.lblCategory, resources.GetString("lblCategory.Error"));
            this.errProvider.SetIconAlignment(this.lblCategory, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCategory.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCategory, ((int)(resources.GetObject("lblCategory.IconPadding"))));
            this.lblCategory.Name = "lblCategory";
            // 
            // lblDesignation
            // 
            resources.ApplyResources(this.lblDesignation, "lblDesignation");
            this.errProvider.SetError(this.lblDesignation, resources.GetString("lblDesignation.Error"));
            this.errProvider.SetIconAlignment(this.lblDesignation, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDesignation.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDesignation, ((int)(resources.GetObject("lblDesignation.IconPadding"))));
            this.lblDesignation.Name = "lblDesignation";
            // 
            // lblDepartment
            // 
            resources.ApplyResources(this.lblDepartment, "lblDepartment");
            this.errProvider.SetError(this.lblDepartment, resources.GetString("lblDepartment.Error"));
            this.errProvider.SetIconAlignment(this.lblDepartment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDepartment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDepartment, ((int)(resources.GetObject("lblDepartment.IconPadding"))));
            this.lblDepartment.Name = "lblDepartment";
            // 
            // lblUserRole
            // 
            resources.ApplyResources(this.lblUserRole, "lblUserRole");
            this.errProvider.SetError(this.lblUserRole, resources.GetString("lblUserRole.Error"));
            this.errProvider.SetIconAlignment(this.lblUserRole, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserRole.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserRole, ((int)(resources.GetObject("lblUserRole.IconPadding"))));
            this.lblUserRole.Name = "lblUserRole";
            // 
            // lblEmployeeType
            // 
            resources.ApplyResources(this.lblEmployeeType, "lblEmployeeType");
            this.errProvider.SetError(this.lblEmployeeType, resources.GetString("lblEmployeeType.Error"));
            this.errProvider.SetIconAlignment(this.lblEmployeeType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmployeeType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmployeeType, ((int)(resources.GetObject("lblEmployeeType.IconPadding"))));
            this.lblEmployeeType.Name = "lblEmployeeType";
            // 
            // cmbDesignation
            // 
            resources.ApplyResources(this.cmbDesignation, "cmbDesignation");
            this.cmbDesignation.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDesignation.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDesignation.DropDownHeight = 300;
            this.cmbDesignation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbDesignation, resources.GetString("cmbDesignation.Error"));
            this.cmbDesignation.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbDesignation, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbDesignation.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbDesignation, ((int)(resources.GetObject("cmbDesignation.IconPadding"))));
            this.cmbDesignation.Name = "cmbDesignation";
            // 
            // cmbDepartment
            // 
            resources.ApplyResources(this.cmbDepartment, "cmbDepartment");
            this.cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDepartment.DropDownHeight = 300;
            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbDepartment, resources.GetString("cmbDepartment.Error"));
            this.cmbDepartment.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbDepartment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbDepartment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbDepartment, ((int)(resources.GetObject("cmbDepartment.IconPadding"))));
            this.cmbDepartment.Name = "cmbDepartment";
            // 
            // cmbUserRole
            // 
            resources.ApplyResources(this.cmbUserRole, "cmbUserRole");
            this.cmbUserRole.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserRole.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserRole.DropDownHeight = 300;
            this.cmbUserRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbUserRole, resources.GetString("cmbUserRole.Error"));
            this.cmbUserRole.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbUserRole, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbUserRole.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbUserRole, ((int)(resources.GetObject("cmbUserRole.IconPadding"))));
            this.cmbUserRole.Name = "cmbUserRole";
            // 
            // cmbEmployeeType
            // 
            resources.ApplyResources(this.cmbEmployeeType, "cmbEmployeeType");
            this.cmbEmployeeType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmployeeType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmployeeType.DropDownHeight = 300;
            this.cmbEmployeeType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbEmployeeType, resources.GetString("cmbEmployeeType.Error"));
            this.cmbEmployeeType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbEmployeeType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbEmployeeType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbEmployeeType, ((int)(resources.GetObject("cmbEmployeeType.IconPadding"))));
            this.cmbEmployeeType.Name = "cmbEmployeeType";
            // 
            // grpVoucherNo
            // 
            resources.ApplyResources(this.grpVoucherNo, "grpVoucherNo");
            this.grpVoucherNo.BackColor = System.Drawing.Color.Transparent;
            this.grpVoucherNo.Controls.Add(this.lblVoucherNo);
            this.grpVoucherNo.Controls.Add(this.txtVoucherNo);
            this.errProvider.SetError(this.grpVoucherNo, resources.GetString("grpVoucherNo.Error"));
            this.errProvider.SetIconAlignment(this.grpVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpVoucherNo, ((int)(resources.GetObject("grpVoucherNo.IconPadding"))));
            this.grpVoucherNo.Name = "grpVoucherNo";
            this.grpVoucherNo.TabStop = false;
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.errProvider.SetError(this.lblVoucherNo, resources.GetString("lblVoucherNo.Error"));
            this.errProvider.SetIconAlignment(this.lblVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblVoucherNo, ((int)(resources.GetObject("lblVoucherNo.IconPadding"))));
            this.lblVoucherNo.Name = "lblVoucherNo";
            // 
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtVoucherNo, resources.GetString("txtVoucherNo.Error"));
            this.txtVoucherNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtVoucherNo, ((int)(resources.GetObject("txtVoucherNo.IconPadding"))));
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
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.ucrDatePicker, resources.GetString("ucrDatePicker.Error"));
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 428);
            this.errProvider.SetIconAlignment(this.ucrDatePicker, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ucrDatePicker.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ucrDatePicker, ((int)(resources.GetObject("ucrDatePicker.IconPadding"))));
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 430);
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errProvider.SetError(this.lblHeading, resources.GetString("lblHeading.Error"));
            this.errProvider.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHeading, ((int)(resources.GetObject("lblHeading.IconPadding"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // frmAdvanceReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmAdvanceReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmAdvanceReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmAdvanceReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmAdvanceReport_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmAdvanceReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmAdvanceReport_Load);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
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
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atGroupBox grpVoucherNo;
        private System.Windows.Forms.Label lblVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNo;
        private atACCFramework.UserControls.atRadioButton rbtVoucherNo;
    }
}