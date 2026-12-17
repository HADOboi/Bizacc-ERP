namespace atACC.CRM.Transactions
{
    partial class frmSupportTransfer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSupportTransfer));
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.btnTransferingTo = new atACCFramework.UserControls.atButton();
            this.lblTransferingReason = new atACCFramework.UserControls.atLabel();
            this.txtTransferingReason = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblTokenNumber = new atACCFramework.UserControls.atLabel();
            this.txtTokenNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblSupportVoucher = new atACCFramework.UserControls.atLabel();
            this.txtSupportVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblCancelStatus = new System.Windows.Forms.Label();
            this.lblNote2 = new atACCFramework.UserControls.atLabel();
            this.txtNote2 = new atACCFramework.UserControls.TextBoxExt();
            this.txtNote1 = new atACCFramework.UserControls.TextBoxExt();
            this.cmbTransferingTo = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbTransferingFrom = new atACCFramework.UserControls.ComboBoxExt();
            this.lblNote1 = new atACCFramework.UserControls.atLabel();
            this.lblTransferingTo = new atACCFramework.UserControls.atLabel();
            this.lblTransferingFrom = new atACCFramework.UserControls.atLabel();
            this.lblParty = new atACCFramework.UserControls.atLabel();
            this.txtParty = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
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
            this.pnlMain.Controls.Add(this.btnTransferingTo);
            this.pnlMain.Controls.Add(this.lblTransferingReason);
            this.pnlMain.Controls.Add(this.lblMandatory4);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.pnlMain.Controls.Add(this.lblTokenNumber);
            this.pnlMain.Controls.Add(this.lblSupportVoucher);
            this.pnlMain.Controls.Add(this.lblCancelStatus);
            this.pnlMain.Controls.Add(this.lblNote2);
            this.pnlMain.Controls.Add(this.txtNote2);
            this.pnlMain.Controls.Add(this.txtNote1);
            this.pnlMain.Controls.Add(this.lblNote1);
            this.pnlMain.Controls.Add(this.lblTransferingTo);
            this.pnlMain.Controls.Add(this.lblTransferingFrom);
            this.pnlMain.Controls.Add(this.lblParty);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.txtTransferingReason);
            this.pnlMain.Controls.Add(this.txtTokenNumber);
            this.pnlMain.Controls.Add(this.txtSupportVoucherNo);
            this.pnlMain.Controls.Add(this.cmbTransferingTo);
            this.pnlMain.Controls.Add(this.cmbTransferingFrom);
            this.pnlMain.Controls.Add(this.txtParty);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // btnTransferingTo
            // 
            resources.ApplyResources(this.btnTransferingTo, "btnTransferingTo");
            this.btnTransferingTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnTransferingTo, resources.GetString("btnTransferingTo.Error"));
            this.btnTransferingTo.FlatAppearance.BorderSize = 0;
            this.btnTransferingTo.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnTransferingTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnTransferingTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnTransferingTo, ((int)(resources.GetObject("btnTransferingTo.IconPadding"))));
            this.btnTransferingTo.Name = "btnTransferingTo";
            this.btnTransferingTo.TabStop = false;
            this.btnTransferingTo.Tag = "";
            this.btnTransferingTo.UseVisualStyleBackColor = false;
            this.btnTransferingTo.Click += new System.EventHandler(this.btnTransferingTo_Click);
            // 
            // lblTransferingReason
            // 
            resources.ApplyResources(this.lblTransferingReason, "lblTransferingReason");
            this.errProvider.SetError(this.lblTransferingReason, resources.GetString("lblTransferingReason.Error"));
            this.errProvider.SetIconAlignment(this.lblTransferingReason, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTransferingReason.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTransferingReason, ((int)(resources.GetObject("lblTransferingReason.IconPadding"))));
            this.lblTransferingReason.Name = "lblTransferingReason";
            this.lblTransferingReason.RequiredField = false;
            // 
            // txtTransferingReason
            // 
            this.txtTransferingReason.AcceptsReturn = true;
            resources.ApplyResources(this.txtTransferingReason, "txtTransferingReason");
            this.txtTransferingReason.BackColor = System.Drawing.SystemColors.Window;
            this.txtTransferingReason.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtTransferingReason, resources.GetString("txtTransferingReason.Error"));
            this.txtTransferingReason.Format = null;
            this.errProvider.SetIconAlignment(this.txtTransferingReason, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtTransferingReason.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtTransferingReason, ((int)(resources.GetObject("txtTransferingReason.IconPadding"))));
            this.txtTransferingReason.isAllowNegative = false;
            this.txtTransferingReason.isAllowSpecialChar = false;
            this.txtTransferingReason.isNumbersOnly = false;
            this.txtTransferingReason.isNumeric = false;
            this.txtTransferingReason.isTouchable = false;
            this.txtTransferingReason.Name = "txtTransferingReason";
            this.txtTransferingReason.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.errProvider.SetError(this.lblMandatory3, resources.GetString("lblMandatory3.Error"));
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory3, ((int)(resources.GetObject("lblMandatory3.IconPadding"))));
            this.lblMandatory3.Name = "lblMandatory3";
            // 
            // lblTokenNumber
            // 
            resources.ApplyResources(this.lblTokenNumber, "lblTokenNumber");
            this.errProvider.SetError(this.lblTokenNumber, resources.GetString("lblTokenNumber.Error"));
            this.errProvider.SetIconAlignment(this.lblTokenNumber, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTokenNumber.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTokenNumber, ((int)(resources.GetObject("lblTokenNumber.IconPadding"))));
            this.lblTokenNumber.Name = "lblTokenNumber";
            this.lblTokenNumber.RequiredField = false;
            // 
            // txtTokenNumber
            // 
            resources.ApplyResources(this.txtTokenNumber, "txtTokenNumber");
            this.txtTokenNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtTokenNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtTokenNumber, resources.GetString("txtTokenNumber.Error"));
            this.txtTokenNumber.Format = null;
            this.errProvider.SetIconAlignment(this.txtTokenNumber, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtTokenNumber.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtTokenNumber, ((int)(resources.GetObject("txtTokenNumber.IconPadding"))));
            this.txtTokenNumber.isAllowNegative = false;
            this.txtTokenNumber.isAllowSpecialChar = false;
            this.txtTokenNumber.isNumbersOnly = false;
            this.txtTokenNumber.isNumeric = false;
            this.txtTokenNumber.isTouchable = false;
            this.txtTokenNumber.Name = "txtTokenNumber";
            this.txtTokenNumber.ReadOnly = true;
            this.txtTokenNumber.TabStop = false;
            this.txtTokenNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblSupportVoucher
            // 
            resources.ApplyResources(this.lblSupportVoucher, "lblSupportVoucher");
            this.errProvider.SetError(this.lblSupportVoucher, resources.GetString("lblSupportVoucher.Error"));
            this.errProvider.SetIconAlignment(this.lblSupportVoucher, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSupportVoucher.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSupportVoucher, ((int)(resources.GetObject("lblSupportVoucher.IconPadding"))));
            this.lblSupportVoucher.Name = "lblSupportVoucher";
            this.lblSupportVoucher.RequiredField = false;
            // 
            // txtSupportVoucherNo
            // 
            this.txtSupportVoucherNo.AcceptsReturn = true;
            resources.ApplyResources(this.txtSupportVoucherNo, "txtSupportVoucherNo");
            this.txtSupportVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtSupportVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtSupportVoucherNo, resources.GetString("txtSupportVoucherNo.Error"));
            this.txtSupportVoucherNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtSupportVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSupportVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtSupportVoucherNo, ((int)(resources.GetObject("txtSupportVoucherNo.IconPadding"))));
            this.txtSupportVoucherNo.isAllowNegative = false;
            this.txtSupportVoucherNo.isAllowSpecialChar = false;
            this.txtSupportVoucherNo.isNumbersOnly = false;
            this.txtSupportVoucherNo.isNumeric = false;
            this.txtSupportVoucherNo.isTouchable = false;
            this.txtSupportVoucherNo.Name = "txtSupportVoucherNo";
            this.txtSupportVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSupportVoucherNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSupportVoucherNo_KeyPress);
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
            // cmbTransferingTo
            // 
            resources.ApplyResources(this.cmbTransferingTo, "cmbTransferingTo");
            this.cmbTransferingTo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTransferingTo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTransferingTo.DropDownHeight = 300;
            this.cmbTransferingTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbTransferingTo, resources.GetString("cmbTransferingTo.Error"));
            this.cmbTransferingTo.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbTransferingTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbTransferingTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbTransferingTo, ((int)(resources.GetObject("cmbTransferingTo.IconPadding"))));
            this.cmbTransferingTo.Name = "cmbTransferingTo";
            // 
            // cmbTransferingFrom
            // 
            resources.ApplyResources(this.cmbTransferingFrom, "cmbTransferingFrom");
            this.cmbTransferingFrom.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTransferingFrom.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTransferingFrom.DropDownHeight = 300;
            this.cmbTransferingFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbTransferingFrom, resources.GetString("cmbTransferingFrom.Error"));
            this.cmbTransferingFrom.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbTransferingFrom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbTransferingFrom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbTransferingFrom, ((int)(resources.GetObject("cmbTransferingFrom.IconPadding"))));
            this.cmbTransferingFrom.Name = "cmbTransferingFrom";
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
            // lblTransferingTo
            // 
            resources.ApplyResources(this.lblTransferingTo, "lblTransferingTo");
            this.errProvider.SetError(this.lblTransferingTo, resources.GetString("lblTransferingTo.Error"));
            this.errProvider.SetIconAlignment(this.lblTransferingTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTransferingTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTransferingTo, ((int)(resources.GetObject("lblTransferingTo.IconPadding"))));
            this.lblTransferingTo.Name = "lblTransferingTo";
            this.lblTransferingTo.RequiredField = false;
            // 
            // lblTransferingFrom
            // 
            resources.ApplyResources(this.lblTransferingFrom, "lblTransferingFrom");
            this.errProvider.SetError(this.lblTransferingFrom, resources.GetString("lblTransferingFrom.Error"));
            this.errProvider.SetIconAlignment(this.lblTransferingFrom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTransferingFrom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTransferingFrom, ((int)(resources.GetObject("lblTransferingFrom.IconPadding"))));
            this.lblTransferingFrom.Name = "lblTransferingFrom";
            this.lblTransferingFrom.RequiredField = false;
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
            this.txtParty.ReadOnly = true;
            this.txtParty.TabStop = false;
            this.txtParty.Value = new decimal(new int[] {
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
            // frmSupportTransfer
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmSupportTransfer";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.frmSupportTransfer_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.frmSupportTransfer_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.frmSupportTransfer_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.frmSupportTransfer_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.frmSupportTransfer_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.frmSupportTransfer_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.frmSupportTransfer_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.frmSupportTransfer_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.frmSupportTransfer_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmSupportTransfer_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.frmSupportTransfer_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.frmSupportTransfer_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.frmSupportTransfer_atBeforeSearch);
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
        private atACCFramework.UserControls.atButton btnTransferingTo;
        private atACCFramework.UserControls.atLabel lblTransferingReason;
        private atACCFramework.UserControls.TextBoxExt txtTransferingReason;
        private System.Windows.Forms.Label lblMandatory4;
        private System.Windows.Forms.Label lblMandatory3;
        private atACCFramework.UserControls.atLabel lblTokenNumber;
        private atACCFramework.UserControls.TextBoxExt txtTokenNumber;
        private atACCFramework.UserControls.atLabel lblSupportVoucher;
        private atACCFramework.UserControls.TextBoxExt txtSupportVoucherNo;
        private System.Windows.Forms.Label lblCancelStatus;
        private atACCFramework.UserControls.atLabel lblNote2;
        private atACCFramework.UserControls.TextBoxExt txtNote2;
        private atACCFramework.UserControls.TextBoxExt txtNote1;
        private atACCFramework.UserControls.ComboBoxExt cmbTransferingTo;
        private atACCFramework.UserControls.ComboBoxExt cmbTransferingFrom;
        private atACCFramework.UserControls.atLabel lblNote1;
        private atACCFramework.UserControls.atLabel lblTransferingTo;
        private atACCFramework.UserControls.atLabel lblTransferingFrom;
        private atACCFramework.UserControls.atLabel lblParty;
        private atACCFramework.UserControls.TextBoxExt txtParty;
        private System.Windows.Forms.Label lblMandatory1;
    }
}