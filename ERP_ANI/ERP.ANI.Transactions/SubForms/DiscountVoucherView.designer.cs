namespace atACC.ANI.Transactions
{
    partial class DiscountVoucherView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DiscountVoucherView));
            this.txtCustomerName = new atACCFramework.UserControls.TextBoxExt();
            this.txtMobileNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblMobileNumber = new atACCFramework.UserControls.atLabel();
            this.txtValue = new atACCFramework.UserControls.TextBoxExt();
            this.lblValue = new atACCFramework.UserControls.atLabel();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.cmbDiscountAccount = new atACCFramework.UserControls.ComboBoxExt();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.lblAccount = new atACCFramework.UserControls.atLabel();
            this.lblCustomerName = new atACCFramework.UserControls.atLabel();
            this.lblRemarks = new atACCFramework.UserControls.atLabel();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.btnGenerateCard = new atACCFramework.UserControls.atButton();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.chkExpiryDate = new System.Windows.Forms.CheckBox();
            this.dtExpiryDate = new atACCFramework.UserControls.atDateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // txtCustomerName
            // 
            resources.ApplyResources(this.txtCustomerName, "txtCustomerName");
            this.txtCustomerName.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomerName.Format = null;
            this.errProvider.SetIconAlignment(this.txtCustomerName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCustomerName.IconAlignment"))));
            this.txtCustomerName.isAllowNegative = false;
            this.txtCustomerName.isAllowSpecialChar = false;
            this.txtCustomerName.isNumbersOnly = false;
            this.txtCustomerName.isNumeric = false;
            this.txtCustomerName.isTouchable = true;
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtMobileNo
            // 
            resources.ApplyResources(this.txtMobileNo, "txtMobileNo");
            this.txtMobileNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtMobileNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMobileNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtMobileNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtMobileNo.IconAlignment"))));
            this.txtMobileNo.isAllowNegative = false;
            this.txtMobileNo.isAllowSpecialChar = false;
            this.txtMobileNo.isNumbersOnly = false;
            this.txtMobileNo.isNumeric = false;
            this.txtMobileNo.isTouchable = true;
            this.txtMobileNo.Name = "txtMobileNo";
            this.txtMobileNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMobileNumber
            // 
            resources.ApplyResources(this.lblMobileNumber, "lblMobileNumber");
            this.errProvider.SetIconAlignment(this.lblMobileNumber, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMobileNumber.IconAlignment"))));
            this.lblMobileNumber.Name = "lblMobileNumber";
            this.lblMobileNumber.RequiredField = false;
            // 
            // txtValue
            // 
            resources.ApplyResources(this.txtValue, "txtValue");
            this.txtValue.BackColor = System.Drawing.SystemColors.Window;
            this.txtValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtValue.Format = null;
            this.errProvider.SetIconAlignment(this.txtValue, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtValue.IconAlignment"))));
            this.txtValue.isAllowNegative = false;
            this.txtValue.isAllowSpecialChar = false;
            this.txtValue.isNumbersOnly = false;
            this.txtValue.isNumeric = true;
            this.txtValue.isTouchable = true;
            this.txtValue.Name = "txtValue";
            this.txtValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblValue
            // 
            resources.ApplyResources(this.lblValue, "lblValue");
            this.errProvider.SetIconAlignment(this.lblValue, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblValue.IconAlignment"))));
            this.lblValue.Name = "lblValue";
            this.lblValue.RequiredField = false;
            // 
            // txtRemarks
            // 
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRemarks.Format = null;
            this.errProvider.SetIconAlignment(this.txtRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtRemarks.IconAlignment"))));
            this.txtRemarks.isAllowNegative = false;
            this.txtRemarks.isAllowSpecialChar = false;
            this.txtRemarks.isNumbersOnly = false;
            this.txtRemarks.isNumeric = false;
            this.txtRemarks.isTouchable = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbDiscountAccount
            // 
            resources.ApplyResources(this.cmbDiscountAccount, "cmbDiscountAccount");
            this.cmbDiscountAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDiscountAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDiscountAccount.DropDownHeight = 300;
            this.cmbDiscountAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiscountAccount.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbDiscountAccount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbDiscountAccount.IconAlignment"))));
            this.cmbDiscountAccount.Name = "cmbDiscountAccount";
            // 
            // chkActive
            // 
            resources.ApplyResources(this.chkActive, "chkActive");
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Name = "chkActive";
            this.chkActive.UseVisualStyleBackColor = true;
            // 
            // lblAccount
            // 
            resources.ApplyResources(this.lblAccount, "lblAccount");
            this.errProvider.SetIconAlignment(this.lblAccount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAccount.IconAlignment"))));
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.RequiredField = false;
            // 
            // lblCustomerName
            // 
            resources.ApplyResources(this.lblCustomerName, "lblCustomerName");
            this.errProvider.SetIconAlignment(this.lblCustomerName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCustomerName.IconAlignment"))));
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.RequiredField = false;
            // 
            // lblRemarks
            // 
            resources.ApplyResources(this.lblRemarks, "lblRemarks");
            this.errProvider.SetIconAlignment(this.lblRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRemarks.IconAlignment"))));
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.RequiredField = false;
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.errProvider.SetIconAlignment(this.lblStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStatus.IconAlignment"))));
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // btnGenerateCard
            // 
            this.btnGenerateCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnGenerateCard.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnGenerateCard, "btnGenerateCard");
            this.btnGenerateCard.ForeColor = System.Drawing.Color.White;
            this.btnGenerateCard.Name = "btnGenerateCard";
            this.btnGenerateCard.UseVisualStyleBackColor = false;
            this.btnGenerateCard.Click += new System.EventHandler(this.btnGenerateCard_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.chkExpiryDate);
            this.pnlMain.Controls.Add(this.dtExpiryDate);
            this.pnlMain.Controls.Add(this.btnGenerateCard);
            this.pnlMain.Controls.Add(this.lblValue);
            this.pnlMain.Controls.Add(this.cmbDiscountAccount);
            this.pnlMain.Controls.Add(this.lblMobileNumber);
            this.pnlMain.Controls.Add(this.lblAccount);
            this.pnlMain.Controls.Add(this.txtCustomerName);
            this.pnlMain.Controls.Add(this.txtRemarks);
            this.pnlMain.Controls.Add(this.lblCustomerName);
            this.pnlMain.Controls.Add(this.chkActive);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.lblRemarks);
            this.pnlMain.Controls.Add(this.txtValue);
            this.pnlMain.Controls.Add(this.txtMobileNo);
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Name = "pnlMain";
            // 
            // chkExpiryDate
            // 
            resources.ApplyResources(this.chkExpiryDate, "chkExpiryDate");
            this.chkExpiryDate.Name = "chkExpiryDate";
            this.chkExpiryDate.UseVisualStyleBackColor = true;
            this.chkExpiryDate.CheckedChanged += new System.EventHandler(this.chkExpiryDate_CheckedChanged);
            // 
            // dtExpiryDate
            // 
            resources.ApplyResources(this.dtExpiryDate, "dtExpiryDate");
            this.dtExpiryDate.BackColor = System.Drawing.Color.Transparent;
            this.dtExpiryDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtExpiryDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtExpiryDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtExpiryDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtExpiryDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtExpiryDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtExpiryDate.Checked = true;
            this.dtExpiryDate.DisbaleDateTimeFormat = false;
            this.dtExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtExpiryDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtExpiryDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtExpiryDate.Name = "dtExpiryDate";
            this.dtExpiryDate.Value = new System.DateTime(2021, 5, 1, 14, 43, 38, 824);
            // 
            // DiscountVoucherView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "DiscountVoucherView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.DiscountVoucherView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.DiscountVoucherView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.DiscountVoucherView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.DiscountVoucherView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.DiscountVoucherView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.DiscountVoucherView_atDelete);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.DiscountVoucherView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.DiscountVoucherView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.DiscountVoucherView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.DiscountVoucherView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.DiscountVoucherView_atBeforeSearch);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DiscountVoucherView_FormClosing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DiscountVoucherView_KeyDown);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.TextBoxExt txtCustomerName;
        private atACCFramework.UserControls.TextBoxExt txtMobileNo;
        private atACCFramework.UserControls.atLabel lblMobileNumber;
        private atACCFramework.UserControls.TextBoxExt txtValue;
        private atACCFramework.UserControls.atLabel lblValue;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.ComboBoxExt cmbDiscountAccount;
        private System.Windows.Forms.CheckBox chkActive;
        private atACCFramework.UserControls.atLabel lblAccount;
        private atACCFramework.UserControls.atLabel lblCustomerName;
        private atACCFramework.UserControls.atLabel lblRemarks;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.atButton btnGenerateCard;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atDateTimePicker dtExpiryDate;
        private System.Windows.Forms.CheckBox chkExpiryDate;
    }
}