namespace atACC.Payroll
{
    partial class frmAttendanceReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAttendanceReport));
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.rbtEmployeewise = new atACCFramework.UserControls.atRadioButton();
            this.rbtDateWise = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.pnlSearchBy = new atACCFramework.UserControls.atPanel();
            this.rbtCheckOut = new atACCFramework.UserControls.atRadioButton();
            this.rbtCheckIn = new atACCFramework.UserControls.atRadioButton();
            this.rbtAllAttendanceType = new atACCFramework.UserControls.atRadioButton();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.rbtBreakOut = new atACCFramework.UserControls.atRadioButton();
            this.rbtBreakIn = new atACCFramework.UserControls.atRadioButton();
            this.pnlMain = new System.Windows.Forms.FlowLayoutPanel();
            this.grpGeneralDetails = new atACCFramework.UserControls.atGroupBox();
            this.cmbShift = new atACCFramework.UserControls.ComboBoxExt();
            this.lblShiftType = new atACCFramework.UserControls.atLabel();
            this.lblAppointedAs = new atACCFramework.UserControls.atLabel();
            this.cmbLeaveType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblEmployeeName = new System.Windows.Forms.Label();
            this.cmbLeaveMode = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbAppointedAs = new atACCFramework.UserControls.ComboBoxExt();
            this.lblLeaveType = new atACCFramework.UserControls.atLabel();
            this.cmbCategory = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.lblLeaveMode = new atACCFramework.UserControls.atLabel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbDepartment = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbEmployeeType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDesignation = new System.Windows.Forms.Label();
            this.lblSalaryFrequency = new atACCFramework.UserControls.atLabel();
            this.cmbUserRole = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.cmbSalaryFreequency = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbDesignation = new atACCFramework.UserControls.ComboBoxExt();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.lblEmployeeType = new System.Windows.Forms.Label();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
            this.pnlSearchBy.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpGeneralDetails.SuspendLayout();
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
            this.pnlOptionalBar.Controls.Add(this.lblReportFormat);
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.button2);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBy);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.rbtBreakOut);
            this.pnlOptionalBar.Controls.Add(this.rbtBreakIn);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.errProvider.SetError(this.lblReportFormat, resources.GetString("lblReportFormat.Error"));
            this.errProvider.SetIconAlignment(this.lblReportFormat, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblReportFormat.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblReportFormat, ((int)(resources.GetObject("lblReportFormat.IconPadding"))));
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // pnlFormatslist
            // 
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.rbtEmployeewise);
            this.pnlFormatslist.Controls.Add(this.rbtDateWise);
            this.pnlFormatslist.Controls.Add(this.button1);
            this.errProvider.SetError(this.pnlFormatslist, resources.GetString("pnlFormatslist.Error"));
            this.errProvider.SetIconAlignment(this.pnlFormatslist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlFormatslist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlFormatslist, ((int)(resources.GetObject("pnlFormatslist.IconPadding"))));
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // rbtEmployeewise
            // 
            resources.ApplyResources(this.rbtEmployeewise, "rbtEmployeewise");
            this.rbtEmployeewise.Checked = true;
            this.errProvider.SetError(this.rbtEmployeewise, resources.GetString("rbtEmployeewise.Error"));
            this.errProvider.SetIconAlignment(this.rbtEmployeewise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtEmployeewise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtEmployeewise, ((int)(resources.GetObject("rbtEmployeewise.IconPadding"))));
            this.rbtEmployeewise.Name = "rbtEmployeewise";
            this.rbtEmployeewise.TabStop = true;
            this.rbtEmployeewise.UseVisualStyleBackColor = true;
            // 
            // rbtDateWise
            // 
            resources.ApplyResources(this.rbtDateWise, "rbtDateWise");
            this.errProvider.SetError(this.rbtDateWise, resources.GetString("rbtDateWise.Error"));
            this.errProvider.SetIconAlignment(this.rbtDateWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtDateWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtDateWise, ((int)(resources.GetObject("rbtDateWise.IconPadding"))));
            this.rbtDateWise.Name = "rbtDateWise";
            this.rbtDateWise.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.button1, resources.GetString("button1.Error"));
            this.button1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.button1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("button1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.button1, ((int)(resources.GetObject("button1.IconPadding"))));
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            resources.ApplyResources(this.button2, "button2");
            this.button2.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.button2, resources.GetString("button2.Error"));
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.button2.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.button2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("button2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.button2, ((int)(resources.GetObject("button2.IconPadding"))));
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // pnlSearchBy
            // 
            resources.ApplyResources(this.pnlSearchBy, "pnlSearchBy");
            this.pnlSearchBy.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBy.Controls.Add(this.rbtCheckOut);
            this.pnlSearchBy.Controls.Add(this.rbtCheckIn);
            this.pnlSearchBy.Controls.Add(this.rbtAllAttendanceType);
            this.pnlSearchBy.Controls.Add(this.atLabel1);
            this.pnlSearchBy.Controls.Add(this.btnSeperator2);
            this.pnlSearchBy.Controls.Add(this.btnSeperator1);
            this.errProvider.SetError(this.pnlSearchBy, resources.GetString("pnlSearchBy.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBy, ((int)(resources.GetObject("pnlSearchBy.IconPadding"))));
            this.pnlSearchBy.Name = "pnlSearchBy";
            // 
            // rbtCheckOut
            // 
            resources.ApplyResources(this.rbtCheckOut, "rbtCheckOut");
            this.errProvider.SetError(this.rbtCheckOut, resources.GetString("rbtCheckOut.Error"));
            this.errProvider.SetIconAlignment(this.rbtCheckOut, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtCheckOut.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtCheckOut, ((int)(resources.GetObject("rbtCheckOut.IconPadding"))));
            this.rbtCheckOut.Name = "rbtCheckOut";
            this.rbtCheckOut.UseVisualStyleBackColor = true;
            // 
            // rbtCheckIn
            // 
            resources.ApplyResources(this.rbtCheckIn, "rbtCheckIn");
            this.errProvider.SetError(this.rbtCheckIn, resources.GetString("rbtCheckIn.Error"));
            this.errProvider.SetIconAlignment(this.rbtCheckIn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtCheckIn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtCheckIn, ((int)(resources.GetObject("rbtCheckIn.IconPadding"))));
            this.rbtCheckIn.Name = "rbtCheckIn";
            this.rbtCheckIn.UseVisualStyleBackColor = true;
            // 
            // rbtAllAttendanceType
            // 
            resources.ApplyResources(this.rbtAllAttendanceType, "rbtAllAttendanceType");
            this.rbtAllAttendanceType.Checked = true;
            this.errProvider.SetError(this.rbtAllAttendanceType, resources.GetString("rbtAllAttendanceType.Error"));
            this.errProvider.SetIconAlignment(this.rbtAllAttendanceType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAllAttendanceType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAllAttendanceType, ((int)(resources.GetObject("rbtAllAttendanceType.IconPadding"))));
            this.rbtAllAttendanceType.Name = "rbtAllAttendanceType";
            this.rbtAllAttendanceType.TabStop = true;
            this.rbtAllAttendanceType.UseVisualStyleBackColor = true;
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
            // rbtBreakOut
            // 
            resources.ApplyResources(this.rbtBreakOut, "rbtBreakOut");
            this.errProvider.SetError(this.rbtBreakOut, resources.GetString("rbtBreakOut.Error"));
            this.errProvider.SetIconAlignment(this.rbtBreakOut, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtBreakOut.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtBreakOut, ((int)(resources.GetObject("rbtBreakOut.IconPadding"))));
            this.rbtBreakOut.Name = "rbtBreakOut";
            this.rbtBreakOut.UseVisualStyleBackColor = true;
            // 
            // rbtBreakIn
            // 
            resources.ApplyResources(this.rbtBreakIn, "rbtBreakIn");
            this.errProvider.SetError(this.rbtBreakIn, resources.GetString("rbtBreakIn.Error"));
            this.errProvider.SetIconAlignment(this.rbtBreakIn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtBreakIn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtBreakIn, ((int)(resources.GetObject("rbtBreakIn.IconPadding"))));
            this.rbtBreakIn.Name = "rbtBreakIn";
            this.rbtBreakIn.UseVisualStyleBackColor = true;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Controls.Add(this.grpGeneralDetails);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpGeneralDetails
            // 
            resources.ApplyResources(this.grpGeneralDetails, "grpGeneralDetails");
            this.grpGeneralDetails.BackColor = System.Drawing.Color.Transparent;
            this.grpGeneralDetails.Controls.Add(this.cmbShift);
            this.grpGeneralDetails.Controls.Add(this.lblShiftType);
            this.grpGeneralDetails.Controls.Add(this.lblAppointedAs);
            this.grpGeneralDetails.Controls.Add(this.cmbLeaveType);
            this.grpGeneralDetails.Controls.Add(this.lblEmployeeName);
            this.grpGeneralDetails.Controls.Add(this.cmbLeaveMode);
            this.grpGeneralDetails.Controls.Add(this.lblBranch);
            this.grpGeneralDetails.Controls.Add(this.cmbAppointedAs);
            this.grpGeneralDetails.Controls.Add(this.lblLeaveType);
            this.grpGeneralDetails.Controls.Add(this.cmbCategory);
            this.grpGeneralDetails.Controls.Add(this.cmbBranch);
            this.grpGeneralDetails.Controls.Add(this.lblLeaveMode);
            this.grpGeneralDetails.Controls.Add(this.txtName);
            this.grpGeneralDetails.Controls.Add(this.lblCategory);
            this.grpGeneralDetails.Controls.Add(this.cmbDepartment);
            this.grpGeneralDetails.Controls.Add(this.cmbEmployeeType);
            this.grpGeneralDetails.Controls.Add(this.lblDesignation);
            this.grpGeneralDetails.Controls.Add(this.lblSalaryFrequency);
            this.grpGeneralDetails.Controls.Add(this.cmbUserRole);
            this.grpGeneralDetails.Controls.Add(this.lblDepartment);
            this.grpGeneralDetails.Controls.Add(this.cmbSalaryFreequency);
            this.grpGeneralDetails.Controls.Add(this.cmbDesignation);
            this.grpGeneralDetails.Controls.Add(this.lblUserRole);
            this.grpGeneralDetails.Controls.Add(this.lblEmployeeType);
            this.errProvider.SetError(this.grpGeneralDetails, resources.GetString("grpGeneralDetails.Error"));
            this.errProvider.SetIconAlignment(this.grpGeneralDetails, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpGeneralDetails.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpGeneralDetails, ((int)(resources.GetObject("grpGeneralDetails.IconPadding"))));
            this.grpGeneralDetails.Name = "grpGeneralDetails";
            this.grpGeneralDetails.TabStop = false;
            // 
            // cmbShift
            // 
            resources.ApplyResources(this.cmbShift, "cmbShift");
            this.cmbShift.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbShift.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbShift.DropDownHeight = 300;
            this.cmbShift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbShift, resources.GetString("cmbShift.Error"));
            this.cmbShift.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbShift, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbShift.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbShift, ((int)(resources.GetObject("cmbShift.IconPadding"))));
            this.cmbShift.Name = "cmbShift";
            // 
            // lblShiftType
            // 
            resources.ApplyResources(this.lblShiftType, "lblShiftType");
            this.errProvider.SetError(this.lblShiftType, resources.GetString("lblShiftType.Error"));
            this.errProvider.SetIconAlignment(this.lblShiftType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblShiftType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblShiftType, ((int)(resources.GetObject("lblShiftType.IconPadding"))));
            this.lblShiftType.Name = "lblShiftType";
            this.lblShiftType.RequiredField = false;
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
            // cmbLeaveType
            // 
            resources.ApplyResources(this.cmbLeaveType, "cmbLeaveType");
            this.cmbLeaveType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLeaveType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLeaveType.DropDownHeight = 300;
            this.cmbLeaveType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbLeaveType, resources.GetString("cmbLeaveType.Error"));
            this.cmbLeaveType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbLeaveType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbLeaveType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbLeaveType, ((int)(resources.GetObject("cmbLeaveType.IconPadding"))));
            this.cmbLeaveType.Name = "cmbLeaveType";
            // 
            // lblEmployeeName
            // 
            resources.ApplyResources(this.lblEmployeeName, "lblEmployeeName");
            this.errProvider.SetError(this.lblEmployeeName, resources.GetString("lblEmployeeName.Error"));
            this.errProvider.SetIconAlignment(this.lblEmployeeName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmployeeName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmployeeName, ((int)(resources.GetObject("lblEmployeeName.IconPadding"))));
            this.lblEmployeeName.Name = "lblEmployeeName";
            // 
            // cmbLeaveMode
            // 
            resources.ApplyResources(this.cmbLeaveMode, "cmbLeaveMode");
            this.cmbLeaveMode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLeaveMode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLeaveMode.DropDownHeight = 300;
            this.cmbLeaveMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbLeaveMode, resources.GetString("cmbLeaveMode.Error"));
            this.cmbLeaveMode.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbLeaveMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbLeaveMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbLeaveMode, ((int)(resources.GetObject("cmbLeaveMode.IconPadding"))));
            this.cmbLeaveMode.Name = "cmbLeaveMode";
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
            // lblLeaveType
            // 
            resources.ApplyResources(this.lblLeaveType, "lblLeaveType");
            this.errProvider.SetError(this.lblLeaveType, resources.GetString("lblLeaveType.Error"));
            this.errProvider.SetIconAlignment(this.lblLeaveType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLeaveType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblLeaveType, ((int)(resources.GetObject("lblLeaveType.IconPadding"))));
            this.lblLeaveType.Name = "lblLeaveType";
            this.lblLeaveType.RequiredField = false;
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
            // lblLeaveMode
            // 
            resources.ApplyResources(this.lblLeaveMode, "lblLeaveMode");
            this.errProvider.SetError(this.lblLeaveMode, resources.GetString("lblLeaveMode.Error"));
            this.errProvider.SetIconAlignment(this.lblLeaveMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLeaveMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblLeaveMode, ((int)(resources.GetObject("lblLeaveMode.IconPadding"))));
            this.lblLeaveMode.Name = "lblLeaveMode";
            this.lblLeaveMode.RequiredField = false;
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
            // lblSalaryFrequency
            // 
            resources.ApplyResources(this.lblSalaryFrequency, "lblSalaryFrequency");
            this.errProvider.SetError(this.lblSalaryFrequency, resources.GetString("lblSalaryFrequency.Error"));
            this.errProvider.SetIconAlignment(this.lblSalaryFrequency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSalaryFrequency.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSalaryFrequency, ((int)(resources.GetObject("lblSalaryFrequency.IconPadding"))));
            this.lblSalaryFrequency.Name = "lblSalaryFrequency";
            this.lblSalaryFrequency.RequiredField = false;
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
            // lblDepartment
            // 
            resources.ApplyResources(this.lblDepartment, "lblDepartment");
            this.errProvider.SetError(this.lblDepartment, resources.GetString("lblDepartment.Error"));
            this.errProvider.SetIconAlignment(this.lblDepartment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDepartment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDepartment, ((int)(resources.GetObject("lblDepartment.IconPadding"))));
            this.lblDepartment.Name = "lblDepartment";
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
            // frmAttendanceReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmAttendanceReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmAttendanceReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmAttendanceReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmAttendanceReport_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmAttendanceReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmAttendanceReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.pnlSearchBy.ResumeLayout(false);
            this.pnlSearchBy.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpGeneralDetails.ResumeLayout(false);
            this.grpGeneralDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBy;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.FlowLayoutPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpGeneralDetails;
        private System.Windows.Forms.Label lblEmployeeName;
        private atACCFramework.UserControls.TextBoxExt txtName;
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
        private atACCFramework.UserControls.atLabel lblSalaryFrequency;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbLeaveType;
        private atACCFramework.UserControls.ComboBoxExt cmbLeaveMode;
        private atACCFramework.UserControls.atLabel lblLeaveType;
        private atACCFramework.UserControls.atLabel lblLeaveMode;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.ComboBoxExt cmbShift;
        private atACCFramework.UserControls.atLabel lblShiftType;
        private atACCFramework.UserControls.atRadioButton rbtCheckOut;
        private atACCFramework.UserControls.atRadioButton rbtCheckIn;
        private atACCFramework.UserControls.atRadioButton rbtBreakOut;
        private atACCFramework.UserControls.atRadioButton rbtBreakIn;
        private atACCFramework.UserControls.atRadioButton rbtAllAttendanceType;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private atACCFramework.UserControls.atRadioButton rbtEmployeewise;
        private atACCFramework.UserControls.atRadioButton rbtDateWise;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}