namespace atACC.Payroll
{
    partial class LeaveAprovalView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LeaveAprovalView));
            this.pnlLeaveApproval = new atACCFramework.UserControls.atPanel();
            this.cmbHR = new atACCFramework.UserControls.ComboBoxExt();
            this.lblHR = new atACCFramework.UserControls.atLabel();
            this.txtRejectedReason = new atACCFramework.UserControls.TextBoxExt();
            this.lblRejectedReason = new atACCFramework.UserControls.atLabel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.btnLeaveRequest = new atACCFramework.UserControls.atButton();
            this.dtToDate = new atACCFramework.UserControls.atDateTimePicker();
            this.dtFromDate = new atACCFramework.UserControls.atDateTimePicker();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.txtReason = new atACCFramework.UserControls.TextBoxExt();
            this.lblReason = new atACCFramework.UserControls.atLabel();
            this.cmbReportTo = new atACCFramework.UserControls.ComboBoxExt();
            this.lblReportTo = new atACCFramework.UserControls.atLabel();
            this.lblToDate = new atACCFramework.UserControls.atLabel();
            this.lblFromDate = new atACCFramework.UserControls.atLabel();
            this.cmbLeaveType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblLeaveType = new atACCFramework.UserControls.atLabel();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.lblCancelledStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.pnlLeaveApproval.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.Add(this.lblCancelledStatus);
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            this.panel1.Controls.SetChildIndex(this.lblCancelledStatus, 0);
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // pnlLeaveApproval
            // 
            resources.ApplyResources(this.pnlLeaveApproval, "pnlLeaveApproval");
            this.pnlLeaveApproval.BackColor = System.Drawing.SystemColors.Window;
            this.pnlLeaveApproval.Controls.Add(this.lblHR);
            this.pnlLeaveApproval.Controls.Add(this.txtRejectedReason);
            this.pnlLeaveApproval.Controls.Add(this.lblRejectedReason);
            this.pnlLeaveApproval.Controls.Add(this.txtName);
            this.pnlLeaveApproval.Controls.Add(this.btnLeaveRequest);
            this.pnlLeaveApproval.Controls.Add(this.lblStatus);
            this.pnlLeaveApproval.Controls.Add(this.txtReason);
            this.pnlLeaveApproval.Controls.Add(this.lblReason);
            this.pnlLeaveApproval.Controls.Add(this.cmbReportTo);
            this.pnlLeaveApproval.Controls.Add(this.lblReportTo);
            this.pnlLeaveApproval.Controls.Add(this.lblToDate);
            this.pnlLeaveApproval.Controls.Add(this.lblFromDate);
            this.pnlLeaveApproval.Controls.Add(this.lblLeaveType);
            this.pnlLeaveApproval.Controls.Add(this.lblEmployee);
            this.pnlLeaveApproval.Controls.Add(this.lblMandatory1);
            this.pnlLeaveApproval.Controls.Add(this.lblMandatory2);
            this.pnlLeaveApproval.Controls.Add(this.lblMandatory3);
            this.pnlLeaveApproval.Controls.Add(this.lblMandatory4);
            this.pnlLeaveApproval.Controls.Add(this.dtToDate);
            this.pnlLeaveApproval.Controls.Add(this.dtFromDate);
            this.pnlLeaveApproval.Controls.Add(this.cmbStatus);
            this.pnlLeaveApproval.Controls.Add(this.cmbHR);
            this.pnlLeaveApproval.Controls.Add(this.cmbLeaveType);
            this.errProvider.SetError(this.pnlLeaveApproval, resources.GetString("pnlLeaveApproval.Error"));
            this.errProvider.SetIconAlignment(this.pnlLeaveApproval, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlLeaveApproval.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlLeaveApproval, ((int)(resources.GetObject("pnlLeaveApproval.IconPadding"))));
            this.pnlLeaveApproval.Name = "pnlLeaveApproval";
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
            this.cmbHR.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbHR_KeyDown);
            // 
            // lblHR
            // 
            resources.ApplyResources(this.lblHR, "lblHR");
            this.errProvider.SetError(this.lblHR, resources.GetString("lblHR.Error"));
            this.errProvider.SetIconAlignment(this.lblHR, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHR.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHR, ((int)(resources.GetObject("lblHR.IconPadding"))));
            this.lblHR.Name = "lblHR";
            this.lblHR.RequiredField = false;
            // 
            // txtRejectedReason
            // 
            resources.ApplyResources(this.txtRejectedReason, "txtRejectedReason");
            this.txtRejectedReason.BackColor = System.Drawing.SystemColors.Window;
            this.txtRejectedReason.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtRejectedReason, resources.GetString("txtRejectedReason.Error"));
            this.txtRejectedReason.Format = null;
            this.errProvider.SetIconAlignment(this.txtRejectedReason, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtRejectedReason.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtRejectedReason, ((int)(resources.GetObject("txtRejectedReason.IconPadding"))));
            this.txtRejectedReason.isAllowNegative = false;
            this.txtRejectedReason.isAllowSpecialChar = false;
            this.txtRejectedReason.isNumbersOnly = false;
            this.txtRejectedReason.isNumeric = false;
            this.txtRejectedReason.isTouchable = false;
            this.txtRejectedReason.Name = "txtRejectedReason";
            this.txtRejectedReason.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtRejectedReason.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRejectedReason_KeyDown);
            // 
            // lblRejectedReason
            // 
            resources.ApplyResources(this.lblRejectedReason, "lblRejectedReason");
            this.errProvider.SetError(this.lblRejectedReason, resources.GetString("lblRejectedReason.Error"));
            this.errProvider.SetIconAlignment(this.lblRejectedReason, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRejectedReason.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRejectedReason, ((int)(resources.GetObject("lblRejectedReason.IconPadding"))));
            this.lblRejectedReason.Name = "lblRejectedReason";
            this.lblRejectedReason.RequiredField = false;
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
            // btnLeaveRequest
            // 
            resources.ApplyResources(this.btnLeaveRequest, "btnLeaveRequest");
            this.btnLeaveRequest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnLeaveRequest, resources.GetString("btnLeaveRequest.Error"));
            this.btnLeaveRequest.FlatAppearance.BorderSize = 0;
            this.btnLeaveRequest.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnLeaveRequest, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnLeaveRequest.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnLeaveRequest, ((int)(resources.GetObject("btnLeaveRequest.IconPadding"))));
            this.btnLeaveRequest.Name = "btnLeaveRequest";
            this.btnLeaveRequest.UseVisualStyleBackColor = false;
            this.btnLeaveRequest.Click += new System.EventHandler(this.btnLeaveRequest_Click);
            // 
            // dtToDate
            // 
            resources.ApplyResources(this.dtToDate, "dtToDate");
            this.dtToDate.BackColor = System.Drawing.Color.Transparent;
            this.dtToDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtToDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtToDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtToDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtToDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtToDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtToDate.Checked = true;
            this.dtToDate.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtToDate, resources.GetString("dtToDate.Error"));
            this.dtToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtToDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtToDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtToDate, ((int)(resources.GetObject("dtToDate.IconPadding"))));
            this.dtToDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtToDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtToDate.Name = "dtToDate";
            this.dtToDate.Value = new System.DateTime(2020, 10, 8, 16, 15, 15, 436);
            // 
            // dtFromDate
            // 
            resources.ApplyResources(this.dtFromDate, "dtFromDate");
            this.dtFromDate.BackColor = System.Drawing.Color.Transparent;
            this.dtFromDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtFromDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtFromDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtFromDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtFromDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtFromDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtFromDate.Checked = true;
            this.dtFromDate.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtFromDate, resources.GetString("dtFromDate.Error"));
            this.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtFromDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtFromDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtFromDate, ((int)(resources.GetObject("dtFromDate.IconPadding"))));
            this.dtFromDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtFromDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtFromDate.Name = "dtFromDate";
            this.dtFromDate.Value = new System.DateTime(2020, 10, 8, 16, 15, 15, 436);
            // 
            // cmbStatus
            // 
            resources.ApplyResources(this.cmbStatus, "cmbStatus");
            this.cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbStatus.DropDownHeight = 300;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbStatus, resources.GetString("cmbStatus.Error"));
            this.cmbStatus.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbStatus, ((int)(resources.GetObject("cmbStatus.IconPadding"))));
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.SelectedValueChanged += new System.EventHandler(this.cmbStatus_SelectedValueChanged);
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.errProvider.SetError(this.lblStatus, resources.GetString("lblStatus.Error"));
            this.errProvider.SetIconAlignment(this.lblStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblStatus, ((int)(resources.GetObject("lblStatus.IconPadding"))));
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // txtReason
            // 
            resources.ApplyResources(this.txtReason, "txtReason");
            this.txtReason.BackColor = System.Drawing.SystemColors.Window;
            this.txtReason.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtReason, resources.GetString("txtReason.Error"));
            this.txtReason.Format = null;
            this.errProvider.SetIconAlignment(this.txtReason, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtReason.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtReason, ((int)(resources.GetObject("txtReason.IconPadding"))));
            this.txtReason.isAllowNegative = false;
            this.txtReason.isAllowSpecialChar = false;
            this.txtReason.isNumbersOnly = false;
            this.txtReason.isNumeric = false;
            this.txtReason.isTouchable = false;
            this.txtReason.Name = "txtReason";
            this.txtReason.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblReason
            // 
            resources.ApplyResources(this.lblReason, "lblReason");
            this.errProvider.SetError(this.lblReason, resources.GetString("lblReason.Error"));
            this.errProvider.SetIconAlignment(this.lblReason, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblReason.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblReason, ((int)(resources.GetObject("lblReason.IconPadding"))));
            this.lblReason.Name = "lblReason";
            this.lblReason.RequiredField = false;
            // 
            // cmbReportTo
            // 
            resources.ApplyResources(this.cmbReportTo, "cmbReportTo");
            this.cmbReportTo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbReportTo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbReportTo.DropDownHeight = 300;
            this.cmbReportTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbReportTo, resources.GetString("cmbReportTo.Error"));
            this.cmbReportTo.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbReportTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbReportTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbReportTo, ((int)(resources.GetObject("cmbReportTo.IconPadding"))));
            this.cmbReportTo.Name = "cmbReportTo";
            // 
            // lblReportTo
            // 
            resources.ApplyResources(this.lblReportTo, "lblReportTo");
            this.errProvider.SetError(this.lblReportTo, resources.GetString("lblReportTo.Error"));
            this.errProvider.SetIconAlignment(this.lblReportTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblReportTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblReportTo, ((int)(resources.GetObject("lblReportTo.IconPadding"))));
            this.lblReportTo.Name = "lblReportTo";
            this.lblReportTo.RequiredField = false;
            // 
            // lblToDate
            // 
            resources.ApplyResources(this.lblToDate, "lblToDate");
            this.errProvider.SetError(this.lblToDate, resources.GetString("lblToDate.Error"));
            this.errProvider.SetIconAlignment(this.lblToDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblToDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblToDate, ((int)(resources.GetObject("lblToDate.IconPadding"))));
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.RequiredField = false;
            // 
            // lblFromDate
            // 
            resources.ApplyResources(this.lblFromDate, "lblFromDate");
            this.errProvider.SetError(this.lblFromDate, resources.GetString("lblFromDate.Error"));
            this.errProvider.SetIconAlignment(this.lblFromDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblFromDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblFromDate, ((int)(resources.GetObject("lblFromDate.IconPadding"))));
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.RequiredField = false;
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
            // lblLeaveType
            // 
            resources.ApplyResources(this.lblLeaveType, "lblLeaveType");
            this.errProvider.SetError(this.lblLeaveType, resources.GetString("lblLeaveType.Error"));
            this.errProvider.SetIconAlignment(this.lblLeaveType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLeaveType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblLeaveType, ((int)(resources.GetObject("lblLeaveType.IconPadding"))));
            this.lblLeaveType.Name = "lblLeaveType";
            this.lblLeaveType.RequiredField = false;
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
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.errProvider.SetError(this.lblMandatory1, resources.GetString("lblMandatory1.Error"));
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory1, ((int)(resources.GetObject("lblMandatory1.IconPadding"))));
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.errProvider.SetError(this.lblMandatory2, resources.GetString("lblMandatory2.Error"));
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory2, ((int)(resources.GetObject("lblMandatory2.IconPadding"))));
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.errProvider.SetError(this.lblMandatory3, resources.GetString("lblMandatory3.Error"));
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory3, ((int)(resources.GetObject("lblMandatory3.IconPadding"))));
            this.lblMandatory3.Name = "lblMandatory3";
            // 
            // lblMandatory4
            // 
            resources.ApplyResources(this.lblMandatory4, "lblMandatory4");
            this.errProvider.SetError(this.lblMandatory4, resources.GetString("lblMandatory4.Error"));
            this.lblMandatory4.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory4, ((int)(resources.GetObject("lblMandatory4.IconPadding"))));
            this.lblMandatory4.Name = "lblMandatory4";
            // 
            // dtVoucherDate
            // 
            resources.ApplyResources(this.dtVoucherDate, "dtVoucherDate");
            this.dtVoucherDate.BackColor = System.Drawing.Color.Transparent;
            this.dtVoucherDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtVoucherDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtVoucherDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtVoucherDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtVoucherDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtVoucherDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtVoucherDate.Checked = true;
            this.dtVoucherDate.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtVoucherDate, resources.GetString("dtVoucherDate.Error"));
            this.dtVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtVoucherDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtVoucherDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtVoucherDate, ((int)(resources.GetObject("dtVoucherDate.IconPadding"))));
            this.dtVoucherDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtVoucherDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtVoucherDate.Name = "dtVoucherDate";
            this.dtVoucherDate.Value = new System.DateTime(2020, 10, 8, 16, 13, 0, 45);
            // 
            // lblVoucherDate
            // 
            resources.ApplyResources(this.lblVoucherDate, "lblVoucherDate");
            this.errProvider.SetError(this.lblVoucherDate, resources.GetString("lblVoucherDate.Error"));
            this.errProvider.SetIconAlignment(this.lblVoucherDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblVoucherDate, ((int)(resources.GetObject("lblVoucherDate.IconPadding"))));
            this.lblVoucherDate.Name = "lblVoucherDate";
            this.lblVoucherDate.RequiredField = false;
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
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.errProvider.SetError(this.lblVoucherNo, resources.GetString("lblVoucherNo.Error"));
            this.errProvider.SetIconAlignment(this.lblVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblVoucherNo, ((int)(resources.GetObject("lblVoucherNo.IconPadding"))));
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // lblCancelledStatus
            // 
            resources.ApplyResources(this.lblCancelledStatus, "lblCancelledStatus");
            this.lblCancelledStatus.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.lblCancelledStatus, resources.GetString("lblCancelledStatus.Error"));
            this.lblCancelledStatus.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblCancelledStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCancelledStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCancelledStatus, ((int)(resources.GetObject("lblCancelledStatus.IconPadding"))));
            this.lblCancelledStatus.Name = "lblCancelledStatus";
            // 
            // LeaveAprovalView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlLeaveApproval);
            this.Name = "LeaveAprovalView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.LeaveApproveView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.LeaveApproveView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.LeaveApproveView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.LeaveAprovalView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.LeaveApproveView_atAfterEditClick);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.LeaveApproveView_atAfterSave);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.LeaveApproveView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.LeaveAprovalView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.LeaveApproveView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.LeaveApproveView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlLeaveApproval, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlLeaveApproval.ResumeLayout(false);
            this.pnlLeaveApproval.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlLeaveApproval;
        private atACCFramework.UserControls.TextBoxExt txtReason;
        private atACCFramework.UserControls.atLabel lblReason;
        private atACCFramework.UserControls.ComboBoxExt cmbReportTo;
        private atACCFramework.UserControls.atLabel lblReportTo;
        private atACCFramework.UserControls.atLabel lblToDate;
        private atACCFramework.UserControls.atLabel lblFromDate;
        private atACCFramework.UserControls.ComboBoxExt cmbLeaveType;
        private atACCFramework.UserControls.atLabel lblLeaveType;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.atDateTimePicker dtToDate;
        private atACCFramework.UserControls.atDateTimePicker dtFromDate;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.Label lblMandatory4;
        private atACCFramework.UserControls.atButton btnLeaveRequest;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.ComboBoxExt cmbHR;
        private atACCFramework.UserControls.atLabel lblHR;
        private atACCFramework.UserControls.TextBoxExt txtRejectedReason;
        private atACCFramework.UserControls.atLabel lblRejectedReason;
        private System.Windows.Forms.Label lblCancelledStatus;
    }
}