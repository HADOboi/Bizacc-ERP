namespace atACC.CRM.Tasks
{
    partial class frmMeeting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMeeting));
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.btnNewStatus = new atACCFramework.UserControls.atButton();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.label1 = new System.Windows.Forms.Label();
            this.lblRemarks = new atACCFramework.UserControls.atLabel();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.lblParticipants = new atACCFramework.UserControls.atLabel();
            this.txtParticipants = new atACCFramework.UserControls.TextBoxExt();
            this.lblOutComePoints = new atACCFramework.UserControls.atLabel();
            this.txtOutcomePoints = new atACCFramework.UserControls.TextBoxExt();
            this.txtMeetingPoints = new atACCFramework.UserControls.TextBoxExt();
            this.lblMeetingPoints = new atACCFramework.UserControls.atLabel();
            this.btnCreateHandledBy = new atACCFramework.UserControls.atButton();
            this.btnCreateRegisteredBy = new atACCFramework.UserControls.atButton();
            this.cmbHandledBy = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbRegisteredBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblHandledBy = new atACCFramework.UserControls.atLabel();
            this.lblRegisteredBy = new atACCFramework.UserControls.atLabel();
            this.lblRelatedTo = new atACCFramework.UserControls.atLabel();
            this.txtRelatedTo = new atACCFramework.UserControls.TextBoxExt();
            this.dtMeetingTo = new atACCFramework.UserControls.atDateTimePicker();
            this.dtMeetingFrom = new atACCFramework.UserControls.atDateTimePicker();
            this.lblMeetingTo = new atACCFramework.UserControls.atLabel();
            this.lblMeetingFrom = new atACCFramework.UserControls.atLabel();
            this.lblMandatory6 = new System.Windows.Forms.Label();
            this.btnCreateMeetingMode = new atACCFramework.UserControls.atButton();
            this.lblMeetingMode = new atACCFramework.UserControls.atLabel();
            this.cmbMeetingMode = new atACCFramework.UserControls.ComboBoxExt();
            this.lblMeetingLocations = new atACCFramework.UserControls.atLabel();
            this.txtMeetingLocations = new atACCFramework.UserControls.TextBoxExt();
            this.txtParty = new atACCFramework.UserControls.TextBoxExt();
            this.lblParty = new atACCFramework.UserControls.atLabel();
            this.lblMeetingSubject = new atACCFramework.UserControls.atLabel();
            this.txtMeetingSubject = new atACCFramework.UserControls.TextBoxExt();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.lblMeetingName = new atACCFramework.UserControls.atLabel();
            this.txtMeetingName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory5 = new System.Windows.Forms.Label();
            this.lblMandatory7 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblMandatory4 = new System.Windows.Forms.Label();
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.btnNewStatus);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.lblRemarks);
            this.pnlMain.Controls.Add(this.txtRemarks);
            this.pnlMain.Controls.Add(this.lblParticipants);
            this.pnlMain.Controls.Add(this.txtParticipants);
            this.pnlMain.Controls.Add(this.lblOutComePoints);
            this.pnlMain.Controls.Add(this.txtOutcomePoints);
            this.pnlMain.Controls.Add(this.txtMeetingPoints);
            this.pnlMain.Controls.Add(this.lblMeetingPoints);
            this.pnlMain.Controls.Add(this.btnCreateHandledBy);
            this.pnlMain.Controls.Add(this.btnCreateRegisteredBy);
            this.pnlMain.Controls.Add(this.cmbHandledBy);
            this.pnlMain.Controls.Add(this.cmbRegisteredBy);
            this.pnlMain.Controls.Add(this.lblHandledBy);
            this.pnlMain.Controls.Add(this.lblRegisteredBy);
            this.pnlMain.Controls.Add(this.lblRelatedTo);
            this.pnlMain.Controls.Add(this.txtRelatedTo);
            this.pnlMain.Controls.Add(this.dtMeetingTo);
            this.pnlMain.Controls.Add(this.dtMeetingFrom);
            this.pnlMain.Controls.Add(this.lblMeetingTo);
            this.pnlMain.Controls.Add(this.lblMeetingFrom);
            this.pnlMain.Controls.Add(this.lblMandatory6);
            this.pnlMain.Controls.Add(this.btnCreateMeetingMode);
            this.pnlMain.Controls.Add(this.lblMeetingMode);
            this.pnlMain.Controls.Add(this.cmbMeetingMode);
            this.pnlMain.Controls.Add(this.lblMeetingLocations);
            this.pnlMain.Controls.Add(this.txtMeetingLocations);
            this.pnlMain.Controls.Add(this.txtParty);
            this.pnlMain.Controls.Add(this.lblParty);
            this.pnlMain.Controls.Add(this.lblMeetingSubject);
            this.pnlMain.Controls.Add(this.txtMeetingSubject);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.lblMeetingName);
            this.pnlMain.Controls.Add(this.txtMeetingName);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblMandatory2);
            this.pnlMain.Controls.Add(this.lblMandatory5);
            this.pnlMain.Controls.Add(this.lblMandatory7);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.pnlMain.Controls.Add(this.lblMandatory4);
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
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.errProvider.SetError(this.label1, resources.GetString("label1.Error"));
            this.label1.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.label1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label1, ((int)(resources.GetObject("label1.IconPadding"))));
            this.label1.Name = "label1";
            // 
            // lblRemarks
            // 
            resources.ApplyResources(this.lblRemarks, "lblRemarks");
            this.errProvider.SetError(this.lblRemarks, resources.GetString("lblRemarks.Error"));
            this.errProvider.SetIconAlignment(this.lblRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRemarks.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRemarks, ((int)(resources.GetObject("lblRemarks.IconPadding"))));
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.RequiredField = false;
            // 
            // txtRemarks
            // 
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtRemarks, resources.GetString("txtRemarks.Error"));
            this.txtRemarks.Format = null;
            this.errProvider.SetIconAlignment(this.txtRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtRemarks.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtRemarks, ((int)(resources.GetObject("txtRemarks.IconPadding"))));
            this.txtRemarks.isAllowNegative = false;
            this.txtRemarks.isAllowSpecialChar = false;
            this.txtRemarks.isNumbersOnly = false;
            this.txtRemarks.isNumeric = false;
            this.txtRemarks.isTouchable = false;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtRemarks.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRemarks_KeyDown);
            // 
            // lblParticipants
            // 
            resources.ApplyResources(this.lblParticipants, "lblParticipants");
            this.errProvider.SetError(this.lblParticipants, resources.GetString("lblParticipants.Error"));
            this.errProvider.SetIconAlignment(this.lblParticipants, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblParticipants.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblParticipants, ((int)(resources.GetObject("lblParticipants.IconPadding"))));
            this.lblParticipants.Name = "lblParticipants";
            this.lblParticipants.RequiredField = false;
            // 
            // txtParticipants
            // 
            resources.ApplyResources(this.txtParticipants, "txtParticipants");
            this.txtParticipants.BackColor = System.Drawing.SystemColors.Window;
            this.txtParticipants.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtParticipants, resources.GetString("txtParticipants.Error"));
            this.txtParticipants.Format = null;
            this.errProvider.SetIconAlignment(this.txtParticipants, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtParticipants.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtParticipants, ((int)(resources.GetObject("txtParticipants.IconPadding"))));
            this.txtParticipants.isAllowNegative = false;
            this.txtParticipants.isAllowSpecialChar = false;
            this.txtParticipants.isNumbersOnly = false;
            this.txtParticipants.isNumeric = false;
            this.txtParticipants.isTouchable = false;
            this.txtParticipants.Name = "txtParticipants";
            this.txtParticipants.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblOutComePoints
            // 
            resources.ApplyResources(this.lblOutComePoints, "lblOutComePoints");
            this.errProvider.SetError(this.lblOutComePoints, resources.GetString("lblOutComePoints.Error"));
            this.errProvider.SetIconAlignment(this.lblOutComePoints, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblOutComePoints.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblOutComePoints, ((int)(resources.GetObject("lblOutComePoints.IconPadding"))));
            this.lblOutComePoints.Name = "lblOutComePoints";
            this.lblOutComePoints.RequiredField = false;
            // 
            // txtOutcomePoints
            // 
            resources.ApplyResources(this.txtOutcomePoints, "txtOutcomePoints");
            this.txtOutcomePoints.BackColor = System.Drawing.SystemColors.Window;
            this.txtOutcomePoints.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtOutcomePoints, resources.GetString("txtOutcomePoints.Error"));
            this.txtOutcomePoints.Format = null;
            this.errProvider.SetIconAlignment(this.txtOutcomePoints, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtOutcomePoints.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtOutcomePoints, ((int)(resources.GetObject("txtOutcomePoints.IconPadding"))));
            this.txtOutcomePoints.isAllowNegative = false;
            this.txtOutcomePoints.isAllowSpecialChar = false;
            this.txtOutcomePoints.isNumbersOnly = false;
            this.txtOutcomePoints.isNumeric = false;
            this.txtOutcomePoints.isTouchable = false;
            this.txtOutcomePoints.Name = "txtOutcomePoints";
            this.txtOutcomePoints.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtMeetingPoints
            // 
            resources.ApplyResources(this.txtMeetingPoints, "txtMeetingPoints");
            this.txtMeetingPoints.BackColor = System.Drawing.SystemColors.Window;
            this.txtMeetingPoints.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtMeetingPoints, resources.GetString("txtMeetingPoints.Error"));
            this.txtMeetingPoints.Format = null;
            this.errProvider.SetIconAlignment(this.txtMeetingPoints, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtMeetingPoints.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtMeetingPoints, ((int)(resources.GetObject("txtMeetingPoints.IconPadding"))));
            this.txtMeetingPoints.isAllowNegative = false;
            this.txtMeetingPoints.isAllowSpecialChar = false;
            this.txtMeetingPoints.isNumbersOnly = false;
            this.txtMeetingPoints.isNumeric = false;
            this.txtMeetingPoints.isTouchable = false;
            this.txtMeetingPoints.Name = "txtMeetingPoints";
            this.txtMeetingPoints.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMeetingPoints
            // 
            resources.ApplyResources(this.lblMeetingPoints, "lblMeetingPoints");
            this.errProvider.SetError(this.lblMeetingPoints, resources.GetString("lblMeetingPoints.Error"));
            this.errProvider.SetIconAlignment(this.lblMeetingPoints, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMeetingPoints.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMeetingPoints, ((int)(resources.GetObject("lblMeetingPoints.IconPadding"))));
            this.lblMeetingPoints.Name = "lblMeetingPoints";
            this.lblMeetingPoints.RequiredField = false;
            // 
            // btnCreateHandledBy
            // 
            resources.ApplyResources(this.btnCreateHandledBy, "btnCreateHandledBy");
            this.btnCreateHandledBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnCreateHandledBy, resources.GetString("btnCreateHandledBy.Error"));
            this.btnCreateHandledBy.FlatAppearance.BorderSize = 0;
            this.btnCreateHandledBy.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnCreateHandledBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCreateHandledBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnCreateHandledBy, ((int)(resources.GetObject("btnCreateHandledBy.IconPadding"))));
            this.btnCreateHandledBy.Name = "btnCreateHandledBy";
            this.btnCreateHandledBy.TabStop = false;
            this.btnCreateHandledBy.Tag = "";
            this.btnCreateHandledBy.UseVisualStyleBackColor = false;
            this.btnCreateHandledBy.Click += new System.EventHandler(this.btnCreateHandledBy_Click);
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
            // cmbHandledBy
            // 
            resources.ApplyResources(this.cmbHandledBy, "cmbHandledBy");
            this.cmbHandledBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbHandledBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbHandledBy.DropDownHeight = 300;
            this.cmbHandledBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbHandledBy, resources.GetString("cmbHandledBy.Error"));
            this.cmbHandledBy.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbHandledBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbHandledBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbHandledBy, ((int)(resources.GetObject("cmbHandledBy.IconPadding"))));
            this.cmbHandledBy.Name = "cmbHandledBy";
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
            // lblHandledBy
            // 
            resources.ApplyResources(this.lblHandledBy, "lblHandledBy");
            this.errProvider.SetError(this.lblHandledBy, resources.GetString("lblHandledBy.Error"));
            this.errProvider.SetIconAlignment(this.lblHandledBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHandledBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHandledBy, ((int)(resources.GetObject("lblHandledBy.IconPadding"))));
            this.lblHandledBy.Name = "lblHandledBy";
            this.lblHandledBy.RequiredField = false;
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
            // lblRelatedTo
            // 
            resources.ApplyResources(this.lblRelatedTo, "lblRelatedTo");
            this.errProvider.SetError(this.lblRelatedTo, resources.GetString("lblRelatedTo.Error"));
            this.errProvider.SetIconAlignment(this.lblRelatedTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRelatedTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRelatedTo, ((int)(resources.GetObject("lblRelatedTo.IconPadding"))));
            this.lblRelatedTo.Name = "lblRelatedTo";
            this.lblRelatedTo.RequiredField = false;
            // 
            // txtRelatedTo
            // 
            resources.ApplyResources(this.txtRelatedTo, "txtRelatedTo");
            this.txtRelatedTo.BackColor = System.Drawing.SystemColors.Window;
            this.txtRelatedTo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtRelatedTo, resources.GetString("txtRelatedTo.Error"));
            this.txtRelatedTo.Format = null;
            this.errProvider.SetIconAlignment(this.txtRelatedTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtRelatedTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtRelatedTo, ((int)(resources.GetObject("txtRelatedTo.IconPadding"))));
            this.txtRelatedTo.isAllowNegative = false;
            this.txtRelatedTo.isAllowSpecialChar = false;
            this.txtRelatedTo.isNumbersOnly = false;
            this.txtRelatedTo.isNumeric = false;
            this.txtRelatedTo.isTouchable = false;
            this.txtRelatedTo.Name = "txtRelatedTo";
            this.txtRelatedTo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // dtMeetingTo
            // 
            resources.ApplyResources(this.dtMeetingTo, "dtMeetingTo");
            this.dtMeetingTo.BackColor = System.Drawing.Color.Transparent;
            this.dtMeetingTo.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtMeetingTo.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtMeetingTo.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtMeetingTo.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtMeetingTo.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtMeetingTo.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtMeetingTo.Checked = true;
            this.dtMeetingTo.DisableCheckingFinancialPeriod = true;
            this.dtMeetingTo.DisbaleDateTimeFormat = false;
            this.dtMeetingTo.DisbaleShortDateTimeFormat = false;
            this.errProvider.SetError(this.dtMeetingTo, resources.GetString("dtMeetingTo.Error"));
            this.dtMeetingTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtMeetingTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtMeetingTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtMeetingTo, ((int)(resources.GetObject("dtMeetingTo.IconPadding"))));
            this.dtMeetingTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtMeetingTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtMeetingTo.Name = "dtMeetingTo";
            this.dtMeetingTo.TabStop = false;
            this.dtMeetingTo.Value = new System.DateTime(2019, 5, 21, 10, 14, 19, 592);
            // 
            // dtMeetingFrom
            // 
            resources.ApplyResources(this.dtMeetingFrom, "dtMeetingFrom");
            this.dtMeetingFrom.BackColor = System.Drawing.Color.Transparent;
            this.dtMeetingFrom.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtMeetingFrom.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtMeetingFrom.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtMeetingFrom.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtMeetingFrom.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtMeetingFrom.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtMeetingFrom.Checked = true;
            this.dtMeetingFrom.DisableCheckingFinancialPeriod = true;
            this.dtMeetingFrom.DisbaleDateTimeFormat = false;
            this.dtMeetingFrom.DisbaleShortDateTimeFormat = false;
            this.errProvider.SetError(this.dtMeetingFrom, resources.GetString("dtMeetingFrom.Error"));
            this.dtMeetingFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtMeetingFrom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtMeetingFrom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtMeetingFrom, ((int)(resources.GetObject("dtMeetingFrom.IconPadding"))));
            this.dtMeetingFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtMeetingFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtMeetingFrom.Name = "dtMeetingFrom";
            this.dtMeetingFrom.TabStop = false;
            this.dtMeetingFrom.Value = new System.DateTime(2019, 5, 21, 10, 14, 19, 592);
            // 
            // lblMeetingTo
            // 
            resources.ApplyResources(this.lblMeetingTo, "lblMeetingTo");
            this.errProvider.SetError(this.lblMeetingTo, resources.GetString("lblMeetingTo.Error"));
            this.errProvider.SetIconAlignment(this.lblMeetingTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMeetingTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMeetingTo, ((int)(resources.GetObject("lblMeetingTo.IconPadding"))));
            this.lblMeetingTo.Name = "lblMeetingTo";
            this.lblMeetingTo.RequiredField = false;
            // 
            // lblMeetingFrom
            // 
            resources.ApplyResources(this.lblMeetingFrom, "lblMeetingFrom");
            this.errProvider.SetError(this.lblMeetingFrom, resources.GetString("lblMeetingFrom.Error"));
            this.errProvider.SetIconAlignment(this.lblMeetingFrom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMeetingFrom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMeetingFrom, ((int)(resources.GetObject("lblMeetingFrom.IconPadding"))));
            this.lblMeetingFrom.Name = "lblMeetingFrom";
            this.lblMeetingFrom.RequiredField = false;
            // 
            // lblMandatory6
            // 
            resources.ApplyResources(this.lblMandatory6, "lblMandatory6");
            this.errProvider.SetError(this.lblMandatory6, resources.GetString("lblMandatory6.Error"));
            this.lblMandatory6.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory6, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory6.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory6, ((int)(resources.GetObject("lblMandatory6.IconPadding"))));
            this.lblMandatory6.Name = "lblMandatory6";
            // 
            // btnCreateMeetingMode
            // 
            resources.ApplyResources(this.btnCreateMeetingMode, "btnCreateMeetingMode");
            this.btnCreateMeetingMode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnCreateMeetingMode, resources.GetString("btnCreateMeetingMode.Error"));
            this.btnCreateMeetingMode.FlatAppearance.BorderSize = 0;
            this.btnCreateMeetingMode.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnCreateMeetingMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCreateMeetingMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnCreateMeetingMode, ((int)(resources.GetObject("btnCreateMeetingMode.IconPadding"))));
            this.btnCreateMeetingMode.Name = "btnCreateMeetingMode";
            this.btnCreateMeetingMode.TabStop = false;
            this.btnCreateMeetingMode.Tag = "";
            this.btnCreateMeetingMode.UseVisualStyleBackColor = false;
            this.btnCreateMeetingMode.Click += new System.EventHandler(this.btnCreateMeetingMode_Click);
            // 
            // lblMeetingMode
            // 
            resources.ApplyResources(this.lblMeetingMode, "lblMeetingMode");
            this.errProvider.SetError(this.lblMeetingMode, resources.GetString("lblMeetingMode.Error"));
            this.errProvider.SetIconAlignment(this.lblMeetingMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMeetingMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMeetingMode, ((int)(resources.GetObject("lblMeetingMode.IconPadding"))));
            this.lblMeetingMode.Name = "lblMeetingMode";
            this.lblMeetingMode.RequiredField = false;
            // 
            // cmbMeetingMode
            // 
            resources.ApplyResources(this.cmbMeetingMode, "cmbMeetingMode");
            this.cmbMeetingMode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbMeetingMode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbMeetingMode.DropDownHeight = 300;
            this.cmbMeetingMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbMeetingMode, resources.GetString("cmbMeetingMode.Error"));
            this.cmbMeetingMode.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbMeetingMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbMeetingMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbMeetingMode, ((int)(resources.GetObject("cmbMeetingMode.IconPadding"))));
            this.cmbMeetingMode.Name = "cmbMeetingMode";
            // 
            // lblMeetingLocations
            // 
            resources.ApplyResources(this.lblMeetingLocations, "lblMeetingLocations");
            this.errProvider.SetError(this.lblMeetingLocations, resources.GetString("lblMeetingLocations.Error"));
            this.errProvider.SetIconAlignment(this.lblMeetingLocations, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMeetingLocations.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMeetingLocations, ((int)(resources.GetObject("lblMeetingLocations.IconPadding"))));
            this.lblMeetingLocations.Name = "lblMeetingLocations";
            this.lblMeetingLocations.RequiredField = false;
            // 
            // txtMeetingLocations
            // 
            resources.ApplyResources(this.txtMeetingLocations, "txtMeetingLocations");
            this.txtMeetingLocations.BackColor = System.Drawing.SystemColors.Window;
            this.txtMeetingLocations.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtMeetingLocations, resources.GetString("txtMeetingLocations.Error"));
            this.txtMeetingLocations.Format = null;
            this.errProvider.SetIconAlignment(this.txtMeetingLocations, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtMeetingLocations.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtMeetingLocations, ((int)(resources.GetObject("txtMeetingLocations.IconPadding"))));
            this.txtMeetingLocations.isAllowNegative = false;
            this.txtMeetingLocations.isAllowSpecialChar = false;
            this.txtMeetingLocations.isNumbersOnly = false;
            this.txtMeetingLocations.isNumeric = false;
            this.txtMeetingLocations.isTouchable = false;
            this.txtMeetingLocations.Name = "txtMeetingLocations";
            this.txtMeetingLocations.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // lblMeetingSubject
            // 
            resources.ApplyResources(this.lblMeetingSubject, "lblMeetingSubject");
            this.errProvider.SetError(this.lblMeetingSubject, resources.GetString("lblMeetingSubject.Error"));
            this.errProvider.SetIconAlignment(this.lblMeetingSubject, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMeetingSubject.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMeetingSubject, ((int)(resources.GetObject("lblMeetingSubject.IconPadding"))));
            this.lblMeetingSubject.Name = "lblMeetingSubject";
            this.lblMeetingSubject.RequiredField = false;
            // 
            // txtMeetingSubject
            // 
            resources.ApplyResources(this.txtMeetingSubject, "txtMeetingSubject");
            this.txtMeetingSubject.BackColor = System.Drawing.SystemColors.Window;
            this.txtMeetingSubject.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtMeetingSubject, resources.GetString("txtMeetingSubject.Error"));
            this.txtMeetingSubject.Format = null;
            this.errProvider.SetIconAlignment(this.txtMeetingSubject, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtMeetingSubject.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtMeetingSubject, ((int)(resources.GetObject("txtMeetingSubject.IconPadding"))));
            this.txtMeetingSubject.isAllowNegative = false;
            this.txtMeetingSubject.isAllowSpecialChar = false;
            this.txtMeetingSubject.isNumbersOnly = false;
            this.txtMeetingSubject.isNumeric = false;
            this.txtMeetingSubject.isTouchable = false;
            this.txtMeetingSubject.Name = "txtMeetingSubject";
            this.txtMeetingSubject.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // lblMeetingName
            // 
            resources.ApplyResources(this.lblMeetingName, "lblMeetingName");
            this.errProvider.SetError(this.lblMeetingName, resources.GetString("lblMeetingName.Error"));
            this.errProvider.SetIconAlignment(this.lblMeetingName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMeetingName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMeetingName, ((int)(resources.GetObject("lblMeetingName.IconPadding"))));
            this.lblMeetingName.Name = "lblMeetingName";
            this.lblMeetingName.RequiredField = false;
            // 
            // txtMeetingName
            // 
            resources.ApplyResources(this.txtMeetingName, "txtMeetingName");
            this.txtMeetingName.BackColor = System.Drawing.SystemColors.Window;
            this.txtMeetingName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtMeetingName, resources.GetString("txtMeetingName.Error"));
            this.txtMeetingName.Format = null;
            this.errProvider.SetIconAlignment(this.txtMeetingName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtMeetingName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtMeetingName, ((int)(resources.GetObject("txtMeetingName.IconPadding"))));
            this.txtMeetingName.isAllowNegative = false;
            this.txtMeetingName.isAllowSpecialChar = false;
            this.txtMeetingName.isNumbersOnly = false;
            this.txtMeetingName.isNumeric = false;
            this.txtMeetingName.isTouchable = false;
            this.txtMeetingName.Name = "txtMeetingName";
            this.txtMeetingName.TabStop = false;
            this.txtMeetingName.Value = new decimal(new int[] {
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
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.errProvider.SetError(this.lblMandatory2, resources.GetString("lblMandatory2.Error"));
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory2, ((int)(resources.GetObject("lblMandatory2.IconPadding"))));
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // lblMandatory5
            // 
            resources.ApplyResources(this.lblMandatory5, "lblMandatory5");
            this.errProvider.SetError(this.lblMandatory5, resources.GetString("lblMandatory5.Error"));
            this.lblMandatory5.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory5.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory5, ((int)(resources.GetObject("lblMandatory5.IconPadding"))));
            this.lblMandatory5.Name = "lblMandatory5";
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
            // frmMeeting
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmMeeting";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.frmMeeting_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.frmMeeting_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.frmMeeting_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.frmMeeting_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.frmMeeting_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.frmMeeting_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.frmMeeting_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.frmMeeting_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmMeeting_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.frmMeeting_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.frmMeeting_atBeforeSearch);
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

        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblMeetingLocations;
        private atACCFramework.UserControls.TextBoxExt txtMeetingLocations;
        private atACCFramework.UserControls.TextBoxExt txtParty;
        private atACCFramework.UserControls.atLabel lblParty;
        private atACCFramework.UserControls.atLabel lblMeetingSubject;
        private atACCFramework.UserControls.TextBoxExt txtMeetingSubject;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atLabel lblMeetingName;
        private atACCFramework.UserControls.TextBoxExt txtMeetingName;
        private atACCFramework.UserControls.atButton btnCreateHandledBy;
        private atACCFramework.UserControls.atButton btnCreateRegisteredBy;
        private atACCFramework.UserControls.ComboBoxExt cmbHandledBy;
        private atACCFramework.UserControls.ComboBoxExt cmbRegisteredBy;
        private atACCFramework.UserControls.atLabel lblHandledBy;
        private atACCFramework.UserControls.atLabel lblRegisteredBy;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.Label lblMandatory4;
        private atACCFramework.UserControls.atLabel lblRelatedTo;
        private atACCFramework.UserControls.TextBoxExt txtRelatedTo;
        private atACCFramework.UserControls.atDateTimePicker dtMeetingTo;
        private atACCFramework.UserControls.atDateTimePicker dtMeetingFrom;
        private atACCFramework.UserControls.atLabel lblMeetingTo;
        private atACCFramework.UserControls.atLabel lblMeetingFrom;
        private System.Windows.Forms.Label lblMandatory5;
        private System.Windows.Forms.Label lblMandatory6;
        private atACCFramework.UserControls.atButton btnCreateMeetingMode;
        private atACCFramework.UserControls.atLabel lblMeetingMode;
        private atACCFramework.UserControls.ComboBoxExt cmbMeetingMode;
        private System.Windows.Forms.Label lblMandatory2;
        private atACCFramework.UserControls.atLabel lblRemarks;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.atLabel lblParticipants;
        private atACCFramework.UserControls.TextBoxExt txtParticipants;
        private atACCFramework.UserControls.atLabel lblOutComePoints;
        private atACCFramework.UserControls.TextBoxExt txtOutcomePoints;
        private atACCFramework.UserControls.TextBoxExt txtMeetingPoints;
        private atACCFramework.UserControls.atLabel lblMeetingPoints;
        private System.Windows.Forms.Label lblCancelStatus;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory7;
        private atACCFramework.UserControls.atButton btnNewStatus;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private System.Windows.Forms.Label label1;
    }
}