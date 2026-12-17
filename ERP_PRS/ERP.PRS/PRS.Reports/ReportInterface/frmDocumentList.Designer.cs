namespace atACC.Payroll
{
    partial class frmDocumentList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDocumentList));
            this.pnlMain = new System.Windows.Forms.FlowLayoutPanel();
            this.grpGeneralDetails = new atACCFramework.UserControls.atGroupBox();
            this.lblDocumentName = new atACCFramework.UserControls.atLabel();
            this.txtDocumentName = new atACCFramework.UserControls.TextBoxExt();
            this.cmbHR = new atACCFramework.UserControls.ComboBoxExt();
            this.lblReportsTo = new atACCFramework.UserControls.atLabel();
            this.lblEmployeeName = new System.Windows.Forms.Label();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbCategory = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbDepartment = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbEmployeeType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDesignation = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.cmbDesignation = new atACCFramework.UserControls.ComboBoxExt();
            this.lblEmployeeType = new System.Windows.Forms.Label();
            this.grpExpiry = new atACCFramework.UserControls.atGroupBox();
            this.lblDays = new atACCFramework.UserControls.atLabel();
            this.lblWithIn = new atACCFramework.UserControls.atLabel();
            this.txtWithIn = new atACCFramework.UserControls.TextBoxExt();
            this.dtAsOn = new atACCFramework.UserControls.atDateTimePicker();
            this.lblAsOn = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBy = new atACCFramework.UserControls.atPanel();
            this.rbtOtherDocuments = new atACCFramework.UserControls.atRadioButton();
            this.rbtVisa = new atACCFramework.UserControls.atRadioButton();
            this.rbtPassport = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpGeneralDetails.SuspendLayout();
            this.grpExpiry.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBy.SuspendLayout();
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Controls.Add(this.grpGeneralDetails);
            this.pnlMain.Controls.Add(this.grpExpiry);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpGeneralDetails
            // 
            resources.ApplyResources(this.grpGeneralDetails, "grpGeneralDetails");
            this.grpGeneralDetails.BackColor = System.Drawing.Color.Transparent;
            this.grpGeneralDetails.Controls.Add(this.lblDocumentName);
            this.grpGeneralDetails.Controls.Add(this.txtDocumentName);
            this.grpGeneralDetails.Controls.Add(this.cmbHR);
            this.grpGeneralDetails.Controls.Add(this.lblReportsTo);
            this.grpGeneralDetails.Controls.Add(this.lblEmployeeName);
            this.grpGeneralDetails.Controls.Add(this.lblBranch);
            this.grpGeneralDetails.Controls.Add(this.cmbCategory);
            this.grpGeneralDetails.Controls.Add(this.cmbBranch);
            this.grpGeneralDetails.Controls.Add(this.txtName);
            this.grpGeneralDetails.Controls.Add(this.lblCategory);
            this.grpGeneralDetails.Controls.Add(this.cmbDepartment);
            this.grpGeneralDetails.Controls.Add(this.cmbEmployeeType);
            this.grpGeneralDetails.Controls.Add(this.lblDesignation);
            this.grpGeneralDetails.Controls.Add(this.lblDepartment);
            this.grpGeneralDetails.Controls.Add(this.cmbDesignation);
            this.grpGeneralDetails.Controls.Add(this.lblEmployeeType);
            this.errProvider.SetError(this.grpGeneralDetails, resources.GetString("grpGeneralDetails.Error"));
            this.errProvider.SetIconAlignment(this.grpGeneralDetails, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpGeneralDetails.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpGeneralDetails, ((int)(resources.GetObject("grpGeneralDetails.IconPadding"))));
            this.grpGeneralDetails.Name = "grpGeneralDetails";
            this.grpGeneralDetails.TabStop = false;
            // 
            // lblDocumentName
            // 
            resources.ApplyResources(this.lblDocumentName, "lblDocumentName");
            this.errProvider.SetError(this.lblDocumentName, resources.GetString("lblDocumentName.Error"));
            this.errProvider.SetIconAlignment(this.lblDocumentName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDocumentName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDocumentName, ((int)(resources.GetObject("lblDocumentName.IconPadding"))));
            this.lblDocumentName.Name = "lblDocumentName";
            this.lblDocumentName.RequiredField = false;
            // 
            // txtDocumentName
            // 
            resources.ApplyResources(this.txtDocumentName, "txtDocumentName");
            this.txtDocumentName.BackColor = System.Drawing.SystemColors.Window;
            this.txtDocumentName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtDocumentName, resources.GetString("txtDocumentName.Error"));
            this.txtDocumentName.Format = null;
            this.errProvider.SetIconAlignment(this.txtDocumentName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDocumentName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtDocumentName, ((int)(resources.GetObject("txtDocumentName.IconPadding"))));
            this.txtDocumentName.isAllowNegative = false;
            this.txtDocumentName.isAllowSpecialChar = false;
            this.txtDocumentName.isNumbersOnly = false;
            this.txtDocumentName.isNumeric = false;
            this.txtDocumentName.isTouchable = false;
            this.txtDocumentName.Name = "txtDocumentName";
            this.txtDocumentName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbHR
            // 
            resources.ApplyResources(this.cmbHR, "cmbHR");
            this.cmbHR.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbHR.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbHR.DropDownHeight = 300;
            this.cmbHR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbHR, resources.GetString("cmbHR.Error"));
            this.cmbHR.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbHR, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbHR.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbHR, ((int)(resources.GetObject("cmbHR.IconPadding"))));
            this.cmbHR.Name = "cmbHR";
            // 
            // lblReportsTo
            // 
            resources.ApplyResources(this.lblReportsTo, "lblReportsTo");
            this.errProvider.SetError(this.lblReportsTo, resources.GetString("lblReportsTo.Error"));
            this.errProvider.SetIconAlignment(this.lblReportsTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblReportsTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblReportsTo, ((int)(resources.GetObject("lblReportsTo.IconPadding"))));
            this.lblReportsTo.Name = "lblReportsTo";
            this.lblReportsTo.RequiredField = false;
            // 
            // lblEmployeeName
            // 
            resources.ApplyResources(this.lblEmployeeName, "lblEmployeeName");
            this.errProvider.SetError(this.lblEmployeeName, resources.GetString("lblEmployeeName.Error"));
            this.errProvider.SetIconAlignment(this.lblEmployeeName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmployeeName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmployeeName, ((int)(resources.GetObject("lblEmployeeName.IconPadding"))));
            this.lblEmployeeName.Name = "lblEmployeeName";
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
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            this.txtName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtName_KeyPress);
            // 
            // lblCategory
            // 
            resources.ApplyResources(this.lblCategory, "lblCategory");
            this.errProvider.SetError(this.lblCategory, resources.GetString("lblCategory.Error"));
            this.errProvider.SetIconAlignment(this.lblCategory, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCategory.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCategory, ((int)(resources.GetObject("lblCategory.IconPadding"))));
            this.lblCategory.Name = "lblCategory";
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
            // lblEmployeeType
            // 
            resources.ApplyResources(this.lblEmployeeType, "lblEmployeeType");
            this.errProvider.SetError(this.lblEmployeeType, resources.GetString("lblEmployeeType.Error"));
            this.errProvider.SetIconAlignment(this.lblEmployeeType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmployeeType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmployeeType, ((int)(resources.GetObject("lblEmployeeType.IconPadding"))));
            this.lblEmployeeType.Name = "lblEmployeeType";
            // 
            // grpExpiry
            // 
            resources.ApplyResources(this.grpExpiry, "grpExpiry");
            this.grpExpiry.BackColor = System.Drawing.Color.Transparent;
            this.grpExpiry.Controls.Add(this.lblDays);
            this.grpExpiry.Controls.Add(this.lblWithIn);
            this.grpExpiry.Controls.Add(this.txtWithIn);
            this.grpExpiry.Controls.Add(this.dtAsOn);
            this.grpExpiry.Controls.Add(this.lblAsOn);
            this.errProvider.SetError(this.grpExpiry, resources.GetString("grpExpiry.Error"));
            this.errProvider.SetIconAlignment(this.grpExpiry, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpExpiry.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpExpiry, ((int)(resources.GetObject("grpExpiry.IconPadding"))));
            this.grpExpiry.Name = "grpExpiry";
            this.grpExpiry.TabStop = false;
            // 
            // lblDays
            // 
            resources.ApplyResources(this.lblDays, "lblDays");
            this.errProvider.SetError(this.lblDays, resources.GetString("lblDays.Error"));
            this.errProvider.SetIconAlignment(this.lblDays, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDays.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDays, ((int)(resources.GetObject("lblDays.IconPadding"))));
            this.lblDays.Name = "lblDays";
            this.lblDays.RequiredField = false;
            // 
            // lblWithIn
            // 
            resources.ApplyResources(this.lblWithIn, "lblWithIn");
            this.errProvider.SetError(this.lblWithIn, resources.GetString("lblWithIn.Error"));
            this.errProvider.SetIconAlignment(this.lblWithIn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblWithIn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblWithIn, ((int)(resources.GetObject("lblWithIn.IconPadding"))));
            this.lblWithIn.Name = "lblWithIn";
            this.lblWithIn.RequiredField = false;
            // 
            // txtWithIn
            // 
            resources.ApplyResources(this.txtWithIn, "txtWithIn");
            this.txtWithIn.BackColor = System.Drawing.SystemColors.Window;
            this.txtWithIn.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtWithIn, resources.GetString("txtWithIn.Error"));
            this.txtWithIn.Format = null;
            this.errProvider.SetIconAlignment(this.txtWithIn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtWithIn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtWithIn, ((int)(resources.GetObject("txtWithIn.IconPadding"))));
            this.txtWithIn.isAllowNegative = false;
            this.txtWithIn.isAllowSpecialChar = false;
            this.txtWithIn.isNumbersOnly = true;
            this.txtWithIn.isNumeric = true;
            this.txtWithIn.isTouchable = false;
            this.txtWithIn.Name = "txtWithIn";
            this.txtWithIn.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // dtAsOn
            // 
            resources.ApplyResources(this.dtAsOn, "dtAsOn");
            this.dtAsOn.BackColor = System.Drawing.Color.Transparent;
            this.dtAsOn.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtAsOn.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtAsOn.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtAsOn.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtAsOn.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtAsOn.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtAsOn.Checked = true;
            this.dtAsOn.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtAsOn, resources.GetString("dtAsOn.Error"));
            this.dtAsOn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtAsOn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtAsOn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtAsOn, ((int)(resources.GetObject("dtAsOn.IconPadding"))));
            this.dtAsOn.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtAsOn.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtAsOn.Name = "dtAsOn";
            this.dtAsOn.Value = new System.DateTime(2020, 12, 1, 19, 44, 3, 897);
            // 
            // lblAsOn
            // 
            resources.ApplyResources(this.lblAsOn, "lblAsOn");
            this.errProvider.SetError(this.lblAsOn, resources.GetString("lblAsOn.Error"));
            this.errProvider.SetIconAlignment(this.lblAsOn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAsOn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAsOn, ((int)(resources.GetObject("lblAsOn.IconPadding"))));
            this.lblAsOn.Name = "lblAsOn";
            this.lblAsOn.RequiredField = false;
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
            this.pnlSearchBy.Controls.Add(this.rbtOtherDocuments);
            this.pnlSearchBy.Controls.Add(this.rbtVisa);
            this.pnlSearchBy.Controls.Add(this.rbtPassport);
            this.pnlSearchBy.Controls.Add(this.rbtAll);
            this.pnlSearchBy.Controls.Add(this.atLabel1);
            this.pnlSearchBy.Controls.Add(this.btnSeperator2);
            this.pnlSearchBy.Controls.Add(this.btnSeperator1);
            this.errProvider.SetError(this.pnlSearchBy, resources.GetString("pnlSearchBy.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBy, ((int)(resources.GetObject("pnlSearchBy.IconPadding"))));
            this.pnlSearchBy.Name = "pnlSearchBy";
            // 
            // rbtOtherDocuments
            // 
            resources.ApplyResources(this.rbtOtherDocuments, "rbtOtherDocuments");
            this.errProvider.SetError(this.rbtOtherDocuments, resources.GetString("rbtOtherDocuments.Error"));
            this.errProvider.SetIconAlignment(this.rbtOtherDocuments, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtOtherDocuments.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtOtherDocuments, ((int)(resources.GetObject("rbtOtherDocuments.IconPadding"))));
            this.rbtOtherDocuments.Name = "rbtOtherDocuments";
            this.rbtOtherDocuments.UseVisualStyleBackColor = true;
            this.rbtOtherDocuments.CheckedChanged += new System.EventHandler(this.rbtOtherDocuments_CheckedChanged);
            // 
            // rbtVisa
            // 
            resources.ApplyResources(this.rbtVisa, "rbtVisa");
            this.errProvider.SetError(this.rbtVisa, resources.GetString("rbtVisa.Error"));
            this.errProvider.SetIconAlignment(this.rbtVisa, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtVisa.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtVisa, ((int)(resources.GetObject("rbtVisa.IconPadding"))));
            this.rbtVisa.Name = "rbtVisa";
            this.rbtVisa.UseVisualStyleBackColor = true;
            this.rbtVisa.CheckedChanged += new System.EventHandler(this.rbtVisa_CheckedChanged);
            // 
            // rbtPassport
            // 
            resources.ApplyResources(this.rbtPassport, "rbtPassport");
            this.errProvider.SetError(this.rbtPassport, resources.GetString("rbtPassport.Error"));
            this.errProvider.SetIconAlignment(this.rbtPassport, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtPassport.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtPassport, ((int)(resources.GetObject("rbtPassport.IconPadding"))));
            this.rbtPassport.Name = "rbtPassport";
            this.rbtPassport.UseVisualStyleBackColor = true;
            this.rbtPassport.CheckedChanged += new System.EventHandler(this.rbtPassport_CheckedChanged);
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.errProvider.SetError(this.rbtAll, resources.GetString("rbtAll.Error"));
            this.errProvider.SetIconAlignment(this.rbtAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAll, ((int)(resources.GetObject("rbtAll.IconPadding"))));
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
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
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errProvider.SetError(this.lblHeading, resources.GetString("lblHeading.Error"));
            this.errProvider.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHeading, ((int)(resources.GetObject("lblHeading.IconPadding"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // frmDocumentList
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmDocumentList";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmDocumentList_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmDocumentList_atDesignClick);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmDocumentList_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmDocumentList_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpGeneralDetails.ResumeLayout(false);
            this.grpGeneralDetails.PerformLayout();
            this.grpExpiry.ResumeLayout(false);
            this.grpExpiry.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchBy.ResumeLayout(false);
            this.pnlSearchBy.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpGeneralDetails;
        private atACCFramework.UserControls.ComboBoxExt cmbHR;
        private atACCFramework.UserControls.atLabel lblReportsTo;
        private System.Windows.Forms.Label lblEmployeeName;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbCategory;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private System.Windows.Forms.Label lblCategory;
        private atACCFramework.UserControls.ComboBoxExt cmbDepartment;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployeeType;
        private System.Windows.Forms.Label lblDesignation;
        private System.Windows.Forms.Label lblDepartment;
        private atACCFramework.UserControls.ComboBoxExt cmbDesignation;
        private System.Windows.Forms.Label lblEmployeeType;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBy;
        private atACCFramework.UserControls.atRadioButton rbtOtherDocuments;
        private atACCFramework.UserControls.atRadioButton rbtVisa;
        private atACCFramework.UserControls.atRadioButton rbtPassport;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atGroupBox grpExpiry;
        private atACCFramework.UserControls.atLabel lblDays;
        private atACCFramework.UserControls.atLabel lblWithIn;
        private atACCFramework.UserControls.TextBoxExt txtWithIn;
        private atACCFramework.UserControls.atDateTimePicker dtAsOn;
        private atACCFramework.UserControls.atLabel lblAsOn;
        private atACCFramework.UserControls.atLabel lblDocumentName;
        private atACCFramework.UserControls.TextBoxExt txtDocumentName;
    }
}