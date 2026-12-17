namespace atACC.CRM.Transactions
{
    partial class frmDealTransfer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDealTransfer));
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.atDealInfo = new atACC.CRM.Transactions.User_Controls.atDealInfo();
            this.btnTransferingTo = new atACCFramework.UserControls.atButton();
            this.lblTransferingReason = new atACCFramework.UserControls.atLabel();
            this.txtTransferingReason = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.lblDealVoucher = new atACCFramework.UserControls.atLabel();
            this.txtDealVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblCancelStatus = new System.Windows.Forms.Label();
            this.lblNote2 = new atACCFramework.UserControls.atLabel();
            this.txtNote2 = new atACCFramework.UserControls.TextBoxExt();
            this.cmbTransferingTo = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbTransferingFrom = new atACCFramework.UserControls.ComboBoxExt();
            this.lblNote1 = new atACCFramework.UserControls.atLabel();
            this.lblTransferingTo = new atACCFramework.UserControls.atLabel();
            this.lblTransferingFrom = new atACCFramework.UserControls.atLabel();
            this.lblDealName = new atACCFramework.UserControls.atLabel();
            this.txtDealName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.txtNote1 = new atACCFramework.UserControls.TextBoxExt();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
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
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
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
            // lblVoucherDate
            // 
            resources.ApplyResources(this.lblVoucherDate, "lblVoucherDate");
            this.lblVoucherDate.Name = "lblVoucherDate";
            this.lblVoucherDate.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.atDealInfo);
            this.pnlMain.Controls.Add(this.btnTransferingTo);
            this.pnlMain.Controls.Add(this.lblTransferingReason);
            this.pnlMain.Controls.Add(this.txtTransferingReason);
            this.pnlMain.Controls.Add(this.lblMandatory4);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.lblDealVoucher);
            this.pnlMain.Controls.Add(this.txtDealVoucherNo);
            this.pnlMain.Controls.Add(this.lblCancelStatus);
            this.pnlMain.Controls.Add(this.lblNote2);
            this.pnlMain.Controls.Add(this.txtNote2);
            this.pnlMain.Controls.Add(this.cmbTransferingTo);
            this.pnlMain.Controls.Add(this.cmbTransferingFrom);
            this.pnlMain.Controls.Add(this.lblNote1);
            this.pnlMain.Controls.Add(this.lblTransferingTo);
            this.pnlMain.Controls.Add(this.lblTransferingFrom);
            this.pnlMain.Controls.Add(this.lblDealName);
            this.pnlMain.Controls.Add(this.txtDealName);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.txtNote1);
            this.pnlMain.Name = "pnlMain";
            // 
            // atDealInfo
            // 
            this.atDealInfo.DealMode = "..";
            this.atDealInfo.DealName = "Deal Name";
            this.atDealInfo.DealRating = 0;
            this.atDealInfo.DealSource = "..";
            this.atDealInfo.DealStage = "..";
            this.atDealInfo.DealStatus = "..";
            resources.ApplyResources(this.atDealInfo, "atDealInfo");
            this.atDealInfo.MobileNo = "..";
            this.atDealInfo.Name = "atDealInfo";
            // 
            // btnTransferingTo
            // 
            this.btnTransferingTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnTransferingTo.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnTransferingTo, "btnTransferingTo");
            this.btnTransferingTo.ForeColor = System.Drawing.Color.White;
            this.btnTransferingTo.Name = "btnTransferingTo";
            this.btnTransferingTo.TabStop = false;
            this.btnTransferingTo.Tag = "";
            this.btnTransferingTo.UseVisualStyleBackColor = false;
            this.btnTransferingTo.Click += new System.EventHandler(this.btnTransferingTo_Click);
            // 
            // lblTransferingReason
            // 
            resources.ApplyResources(this.lblTransferingReason, "lblTransferingReason");
            this.lblTransferingReason.Name = "lblTransferingReason";
            this.lblTransferingReason.RequiredField = false;
            // 
            // txtTransferingReason
            // 
            this.txtTransferingReason.AcceptsReturn = true;
            this.txtTransferingReason.BackColor = System.Drawing.SystemColors.Window;
            this.txtTransferingReason.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTransferingReason.Format = null;
            this.txtTransferingReason.isAllowNegative = false;
            this.txtTransferingReason.isAllowSpecialChar = false;
            this.txtTransferingReason.isNumbersOnly = false;
            this.txtTransferingReason.isNumeric = false;
            this.txtTransferingReason.isTouchable = false;
            resources.ApplyResources(this.txtTransferingReason, "txtTransferingReason");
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
            this.lblMandatory4.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory4.Name = "lblMandatory4";
            // 
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory3.Name = "lblMandatory3";
            // 
            // lblCustomer
            // 
            resources.ApplyResources(this.lblCustomer, "lblCustomer");
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.RequiredField = false;
            // 
            // txtCustomer
            // 
            this.txtCustomer.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomer.Format = null;
            this.txtCustomer.isAllowNegative = false;
            this.txtCustomer.isAllowSpecialChar = false;
            this.txtCustomer.isNumbersOnly = false;
            this.txtCustomer.isNumeric = false;
            this.txtCustomer.isTouchable = false;
            resources.ApplyResources(this.txtCustomer, "txtCustomer");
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
            this.lblDealVoucher.Name = "lblDealVoucher";
            this.lblDealVoucher.RequiredField = false;
            // 
            // txtDealVoucherNo
            // 
            this.txtDealVoucherNo.AcceptsReturn = true;
            this.txtDealVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtDealVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDealVoucherNo.Format = null;
            this.txtDealVoucherNo.isAllowNegative = false;
            this.txtDealVoucherNo.isAllowSpecialChar = false;
            this.txtDealVoucherNo.isNumbersOnly = false;
            this.txtDealVoucherNo.isNumeric = false;
            this.txtDealVoucherNo.isTouchable = false;
            resources.ApplyResources(this.txtDealVoucherNo, "txtDealVoucherNo");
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
            this.txtDealVoucherNo.MouseMove += new System.Windows.Forms.MouseEventHandler(this.txtDealVoucherNo_MouseMove);
            // 
            // lblCancelStatus
            // 
            resources.ApplyResources(this.lblCancelStatus, "lblCancelStatus");
            this.lblCancelStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblCancelStatus.ForeColor = System.Drawing.Color.Crimson;
            this.lblCancelStatus.Name = "lblCancelStatus";
            // 
            // lblNote2
            // 
            resources.ApplyResources(this.lblNote2, "lblNote2");
            this.lblNote2.Name = "lblNote2";
            this.lblNote2.RequiredField = false;
            // 
            // txtNote2
            // 
            resources.ApplyResources(this.txtNote2, "txtNote2");
            this.txtNote2.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNote2.Format = null;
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
            // cmbTransferingTo
            // 
            this.cmbTransferingTo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTransferingTo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTransferingTo.DropDownHeight = 300;
            this.cmbTransferingTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbTransferingTo, "cmbTransferingTo");
            this.cmbTransferingTo.FormattingEnabled = true;
            this.cmbTransferingTo.Name = "cmbTransferingTo";
            // 
            // cmbTransferingFrom
            // 
            this.cmbTransferingFrom.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTransferingFrom.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTransferingFrom.DropDownHeight = 300;
            this.cmbTransferingFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbTransferingFrom, "cmbTransferingFrom");
            this.cmbTransferingFrom.FormattingEnabled = true;
            this.cmbTransferingFrom.Name = "cmbTransferingFrom";
            // 
            // lblNote1
            // 
            resources.ApplyResources(this.lblNote1, "lblNote1");
            this.lblNote1.Name = "lblNote1";
            this.lblNote1.RequiredField = false;
            // 
            // lblTransferingTo
            // 
            resources.ApplyResources(this.lblTransferingTo, "lblTransferingTo");
            this.lblTransferingTo.Name = "lblTransferingTo";
            this.lblTransferingTo.RequiredField = false;
            // 
            // lblTransferingFrom
            // 
            resources.ApplyResources(this.lblTransferingFrom, "lblTransferingFrom");
            this.lblTransferingFrom.Name = "lblTransferingFrom";
            this.lblTransferingFrom.RequiredField = false;
            // 
            // lblDealName
            // 
            resources.ApplyResources(this.lblDealName, "lblDealName");
            this.lblDealName.Name = "lblDealName";
            this.lblDealName.RequiredField = false;
            // 
            // txtDealName
            // 
            this.txtDealName.BackColor = System.Drawing.SystemColors.Window;
            this.txtDealName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDealName.Format = null;
            this.txtDealName.isAllowNegative = false;
            this.txtDealName.isAllowSpecialChar = false;
            this.txtDealName.isNumbersOnly = false;
            this.txtDealName.isNumeric = false;
            this.txtDealName.isTouchable = false;
            resources.ApplyResources(this.txtDealName, "txtDealName");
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
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // txtNote1
            // 
            resources.ApplyResources(this.txtNote1, "txtNote1");
            this.txtNote1.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNote1.Format = null;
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
            // frmDealTransfer
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmDealTransfer";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.frmDealTransfer_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.frmDealTransfer_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.frmDealTransfer_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.frmDealTransfer_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.frmDealTransfer_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.frmDealTransfer_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.frmDealTransfer_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.frmDealTransfer_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.frmDealTransfer_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmDealTransfer_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.frmDealTransfer_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.frmDealTransfer_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.frmDealTransfer_atBeforeSearch);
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
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atLabel lblDealVoucher;
        private atACCFramework.UserControls.TextBoxExt txtDealVoucherNo;
        private System.Windows.Forms.Label lblCancelStatus;
        private atACCFramework.UserControls.atLabel lblNote2;
        private atACCFramework.UserControls.TextBoxExt txtNote2;
        private atACCFramework.UserControls.TextBoxExt txtNote1;
        private atACCFramework.UserControls.ComboBoxExt cmbTransferingTo;
        private atACCFramework.UserControls.ComboBoxExt cmbTransferingFrom;
        private atACCFramework.UserControls.atLabel lblNote1;
        private atACCFramework.UserControls.atLabel lblTransferingTo;
        private atACCFramework.UserControls.atLabel lblTransferingFrom;
        private atACCFramework.UserControls.atLabel lblDealName;
        private atACCFramework.UserControls.TextBoxExt txtDealName;
        private System.Windows.Forms.Label lblMandatory1;
        private User_Controls.atDealInfo atDealInfo;
    }
}