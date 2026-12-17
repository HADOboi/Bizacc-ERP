namespace atACC.Payroll
{
    partial class RelieveRequestView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RelieveRequestView));
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.pnlCommon = new atACCFramework.UserControls.atPanel();
            this.cmbHR = new atACCFramework.UserControls.ComboBoxExt();
            this.lblHR = new atACCFramework.UserControls.atLabel();
            this.txtRejectedReason = new atACCFramework.UserControls.TextBoxExt();
            this.lblRejectedReason = new atACCFramework.UserControls.atLabel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.dtRelieveDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.lblLeaveType = new atACCFramework.UserControls.atLabel();
            this.cmRelieveType = new atACCFramework.UserControls.ComboBoxExt();
            this.txtReason = new atACCFramework.UserControls.TextBoxExt();
            this.lblRelievingDate = new atACCFramework.UserControls.atLabel();
            this.lblReason = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbReportTo = new atACCFramework.UserControls.ComboBoxExt();
            this.lblReportTo = new atACCFramework.UserControls.atLabel();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblCancelledStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.pnlCommon.SuspendLayout();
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
            this.txtVoucherNo.Validated += new System.EventHandler(this.txtVoucherNo_Validated);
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
            this.dtVoucherDate.Value = new System.DateTime(2020, 10, 8, 20, 6, 0, 691);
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
            // pnlCommon
            // 
            resources.ApplyResources(this.pnlCommon, "pnlCommon");
            this.pnlCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCommon.Controls.Add(this.cmbHR);
            this.pnlCommon.Controls.Add(this.lblHR);
            this.pnlCommon.Controls.Add(this.txtRejectedReason);
            this.pnlCommon.Controls.Add(this.lblRejectedReason);
            this.pnlCommon.Controls.Add(this.dtRelieveDate);
            this.pnlCommon.Controls.Add(this.lblEmployee);
            this.pnlCommon.Controls.Add(this.lblLeaveType);
            this.pnlCommon.Controls.Add(this.lblRelievingDate);
            this.pnlCommon.Controls.Add(this.lblReason);
            this.pnlCommon.Controls.Add(this.cmbStatus);
            this.pnlCommon.Controls.Add(this.lblStatus);
            this.pnlCommon.Controls.Add(this.lblReportTo);
            this.pnlCommon.Controls.Add(this.lblMandatory1);
            this.pnlCommon.Controls.Add(this.lblMandatory2);
            this.pnlCommon.Controls.Add(this.lblMandatory3);
            this.pnlCommon.Controls.Add(this.txtName);
            this.pnlCommon.Controls.Add(this.cmRelieveType);
            this.pnlCommon.Controls.Add(this.txtReason);
            this.pnlCommon.Controls.Add(this.cmbReportTo);
            this.errProvider.SetError(this.pnlCommon, resources.GetString("pnlCommon.Error"));
            this.errProvider.SetIconAlignment(this.pnlCommon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlCommon.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlCommon, ((int)(resources.GetObject("pnlCommon.IconPadding"))));
            this.pnlCommon.Name = "pnlCommon";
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
            this.dtRelieveDate.Value = new System.DateTime(2020, 10, 8, 20, 6, 0, 691);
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
            // lblLeaveType
            // 
            resources.ApplyResources(this.lblLeaveType, "lblLeaveType");
            this.errProvider.SetError(this.lblLeaveType, resources.GetString("lblLeaveType.Error"));
            this.errProvider.SetIconAlignment(this.lblLeaveType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLeaveType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblLeaveType, ((int)(resources.GetObject("lblLeaveType.IconPadding"))));
            this.lblLeaveType.Name = "lblLeaveType";
            this.lblLeaveType.RequiredField = false;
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
            this.txtReason.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtReason_KeyDown);
            // 
            // lblRelievingDate
            // 
            resources.ApplyResources(this.lblRelievingDate, "lblRelievingDate");
            this.errProvider.SetError(this.lblRelievingDate, resources.GetString("lblRelievingDate.Error"));
            this.errProvider.SetIconAlignment(this.lblRelievingDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRelievingDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRelievingDate, ((int)(resources.GetObject("lblRelievingDate.IconPadding"))));
            this.lblRelievingDate.Name = "lblRelievingDate";
            this.lblRelievingDate.RequiredField = false;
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
            // RelieveRequestView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCommon);
            this.Name = "RelieveRequestView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.RelieveRequestView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.RelieveRequestView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.RelieveRequestView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.RelieveRequestView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.RelieveRequestView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.RelieveRequestView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.RelieveRequestView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.RelieveRequestView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.RelieveRequestView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.RelieveRequestView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.RelieveRequestView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.RelieveRequestView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlCommon, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlCommon.ResumeLayout(false);
            this.pnlCommon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNo;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.atPanel pnlCommon;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.atDateTimePicker dtRelieveDate;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private atACCFramework.UserControls.atLabel lblLeaveType;
        private atACCFramework.UserControls.ComboBoxExt cmRelieveType;
        private atACCFramework.UserControls.TextBoxExt txtReason;
        private atACCFramework.UserControls.atLabel lblRelievingDate;
        private atACCFramework.UserControls.atLabel lblReason;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbReportTo;
        private atACCFramework.UserControls.atLabel lblReportTo;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory3;
        private atACCFramework.UserControls.TextBoxExt txtRejectedReason;
        private atACCFramework.UserControls.atLabel lblRejectedReason;
        private atACCFramework.UserControls.ComboBoxExt cmbHR;
        private atACCFramework.UserControls.atLabel lblHR;
        private System.Windows.Forms.Label lblCancelledStatus;
    }
}