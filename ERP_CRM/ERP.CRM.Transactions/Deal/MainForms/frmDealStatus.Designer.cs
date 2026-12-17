namespace atACC.CRM.Transactions
{
    partial class frmDealStatus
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDealStatus));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.atDealInfo = new atACC.CRM.Transactions.User_Controls.atDealInfo();
            this.lblClosedBy = new atACCFramework.UserControls.atLabel();
            this.cmbClosedBy = new atACCFramework.UserControls.ComboBoxExt();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.lblRating = new atACCFramework.UserControls.atLabel();
            this.ratDeal = new atACC.CRM.Transactions.User_Controls.atStarRating();
            this.lblClosingDate = new atACCFramework.UserControls.atLabel();
            this.dtClosingDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblMandatory6 = new System.Windows.Forms.Label();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.lblDealVoucher = new atACCFramework.UserControls.atLabel();
            this.txtDealVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblDealName = new atACCFramework.UserControls.atLabel();
            this.txtDealName = new atACCFramework.UserControls.TextBoxExt();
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
            this.pnlMain.Controls.Add(this.atDealInfo);
            this.pnlMain.Controls.Add(this.lblClosedBy);
            this.pnlMain.Controls.Add(this.cmbClosedBy);
            this.pnlMain.Controls.Add(this.btnCancel);
            this.pnlMain.Controls.Add(this.btnOK);
            this.pnlMain.Controls.Add(this.lblRating);
            this.pnlMain.Controls.Add(this.ratDeal);
            this.pnlMain.Controls.Add(this.lblClosingDate);
            this.pnlMain.Controls.Add(this.dtClosingDate);
            this.pnlMain.Controls.Add(this.lblMandatory6);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.lblDealVoucher);
            this.pnlMain.Controls.Add(this.txtDealVoucherNo);
            this.pnlMain.Controls.Add(this.lblDealName);
            this.pnlMain.Controls.Add(this.txtDealName);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // atDealInfo
            // 
            resources.ApplyResources(this.atDealInfo, "atDealInfo");
            this.atDealInfo.DealMode = "..";
            this.atDealInfo.DealName = "Deal Name";
            this.atDealInfo.DealRating = 0;
            this.atDealInfo.DealSource = "..";
            this.atDealInfo.DealStage = "..";
            this.atDealInfo.DealStatus = "..";
            this.errProvider.SetError(this.atDealInfo, resources.GetString("atDealInfo.Error"));
            this.errProvider.SetIconAlignment(this.atDealInfo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atDealInfo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atDealInfo, ((int)(resources.GetObject("atDealInfo.IconPadding"))));
            this.atDealInfo.MobileNo = "..";
            this.atDealInfo.Name = "atDealInfo";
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
            // lblRating
            // 
            resources.ApplyResources(this.lblRating, "lblRating");
            this.errProvider.SetError(this.lblRating, resources.GetString("lblRating.Error"));
            this.errProvider.SetIconAlignment(this.lblRating, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRating.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRating, ((int)(resources.GetObject("lblRating.IconPadding"))));
            this.lblRating.Name = "lblRating";
            this.lblRating.RequiredField = false;
            // 
            // ratDeal
            // 
            resources.ApplyResources(this.ratDeal, "ratDeal");
            this.errProvider.SetError(this.ratDeal, resources.GetString("ratDeal.Error"));
            this.errProvider.SetIconAlignment(this.ratDeal, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ratDeal.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ratDeal, ((int)(resources.GetObject("ratDeal.IconPadding"))));
            this.ratDeal.Name = "ratDeal";
            this.ratDeal.Rating = 0;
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
            // lblDealVoucher
            // 
            resources.ApplyResources(this.lblDealVoucher, "lblDealVoucher");
            this.errProvider.SetError(this.lblDealVoucher, resources.GetString("lblDealVoucher.Error"));
            this.errProvider.SetIconAlignment(this.lblDealVoucher, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDealVoucher.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDealVoucher, ((int)(resources.GetObject("lblDealVoucher.IconPadding"))));
            this.lblDealVoucher.Name = "lblDealVoucher";
            this.lblDealVoucher.RequiredField = false;
            // 
            // txtDealVoucherNo
            // 
            this.txtDealVoucherNo.AcceptsReturn = true;
            resources.ApplyResources(this.txtDealVoucherNo, "txtDealVoucherNo");
            this.txtDealVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtDealVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtDealVoucherNo, resources.GetString("txtDealVoucherNo.Error"));
            this.txtDealVoucherNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtDealVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDealVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtDealVoucherNo, ((int)(resources.GetObject("txtDealVoucherNo.IconPadding"))));
            this.txtDealVoucherNo.isAllowNegative = false;
            this.txtDealVoucherNo.isAllowSpecialChar = false;
            this.txtDealVoucherNo.isNumbersOnly = false;
            this.txtDealVoucherNo.isNumeric = false;
            this.txtDealVoucherNo.isTouchable = false;
            this.txtDealVoucherNo.Name = "txtDealVoucherNo";
            this.txtDealVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDealVoucherNo.Enter += new System.EventHandler(this.txtDealVoucherNo_Enter);
            this.txtDealVoucherNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDealVoucherNo_KeyPress);
            this.txtDealVoucherNo.Leave += new System.EventHandler(this.txtDealVoucherNo_Leave);
            this.txtDealVoucherNo.MouseEnter += new System.EventHandler(this.txtDealVoucherNo_MouseEnter);
            this.txtDealVoucherNo.MouseLeave += new System.EventHandler(this.txtDealVoucherNo_MouseLeave);
            // 
            // lblDealName
            // 
            resources.ApplyResources(this.lblDealName, "lblDealName");
            this.errProvider.SetError(this.lblDealName, resources.GetString("lblDealName.Error"));
            this.errProvider.SetIconAlignment(this.lblDealName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDealName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDealName, ((int)(resources.GetObject("lblDealName.IconPadding"))));
            this.lblDealName.Name = "lblDealName";
            this.lblDealName.RequiredField = false;
            // 
            // txtDealName
            // 
            resources.ApplyResources(this.txtDealName, "txtDealName");
            this.txtDealName.BackColor = System.Drawing.SystemColors.Window;
            this.txtDealName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtDealName, resources.GetString("txtDealName.Error"));
            this.txtDealName.Format = null;
            this.errProvider.SetIconAlignment(this.txtDealName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDealName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtDealName, ((int)(resources.GetObject("txtDealName.IconPadding"))));
            this.txtDealName.isAllowNegative = false;
            this.txtDealName.isAllowSpecialChar = false;
            this.txtDealName.isNumbersOnly = false;
            this.txtDealName.isNumeric = false;
            this.txtDealName.isTouchable = false;
            this.txtDealName.Name = "txtDealName";
            this.txtDealName.ReadOnly = true;
            this.txtDealName.TabStop = false;
            this.txtDealName.Value = new decimal(new int[] {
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
            // frmDealStatus
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmDealStatus";
            this.Load += new System.EventHandler(this.frmUpdateDealStatus_Load);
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
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atLabel lblDealVoucher;
        private atACCFramework.UserControls.TextBoxExt txtDealVoucherNo;
        private atACCFramework.UserControls.atLabel lblDealName;
        private atACCFramework.UserControls.TextBoxExt txtDealName;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory6;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblClosingDate;
        private atACCFramework.UserControls.atDateTimePicker dtClosingDate;
        private atACCFramework.UserControls.atLabel lblRating;
        private User_Controls.atStarRating ratDeal;
        private User_Controls.atDealInfo atDealInfo;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.ErrorProvider errProvider;
        private atACCFramework.UserControls.atLabel lblClosedBy;
        private atACCFramework.UserControls.ComboBoxExt cmbClosedBy;
    }
}