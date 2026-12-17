namespace atACC.CRM.Transactions
{
    partial class frmSupportEntry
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSupportEntry));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.btnCheckHistory = new System.Windows.Forms.Button();
            this.txtTokenNumber = new atACCFramework.UserControls.TextBoxNormal();
            this.lblTokenNumber = new atACCFramework.UserControls.atLabel();
            this.txtNumberOfDaysToTaken = new atACCFramework.UserControls.TextBoxNormal();
            this.lblHandledOrClosedBy = new atACCFramework.UserControls.atLabel();
            this.lblDaysToTaken = new atACCFramework.UserControls.atLabel();
            this.lblClosingDate = new atACCFramework.UserControls.atLabel();
            this.lblExpectingClosingDate = new atACCFramework.UserControls.atLabel();
            this.dtExpectingClosingDate = new atACCFramework.UserControls.atDateTimePicker();
            this.btnNewPotential = new atACCFramework.UserControls.atButton();
            this.lblProduct = new atACCFramework.UserControls.atLabel();
            this.lblPotential = new atACCFramework.UserControls.atLabel();
            this.cmbPotential = new atACCFramework.UserControls.ComboBoxExt();
            this.btnNewResonse = new atACCFramework.UserControls.atButton();
            this.lblResponse = new atACCFramework.UserControls.atLabel();
            this.cmbResponse = new atACCFramework.UserControls.ComboBoxExt();
            this.lblRemarks = new atACCFramework.UserControls.atLabel();
            this.lblComplaint = new atACCFramework.UserControls.atLabel();
            this.btnNewCreateTypeOfSupport = new atACCFramework.UserControls.atButton();
            this.lblTypeOfSupport = new atACCFramework.UserControls.atLabel();
            this.lblReportedPerson = new atACCFramework.UserControls.atLabel();
            this.lblRegisteredDate = new atACCFramework.UserControls.atLabel();
            this.dtClosingDate = new atACCFramework.UserControls.atDateTimePicker();
            this.dtRegisteredDate = new atACCFramework.UserControls.atDateTimePicker();
            this.btnNewStage = new atACCFramework.UserControls.atButton();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.cmbStage = new atACCFramework.UserControls.ComboBoxExt();
            this.btnNewReportTo = new atACCFramework.UserControls.atButton();
            this.btnNewRegisteredBy = new atACCFramework.UserControls.atButton();
            this.btnNewStatus = new atACCFramework.UserControls.atButton();
            this.btnNewSupportMode = new atACCFramework.UserControls.atButton();
            this.btnMiscellaneous = new System.Windows.Forms.Button();
            this.lblReportTo = new atACCFramework.UserControls.atLabel();
            this.lblRegisteredBy = new atACCFramework.UserControls.atLabel();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblParty = new atACCFramework.UserControls.atLabel();
            this.lblSupportMode = new atACCFramework.UserControls.atLabel();
            this.cmbSupportMode = new atACCFramework.UserControls.ComboBoxExt();
            this.lblEmail = new atACCFramework.UserControls.atLabel();
            this.lblMobileNumber = new atACCFramework.UserControls.atLabel();
            this.lblCompany = new atACCFramework.UserControls.atLabel();
            this.lblMandatory5 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblMandatory6 = new System.Windows.Forms.Label();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory8 = new System.Windows.Forms.Label();
            this.lblMandatory9 = new System.Windows.Forms.Label();
            this.lblMandatory7 = new System.Windows.Forms.Label();
            this.txtProduct = new atACCFramework.UserControls.TextBoxExt();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.cmbComplaint = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbTypeOfSupport = new atACCFramework.UserControls.ComboBoxExt();
            this.txtReportedPerson = new atACCFramework.UserControls.TextBoxExt();
            this.txtParty = new atACCFramework.UserControls.TextBoxExt();
            this.cmbReportTo = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbRegisteredBy = new atACCFramework.UserControls.ComboBoxExt();
            this.txtEmail = new atACCFramework.UserControls.TextBoxExt();
            this.txtMobileNumber = new atACCFramework.UserControls.TextBoxExt();
            this.txtCompany = new atACCFramework.UserControls.TextBoxExt();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblCancelStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblCancelStatus);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.SetChildIndex(this.lblCancelStatus, 0);
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.btnCheckHistory);
            this.pnlMain.Controls.Add(this.txtTokenNumber);
            this.pnlMain.Controls.Add(this.lblTokenNumber);
            this.pnlMain.Controls.Add(this.txtNumberOfDaysToTaken);
            this.pnlMain.Controls.Add(this.lblHandledOrClosedBy);
            this.pnlMain.Controls.Add(this.lblDaysToTaken);
            this.pnlMain.Controls.Add(this.lblClosingDate);
            this.pnlMain.Controls.Add(this.lblExpectingClosingDate);
            this.pnlMain.Controls.Add(this.dtExpectingClosingDate);
            this.pnlMain.Controls.Add(this.btnNewPotential);
            this.pnlMain.Controls.Add(this.lblProduct);
            this.pnlMain.Controls.Add(this.lblPotential);
            this.pnlMain.Controls.Add(this.cmbPotential);
            this.pnlMain.Controls.Add(this.btnNewResonse);
            this.pnlMain.Controls.Add(this.lblResponse);
            this.pnlMain.Controls.Add(this.cmbResponse);
            this.pnlMain.Controls.Add(this.lblRemarks);
            this.pnlMain.Controls.Add(this.lblComplaint);
            this.pnlMain.Controls.Add(this.btnNewCreateTypeOfSupport);
            this.pnlMain.Controls.Add(this.lblTypeOfSupport);
            this.pnlMain.Controls.Add(this.lblReportedPerson);
            this.pnlMain.Controls.Add(this.lblRegisteredDate);
            this.pnlMain.Controls.Add(this.dtClosingDate);
            this.pnlMain.Controls.Add(this.dtRegisteredDate);
            this.pnlMain.Controls.Add(this.btnNewStage);
            this.pnlMain.Controls.Add(this.atLabel1);
            this.pnlMain.Controls.Add(this.cmbStage);
            this.pnlMain.Controls.Add(this.btnNewReportTo);
            this.pnlMain.Controls.Add(this.btnNewRegisteredBy);
            this.pnlMain.Controls.Add(this.btnNewStatus);
            this.pnlMain.Controls.Add(this.btnNewSupportMode);
            this.pnlMain.Controls.Add(this.btnMiscellaneous);
            this.pnlMain.Controls.Add(this.lblReportTo);
            this.pnlMain.Controls.Add(this.lblRegisteredBy);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.lblParty);
            this.pnlMain.Controls.Add(this.lblSupportMode);
            this.pnlMain.Controls.Add(this.cmbSupportMode);
            this.pnlMain.Controls.Add(this.lblEmail);
            this.pnlMain.Controls.Add(this.lblMobileNumber);
            this.pnlMain.Controls.Add(this.lblCompany);
            this.pnlMain.Controls.Add(this.lblMandatory5);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.pnlMain.Controls.Add(this.lblMandatory6);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblMandatory2);
            this.pnlMain.Controls.Add(this.lblMandatory8);
            this.pnlMain.Controls.Add(this.lblMandatory9);
            this.pnlMain.Controls.Add(this.lblMandatory7);
            this.pnlMain.Controls.Add(this.txtProduct);
            this.pnlMain.Controls.Add(this.txtRemarks);
            this.pnlMain.Controls.Add(this.cmbComplaint);
            this.pnlMain.Controls.Add(this.cmbTypeOfSupport);
            this.pnlMain.Controls.Add(this.txtReportedPerson);
            this.pnlMain.Controls.Add(this.txtParty);
            this.pnlMain.Controls.Add(this.cmbReportTo);
            this.pnlMain.Controls.Add(this.cmbRegisteredBy);
            this.pnlMain.Controls.Add(this.txtEmail);
            this.pnlMain.Controls.Add(this.txtMobileNumber);
            this.pnlMain.Controls.Add(this.txtCompany);
            this.pnlMain.Name = "pnlMain";
            // 
            // btnCheckHistory
            // 
            resources.ApplyResources(this.btnCheckHistory, "btnCheckHistory");
            this.btnCheckHistory.FlatAppearance.BorderSize = 0;
            this.btnCheckHistory.Name = "btnCheckHistory";
            this.btnCheckHistory.TabStop = false;
            this.btnCheckHistory.UseVisualStyleBackColor = true;
            this.btnCheckHistory.Click += new System.EventHandler(this.btnCheckHistory_Click);
            // 
            // txtTokenNumber
            // 
            resources.ApplyResources(this.txtTokenNumber, "txtTokenNumber");
            this.txtTokenNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtTokenNumber.Format = null;
            this.txtTokenNumber.isAllowNegative = false;
            this.txtTokenNumber.isAllowSpecialChar = false;
            this.txtTokenNumber.isNumeric = true;
            this.txtTokenNumber.isTouchable = false;
            this.txtTokenNumber.Name = "txtTokenNumber";
            this.txtTokenNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblTokenNumber
            // 
            resources.ApplyResources(this.lblTokenNumber, "lblTokenNumber");
            this.lblTokenNumber.BackColor = System.Drawing.Color.Transparent;
            this.lblTokenNumber.Name = "lblTokenNumber";
            this.lblTokenNumber.RequiredField = false;
            // 
            // txtNumberOfDaysToTaken
            // 
            resources.ApplyResources(this.txtNumberOfDaysToTaken, "txtNumberOfDaysToTaken");
            this.txtNumberOfDaysToTaken.BackColor = System.Drawing.SystemColors.Window;
            this.txtNumberOfDaysToTaken.Format = null;
            this.txtNumberOfDaysToTaken.isAllowNegative = false;
            this.txtNumberOfDaysToTaken.isAllowSpecialChar = false;
            this.txtNumberOfDaysToTaken.isNumeric = true;
            this.txtNumberOfDaysToTaken.isTouchable = false;
            this.txtNumberOfDaysToTaken.Name = "txtNumberOfDaysToTaken";
            this.txtNumberOfDaysToTaken.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblHandledOrClosedBy
            // 
            resources.ApplyResources(this.lblHandledOrClosedBy, "lblHandledOrClosedBy");
            this.lblHandledOrClosedBy.ForeColor = System.Drawing.Color.Goldenrod;
            this.lblHandledOrClosedBy.Name = "lblHandledOrClosedBy";
            this.lblHandledOrClosedBy.RequiredField = false;
            // 
            // lblDaysToTaken
            // 
            resources.ApplyResources(this.lblDaysToTaken, "lblDaysToTaken");
            this.lblDaysToTaken.BackColor = System.Drawing.Color.Transparent;
            this.lblDaysToTaken.Name = "lblDaysToTaken";
            this.lblDaysToTaken.RequiredField = false;
            // 
            // lblClosingDate
            // 
            resources.ApplyResources(this.lblClosingDate, "lblClosingDate");
            this.lblClosingDate.Name = "lblClosingDate";
            this.lblClosingDate.RequiredField = false;
            // 
            // lblExpectingClosingDate
            // 
            resources.ApplyResources(this.lblExpectingClosingDate, "lblExpectingClosingDate");
            this.lblExpectingClosingDate.Name = "lblExpectingClosingDate";
            this.lblExpectingClosingDate.RequiredField = false;
            // 
            // dtExpectingClosingDate
            // 
            resources.ApplyResources(this.dtExpectingClosingDate, "dtExpectingClosingDate");
            this.dtExpectingClosingDate.BackColor = System.Drawing.Color.Transparent;
            this.dtExpectingClosingDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtExpectingClosingDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtExpectingClosingDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtExpectingClosingDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtExpectingClosingDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtExpectingClosingDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtExpectingClosingDate.Checked = true;
            this.dtExpectingClosingDate.DisableCheckingFinancialPeriod = true;
            this.dtExpectingClosingDate.DisbaleDateTimeFormat = false;
            this.dtExpectingClosingDate.DisbaleShortDateTimeFormat = false;
            this.dtExpectingClosingDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtExpectingClosingDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtExpectingClosingDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtExpectingClosingDate.Name = "dtExpectingClosingDate";
            this.dtExpectingClosingDate.Value = new System.DateTime(2022, 4, 22, 10, 5, 9, 86);
            // 
            // btnNewPotential
            // 
            resources.ApplyResources(this.btnNewPotential, "btnNewPotential");
            this.btnNewPotential.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewPotential.FlatAppearance.BorderSize = 0;
            this.btnNewPotential.ForeColor = System.Drawing.Color.White;
            this.btnNewPotential.Name = "btnNewPotential";
            this.btnNewPotential.TabStop = false;
            this.btnNewPotential.UseVisualStyleBackColor = false;
            this.btnNewPotential.Click += new System.EventHandler(this.btnNewPotential_Click);
            // 
            // lblProduct
            // 
            resources.ApplyResources(this.lblProduct, "lblProduct");
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.RequiredField = false;
            // 
            // lblPotential
            // 
            resources.ApplyResources(this.lblPotential, "lblPotential");
            this.lblPotential.Name = "lblPotential";
            this.lblPotential.RequiredField = false;
            // 
            // cmbPotential
            // 
            resources.ApplyResources(this.cmbPotential, "cmbPotential");
            this.cmbPotential.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPotential.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPotential.DropDownHeight = 300;
            this.cmbPotential.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPotential.FormattingEnabled = true;
            this.cmbPotential.Name = "cmbPotential";
            // 
            // btnNewResonse
            // 
            resources.ApplyResources(this.btnNewResonse, "btnNewResonse");
            this.btnNewResonse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewResonse.FlatAppearance.BorderSize = 0;
            this.btnNewResonse.ForeColor = System.Drawing.Color.White;
            this.btnNewResonse.Name = "btnNewResonse";
            this.btnNewResonse.TabStop = false;
            this.btnNewResonse.UseVisualStyleBackColor = false;
            this.btnNewResonse.Click += new System.EventHandler(this.btnNewResonse_Click);
            // 
            // lblResponse
            // 
            resources.ApplyResources(this.lblResponse, "lblResponse");
            this.lblResponse.Name = "lblResponse";
            this.lblResponse.RequiredField = false;
            // 
            // cmbResponse
            // 
            resources.ApplyResources(this.cmbResponse, "cmbResponse");
            this.cmbResponse.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbResponse.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbResponse.DropDownHeight = 300;
            this.cmbResponse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbResponse.FormattingEnabled = true;
            this.cmbResponse.Name = "cmbResponse";
            // 
            // lblRemarks
            // 
            resources.ApplyResources(this.lblRemarks, "lblRemarks");
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.RequiredField = false;
            // 
            // lblComplaint
            // 
            resources.ApplyResources(this.lblComplaint, "lblComplaint");
            this.lblComplaint.Name = "lblComplaint";
            this.lblComplaint.RequiredField = false;
            // 
            // btnNewCreateTypeOfSupport
            // 
            this.btnNewCreateTypeOfSupport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewCreateTypeOfSupport.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnNewCreateTypeOfSupport, "btnNewCreateTypeOfSupport");
            this.btnNewCreateTypeOfSupport.ForeColor = System.Drawing.Color.White;
            this.btnNewCreateTypeOfSupport.Name = "btnNewCreateTypeOfSupport";
            this.btnNewCreateTypeOfSupport.TabStop = false;
            this.btnNewCreateTypeOfSupport.Tag = "";
            this.btnNewCreateTypeOfSupport.UseVisualStyleBackColor = false;
            this.btnNewCreateTypeOfSupport.Click += new System.EventHandler(this.btnNewCreateTypeOfSupport_Click);
            // 
            // lblTypeOfSupport
            // 
            resources.ApplyResources(this.lblTypeOfSupport, "lblTypeOfSupport");
            this.lblTypeOfSupport.Name = "lblTypeOfSupport";
            this.lblTypeOfSupport.RequiredField = false;
            // 
            // lblReportedPerson
            // 
            resources.ApplyResources(this.lblReportedPerson, "lblReportedPerson");
            this.lblReportedPerson.Name = "lblReportedPerson";
            this.lblReportedPerson.RequiredField = false;
            // 
            // lblRegisteredDate
            // 
            resources.ApplyResources(this.lblRegisteredDate, "lblRegisteredDate");
            this.lblRegisteredDate.Name = "lblRegisteredDate";
            this.lblRegisteredDate.RequiredField = false;
            // 
            // dtClosingDate
            // 
            resources.ApplyResources(this.dtClosingDate, "dtClosingDate");
            this.dtClosingDate.BackColor = System.Drawing.Color.Transparent;
            this.dtClosingDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtClosingDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtClosingDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtClosingDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtClosingDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtClosingDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtClosingDate.Checked = true;
            this.dtClosingDate.DisableCheckingFinancialPeriod = true;
            this.dtClosingDate.DisbaleDateTimeFormat = false;
            this.dtClosingDate.DisbaleShortDateTimeFormat = false;
            this.dtClosingDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtClosingDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtClosingDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtClosingDate.Name = "dtClosingDate";
            this.dtClosingDate.Value = new System.DateTime(2022, 4, 22, 10, 5, 9, 86);
            // 
            // dtRegisteredDate
            // 
            resources.ApplyResources(this.dtRegisteredDate, "dtRegisteredDate");
            this.dtRegisteredDate.BackColor = System.Drawing.Color.Transparent;
            this.dtRegisteredDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtRegisteredDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtRegisteredDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtRegisteredDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtRegisteredDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtRegisteredDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtRegisteredDate.Checked = true;
            this.dtRegisteredDate.DisableCheckingFinancialPeriod = true;
            this.dtRegisteredDate.DisbaleDateTimeFormat = false;
            this.dtRegisteredDate.DisbaleShortDateTimeFormat = false;
            this.dtRegisteredDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtRegisteredDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtRegisteredDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtRegisteredDate.Name = "dtRegisteredDate";
            this.dtRegisteredDate.Value = new System.DateTime(2022, 4, 22, 10, 5, 9, 86);
            // 
            // btnNewStage
            // 
            resources.ApplyResources(this.btnNewStage, "btnNewStage");
            this.btnNewStage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewStage.FlatAppearance.BorderSize = 0;
            this.btnNewStage.ForeColor = System.Drawing.Color.White;
            this.btnNewStage.Name = "btnNewStage";
            this.btnNewStage.TabStop = false;
            this.btnNewStage.UseVisualStyleBackColor = false;
            this.btnNewStage.Click += new System.EventHandler(this.btnNewStage_Click);
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // cmbStage
            // 
            resources.ApplyResources(this.cmbStage, "cmbStage");
            this.cmbStage.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbStage.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbStage.DropDownHeight = 300;
            this.cmbStage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStage.FormattingEnabled = true;
            this.cmbStage.Name = "cmbStage";
            // 
            // btnNewReportTo
            // 
            this.btnNewReportTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewReportTo.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnNewReportTo, "btnNewReportTo");
            this.btnNewReportTo.ForeColor = System.Drawing.Color.White;
            this.btnNewReportTo.Name = "btnNewReportTo";
            this.btnNewReportTo.TabStop = false;
            this.btnNewReportTo.UseVisualStyleBackColor = false;
            this.btnNewReportTo.Click += new System.EventHandler(this.btnNewReportTo_Click);
            // 
            // btnNewRegisteredBy
            // 
            this.btnNewRegisteredBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewRegisteredBy.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnNewRegisteredBy, "btnNewRegisteredBy");
            this.btnNewRegisteredBy.ForeColor = System.Drawing.Color.White;
            this.btnNewRegisteredBy.Name = "btnNewRegisteredBy";
            this.btnNewRegisteredBy.TabStop = false;
            this.btnNewRegisteredBy.UseVisualStyleBackColor = false;
            this.btnNewRegisteredBy.Click += new System.EventHandler(this.btnNewRegisteredBy_Click);
            // 
            // btnNewStatus
            // 
            resources.ApplyResources(this.btnNewStatus, "btnNewStatus");
            this.btnNewStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewStatus.FlatAppearance.BorderSize = 0;
            this.btnNewStatus.ForeColor = System.Drawing.Color.White;
            this.btnNewStatus.Name = "btnNewStatus";
            this.btnNewStatus.TabStop = false;
            this.btnNewStatus.UseVisualStyleBackColor = false;
            this.btnNewStatus.Click += new System.EventHandler(this.btnNewStatus_Click);
            // 
            // btnNewSupportMode
            // 
            resources.ApplyResources(this.btnNewSupportMode, "btnNewSupportMode");
            this.btnNewSupportMode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewSupportMode.FlatAppearance.BorderSize = 0;
            this.btnNewSupportMode.ForeColor = System.Drawing.Color.White;
            this.btnNewSupportMode.Name = "btnNewSupportMode";
            this.btnNewSupportMode.TabStop = false;
            this.btnNewSupportMode.Tag = "";
            this.btnNewSupportMode.UseVisualStyleBackColor = false;
            this.btnNewSupportMode.Click += new System.EventHandler(this.btnNewSupportMode_Click);
            // 
            // btnMiscellaneous
            // 
            resources.ApplyResources(this.btnMiscellaneous, "btnMiscellaneous");
            this.btnMiscellaneous.FlatAppearance.BorderSize = 0;
            this.btnMiscellaneous.Name = "btnMiscellaneous";
            this.btnMiscellaneous.TabStop = false;
            this.btnMiscellaneous.UseVisualStyleBackColor = true;
            this.btnMiscellaneous.Click += new System.EventHandler(this.btnMiscellaneous_Click);
            // 
            // lblReportTo
            // 
            resources.ApplyResources(this.lblReportTo, "lblReportTo");
            this.lblReportTo.Name = "lblReportTo";
            this.lblReportTo.RequiredField = false;
            // 
            // lblRegisteredBy
            // 
            resources.ApplyResources(this.lblRegisteredBy, "lblRegisteredBy");
            this.lblRegisteredBy.Name = "lblRegisteredBy";
            this.lblRegisteredBy.RequiredField = false;
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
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
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // lblParty
            // 
            resources.ApplyResources(this.lblParty, "lblParty");
            this.lblParty.Name = "lblParty";
            this.lblParty.RequiredField = false;
            // 
            // lblSupportMode
            // 
            resources.ApplyResources(this.lblSupportMode, "lblSupportMode");
            this.lblSupportMode.Name = "lblSupportMode";
            this.lblSupportMode.RequiredField = false;
            // 
            // cmbSupportMode
            // 
            resources.ApplyResources(this.cmbSupportMode, "cmbSupportMode");
            this.cmbSupportMode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSupportMode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSupportMode.DropDownHeight = 300;
            this.cmbSupportMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupportMode.FormattingEnabled = true;
            this.cmbSupportMode.Name = "cmbSupportMode";
            // 
            // lblEmail
            // 
            resources.ApplyResources(this.lblEmail, "lblEmail");
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.RequiredField = false;
            // 
            // lblMobileNumber
            // 
            resources.ApplyResources(this.lblMobileNumber, "lblMobileNumber");
            this.lblMobileNumber.Name = "lblMobileNumber";
            this.lblMobileNumber.RequiredField = false;
            // 
            // lblCompany
            // 
            resources.ApplyResources(this.lblCompany, "lblCompany");
            this.lblCompany.Name = "lblCompany";
            this.lblCompany.RequiredField = false;
            // 
            // lblMandatory5
            // 
            resources.ApplyResources(this.lblMandatory5, "lblMandatory5");
            this.lblMandatory5.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory5.Name = "lblMandatory5";
            // 
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory3.Name = "lblMandatory3";
            // 
            // lblMandatory6
            // 
            resources.ApplyResources(this.lblMandatory6, "lblMandatory6");
            this.lblMandatory6.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory6.Name = "lblMandatory6";
            // 
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // lblMandatory8
            // 
            resources.ApplyResources(this.lblMandatory8, "lblMandatory8");
            this.lblMandatory8.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory8.Name = "lblMandatory8";
            // 
            // lblMandatory9
            // 
            resources.ApplyResources(this.lblMandatory9, "lblMandatory9");
            this.lblMandatory9.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory9.Name = "lblMandatory9";
            // 
            // lblMandatory7
            // 
            resources.ApplyResources(this.lblMandatory7, "lblMandatory7");
            this.lblMandatory7.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory7.Name = "lblMandatory7";
            // 
            // txtProduct
            // 
            this.txtProduct.BackColor = System.Drawing.SystemColors.Window;
            this.txtProduct.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProduct.Format = null;
            this.txtProduct.isAllowNegative = false;
            this.txtProduct.isAllowSpecialChar = false;
            this.txtProduct.isNumbersOnly = false;
            this.txtProduct.isNumeric = false;
            this.txtProduct.isTouchable = false;
            resources.ApplyResources(this.txtProduct, "txtProduct");
            this.txtProduct.Name = "txtProduct";
            this.txtProduct.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProduct.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProduct_KeyPress);
            // 
            // txtRemarks
            // 
            this.txtRemarks.AcceptsReturn = true;
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRemarks.Format = null;
            this.txtRemarks.isAllowNegative = false;
            this.txtRemarks.isAllowSpecialChar = false;
            this.txtRemarks.isNumbersOnly = false;
            this.txtRemarks.isNumeric = false;
            this.txtRemarks.isTouchable = false;
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbComplaint
            // 
            this.cmbComplaint.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbComplaint.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbComplaint.DropDownHeight = 300;
            resources.ApplyResources(this.cmbComplaint, "cmbComplaint");
            this.cmbComplaint.FormattingEnabled = true;
            this.cmbComplaint.Name = "cmbComplaint";
            // 
            // cmbTypeOfSupport
            // 
            this.cmbTypeOfSupport.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTypeOfSupport.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTypeOfSupport.DropDownHeight = 300;
            this.cmbTypeOfSupport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbTypeOfSupport, "cmbTypeOfSupport");
            this.cmbTypeOfSupport.FormattingEnabled = true;
            this.cmbTypeOfSupport.Name = "cmbTypeOfSupport";
            // 
            // txtReportedPerson
            // 
            this.txtReportedPerson.BackColor = System.Drawing.SystemColors.Window;
            this.txtReportedPerson.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReportedPerson.Format = null;
            this.txtReportedPerson.isAllowNegative = false;
            this.txtReportedPerson.isAllowSpecialChar = false;
            this.txtReportedPerson.isNumbersOnly = false;
            this.txtReportedPerson.isNumeric = false;
            this.txtReportedPerson.isTouchable = false;
            resources.ApplyResources(this.txtReportedPerson, "txtReportedPerson");
            this.txtReportedPerson.Name = "txtReportedPerson";
            this.txtReportedPerson.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtParty
            // 
            this.txtParty.BackColor = System.Drawing.SystemColors.Window;
            this.txtParty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtParty.Format = null;
            this.txtParty.isAllowNegative = false;
            this.txtParty.isAllowSpecialChar = false;
            this.txtParty.isNumbersOnly = false;
            this.txtParty.isNumeric = false;
            this.txtParty.isTouchable = false;
            resources.ApplyResources(this.txtParty, "txtParty");
            this.txtParty.Name = "txtParty";
            this.txtParty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtParty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtParty_KeyPress);
            // 
            // cmbReportTo
            // 
            this.cmbReportTo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbReportTo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbReportTo.DropDownHeight = 300;
            this.cmbReportTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbReportTo, "cmbReportTo");
            this.cmbReportTo.FormattingEnabled = true;
            this.cmbReportTo.Name = "cmbReportTo";
            // 
            // cmbRegisteredBy
            // 
            this.cmbRegisteredBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRegisteredBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRegisteredBy.DropDownHeight = 300;
            this.cmbRegisteredBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbRegisteredBy, "cmbRegisteredBy");
            this.cmbRegisteredBy.FormattingEnabled = true;
            this.cmbRegisteredBy.Name = "cmbRegisteredBy";
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.SystemColors.Window;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Format = null;
            this.txtEmail.isAllowNegative = false;
            this.txtEmail.isAllowSpecialChar = false;
            this.txtEmail.isNumbersOnly = false;
            this.txtEmail.isNumeric = false;
            this.txtEmail.isTouchable = false;
            resources.ApplyResources(this.txtEmail, "txtEmail");
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = true;
            this.txtEmail.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtMobileNumber
            // 
            this.txtMobileNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtMobileNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMobileNumber.Format = null;
            this.txtMobileNumber.isAllowNegative = false;
            this.txtMobileNumber.isAllowSpecialChar = false;
            this.txtMobileNumber.isNumbersOnly = true;
            this.txtMobileNumber.isNumeric = false;
            this.txtMobileNumber.isTouchable = false;
            resources.ApplyResources(this.txtMobileNumber, "txtMobileNumber");
            this.txtMobileNumber.Name = "txtMobileNumber";
            this.txtMobileNumber.ReadOnly = true;
            this.txtMobileNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtCompany
            // 
            this.txtCompany.BackColor = System.Drawing.SystemColors.Window;
            this.txtCompany.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCompany.Format = null;
            this.txtCompany.isAllowNegative = false;
            this.txtCompany.isAllowSpecialChar = false;
            this.txtCompany.isNumbersOnly = false;
            this.txtCompany.isNumeric = false;
            this.txtCompany.isTouchable = false;
            resources.ApplyResources(this.txtCompany, "txtCompany");
            this.txtCompany.Name = "txtCompany";
            this.txtCompany.ReadOnly = true;
            this.txtCompany.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblVoucherDate
            // 
            resources.ApplyResources(this.lblVoucherDate, "lblVoucherDate");
            this.lblVoucherDate.Name = "lblVoucherDate";
            this.lblVoucherDate.RequiredField = false;
            // 
            // dtVoucherDate
            // 
            this.dtVoucherDate.BackColor = System.Drawing.Color.Transparent;
            this.dtVoucherDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtVoucherDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtVoucherDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtVoucherDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtVoucherDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtVoucherDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtVoucherDate.Checked = true;
            resources.ApplyResources(this.dtVoucherDate, "dtVoucherDate");
            this.dtVoucherDate.DisableCheckingFinancialPeriod = false;
            this.dtVoucherDate.DisbaleDateTimeFormat = false;
            this.dtVoucherDate.DisbaleShortDateTimeFormat = false;
            this.dtVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtVoucherDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtVoucherDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtVoucherDate.Name = "dtVoucherDate";
            this.dtVoucherDate.TabStop = false;
            this.dtVoucherDate.Value = new System.DateTime(2019, 5, 21, 10, 14, 19, 592);
            this.dtVoucherDate.ValueChanged += new System.EventHandler(this.dtVoucherDate_ValueChanged);
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // txtVoucherNo
            // 
            this.txtVoucherNo.BackColor = System.Drawing.Color.Transparent;
            this.txtVoucherNo.DataSource = null;
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.SelectedIndex = -1;
            this.txtVoucherNo.SelectedItem = null;
            this.txtVoucherNo.TabStop = false;
            // 
            // lblCancelStatus
            // 
            resources.ApplyResources(this.lblCancelStatus, "lblCancelStatus");
            this.lblCancelStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblCancelStatus.ForeColor = System.Drawing.Color.Crimson;
            this.lblCancelStatus.Name = "lblCancelStatus";
            // 
            // frmSupportEntry
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmSupportEntry";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.frmSupportEntry_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.frmSupportEntry_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.frmSupportEntry_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.frmSupportEntry_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.frmSupportEntry_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.frmSupportEntry_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.frmSupportEntry_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.frmSupportEntry_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.frmSupportEntry_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmSupportEntry_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.frmSupportEntry_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.frmSupportEntry_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.frmSupportEntry_atBeforeSearch);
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
        private atACCFramework.UserControls.atLabel lblHandledOrClosedBy;
        private atACCFramework.UserControls.atLabel lblRegisteredDate;
        private atACCFramework.UserControls.atDateTimePicker dtClosingDate;
        private atACCFramework.UserControls.atDateTimePicker dtRegisteredDate;
        private atACCFramework.UserControls.atButton btnNewStage;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.ComboBoxExt cmbStage;
        private atACCFramework.UserControls.TextBoxExt txtParty;
        private System.Windows.Forms.Label lblMandatory7;
        private atACCFramework.UserControls.atButton btnNewReportTo;
        private atACCFramework.UserControls.atButton btnNewRegisteredBy;
        private atACCFramework.UserControls.atButton btnNewStatus;
        private System.Windows.Forms.Button btnMiscellaneous;
        private atACCFramework.UserControls.atLabel lblReportTo;
        private atACCFramework.UserControls.ComboBoxExt cmbReportTo;
        private atACCFramework.UserControls.atLabel lblRegisteredBy;
        private atACCFramework.UserControls.ComboBoxExt cmbRegisteredBy;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblParty;
        private atACCFramework.UserControls.atLabel lblSupportMode;
        private atACCFramework.UserControls.ComboBoxExt cmbSupportMode;
        private atACCFramework.UserControls.atLabel lblEmail;
        private atACCFramework.UserControls.TextBoxExt txtEmail;
        private atACCFramework.UserControls.atLabel lblMobileNumber;
        private atACCFramework.UserControls.TextBoxExt txtMobileNumber;
        private atACCFramework.UserControls.atLabel lblCompany;
        private atACCFramework.UserControls.TextBoxExt txtCompany;
        private System.Windows.Forms.Label lblMandatory5;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.Label lblMandatory6;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.atLabel lblComplaint;
        private atACCFramework.UserControls.ComboBoxExt cmbComplaint;
        private atACCFramework.UserControls.atButton btnNewCreateTypeOfSupport;
        private atACCFramework.UserControls.atLabel lblTypeOfSupport;
        private atACCFramework.UserControls.ComboBoxExt cmbTypeOfSupport;
        private atACCFramework.UserControls.atLabel lblReportedPerson;
        private atACCFramework.UserControls.TextBoxExt txtReportedPerson;
        private atACCFramework.UserControls.atLabel lblRemarks;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.atButton btnNewSupportMode;
        private atACCFramework.UserControls.atLabel lblProduct;
        private atACCFramework.UserControls.TextBoxExt txtProduct;
        private atACCFramework.UserControls.atLabel lblPotential;
        private atACCFramework.UserControls.ComboBoxExt cmbPotential;
        private atACCFramework.UserControls.atButton btnNewResonse;
        private atACCFramework.UserControls.atLabel lblResponse;
        private atACCFramework.UserControls.ComboBoxExt cmbResponse;
        private atACCFramework.UserControls.atButton btnNewPotential;
        private atACCFramework.UserControls.atLabel lblExpectingClosingDate;
        private atACCFramework.UserControls.atDateTimePicker dtExpectingClosingDate;
        private atACCFramework.UserControls.atLabel lblClosingDate;
        private atACCFramework.UserControls.atLabel lblDaysToTaken;
        private atACCFramework.UserControls.TextBoxNormal txtTokenNumber;
        private atACCFramework.UserControls.atLabel lblTokenNumber;
        private atACCFramework.UserControls.TextBoxNormal txtNumberOfDaysToTaken;
        private System.Windows.Forms.Label lblCancelStatus;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory8;
        private System.Windows.Forms.Label lblMandatory9;
        private System.Windows.Forms.Button btnCheckHistory;
    }
}