namespace atACC.CRM.Transactions
{
    partial class frmLeadEmailSubmission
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLeadEmailSubmission));
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.atLeadInfo = new atACC.CRM.Transactions.User_Controls.atLeadInfo();
            this.lblEmailSendDate = new atACCFramework.UserControls.atLabel();
            this.dtSendDate = new atACCFramework.UserControls.atDateTimePicker();
            this.btnCreateSendBy = new atACCFramework.UserControls.atButton();
            this.lblContent = new atACCFramework.UserControls.atLabel();
            this.lblSendBy = new atACCFramework.UserControls.atLabel();
            this.lblSubject = new atACCFramework.UserControls.atLabel();
            this.lblBCC = new atACCFramework.UserControls.atLabel();
            this.lblCC = new atACCFramework.UserControls.atLabel();
            this.lblEmail = new atACCFramework.UserControls.atLabel();
            this.cmbSendBy = new atACCFramework.UserControls.ComboBoxExt();
            this.txtContent = new atACCFramework.UserControls.TextBoxExt();
            this.txtSubject = new atACCFramework.UserControls.TextBoxExt();
            this.txtBCC = new atACCFramework.UserControls.TextBoxExt();
            this.txtCC = new atACCFramework.UserControls.TextBoxExt();
            this.txtEmail = new atACCFramework.UserControls.TextBoxExt();
            this.lblRecipient = new atACCFramework.UserControls.atLabel();
            this.txtRecipient = new atACCFramework.UserControls.TextBoxExt();
            this.btnNewStatus = new atACCFramework.UserControls.atButton();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.lblLeadVoucher = new atACCFramework.UserControls.atLabel();
            this.txtLeadVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblCancelStatus = new System.Windows.Forms.Label();
            this.lblNote2 = new atACCFramework.UserControls.atLabel();
            this.txtNote2 = new atACCFramework.UserControls.TextBoxExt();
            this.txtNote1 = new atACCFramework.UserControls.TextBoxExt();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblNote1 = new atACCFramework.UserControls.atLabel();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.lblLeadName = new atACCFramework.UserControls.atLabel();
            this.txtLeadName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory7 = new System.Windows.Forms.Label();
            this.btnAttachments = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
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
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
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
            this.pnlMain.Controls.Add(this.atLeadInfo);
            this.pnlMain.Controls.Add(this.lblEmailSendDate);
            this.pnlMain.Controls.Add(this.dtSendDate);
            this.pnlMain.Controls.Add(this.btnCreateSendBy);
            this.pnlMain.Controls.Add(this.lblContent);
            this.pnlMain.Controls.Add(this.lblSendBy);
            this.pnlMain.Controls.Add(this.lblSubject);
            this.pnlMain.Controls.Add(this.lblBCC);
            this.pnlMain.Controls.Add(this.lblCC);
            this.pnlMain.Controls.Add(this.lblEmail);
            this.pnlMain.Controls.Add(this.cmbSendBy);
            this.pnlMain.Controls.Add(this.txtContent);
            this.pnlMain.Controls.Add(this.txtSubject);
            this.pnlMain.Controls.Add(this.txtBCC);
            this.pnlMain.Controls.Add(this.txtCC);
            this.pnlMain.Controls.Add(this.txtEmail);
            this.pnlMain.Controls.Add(this.lblRecipient);
            this.pnlMain.Controls.Add(this.txtRecipient);
            this.pnlMain.Controls.Add(this.btnNewStatus);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.lblLeadVoucher);
            this.pnlMain.Controls.Add(this.lblCancelStatus);
            this.pnlMain.Controls.Add(this.lblNote2);
            this.pnlMain.Controls.Add(this.txtNote2);
            this.pnlMain.Controls.Add(this.txtNote1);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.lblNote1);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.lblLeadName);
            this.pnlMain.Controls.Add(this.txtLeadName);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblMandatory7);
            this.pnlMain.Controls.Add(this.btnAttachments);
            this.pnlMain.Controls.Add(this.txtLeadVoucherNo);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // atLeadInfo
            // 
            resources.ApplyResources(this.atLeadInfo, "atLeadInfo");
            this.errProvider.SetError(this.atLeadInfo, resources.GetString("atLeadInfo.Error"));
            this.errProvider.SetIconAlignment(this.atLeadInfo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLeadInfo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLeadInfo, ((int)(resources.GetObject("atLeadInfo.IconPadding"))));
            this.atLeadInfo.LeadMode = "..";
            this.atLeadInfo.LeadName = "Lead Name";
            this.atLeadInfo.LeadRating = 0;
            this.atLeadInfo.LeadSource = "..";
            this.atLeadInfo.LeadStatus = "..";
            this.atLeadInfo.MobileNo = "..";
            this.atLeadInfo.Name = "atLeadInfo";
            // 
            // lblEmailSendDate
            // 
            resources.ApplyResources(this.lblEmailSendDate, "lblEmailSendDate");
            this.errProvider.SetError(this.lblEmailSendDate, resources.GetString("lblEmailSendDate.Error"));
            this.errProvider.SetIconAlignment(this.lblEmailSendDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmailSendDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmailSendDate, ((int)(resources.GetObject("lblEmailSendDate.IconPadding"))));
            this.lblEmailSendDate.Name = "lblEmailSendDate";
            this.lblEmailSendDate.RequiredField = false;
            // 
            // dtSendDate
            // 
            resources.ApplyResources(this.dtSendDate, "dtSendDate");
            this.dtSendDate.BackColor = System.Drawing.Color.Transparent;
            this.dtSendDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtSendDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtSendDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtSendDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtSendDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtSendDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtSendDate.Checked = true;
            this.dtSendDate.DisableCheckingFinancialPeriod = true;
            this.dtSendDate.DisbaleDateTimeFormat = false;
            this.dtSendDate.DisbaleShortDateTimeFormat = false;
            this.errProvider.SetError(this.dtSendDate, resources.GetString("dtSendDate.Error"));
            this.dtSendDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtSendDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtSendDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtSendDate, ((int)(resources.GetObject("dtSendDate.IconPadding"))));
            this.dtSendDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtSendDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtSendDate.Name = "dtSendDate";
            this.dtSendDate.Value = new System.DateTime(2022, 4, 22, 10, 5, 9, 86);
            this.dtSendDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtSendDate_KeyDown);
            // 
            // btnCreateSendBy
            // 
            resources.ApplyResources(this.btnCreateSendBy, "btnCreateSendBy");
            this.btnCreateSendBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnCreateSendBy, resources.GetString("btnCreateSendBy.Error"));
            this.btnCreateSendBy.FlatAppearance.BorderSize = 0;
            this.btnCreateSendBy.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnCreateSendBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCreateSendBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnCreateSendBy, ((int)(resources.GetObject("btnCreateSendBy.IconPadding"))));
            this.btnCreateSendBy.Name = "btnCreateSendBy";
            this.btnCreateSendBy.TabStop = false;
            this.btnCreateSendBy.Tag = "";
            this.btnCreateSendBy.UseVisualStyleBackColor = false;
            this.btnCreateSendBy.Click += new System.EventHandler(this.btnCreateSendBy_Click);
            // 
            // lblContent
            // 
            resources.ApplyResources(this.lblContent, "lblContent");
            this.errProvider.SetError(this.lblContent, resources.GetString("lblContent.Error"));
            this.errProvider.SetIconAlignment(this.lblContent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblContent.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblContent, ((int)(resources.GetObject("lblContent.IconPadding"))));
            this.lblContent.Name = "lblContent";
            this.lblContent.RequiredField = false;
            // 
            // lblSendBy
            // 
            resources.ApplyResources(this.lblSendBy, "lblSendBy");
            this.errProvider.SetError(this.lblSendBy, resources.GetString("lblSendBy.Error"));
            this.errProvider.SetIconAlignment(this.lblSendBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSendBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSendBy, ((int)(resources.GetObject("lblSendBy.IconPadding"))));
            this.lblSendBy.Name = "lblSendBy";
            this.lblSendBy.RequiredField = false;
            // 
            // lblSubject
            // 
            resources.ApplyResources(this.lblSubject, "lblSubject");
            this.errProvider.SetError(this.lblSubject, resources.GetString("lblSubject.Error"));
            this.errProvider.SetIconAlignment(this.lblSubject, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSubject.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSubject, ((int)(resources.GetObject("lblSubject.IconPadding"))));
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.RequiredField = false;
            // 
            // lblBCC
            // 
            resources.ApplyResources(this.lblBCC, "lblBCC");
            this.errProvider.SetError(this.lblBCC, resources.GetString("lblBCC.Error"));
            this.errProvider.SetIconAlignment(this.lblBCC, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBCC.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBCC, ((int)(resources.GetObject("lblBCC.IconPadding"))));
            this.lblBCC.Name = "lblBCC";
            this.lblBCC.RequiredField = false;
            // 
            // lblCC
            // 
            resources.ApplyResources(this.lblCC, "lblCC");
            this.errProvider.SetError(this.lblCC, resources.GetString("lblCC.Error"));
            this.errProvider.SetIconAlignment(this.lblCC, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCC.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCC, ((int)(resources.GetObject("lblCC.IconPadding"))));
            this.lblCC.Name = "lblCC";
            this.lblCC.RequiredField = false;
            // 
            // lblEmail
            // 
            resources.ApplyResources(this.lblEmail, "lblEmail");
            this.errProvider.SetError(this.lblEmail, resources.GetString("lblEmail.Error"));
            this.errProvider.SetIconAlignment(this.lblEmail, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmail.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmail, ((int)(resources.GetObject("lblEmail.IconPadding"))));
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.RequiredField = false;
            // 
            // cmbSendBy
            // 
            resources.ApplyResources(this.cmbSendBy, "cmbSendBy");
            this.cmbSendBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSendBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSendBy.DropDownHeight = 300;
            this.cmbSendBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbSendBy, resources.GetString("cmbSendBy.Error"));
            this.cmbSendBy.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbSendBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbSendBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbSendBy, ((int)(resources.GetObject("cmbSendBy.IconPadding"))));
            this.cmbSendBy.Name = "cmbSendBy";
            // 
            // txtContent
            // 
            this.txtContent.AcceptsReturn = true;
            resources.ApplyResources(this.txtContent, "txtContent");
            this.txtContent.BackColor = System.Drawing.SystemColors.Window;
            this.txtContent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtContent, resources.GetString("txtContent.Error"));
            this.txtContent.Format = null;
            this.errProvider.SetIconAlignment(this.txtContent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtContent.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtContent, ((int)(resources.GetObject("txtContent.IconPadding"))));
            this.txtContent.isAllowNegative = false;
            this.txtContent.isAllowSpecialChar = false;
            this.txtContent.isNumbersOnly = false;
            this.txtContent.isNumeric = false;
            this.txtContent.isTouchable = false;
            this.txtContent.Name = "txtContent";
            this.txtContent.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtSubject
            // 
            this.txtSubject.AcceptsReturn = true;
            resources.ApplyResources(this.txtSubject, "txtSubject");
            this.txtSubject.BackColor = System.Drawing.SystemColors.Window;
            this.txtSubject.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtSubject, resources.GetString("txtSubject.Error"));
            this.txtSubject.Format = null;
            this.errProvider.SetIconAlignment(this.txtSubject, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSubject.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtSubject, ((int)(resources.GetObject("txtSubject.IconPadding"))));
            this.txtSubject.isAllowNegative = false;
            this.txtSubject.isAllowSpecialChar = false;
            this.txtSubject.isNumbersOnly = false;
            this.txtSubject.isNumeric = false;
            this.txtSubject.isTouchable = false;
            this.txtSubject.Name = "txtSubject";
            this.txtSubject.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtBCC
            // 
            this.txtBCC.AcceptsReturn = true;
            resources.ApplyResources(this.txtBCC, "txtBCC");
            this.txtBCC.BackColor = System.Drawing.SystemColors.Window;
            this.txtBCC.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtBCC, resources.GetString("txtBCC.Error"));
            this.txtBCC.Format = null;
            this.errProvider.SetIconAlignment(this.txtBCC, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtBCC.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtBCC, ((int)(resources.GetObject("txtBCC.IconPadding"))));
            this.txtBCC.isAllowNegative = false;
            this.txtBCC.isAllowSpecialChar = false;
            this.txtBCC.isNumbersOnly = false;
            this.txtBCC.isNumeric = false;
            this.txtBCC.isTouchable = false;
            this.txtBCC.Name = "txtBCC";
            this.txtBCC.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtCC
            // 
            this.txtCC.AcceptsReturn = true;
            resources.ApplyResources(this.txtCC, "txtCC");
            this.txtCC.BackColor = System.Drawing.SystemColors.Window;
            this.txtCC.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtCC, resources.GetString("txtCC.Error"));
            this.txtCC.Format = null;
            this.errProvider.SetIconAlignment(this.txtCC, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCC.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCC, ((int)(resources.GetObject("txtCC.IconPadding"))));
            this.txtCC.isAllowNegative = false;
            this.txtCC.isAllowSpecialChar = false;
            this.txtCC.isNumbersOnly = false;
            this.txtCC.isNumeric = false;
            this.txtCC.isTouchable = false;
            this.txtCC.Name = "txtCC";
            this.txtCC.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtEmail
            // 
            this.txtEmail.AcceptsReturn = true;
            resources.ApplyResources(this.txtEmail, "txtEmail");
            this.txtEmail.BackColor = System.Drawing.SystemColors.Window;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtEmail, resources.GetString("txtEmail.Error"));
            this.txtEmail.Format = null;
            this.errProvider.SetIconAlignment(this.txtEmail, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtEmail.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtEmail, ((int)(resources.GetObject("txtEmail.IconPadding"))));
            this.txtEmail.isAllowNegative = false;
            this.txtEmail.isAllowSpecialChar = false;
            this.txtEmail.isNumbersOnly = false;
            this.txtEmail.isNumeric = false;
            this.txtEmail.isTouchable = false;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblRecipient
            // 
            resources.ApplyResources(this.lblRecipient, "lblRecipient");
            this.errProvider.SetError(this.lblRecipient, resources.GetString("lblRecipient.Error"));
            this.errProvider.SetIconAlignment(this.lblRecipient, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRecipient.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRecipient, ((int)(resources.GetObject("lblRecipient.IconPadding"))));
            this.lblRecipient.Name = "lblRecipient";
            this.lblRecipient.RequiredField = false;
            // 
            // txtRecipient
            // 
            this.txtRecipient.AcceptsReturn = true;
            resources.ApplyResources(this.txtRecipient, "txtRecipient");
            this.txtRecipient.BackColor = System.Drawing.SystemColors.Window;
            this.txtRecipient.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtRecipient, resources.GetString("txtRecipient.Error"));
            this.txtRecipient.Format = null;
            this.errProvider.SetIconAlignment(this.txtRecipient, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtRecipient.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtRecipient, ((int)(resources.GetObject("txtRecipient.IconPadding"))));
            this.txtRecipient.isAllowNegative = false;
            this.txtRecipient.isAllowSpecialChar = false;
            this.txtRecipient.isNumbersOnly = false;
            this.txtRecipient.isNumeric = false;
            this.txtRecipient.isTouchable = false;
            this.txtRecipient.Name = "txtRecipient";
            this.txtRecipient.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            this.txtCustomer.ReadOnly = true;
            this.txtCustomer.TabStop = false;
            this.txtCustomer.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblLeadVoucher
            // 
            resources.ApplyResources(this.lblLeadVoucher, "lblLeadVoucher");
            this.errProvider.SetError(this.lblLeadVoucher, resources.GetString("lblLeadVoucher.Error"));
            this.errProvider.SetIconAlignment(this.lblLeadVoucher, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLeadVoucher.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblLeadVoucher, ((int)(resources.GetObject("lblLeadVoucher.IconPadding"))));
            this.lblLeadVoucher.Name = "lblLeadVoucher";
            this.lblLeadVoucher.RequiredField = false;
            // 
            // txtLeadVoucherNo
            // 
            this.txtLeadVoucherNo.AcceptsReturn = true;
            resources.ApplyResources(this.txtLeadVoucherNo, "txtLeadVoucherNo");
            this.txtLeadVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtLeadVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtLeadVoucherNo, resources.GetString("txtLeadVoucherNo.Error"));
            this.txtLeadVoucherNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtLeadVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtLeadVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtLeadVoucherNo, ((int)(resources.GetObject("txtLeadVoucherNo.IconPadding"))));
            this.txtLeadVoucherNo.isAllowNegative = false;
            this.txtLeadVoucherNo.isAllowSpecialChar = false;
            this.txtLeadVoucherNo.isNumbersOnly = false;
            this.txtLeadVoucherNo.isNumeric = false;
            this.txtLeadVoucherNo.isTouchable = false;
            this.txtLeadVoucherNo.Name = "txtLeadVoucherNo";
            this.txtLeadVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtLeadVoucherNo.Enter += new System.EventHandler(this.txtLeadVoucherNo_Enter);
            this.txtLeadVoucherNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLeadVoucherNo_KeyPress);
            this.txtLeadVoucherNo.Leave += new System.EventHandler(this.txtLeadVoucherNo_Leave);
            this.txtLeadVoucherNo.MouseEnter += new System.EventHandler(this.txtLeadVoucherNo_MouseEnter);
            this.txtLeadVoucherNo.MouseLeave += new System.EventHandler(this.txtLeadVoucherNo_MouseLeave);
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
            // lblNote2
            // 
            resources.ApplyResources(this.lblNote2, "lblNote2");
            this.errProvider.SetError(this.lblNote2, resources.GetString("lblNote2.Error"));
            this.errProvider.SetIconAlignment(this.lblNote2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblNote2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblNote2, ((int)(resources.GetObject("lblNote2.IconPadding"))));
            this.lblNote2.Name = "lblNote2";
            this.lblNote2.RequiredField = false;
            // 
            // txtNote2
            // 
            resources.ApplyResources(this.txtNote2, "txtNote2");
            this.txtNote2.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtNote2, resources.GetString("txtNote2.Error"));
            this.txtNote2.Format = null;
            this.errProvider.SetIconAlignment(this.txtNote2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtNote2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtNote2, ((int)(resources.GetObject("txtNote2.IconPadding"))));
            this.txtNote2.isAllowNegative = false;
            this.txtNote2.isAllowSpecialChar = false;
            this.txtNote2.isNumbersOnly = false;
            this.txtNote2.isNumeric = false;
            this.txtNote2.isTouchable = false;
            this.txtNote2.Name = "txtNote2";
            this.txtNote2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtNote2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNote2_KeyDown);
            // 
            // txtNote1
            // 
            resources.ApplyResources(this.txtNote1, "txtNote1");
            this.txtNote1.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtNote1, resources.GetString("txtNote1.Error"));
            this.txtNote1.Format = null;
            this.errProvider.SetIconAlignment(this.txtNote1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtNote1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtNote1, ((int)(resources.GetObject("txtNote1.IconPadding"))));
            this.txtNote1.isAllowNegative = false;
            this.txtNote1.isAllowSpecialChar = false;
            this.txtNote1.isNumbersOnly = false;
            this.txtNote1.isNumeric = false;
            this.txtNote1.isTouchable = false;
            this.txtNote1.Name = "txtNote1";
            this.txtNote1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // lblNote1
            // 
            resources.ApplyResources(this.lblNote1, "lblNote1");
            this.errProvider.SetError(this.lblNote1, resources.GetString("lblNote1.Error"));
            this.errProvider.SetIconAlignment(this.lblNote1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblNote1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblNote1, ((int)(resources.GetObject("lblNote1.IconPadding"))));
            this.lblNote1.Name = "lblNote1";
            this.lblNote1.RequiredField = false;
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
            // lblLeadName
            // 
            resources.ApplyResources(this.lblLeadName, "lblLeadName");
            this.errProvider.SetError(this.lblLeadName, resources.GetString("lblLeadName.Error"));
            this.errProvider.SetIconAlignment(this.lblLeadName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLeadName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblLeadName, ((int)(resources.GetObject("lblLeadName.IconPadding"))));
            this.lblLeadName.Name = "lblLeadName";
            this.lblLeadName.RequiredField = false;
            // 
            // txtLeadName
            // 
            resources.ApplyResources(this.txtLeadName, "txtLeadName");
            this.txtLeadName.BackColor = System.Drawing.SystemColors.Window;
            this.txtLeadName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtLeadName, resources.GetString("txtLeadName.Error"));
            this.txtLeadName.Format = null;
            this.errProvider.SetIconAlignment(this.txtLeadName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtLeadName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtLeadName, ((int)(resources.GetObject("txtLeadName.IconPadding"))));
            this.txtLeadName.isAllowNegative = false;
            this.txtLeadName.isAllowSpecialChar = false;
            this.txtLeadName.isNumbersOnly = false;
            this.txtLeadName.isNumeric = false;
            this.txtLeadName.isTouchable = false;
            this.txtLeadName.Name = "txtLeadName";
            this.txtLeadName.ReadOnly = true;
            this.txtLeadName.TabStop = false;
            this.txtLeadName.Value = new decimal(new int[] {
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
            // lblMandatory7
            // 
            resources.ApplyResources(this.lblMandatory7, "lblMandatory7");
            this.errProvider.SetError(this.lblMandatory7, resources.GetString("lblMandatory7.Error"));
            this.lblMandatory7.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory7, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory7.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory7, ((int)(resources.GetObject("lblMandatory7.IconPadding"))));
            this.lblMandatory7.Name = "lblMandatory7";
            // 
            // btnAttachments
            // 
            resources.ApplyResources(this.btnAttachments, "btnAttachments");
            this.errProvider.SetError(this.btnAttachments, resources.GetString("btnAttachments.Error"));
            this.btnAttachments.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnAttachments, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnAttachments.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnAttachments, ((int)(resources.GetObject("btnAttachments.IconPadding"))));
            this.btnAttachments.Name = "btnAttachments";
            this.btnAttachments.TabStop = false;
            this.btnAttachments.UseVisualStyleBackColor = true;
            this.btnAttachments.Click += new System.EventHandler(this.btnAttachments_Click);
            // 
            // frmLeadEmailSubmission
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmLeadEmailSubmission";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.frmLeadEmailSubmission_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.frmLeadEmailSubmission_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.frmLeadEmailSubmission_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.frmLeadEmailSubmission_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.frmLeadEmailSubmission_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.frmLeadEmailSubmission_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.frmLeadEmailSubmission_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.frmLeadEmailSubmission_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.frmLeadEmailSubmission_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmLeadEmailSubmission_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.frmLeadEmailSubmission_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.frmLeadEmailSubmission_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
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
        private User_Controls.atLeadInfo atLeadInfo;
        private atACCFramework.UserControls.atButton btnNewStatus;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atLabel lblLeadVoucher;
        private atACCFramework.UserControls.TextBoxExt txtLeadVoucherNo;
        private System.Windows.Forms.Label lblCancelStatus;
        private atACCFramework.UserControls.atLabel lblNote2;
        private atACCFramework.UserControls.TextBoxExt txtNote2;
        private atACCFramework.UserControls.TextBoxExt txtNote1;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblNote1;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.atLabel lblLeadName;
        private atACCFramework.UserControls.TextBoxExt txtLeadName;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory7;
        private atACCFramework.UserControls.TextBoxExt txtContent;
        private atACCFramework.UserControls.TextBoxExt txtSubject;
        private atACCFramework.UserControls.TextBoxExt txtBCC;
        private atACCFramework.UserControls.TextBoxExt txtCC;
        private atACCFramework.UserControls.TextBoxExt txtEmail;
        private atACCFramework.UserControls.atLabel lblRecipient;
        private atACCFramework.UserControls.TextBoxExt txtRecipient;
        private atACCFramework.UserControls.ComboBoxExt cmbSendBy;
        private atACCFramework.UserControls.atLabel lblSubject;
        private atACCFramework.UserControls.atLabel lblBCC;
        private atACCFramework.UserControls.atLabel lblCC;
        private atACCFramework.UserControls.atLabel lblEmail;
        private atACCFramework.UserControls.atLabel lblContent;
        private atACCFramework.UserControls.atLabel lblSendBy;
        private atACCFramework.UserControls.atButton btnCreateSendBy;
        private System.Windows.Forms.Button btnAttachments;
        private atACCFramework.UserControls.atLabel lblEmailSendDate;
        private atACCFramework.UserControls.atDateTimePicker dtSendDate;
    }
}