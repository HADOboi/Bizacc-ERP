namespace atACC.Payroll
{
    partial class frmRelieveReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRelieveReport));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new System.Windows.Forms.FlowLayoutPanel();
            this.grpCommon = new atACCFramework.UserControls.atGroupBox();
            this.txtReportTo = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.cmbLeaveType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.lblEmployeeName = new System.Windows.Forms.Label();
            this.lblWorkShift = new atACCFramework.UserControls.atLabel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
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
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBy = new atACCFramework.UserControls.atPanel();
            this.rbtPending = new atACCFramework.UserControls.atRadioButton();
            this.rbtRejected = new atACCFramework.UserControls.atRadioButton();
            this.rbtApproved = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpCommon.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBy.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHeading);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Controls.Add(this.grpCommon);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Name = "pnlMain";
            // 
            // grpCommon
            // 
            this.grpCommon.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon.Controls.Add(this.txtReportTo);
            this.grpCommon.Controls.Add(this.atLabel3);
            this.grpCommon.Controls.Add(this.atLabel2);
            this.grpCommon.Controls.Add(this.cmbLeaveType);
            this.grpCommon.Controls.Add(this.lblBranch);
            this.grpCommon.Controls.Add(this.cmbBranch);
            this.grpCommon.Controls.Add(this.lblEmployeeName);
            this.grpCommon.Controls.Add(this.lblWorkShift);
            this.grpCommon.Controls.Add(this.txtName);
            this.grpCommon.Controls.Add(this.cmbWorkShift);
            this.grpCommon.Controls.Add(this.lblSalaryFrequency);
            this.grpCommon.Controls.Add(this.lblAppointedAs);
            this.grpCommon.Controls.Add(this.cmbSalaryFreequency);
            this.grpCommon.Controls.Add(this.cmbAppointedAs);
            this.grpCommon.Controls.Add(this.cmbCategory);
            this.grpCommon.Controls.Add(this.lblCategory);
            this.grpCommon.Controls.Add(this.lblDesignation);
            this.grpCommon.Controls.Add(this.lblDepartment);
            this.grpCommon.Controls.Add(this.lblUserRole);
            this.grpCommon.Controls.Add(this.lblEmployeeType);
            this.grpCommon.Controls.Add(this.cmbDesignation);
            this.grpCommon.Controls.Add(this.cmbDepartment);
            this.grpCommon.Controls.Add(this.cmbUserRole);
            this.grpCommon.Controls.Add(this.cmbEmployeeType);
            resources.ApplyResources(this.grpCommon, "grpCommon");
            this.grpCommon.Name = "grpCommon";
            this.grpCommon.TabStop = false;
            // 
            // txtReportTo
            // 
            resources.ApplyResources(this.txtReportTo, "txtReportTo");
            this.txtReportTo.BackColor = System.Drawing.SystemColors.Window;
            this.txtReportTo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReportTo.Format = null;
            this.txtReportTo.isAllowNegative = false;
            this.txtReportTo.isAllowSpecialChar = false;
            this.txtReportTo.isNumbersOnly = false;
            this.txtReportTo.isNumeric = false;
            this.txtReportTo.isTouchable = false;
            this.txtReportTo.Name = "txtReportTo";
            this.txtReportTo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtReportTo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtReportTo_KeyPress);
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // cmbLeaveType
            // 
            this.cmbLeaveType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLeaveType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLeaveType.DropDownHeight = 300;
            this.cmbLeaveType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbLeaveType, "cmbLeaveType");
            this.cmbLeaveType.FormattingEnabled = true;
            this.cmbLeaveType.Name = "cmbLeaveType";
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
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
            this.cmbBranch.Name = "cmbBranch";
            // 
            // lblEmployeeName
            // 
            resources.ApplyResources(this.lblEmployeeName, "lblEmployeeName");
            this.lblEmployeeName.Name = "lblEmployeeName";
            // 
            // lblWorkShift
            // 
            resources.ApplyResources(this.lblWorkShift, "lblWorkShift");
            this.lblWorkShift.Name = "lblWorkShift";
            this.lblWorkShift.RequiredField = false;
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
            this.txtName.isTouchable = false;
            this.txtName.Name = "txtName";
            this.txtName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            this.txtName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtName_KeyPress);
            // 
            // cmbWorkShift
            // 
            this.cmbWorkShift.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbWorkShift.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbWorkShift.DropDownHeight = 300;
            this.cmbWorkShift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbWorkShift, "cmbWorkShift");
            this.cmbWorkShift.FormattingEnabled = true;
            this.cmbWorkShift.Name = "cmbWorkShift";
            // 
            // lblSalaryFrequency
            // 
            resources.ApplyResources(this.lblSalaryFrequency, "lblSalaryFrequency");
            this.lblSalaryFrequency.Name = "lblSalaryFrequency";
            this.lblSalaryFrequency.RequiredField = false;
            // 
            // lblAppointedAs
            // 
            resources.ApplyResources(this.lblAppointedAs, "lblAppointedAs");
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
            this.cmbCategory.Name = "cmbCategory";
            // 
            // lblCategory
            // 
            resources.ApplyResources(this.lblCategory, "lblCategory");
            this.lblCategory.Name = "lblCategory";
            // 
            // lblDesignation
            // 
            resources.ApplyResources(this.lblDesignation, "lblDesignation");
            this.lblDesignation.Name = "lblDesignation";
            // 
            // lblDepartment
            // 
            resources.ApplyResources(this.lblDepartment, "lblDepartment");
            this.lblDepartment.Name = "lblDepartment";
            // 
            // lblUserRole
            // 
            resources.ApplyResources(this.lblUserRole, "lblUserRole");
            this.lblUserRole.Name = "lblUserRole";
            // 
            // lblEmployeeType
            // 
            resources.ApplyResources(this.lblEmployeeType, "lblEmployeeType");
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
            this.cmbEmployeeType.Name = "cmbEmployeeType";
            // 
            // ucrDatePicker
            // 
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 428);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 430);
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBy);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchBy
            // 
            this.pnlSearchBy.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBy.Controls.Add(this.rbtPending);
            this.pnlSearchBy.Controls.Add(this.rbtRejected);
            this.pnlSearchBy.Controls.Add(this.rbtApproved);
            this.pnlSearchBy.Controls.Add(this.rbtAll);
            this.pnlSearchBy.Controls.Add(this.atLabel1);
            this.pnlSearchBy.Controls.Add(this.btnSeperator2);
            this.pnlSearchBy.Controls.Add(this.btnSeperator1);
            resources.ApplyResources(this.pnlSearchBy, "pnlSearchBy");
            this.pnlSearchBy.Name = "pnlSearchBy";
            // 
            // rbtPending
            // 
            resources.ApplyResources(this.rbtPending, "rbtPending");
            this.rbtPending.Name = "rbtPending";
            this.rbtPending.UseVisualStyleBackColor = true;
            // 
            // rbtRejected
            // 
            resources.ApplyResources(this.rbtRejected, "rbtRejected");
            this.rbtRejected.Name = "rbtRejected";
            this.rbtRejected.UseVisualStyleBackColor = true;
            // 
            // rbtApproved
            // 
            resources.ApplyResources(this.rbtApproved, "rbtApproved");
            this.rbtApproved.Name = "rbtApproved";
            this.rbtApproved.UseVisualStyleBackColor = true;
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // btnSeperator1
            // 
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // frmRelieveReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmRelieveReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmRelieveReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmRelieveReport_atDesignClick);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmRelieveReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmRelieveReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchBy.ResumeLayout(false);
            this.pnlSearchBy.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.FlowLayoutPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpCommon;
        private atACCFramework.UserControls.TextBoxExt txtReportTo;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.ComboBoxExt cmbLeaveType;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private System.Windows.Forms.Label lblEmployeeName;
        private atACCFramework.UserControls.atLabel lblWorkShift;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.ComboBoxExt cmbWorkShift;
        private atACCFramework.UserControls.atLabel lblSalaryFrequency;
        private atACCFramework.UserControls.atLabel lblAppointedAs;
        private atACCFramework.UserControls.ComboBoxExt cmbSalaryFreequency;
        private atACCFramework.UserControls.ComboBoxExt cmbAppointedAs;
        private atACCFramework.UserControls.ComboBoxExt cmbCategory;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblDesignation;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Label lblEmployeeType;
        private atACCFramework.UserControls.ComboBoxExt cmbDesignation;
        private atACCFramework.UserControls.ComboBoxExt cmbDepartment;
        private atACCFramework.UserControls.ComboBoxExt cmbUserRole;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployeeType;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBy;
        private atACCFramework.UserControls.atRadioButton rbtPending;
        private atACCFramework.UserControls.atRadioButton rbtRejected;
        private atACCFramework.UserControls.atRadioButton rbtApproved;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperator0;
    }
}