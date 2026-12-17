namespace atACC.Payroll
{
    partial class RelieveApprovalView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RelieveApprovalView));
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.pnlLeaveApproval = new atACCFramework.UserControls.atPanel();
            this.txtRejectedReason = new atACCFramework.UserControls.TextBoxExt();
            this.lblRejectedReason = new atACCFramework.UserControls.atLabel();
            this.cmbHR = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.btnRelieveRequest = new atACCFramework.UserControls.atButton();
            this.dtRelieveDate = new atACCFramework.UserControls.atDateTimePicker();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.txtReason = new atACCFramework.UserControls.TextBoxExt();
            this.lblReason = new atACCFramework.UserControls.atLabel();
            this.cmbReportTo = new atACCFramework.UserControls.ComboBoxExt();
            this.lblReportTo = new atACCFramework.UserControls.atLabel();
            this.lblRelieveDate = new atACCFramework.UserControls.atLabel();
            this.cmRelieveType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblRelieveType = new atACCFramework.UserControls.atLabel();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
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
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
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
            // pnlLeaveApproval
            // 
            resources.ApplyResources(this.pnlLeaveApproval, "pnlLeaveApproval");
            this.pnlLeaveApproval.BackColor = System.Drawing.SystemColors.Window;
            this.pnlLeaveApproval.Controls.Add(this.txtRejectedReason);
            this.pnlLeaveApproval.Controls.Add(this.lblRejectedReason);
            this.pnlLeaveApproval.Controls.Add(this.cmbHR);
            this.pnlLeaveApproval.Controls.Add(this.atLabel1);
            this.pnlLeaveApproval.Controls.Add(this.btnRelieveRequest);
            this.pnlLeaveApproval.Controls.Add(this.dtRelieveDate);
            this.pnlLeaveApproval.Controls.Add(this.cmbStatus);
            this.pnlLeaveApproval.Controls.Add(this.lblStatus);
            this.pnlLeaveApproval.Controls.Add(this.lblReason);
            this.pnlLeaveApproval.Controls.Add(this.lblReportTo);
            this.pnlLeaveApproval.Controls.Add(this.lblRelieveDate);
            this.pnlLeaveApproval.Controls.Add(this.lblRelieveType);
            this.pnlLeaveApproval.Controls.Add(this.lblEmployee);
            this.pnlLeaveApproval.Controls.Add(this.lblMandatory1);
            this.pnlLeaveApproval.Controls.Add(this.lblMandatory2);
            this.pnlLeaveApproval.Controls.Add(this.lblMandatory3);
            this.pnlLeaveApproval.Controls.Add(this.txtName);
            this.pnlLeaveApproval.Controls.Add(this.txtReason);
            this.pnlLeaveApproval.Controls.Add(this.cmRelieveType);
            this.pnlLeaveApproval.Controls.Add(this.cmbReportTo);
            this.errProvider.SetError(this.pnlLeaveApproval, resources.GetString("pnlLeaveApproval.Error"));
            this.errProvider.SetIconAlignment(this.pnlLeaveApproval, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlLeaveApproval.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlLeaveApproval, ((int)(resources.GetObject("pnlLeaveApproval.IconPadding"))));
            this.pnlLeaveApproval.Name = "pnlLeaveApproval";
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
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errProvider.SetError(this.atLabel1, resources.GetString("atLabel1.Error"));
            this.errProvider.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel1, ((int)(resources.GetObject("atLabel1.IconPadding"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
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
            // btnRelieveRequest
            // 
            resources.ApplyResources(this.btnRelieveRequest, "btnRelieveRequest");
            this.btnRelieveRequest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnRelieveRequest, resources.GetString("btnRelieveRequest.Error"));
            this.btnRelieveRequest.FlatAppearance.BorderSize = 0;
            this.btnRelieveRequest.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnRelieveRequest, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnRelieveRequest.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnRelieveRequest, ((int)(resources.GetObject("btnRelieveRequest.IconPadding"))));
            this.btnRelieveRequest.Name = "btnRelieveRequest";
            this.btnRelieveRequest.UseVisualStyleBackColor = false;
            this.btnRelieveRequest.Click += new System.EventHandler(this.btnRelieveRequest_Click);
            // 
            // dtRelieveDate
            // 
            resources.ApplyResources(this.dtRelieveDate, "dtRelieveDate");
            this.dtRelieveDate.BackColor = System.Drawing.Color.Transparent;
            this.dtRelieveDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtRelieveDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtRelieveDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtRelieveDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtRelieveDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtRelieveDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtRelieveDate.Checked = true;
            this.dtRelieveDate.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtRelieveDate, resources.GetString("dtRelieveDate.Error"));
            this.dtRelieveDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtRelieveDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtRelieveDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtRelieveDate, ((int)(resources.GetObject("dtRelieveDate.IconPadding"))));
            this.dtRelieveDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtRelieveDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtRelieveDate.Name = "dtRelieveDate";
            this.dtRelieveDate.Value = new System.DateTime(2020, 10, 8, 16, 15, 15, 436);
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
            // lblRelieveDate
            // 
            resources.ApplyResources(this.lblRelieveDate, "lblRelieveDate");
            this.errProvider.SetError(this.lblRelieveDate, resources.GetString("lblRelieveDate.Error"));
            this.errProvider.SetIconAlignment(this.lblRelieveDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRelieveDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRelieveDate, ((int)(resources.GetObject("lblRelieveDate.IconPadding"))));
            this.lblRelieveDate.Name = "lblRelieveDate";
            this.lblRelieveDate.RequiredField = false;
            // 
            // cmRelieveType
            // 
            resources.ApplyResources(this.cmRelieveType, "cmRelieveType");
            this.cmRelieveType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmRelieveType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmRelieveType.DropDownHeight = 300;
            this.cmRelieveType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmRelieveType, resources.GetString("cmRelieveType.Error"));
            this.cmRelieveType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmRelieveType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmRelieveType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmRelieveType, ((int)(resources.GetObject("cmRelieveType.IconPadding"))));
            this.cmRelieveType.Name = "cmRelieveType";
            // 
            // lblRelieveType
            // 
            resources.ApplyResources(this.lblRelieveType, "lblRelieveType");
            this.errProvider.SetError(this.lblRelieveType, resources.GetString("lblRelieveType.Error"));
            this.errProvider.SetIconAlignment(this.lblRelieveType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRelieveType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRelieveType, ((int)(resources.GetObject("lblRelieveType.IconPadding"))));
            this.lblRelieveType.Name = "lblRelieveType";
            this.lblRelieveType.RequiredField = false;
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
            // RelieveApprovalView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlLeaveApproval);
            this.Name = "RelieveApprovalView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.RelieveApprovalView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.RelieveApprovalView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.RelieveApprovalView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.RelieveApprovalView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.RelieveApprovalView_atAfterEditClick);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.RelieveApprovalView_atAfterSave);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.RelieveApprovalView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.RelieveApprovalView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.RelieveApprovalView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.RelieveApprovalView_atBeforeSearch);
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

        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNo;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atPanel pnlLeaveApproval;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.atButton btnRelieveRequest;
        private atACCFramework.UserControls.atDateTimePicker dtRelieveDate;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.TextBoxExt txtReason;
        private atACCFramework.UserControls.atLabel lblReason;
        private atACCFramework.UserControls.ComboBoxExt cmbReportTo;
        private atACCFramework.UserControls.atLabel lblReportTo;
        private atACCFramework.UserControls.atLabel lblRelieveDate;
        private atACCFramework.UserControls.ComboBoxExt cmRelieveType;
        private atACCFramework.UserControls.atLabel lblRelieveType;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory3;
        private atACCFramework.UserControls.ComboBoxExt cmbHR;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtRejectedReason;
        private atACCFramework.UserControls.atLabel lblRejectedReason;
        private System.Windows.Forms.Label lblCancelledStatus;
    }
}