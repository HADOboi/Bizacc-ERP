namespace atACC.CRM.Tasks
{
    partial class frmProductChanges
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProductChanges));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.btnNewStatus = new atACCFramework.UserControls.atButton();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblMandatory7 = new System.Windows.Forms.Label();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.dtClosingOn = new atACCFramework.UserControls.atDateTimePicker();
            this.dtStartFrom = new atACCFramework.UserControls.atDateTimePicker();
            this.lblClosingDate = new atACCFramework.UserControls.atLabel();
            this.lblStartDate = new atACCFramework.UserControls.atLabel();
            this.txtRequiredHour = new atACCFramework.UserControls.TextBoxExt();
            this.txtRequiredDays = new atACCFramework.UserControls.TextBoxExt();
            this.lblQuotedAmount = new atACCFramework.UserControls.atLabel();
            this.txtQuotedAmount = new atACCFramework.UserControls.TextBoxExt();
            this.lblChange = new atACCFramework.UserControls.atLabel();
            this.txtChange = new atACCFramework.UserControls.TextBoxExt();
            this.btnAssignedTo = new atACCFramework.UserControls.atButton();
            this.btnCreateRegisteredBy = new atACCFramework.UserControls.atButton();
            this.cmbAssignedTo = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbRegisteredBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblAssignedTo = new atACCFramework.UserControls.atLabel();
            this.lblRegisteredBy = new atACCFramework.UserControls.atLabel();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.btnChangeType = new atACCFramework.UserControls.atButton();
            this.lblChangeType = new atACCFramework.UserControls.atLabel();
            this.cmbChangeType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.txtParty = new atACCFramework.UserControls.TextBoxExt();
            this.lblParty = new atACCFramework.UserControls.atLabel();
            this.lblProduct = new atACCFramework.UserControls.atLabel();
            this.txtProduct = new atACCFramework.UserControls.TextBoxExt();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.lblCancelStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.Add(this.lblCancelStatus);
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            this.panel1.Controls.SetChildIndex(this.lblCancelStatus, 0);
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.btnNewStatus);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.lblMandatory7);
            this.pnlMain.Controls.Add(this.atLabel3);
            this.pnlMain.Controls.Add(this.atLabel2);
            this.pnlMain.Controls.Add(this.atLabel1);
            this.pnlMain.Controls.Add(this.dtClosingOn);
            this.pnlMain.Controls.Add(this.dtStartFrom);
            this.pnlMain.Controls.Add(this.lblClosingDate);
            this.pnlMain.Controls.Add(this.lblStartDate);
            this.pnlMain.Controls.Add(this.txtRequiredHour);
            this.pnlMain.Controls.Add(this.txtRequiredDays);
            this.pnlMain.Controls.Add(this.lblQuotedAmount);
            this.pnlMain.Controls.Add(this.txtQuotedAmount);
            this.pnlMain.Controls.Add(this.lblChange);
            this.pnlMain.Controls.Add(this.txtChange);
            this.pnlMain.Controls.Add(this.btnAssignedTo);
            this.pnlMain.Controls.Add(this.btnCreateRegisteredBy);
            this.pnlMain.Controls.Add(this.cmbAssignedTo);
            this.pnlMain.Controls.Add(this.cmbRegisteredBy);
            this.pnlMain.Controls.Add(this.lblAssignedTo);
            this.pnlMain.Controls.Add(this.lblRegisteredBy);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.pnlMain.Controls.Add(this.lblMandatory4);
            this.pnlMain.Controls.Add(this.btnChangeType);
            this.pnlMain.Controls.Add(this.lblChangeType);
            this.pnlMain.Controls.Add(this.cmbChangeType);
            this.pnlMain.Controls.Add(this.lblMandatory2);
            this.pnlMain.Controls.Add(this.txtParty);
            this.pnlMain.Controls.Add(this.lblParty);
            this.pnlMain.Controls.Add(this.lblProduct);
            this.pnlMain.Controls.Add(this.txtProduct);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // btnNewStatus
            // 
            resources.ApplyResources(this.btnNewStatus, "btnNewStatus");
            this.btnNewStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnNewStatus, resources.GetString("btnNewStatus.Error"));
            this.btnNewStatus.FlatAppearance.BorderSize = 0;
            this.btnNewStatus.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnNewStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnNewStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnNewStatus, ((int)(resources.GetObject("btnNewStatus.IconPadding"))));
            this.btnNewStatus.Name = "btnNewStatus";
            this.btnNewStatus.TabStop = false;
            this.btnNewStatus.Tag = "";
            this.btnNewStatus.UseVisualStyleBackColor = false;
            this.btnNewStatus.Click += new System.EventHandler(this.btnNewStatus_Click);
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
            this.cmbStatus.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbStatus_KeyDown);
            // 
            // lblMandatory7
            // 
            resources.ApplyResources(this.lblMandatory7, "lblMandatory7");
            this.errProvider.SetError(this.lblMandatory7, resources.GetString("lblMandatory7.Error"));
            this.lblMandatory7.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory7, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory7.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory7, ((int)(resources.GetObject("lblMandatory7.IconPadding"))));
            this.lblMandatory7.Name = "lblMandatory7";
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.errProvider.SetError(this.atLabel3, resources.GetString("atLabel3.Error"));
            this.errProvider.SetIconAlignment(this.atLabel3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel3, ((int)(resources.GetObject("atLabel3.IconPadding"))));
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.errProvider.SetError(this.atLabel2, resources.GetString("atLabel2.Error"));
            this.errProvider.SetIconAlignment(this.atLabel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel2, ((int)(resources.GetObject("atLabel2.IconPadding"))));
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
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
            // dtClosingOn
            // 
            resources.ApplyResources(this.dtClosingOn, "dtClosingOn");
            this.dtClosingOn.BackColor = System.Drawing.Color.Transparent;
            this.dtClosingOn.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtClosingOn.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtClosingOn.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtClosingOn.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtClosingOn.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtClosingOn.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtClosingOn.Checked = true;
            this.dtClosingOn.DisableCheckingFinancialPeriod = true;
            this.dtClosingOn.DisbaleDateTimeFormat = false;
            this.dtClosingOn.DisbaleShortDateTimeFormat = false;
            this.errProvider.SetError(this.dtClosingOn, resources.GetString("dtClosingOn.Error"));
            this.dtClosingOn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtClosingOn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtClosingOn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtClosingOn, ((int)(resources.GetObject("dtClosingOn.IconPadding"))));
            this.dtClosingOn.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtClosingOn.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtClosingOn.Name = "dtClosingOn";
            this.dtClosingOn.TabStop = false;
            this.dtClosingOn.Value = new System.DateTime(2019, 5, 21, 10, 14, 19, 592);
            // 
            // dtStartFrom
            // 
            resources.ApplyResources(this.dtStartFrom, "dtStartFrom");
            this.dtStartFrom.BackColor = System.Drawing.Color.Transparent;
            this.dtStartFrom.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtStartFrom.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtStartFrom.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtStartFrom.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtStartFrom.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtStartFrom.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtStartFrom.Checked = true;
            this.dtStartFrom.DisableCheckingFinancialPeriod = true;
            this.dtStartFrom.DisbaleDateTimeFormat = false;
            this.dtStartFrom.DisbaleShortDateTimeFormat = false;
            this.errProvider.SetError(this.dtStartFrom, resources.GetString("dtStartFrom.Error"));
            this.dtStartFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtStartFrom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtStartFrom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtStartFrom, ((int)(resources.GetObject("dtStartFrom.IconPadding"))));
            this.dtStartFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtStartFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtStartFrom.Name = "dtStartFrom";
            this.dtStartFrom.TabStop = false;
            this.dtStartFrom.Value = new System.DateTime(2019, 5, 21, 10, 14, 19, 592);
            // 
            // lblClosingDate
            // 
            resources.ApplyResources(this.lblClosingDate, "lblClosingDate");
            this.errProvider.SetError(this.lblClosingDate, resources.GetString("lblClosingDate.Error"));
            this.errProvider.SetIconAlignment(this.lblClosingDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblClosingDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblClosingDate, ((int)(resources.GetObject("lblClosingDate.IconPadding"))));
            this.lblClosingDate.Name = "lblClosingDate";
            this.lblClosingDate.RequiredField = false;
            // 
            // lblStartDate
            // 
            resources.ApplyResources(this.lblStartDate, "lblStartDate");
            this.errProvider.SetError(this.lblStartDate, resources.GetString("lblStartDate.Error"));
            this.errProvider.SetIconAlignment(this.lblStartDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStartDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblStartDate, ((int)(resources.GetObject("lblStartDate.IconPadding"))));
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.RequiredField = false;
            // 
            // txtRequiredHour
            // 
            resources.ApplyResources(this.txtRequiredHour, "txtRequiredHour");
            this.txtRequiredHour.BackColor = System.Drawing.SystemColors.Window;
            this.txtRequiredHour.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtRequiredHour, resources.GetString("txtRequiredHour.Error"));
            this.txtRequiredHour.Format = null;
            this.errProvider.SetIconAlignment(this.txtRequiredHour, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtRequiredHour.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtRequiredHour, ((int)(resources.GetObject("txtRequiredHour.IconPadding"))));
            this.txtRequiredHour.isAllowNegative = false;
            this.txtRequiredHour.isAllowSpecialChar = false;
            this.txtRequiredHour.isNumbersOnly = true;
            this.txtRequiredHour.isNumeric = true;
            this.txtRequiredHour.isTouchable = false;
            this.txtRequiredHour.Name = "txtRequiredHour";
            this.txtRequiredHour.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtRequiredHour.Validated += new System.EventHandler(this.txtRequiredHour_Validated);
            // 
            // txtRequiredDays
            // 
            resources.ApplyResources(this.txtRequiredDays, "txtRequiredDays");
            this.txtRequiredDays.BackColor = System.Drawing.SystemColors.Window;
            this.txtRequiredDays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtRequiredDays, resources.GetString("txtRequiredDays.Error"));
            this.txtRequiredDays.Format = null;
            this.errProvider.SetIconAlignment(this.txtRequiredDays, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtRequiredDays.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtRequiredDays, ((int)(resources.GetObject("txtRequiredDays.IconPadding"))));
            this.txtRequiredDays.isAllowNegative = false;
            this.txtRequiredDays.isAllowSpecialChar = false;
            this.txtRequiredDays.isNumbersOnly = true;
            this.txtRequiredDays.isNumeric = true;
            this.txtRequiredDays.isTouchable = false;
            this.txtRequiredDays.Name = "txtRequiredDays";
            this.txtRequiredDays.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblQuotedAmount
            // 
            resources.ApplyResources(this.lblQuotedAmount, "lblQuotedAmount");
            this.errProvider.SetError(this.lblQuotedAmount, resources.GetString("lblQuotedAmount.Error"));
            this.errProvider.SetIconAlignment(this.lblQuotedAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblQuotedAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblQuotedAmount, ((int)(resources.GetObject("lblQuotedAmount.IconPadding"))));
            this.lblQuotedAmount.Name = "lblQuotedAmount";
            this.lblQuotedAmount.RequiredField = false;
            // 
            // txtQuotedAmount
            // 
            this.txtQuotedAmount.AcceptsReturn = true;
            resources.ApplyResources(this.txtQuotedAmount, "txtQuotedAmount");
            this.txtQuotedAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtQuotedAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtQuotedAmount, resources.GetString("txtQuotedAmount.Error"));
            this.txtQuotedAmount.Format = null;
            this.errProvider.SetIconAlignment(this.txtQuotedAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtQuotedAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtQuotedAmount, ((int)(resources.GetObject("txtQuotedAmount.IconPadding"))));
            this.txtQuotedAmount.isAllowNegative = false;
            this.txtQuotedAmount.isAllowSpecialChar = false;
            this.txtQuotedAmount.isNumbersOnly = false;
            this.txtQuotedAmount.isNumeric = true;
            this.txtQuotedAmount.isTouchable = false;
            this.txtQuotedAmount.Name = "txtQuotedAmount";
            this.txtQuotedAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblChange
            // 
            resources.ApplyResources(this.lblChange, "lblChange");
            this.errProvider.SetError(this.lblChange, resources.GetString("lblChange.Error"));
            this.errProvider.SetIconAlignment(this.lblChange, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblChange.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblChange, ((int)(resources.GetObject("lblChange.IconPadding"))));
            this.lblChange.Name = "lblChange";
            this.lblChange.RequiredField = false;
            // 
            // txtChange
            // 
            resources.ApplyResources(this.txtChange, "txtChange");
            this.txtChange.BackColor = System.Drawing.SystemColors.Window;
            this.txtChange.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtChange, resources.GetString("txtChange.Error"));
            this.txtChange.Format = null;
            this.errProvider.SetIconAlignment(this.txtChange, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtChange.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtChange, ((int)(resources.GetObject("txtChange.IconPadding"))));
            this.txtChange.isAllowNegative = false;
            this.txtChange.isAllowSpecialChar = false;
            this.txtChange.isNumbersOnly = false;
            this.txtChange.isNumeric = false;
            this.txtChange.isTouchable = false;
            this.txtChange.Name = "txtChange";
            this.txtChange.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnAssignedTo
            // 
            resources.ApplyResources(this.btnAssignedTo, "btnAssignedTo");
            this.btnAssignedTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnAssignedTo, resources.GetString("btnAssignedTo.Error"));
            this.btnAssignedTo.FlatAppearance.BorderSize = 0;
            this.btnAssignedTo.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnAssignedTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnAssignedTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnAssignedTo, ((int)(resources.GetObject("btnAssignedTo.IconPadding"))));
            this.btnAssignedTo.Name = "btnAssignedTo";
            this.btnAssignedTo.TabStop = false;
            this.btnAssignedTo.Tag = "";
            this.btnAssignedTo.UseVisualStyleBackColor = false;
            this.btnAssignedTo.Click += new System.EventHandler(this.btnAssignedTo_Click);
            // 
            // btnCreateRegisteredBy
            // 
            resources.ApplyResources(this.btnCreateRegisteredBy, "btnCreateRegisteredBy");
            this.btnCreateRegisteredBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnCreateRegisteredBy, resources.GetString("btnCreateRegisteredBy.Error"));
            this.btnCreateRegisteredBy.FlatAppearance.BorderSize = 0;
            this.btnCreateRegisteredBy.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnCreateRegisteredBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCreateRegisteredBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnCreateRegisteredBy, ((int)(resources.GetObject("btnCreateRegisteredBy.IconPadding"))));
            this.btnCreateRegisteredBy.Name = "btnCreateRegisteredBy";
            this.btnCreateRegisteredBy.TabStop = false;
            this.btnCreateRegisteredBy.Tag = "";
            this.btnCreateRegisteredBy.UseVisualStyleBackColor = false;
            this.btnCreateRegisteredBy.Click += new System.EventHandler(this.btnCreateRegisteredBy_Click);
            // 
            // cmbAssignedTo
            // 
            resources.ApplyResources(this.cmbAssignedTo, "cmbAssignedTo");
            this.cmbAssignedTo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAssignedTo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAssignedTo.DropDownHeight = 300;
            this.cmbAssignedTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbAssignedTo, resources.GetString("cmbAssignedTo.Error"));
            this.cmbAssignedTo.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAssignedTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAssignedTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAssignedTo, ((int)(resources.GetObject("cmbAssignedTo.IconPadding"))));
            this.cmbAssignedTo.Name = "cmbAssignedTo";
            // 
            // cmbRegisteredBy
            // 
            resources.ApplyResources(this.cmbRegisteredBy, "cmbRegisteredBy");
            this.cmbRegisteredBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRegisteredBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRegisteredBy.DropDownHeight = 300;
            this.cmbRegisteredBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbRegisteredBy, resources.GetString("cmbRegisteredBy.Error"));
            this.cmbRegisteredBy.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbRegisteredBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbRegisteredBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbRegisteredBy, ((int)(resources.GetObject("cmbRegisteredBy.IconPadding"))));
            this.cmbRegisteredBy.Name = "cmbRegisteredBy";
            // 
            // lblAssignedTo
            // 
            resources.ApplyResources(this.lblAssignedTo, "lblAssignedTo");
            this.errProvider.SetError(this.lblAssignedTo, resources.GetString("lblAssignedTo.Error"));
            this.errProvider.SetIconAlignment(this.lblAssignedTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAssignedTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAssignedTo, ((int)(resources.GetObject("lblAssignedTo.IconPadding"))));
            this.lblAssignedTo.Name = "lblAssignedTo";
            this.lblAssignedTo.RequiredField = false;
            // 
            // lblRegisteredBy
            // 
            resources.ApplyResources(this.lblRegisteredBy, "lblRegisteredBy");
            this.errProvider.SetError(this.lblRegisteredBy, resources.GetString("lblRegisteredBy.Error"));
            this.errProvider.SetIconAlignment(this.lblRegisteredBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRegisteredBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRegisteredBy, ((int)(resources.GetObject("lblRegisteredBy.IconPadding"))));
            this.lblRegisteredBy.Name = "lblRegisteredBy";
            this.lblRegisteredBy.RequiredField = false;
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
            // btnChangeType
            // 
            resources.ApplyResources(this.btnChangeType, "btnChangeType");
            this.btnChangeType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnChangeType, resources.GetString("btnChangeType.Error"));
            this.btnChangeType.FlatAppearance.BorderSize = 0;
            this.btnChangeType.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnChangeType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnChangeType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnChangeType, ((int)(resources.GetObject("btnChangeType.IconPadding"))));
            this.btnChangeType.Name = "btnChangeType";
            this.btnChangeType.TabStop = false;
            this.btnChangeType.Tag = "";
            this.btnChangeType.UseVisualStyleBackColor = false;
            this.btnChangeType.Click += new System.EventHandler(this.btnChangeType_Click);
            // 
            // lblChangeType
            // 
            resources.ApplyResources(this.lblChangeType, "lblChangeType");
            this.errProvider.SetError(this.lblChangeType, resources.GetString("lblChangeType.Error"));
            this.errProvider.SetIconAlignment(this.lblChangeType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblChangeType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblChangeType, ((int)(resources.GetObject("lblChangeType.IconPadding"))));
            this.lblChangeType.Name = "lblChangeType";
            this.lblChangeType.RequiredField = false;
            // 
            // cmbChangeType
            // 
            resources.ApplyResources(this.cmbChangeType, "cmbChangeType");
            this.cmbChangeType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbChangeType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbChangeType.DropDownHeight = 300;
            this.cmbChangeType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbChangeType, resources.GetString("cmbChangeType.Error"));
            this.cmbChangeType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbChangeType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbChangeType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbChangeType, ((int)(resources.GetObject("cmbChangeType.IconPadding"))));
            this.cmbChangeType.Name = "cmbChangeType";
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
            // txtParty
            // 
            resources.ApplyResources(this.txtParty, "txtParty");
            this.txtParty.BackColor = System.Drawing.SystemColors.Window;
            this.txtParty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtParty, resources.GetString("txtParty.Error"));
            this.txtParty.Format = null;
            this.errProvider.SetIconAlignment(this.txtParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtParty, ((int)(resources.GetObject("txtParty.IconPadding"))));
            this.txtParty.isAllowNegative = false;
            this.txtParty.isAllowSpecialChar = false;
            this.txtParty.isNumbersOnly = false;
            this.txtParty.isNumeric = false;
            this.txtParty.isTouchable = false;
            this.txtParty.Name = "txtParty";
            this.txtParty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtParty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtParty_KeyPress);
            // 
            // lblParty
            // 
            resources.ApplyResources(this.lblParty, "lblParty");
            this.errProvider.SetError(this.lblParty, resources.GetString("lblParty.Error"));
            this.errProvider.SetIconAlignment(this.lblParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblParty, ((int)(resources.GetObject("lblParty.IconPadding"))));
            this.lblParty.Name = "lblParty";
            this.lblParty.RequiredField = false;
            // 
            // lblProduct
            // 
            resources.ApplyResources(this.lblProduct, "lblProduct");
            this.errProvider.SetError(this.lblProduct, resources.GetString("lblProduct.Error"));
            this.errProvider.SetIconAlignment(this.lblProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblProduct, ((int)(resources.GetObject("lblProduct.IconPadding"))));
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.RequiredField = false;
            // 
            // txtProduct
            // 
            resources.ApplyResources(this.txtProduct, "txtProduct");
            this.txtProduct.BackColor = System.Drawing.SystemColors.Window;
            this.txtProduct.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtProduct, resources.GetString("txtProduct.Error"));
            this.txtProduct.Format = null;
            this.errProvider.SetIconAlignment(this.txtProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtProduct, ((int)(resources.GetObject("txtProduct.IconPadding"))));
            this.txtProduct.isAllowNegative = false;
            this.txtProduct.isAllowSpecialChar = false;
            this.txtProduct.isNumbersOnly = false;
            this.txtProduct.isNumeric = false;
            this.txtProduct.isTouchable = false;
            this.txtProduct.Name = "txtProduct";
            this.txtProduct.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProduct.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProduct_KeyPress);
            // 
            // lblCustomer
            // 
            resources.ApplyResources(this.lblCustomer, "lblCustomer");
            this.errProvider.SetError(this.lblCustomer, resources.GetString("lblCustomer.Error"));
            this.errProvider.SetIconAlignment(this.lblCustomer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCustomer.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCustomer, ((int)(resources.GetObject("lblCustomer.IconPadding"))));
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.RequiredField = false;
            // 
            // txtCustomer
            // 
            resources.ApplyResources(this.txtCustomer, "txtCustomer");
            this.txtCustomer.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtCustomer, resources.GetString("txtCustomer.Error"));
            this.txtCustomer.Format = null;
            this.errProvider.SetIconAlignment(this.txtCustomer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCustomer.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCustomer, ((int)(resources.GetObject("txtCustomer.IconPadding"))));
            this.txtCustomer.isAllowNegative = false;
            this.txtCustomer.isAllowSpecialChar = false;
            this.txtCustomer.isNumbersOnly = false;
            this.txtCustomer.isNumeric = false;
            this.txtCustomer.isTouchable = false;
            this.txtCustomer.Name = "txtCustomer";
            this.txtCustomer.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            this.dtVoucherDate.DisableCheckingFinancialPeriod = false;
            this.dtVoucherDate.DisbaleDateTimeFormat = false;
            this.dtVoucherDate.DisbaleShortDateTimeFormat = false;
            this.errProvider.SetError(this.dtVoucherDate, resources.GetString("dtVoucherDate.Error"));
            this.dtVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtVoucherDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtVoucherDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtVoucherDate, ((int)(resources.GetObject("dtVoucherDate.IconPadding"))));
            this.dtVoucherDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtVoucherDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtVoucherDate.Name = "dtVoucherDate";
            this.dtVoucherDate.TabStop = false;
            this.dtVoucherDate.Value = new System.DateTime(2019, 5, 21, 10, 14, 19, 592);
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
            // lblVoucherDate
            // 
            resources.ApplyResources(this.lblVoucherDate, "lblVoucherDate");
            this.errProvider.SetError(this.lblVoucherDate, resources.GetString("lblVoucherDate.Error"));
            this.errProvider.SetIconAlignment(this.lblVoucherDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblVoucherDate, ((int)(resources.GetObject("lblVoucherDate.IconPadding"))));
            this.lblVoucherDate.Name = "lblVoucherDate";
            this.lblVoucherDate.RequiredField = false;
            // 
            // lblCancelStatus
            // 
            resources.ApplyResources(this.lblCancelStatus, "lblCancelStatus");
            this.lblCancelStatus.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.lblCancelStatus, resources.GetString("lblCancelStatus.Error"));
            this.lblCancelStatus.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblCancelStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCancelStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCancelStatus, ((int)(resources.GetObject("lblCancelStatus.IconPadding"))));
            this.lblCancelStatus.Name = "lblCancelStatus";
            // 
            // frmProductChanges
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmProductChanges";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.frmProductChanges_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.frmProductChanges_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.frmProductChanges_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.frmProductChanges_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.frmProductChanges_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.frmProductChanges_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.frmProductChanges_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.frmProductChanges_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmProductChanges_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.frmProductChanges_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.frmProductChanges_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblChange;
        private atACCFramework.UserControls.TextBoxExt txtChange;
        private atACCFramework.UserControls.atButton btnAssignedTo;
        private atACCFramework.UserControls.atButton btnCreateRegisteredBy;
        private atACCFramework.UserControls.ComboBoxExt cmbAssignedTo;
        private atACCFramework.UserControls.ComboBoxExt cmbRegisteredBy;
        private atACCFramework.UserControls.atLabel lblAssignedTo;
        private atACCFramework.UserControls.atLabel lblRegisteredBy;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.Label lblMandatory4;
        private atACCFramework.UserControls.atButton btnChangeType;
        private atACCFramework.UserControls.atLabel lblChangeType;
        private atACCFramework.UserControls.ComboBoxExt cmbChangeType;
        private System.Windows.Forms.Label lblMandatory2;
        private atACCFramework.UserControls.TextBoxExt txtParty;
        private atACCFramework.UserControls.atLabel lblParty;
        private atACCFramework.UserControls.atLabel lblProduct;
        private atACCFramework.UserControls.TextBoxExt txtProduct;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.atLabel lblQuotedAmount;
        private atACCFramework.UserControls.TextBoxExt txtQuotedAmount;
        private atACCFramework.UserControls.TextBoxExt txtRequiredHour;
        private atACCFramework.UserControls.TextBoxExt txtRequiredDays;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atDateTimePicker dtClosingOn;
        private atACCFramework.UserControls.atDateTimePicker dtStartFrom;
        private atACCFramework.UserControls.atLabel lblClosingDate;
        private atACCFramework.UserControls.atLabel lblStartDate;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private System.Windows.Forms.Label lblMandatory7;
        private atACCFramework.UserControls.atButton btnNewStatus;
        private System.Windows.Forms.Label lblCancelStatus;
        private System.Windows.Forms.Label lblMandatory1;
    }
}