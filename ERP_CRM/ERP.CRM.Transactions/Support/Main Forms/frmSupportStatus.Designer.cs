namespace atACC.CRM.Transactions
{
    partial class frmSupportStatus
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSupportStatus));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblClosedBy = new atACCFramework.UserControls.atLabel();
            this.cmbClosedBy = new atACCFramework.UserControls.ComboBoxExt();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.lblClosingDate = new atACCFramework.UserControls.atLabel();
            this.dtClosingDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblMandatory6 = new System.Windows.Forms.Label();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblTokenNumber = new atACCFramework.UserControls.atLabel();
            this.txtTokenNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblSupportVoucher = new atACCFramework.UserControls.atLabel();
            this.txtSupportVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblParty = new atACCFramework.UserControls.atLabel();
            this.txtParty = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.errProvider.SetError(this.pnlHeader, resources.GetString("pnlHeader.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader, ((int)(resources.GetObject("pnlHeader.IconPadding"))));
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.errProvider.SetError(this.btnSeperator0, resources.GetString("btnSeperator0.Error"));
            this.btnSeperator0.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator0, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator0.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator0, ((int)(resources.GetObject("btnSeperator0.IconPadding"))));
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.errProvider.SetError(this.btnClose, resources.GetString("btnClose.Error"));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.btnClose, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnClose.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnClose, ((int)(resources.GetObject("btnClose.IconPadding"))));
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblClosedBy);
            this.pnlMain.Controls.Add(this.cmbClosedBy);
            this.pnlMain.Controls.Add(this.btnCancel);
            this.pnlMain.Controls.Add(this.btnOK);
            this.pnlMain.Controls.Add(this.lblClosingDate);
            this.pnlMain.Controls.Add(this.dtClosingDate);
            this.pnlMain.Controls.Add(this.lblMandatory6);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.lblTokenNumber);
            this.pnlMain.Controls.Add(this.txtTokenNumber);
            this.pnlMain.Controls.Add(this.lblSupportVoucher);
            this.pnlMain.Controls.Add(this.txtSupportVoucherNo);
            this.pnlMain.Controls.Add(this.lblParty);
            this.pnlMain.Controls.Add(this.txtParty);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // lblClosedBy
            // 
            resources.ApplyResources(this.lblClosedBy, "lblClosedBy");
            this.errProvider.SetError(this.lblClosedBy, resources.GetString("lblClosedBy.Error"));
            this.errProvider.SetIconAlignment(this.lblClosedBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblClosedBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblClosedBy, ((int)(resources.GetObject("lblClosedBy.IconPadding"))));
            this.lblClosedBy.Name = "lblClosedBy";
            this.lblClosedBy.RequiredField = false;
            // 
            // cmbClosedBy
            // 
            resources.ApplyResources(this.cmbClosedBy, "cmbClosedBy");
            this.cmbClosedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbClosedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbClosedBy.DropDownHeight = 300;
            this.cmbClosedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbClosedBy, resources.GetString("cmbClosedBy.Error"));
            this.cmbClosedBy.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbClosedBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbClosedBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbClosedBy, ((int)(resources.GetObject("cmbClosedBy.IconPadding"))));
            this.cmbClosedBy.Name = "cmbClosedBy";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnCancel, resources.GetString("btnCancel.Error"));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnCancel, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCancel.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnCancel, ((int)(resources.GetObject("btnCancel.IconPadding"))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnOK, resources.GetString("btnOK.Error"));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnOK, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnOK.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnOK, ((int)(resources.GetObject("btnOK.IconPadding"))));
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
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
            this.errProvider.SetError(this.dtClosingDate, resources.GetString("dtClosingDate.Error"));
            this.dtClosingDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtClosingDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtClosingDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtClosingDate, ((int)(resources.GetObject("dtClosingDate.IconPadding"))));
            this.dtClosingDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtClosingDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtClosingDate.Name = "dtClosingDate";
            this.dtClosingDate.Value = new System.DateTime(2022, 4, 22, 10, 5, 9, 86);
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
            // errProvider
            // 
            this.errProvider.ContainerControl = this;
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // frmSupportStatus
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmSupportStatus";
            this.Load += new System.EventHandler(this.frmUpdateSupportStatus_Load);
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblTokenNumber;
        private atACCFramework.UserControls.TextBoxExt txtTokenNumber;
        private atACCFramework.UserControls.atLabel lblSupportVoucher;
        private atACCFramework.UserControls.TextBoxExt txtSupportVoucherNo;
        private atACCFramework.UserControls.atLabel lblParty;
        private atACCFramework.UserControls.TextBoxExt txtParty;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory6;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblClosingDate;
        private atACCFramework.UserControls.atDateTimePicker dtClosingDate;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.ErrorProvider errProvider;
        private atACCFramework.UserControls.atLabel lblClosedBy;
        private atACCFramework.UserControls.ComboBoxExt cmbClosedBy;
    }
}