namespace atACC.HTL.Reports
{
    partial class frmBookingReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBookingReport));
            this.ucReportCriteria = new atACCFramework.UserControls.ucReportCriteria();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.pnlSanctionStatus = new atACCFramework.UserControls.atPanel();
            this.rbtAllRoom = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator6 = new System.Windows.Forms.Button();
            this.rbtHall = new atACCFramework.UserControls.atRadioButton();
            this.rbtRoom = new atACCFramework.UserControls.atRadioButton();
            this.pnlCurrencyCriteria = new atACCFramework.UserControls.atPanel();
            this.btnSeperator8 = new System.Windows.Forms.Button();
            this.rbtTransaction = new atACCFramework.UserControls.atRadioButton();
            this.lblCurrency = new atACCFramework.UserControls.atLabel();
            this.rbtCompany = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator7 = new System.Windows.Forms.Button();
            this.pnlSearchByCommon = new atACCFramework.UserControls.atPanel();
            this.rbtAllBooking = new atACCFramework.UserControls.atRadioButton();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.rbtGroupBooking = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.rbtBooking = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpCommon = new atACCFramework.UserControls.atGroupBox();
            this.lblRemarks = new atACCFramework.UserControls.atLabel();
            this.lblVoucherNumber = new atACCFramework.UserControls.atLabel();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.txtVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.cmbRoom = new atACCFramework.UserControls.ComboBoxExt();
            this.lblRateType = new atACCFramework.UserControls.atLabel();
            this.cmbRateType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.cmbEmployee = new atACCFramework.UserControls.ComboBoxExt();
            this.lblAgent = new atACCFramework.UserControls.atLabel();
            this.cmbAgent = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBookingType = new atACCFramework.UserControls.atLabel();
            this.cmbBookingType = new atACCFramework.UserControls.ComboBoxExt();
            this.txtGuest = new atACCFramework.UserControls.TextBoxExt();
            this.lblSource = new atACCFramework.UserControls.atLabel();
            this.lblRoom = new System.Windows.Forms.Label();
            this.lblGuest = new atACCFramework.UserControls.atLabel();
            this.cmbSource = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbGuestType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblRoomType = new atACCFramework.UserControls.atLabel();
            this.lblGuestType = new atACCFramework.UserControls.atLabel();
            this.cmbRoomType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblHead = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.pnlSanctionStatus.SuspendLayout();
            this.pnlCurrencyCriteria.SuspendLayout();
            this.pnlSearchByCommon.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpCommon.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHead);
            // 
            // ucReportCriteria
            // 
            this.ucReportCriteria.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.ucReportCriteria, "ucReportCriteria");
            this.ucReportCriteria.FromDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 428);
            this.ucReportCriteria.Name = "ucReportCriteria";
            this.ucReportCriteria.ToDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 430);
            // 
            // pnlSearchBylist
            // 
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.pnlSanctionStatus);
            this.pnlSearchBylist.Controls.Add(this.pnlCurrencyCriteria);
            this.pnlSearchBylist.Controls.Add(this.pnlSearchByCommon);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator0);
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // pnlSanctionStatus
            // 
            this.pnlSanctionStatus.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSanctionStatus.Controls.Add(this.rbtAllRoom);
            this.pnlSanctionStatus.Controls.Add(this.btnSeperator6);
            this.pnlSanctionStatus.Controls.Add(this.rbtHall);
            this.pnlSanctionStatus.Controls.Add(this.rbtRoom);
            resources.ApplyResources(this.pnlSanctionStatus, "pnlSanctionStatus");
            this.pnlSanctionStatus.Name = "pnlSanctionStatus";
            // 
            // rbtAllRoom
            // 
            resources.ApplyResources(this.rbtAllRoom, "rbtAllRoom");
            this.rbtAllRoom.Checked = true;
            this.rbtAllRoom.Name = "rbtAllRoom";
            this.rbtAllRoom.TabStop = true;
            this.rbtAllRoom.UseVisualStyleBackColor = true;
            // 
            // btnSeperator6
            // 
            this.btnSeperator6.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator6.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator6, "btnSeperator6");
            this.btnSeperator6.Name = "btnSeperator6";
            this.btnSeperator6.UseVisualStyleBackColor = false;
            // 
            // rbtHall
            // 
            resources.ApplyResources(this.rbtHall, "rbtHall");
            this.rbtHall.Name = "rbtHall";
            this.rbtHall.UseVisualStyleBackColor = true;
            // 
            // rbtRoom
            // 
            resources.ApplyResources(this.rbtRoom, "rbtRoom");
            this.rbtRoom.Name = "rbtRoom";
            this.rbtRoom.UseVisualStyleBackColor = true;
            // 
            // pnlCurrencyCriteria
            // 
            this.pnlCurrencyCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCurrencyCriteria.Controls.Add(this.btnSeperator8);
            this.pnlCurrencyCriteria.Controls.Add(this.rbtTransaction);
            this.pnlCurrencyCriteria.Controls.Add(this.lblCurrency);
            this.pnlCurrencyCriteria.Controls.Add(this.rbtCompany);
            this.pnlCurrencyCriteria.Controls.Add(this.btnSeperator7);
            resources.ApplyResources(this.pnlCurrencyCriteria, "pnlCurrencyCriteria");
            this.pnlCurrencyCriteria.Name = "pnlCurrencyCriteria";
            // 
            // btnSeperator8
            // 
            this.btnSeperator8.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator8.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator8, "btnSeperator8");
            this.btnSeperator8.Name = "btnSeperator8";
            this.btnSeperator8.UseVisualStyleBackColor = false;
            // 
            // rbtTransaction
            // 
            resources.ApplyResources(this.rbtTransaction, "rbtTransaction");
            this.rbtTransaction.Name = "rbtTransaction";
            this.rbtTransaction.UseVisualStyleBackColor = true;
            // 
            // lblCurrency
            // 
            resources.ApplyResources(this.lblCurrency, "lblCurrency");
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.RequiredField = false;
            // 
            // rbtCompany
            // 
            resources.ApplyResources(this.rbtCompany, "rbtCompany");
            this.rbtCompany.Checked = true;
            this.rbtCompany.Name = "rbtCompany";
            this.rbtCompany.TabStop = true;
            this.rbtCompany.UseVisualStyleBackColor = true;
            // 
            // btnSeperator7
            // 
            this.btnSeperator7.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator7.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator7, "btnSeperator7");
            this.btnSeperator7.Name = "btnSeperator7";
            this.btnSeperator7.UseVisualStyleBackColor = false;
            // 
            // pnlSearchByCommon
            // 
            this.pnlSearchByCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchByCommon.Controls.Add(this.rbtAllBooking);
            this.pnlSearchByCommon.Controls.Add(this.lblSearchBy);
            this.pnlSearchByCommon.Controls.Add(this.rbtGroupBooking);
            this.pnlSearchByCommon.Controls.Add(this.btnSeperator4);
            this.pnlSearchByCommon.Controls.Add(this.rbtBooking);
            this.pnlSearchByCommon.Controls.Add(this.btnSeperator3);
            resources.ApplyResources(this.pnlSearchByCommon, "pnlSearchByCommon");
            this.pnlSearchByCommon.Name = "pnlSearchByCommon";
            // 
            // rbtAllBooking
            // 
            resources.ApplyResources(this.rbtAllBooking, "rbtAllBooking");
            this.rbtAllBooking.Checked = true;
            this.rbtAllBooking.Name = "rbtAllBooking";
            this.rbtAllBooking.TabStop = true;
            this.rbtAllBooking.UseVisualStyleBackColor = true;
            this.rbtAllBooking.CheckedChanged += new System.EventHandler(this.rbtAllBooking_CheckedChanged);
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // rbtGroupBooking
            // 
            resources.ApplyResources(this.rbtGroupBooking, "rbtGroupBooking");
            this.rbtGroupBooking.Name = "rbtGroupBooking";
            this.rbtGroupBooking.UseVisualStyleBackColor = true;
            this.rbtGroupBooking.CheckedChanged += new System.EventHandler(this.rbtGroupBooking_CheckedChanged);
            // 
            // btnSeperator4
            // 
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // rbtBooking
            // 
            resources.ApplyResources(this.rbtBooking, "rbtBooking");
            this.rbtBooking.Name = "rbtBooking";
            this.rbtBooking.UseVisualStyleBackColor = true;
            this.rbtBooking.CheckedChanged += new System.EventHandler(this.rbtBooking_CheckedChanged);
            // 
            // btnSeperator3
            // 
            this.btnSeperator3.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator3.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator3, "btnSeperator3");
            this.btnSeperator3.Name = "btnSeperator3";
            this.btnSeperator3.UseVisualStyleBackColor = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.ucReportCriteria);
            this.pnlMain.Controls.Add(this.grpCommon);
            this.pnlMain.Name = "pnlMain";
            // 
            // grpCommon
            // 
            resources.ApplyResources(this.grpCommon, "grpCommon");
            this.grpCommon.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon.Controls.Add(this.lblRemarks);
            this.grpCommon.Controls.Add(this.lblVoucherNumber);
            this.grpCommon.Controls.Add(this.txtRemarks);
            this.grpCommon.Controls.Add(this.txtVoucherNo);
            this.grpCommon.Controls.Add(this.cmbRoom);
            this.grpCommon.Controls.Add(this.lblRateType);
            this.grpCommon.Controls.Add(this.cmbRateType);
            this.grpCommon.Controls.Add(this.lblBranch);
            this.grpCommon.Controls.Add(this.cmbBranch);
            this.grpCommon.Controls.Add(this.lblEmployee);
            this.grpCommon.Controls.Add(this.cmbEmployee);
            this.grpCommon.Controls.Add(this.lblAgent);
            this.grpCommon.Controls.Add(this.cmbAgent);
            this.grpCommon.Controls.Add(this.lblBookingType);
            this.grpCommon.Controls.Add(this.cmbBookingType);
            this.grpCommon.Controls.Add(this.txtGuest);
            this.grpCommon.Controls.Add(this.lblSource);
            this.grpCommon.Controls.Add(this.lblRoom);
            this.grpCommon.Controls.Add(this.lblGuest);
            this.grpCommon.Controls.Add(this.cmbSource);
            this.grpCommon.Controls.Add(this.cmbGuestType);
            this.grpCommon.Controls.Add(this.lblRoomType);
            this.grpCommon.Controls.Add(this.lblGuestType);
            this.grpCommon.Controls.Add(this.cmbRoomType);
            this.grpCommon.Name = "grpCommon";
            this.grpCommon.TabStop = false;
            // 
            // lblRemarks
            // 
            resources.ApplyResources(this.lblRemarks, "lblRemarks");
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.RequiredField = false;
            // 
            // lblVoucherNumber
            // 
            resources.ApplyResources(this.lblVoucherNumber, "lblVoucherNumber");
            this.lblVoucherNumber.Name = "lblVoucherNumber";
            this.lblVoucherNumber.RequiredField = false;
            // 
            // txtRemarks
            // 
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRemarks.Format = null;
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
            // 
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVoucherNo.Format = null;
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
            // 
            // cmbRoom
            // 
            this.cmbRoom.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRoom.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRoom.DropDownHeight = 300;
            this.cmbRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbRoom, "cmbRoom");
            this.cmbRoom.FormattingEnabled = true;
            this.cmbRoom.Name = "cmbRoom";
            // 
            // lblRateType
            // 
            resources.ApplyResources(this.lblRateType, "lblRateType");
            this.lblRateType.Name = "lblRateType";
            this.lblRateType.RequiredField = false;
            // 
            // cmbRateType
            // 
            this.cmbRateType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRateType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRateType.DropDownHeight = 300;
            this.cmbRateType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbRateType, "cmbRateType");
            this.cmbRateType.FormattingEnabled = true;
            this.cmbRateType.Name = "cmbRateType";
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
            // 
            // cmbBranch
            // 
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Name = "cmbBranch";
            // 
            // lblEmployee
            // 
            resources.ApplyResources(this.lblEmployee, "lblEmployee");
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.RequiredField = false;
            // 
            // cmbEmployee
            // 
            this.cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmployee.DropDownHeight = 300;
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbEmployee, "cmbEmployee");
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Name = "cmbEmployee";
            // 
            // lblAgent
            // 
            resources.ApplyResources(this.lblAgent, "lblAgent");
            this.lblAgent.Name = "lblAgent";
            this.lblAgent.RequiredField = false;
            // 
            // cmbAgent
            // 
            this.cmbAgent.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAgent.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAgent.DropDownHeight = 300;
            this.cmbAgent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbAgent, "cmbAgent");
            this.cmbAgent.FormattingEnabled = true;
            this.cmbAgent.Name = "cmbAgent";
            // 
            // lblBookingType
            // 
            resources.ApplyResources(this.lblBookingType, "lblBookingType");
            this.lblBookingType.Name = "lblBookingType";
            this.lblBookingType.RequiredField = false;
            // 
            // cmbBookingType
            // 
            this.cmbBookingType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBookingType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBookingType.DropDownHeight = 300;
            this.cmbBookingType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbBookingType, "cmbBookingType");
            this.cmbBookingType.FormattingEnabled = true;
            this.cmbBookingType.Name = "cmbBookingType";
            // 
            // txtGuest
            // 
            resources.ApplyResources(this.txtGuest, "txtGuest");
            this.txtGuest.BackColor = System.Drawing.SystemColors.Window;
            this.txtGuest.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGuest.Format = null;
            this.txtGuest.isAllowNegative = false;
            this.txtGuest.isAllowSpecialChar = false;
            this.txtGuest.isNumbersOnly = false;
            this.txtGuest.isNumeric = false;
            this.txtGuest.isTouchable = false;
            this.txtGuest.Name = "txtGuest";
            this.txtGuest.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtGuest.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtGuest_KeyPress);
            // 
            // lblSource
            // 
            resources.ApplyResources(this.lblSource, "lblSource");
            this.lblSource.Name = "lblSource";
            this.lblSource.RequiredField = false;
            // 
            // lblRoom
            // 
            resources.ApplyResources(this.lblRoom, "lblRoom");
            this.lblRoom.Name = "lblRoom";
            // 
            // lblGuest
            // 
            resources.ApplyResources(this.lblGuest, "lblGuest");
            this.lblGuest.Name = "lblGuest";
            this.lblGuest.RequiredField = false;
            // 
            // cmbSource
            // 
            this.cmbSource.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSource.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSource.DropDownHeight = 300;
            this.cmbSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbSource, "cmbSource");
            this.cmbSource.FormattingEnabled = true;
            this.cmbSource.Name = "cmbSource";
            // 
            // cmbGuestType
            // 
            this.cmbGuestType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbGuestType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbGuestType.DropDownHeight = 300;
            this.cmbGuestType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbGuestType, "cmbGuestType");
            this.cmbGuestType.FormattingEnabled = true;
            this.cmbGuestType.Name = "cmbGuestType";
            // 
            // lblRoomType
            // 
            resources.ApplyResources(this.lblRoomType, "lblRoomType");
            this.lblRoomType.Name = "lblRoomType";
            this.lblRoomType.RequiredField = false;
            // 
            // lblGuestType
            // 
            resources.ApplyResources(this.lblGuestType, "lblGuestType");
            this.lblGuestType.Name = "lblGuestType";
            this.lblGuestType.RequiredField = false;
            // 
            // cmbRoomType
            // 
            this.cmbRoomType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRoomType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRoomType.DropDownHeight = 300;
            this.cmbRoomType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbRoomType, "cmbRoomType");
            this.cmbRoomType.FormattingEnabled = true;
            this.cmbRoomType.Name = "cmbRoomType";
            // 
            // lblHead
            // 
            resources.ApplyResources(this.lblHead, "lblHead");
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            // 
            // frmBookingReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSearchBylist);
            this.Name = "frmBookingReport";
            this.atPreviewClick += new atACC.HTL.UI.PreviewClickEventHandler(this.frmBookingReport_atPreviewClick);
            this.atDesignClick += new atACC.HTL.UI.DesignClickEventHandler(this.frmBookingReport_atDesignClick);
            this.atValidate += new atACC.HTL.UI.ValidateEventHandler(this.frmBookingReport_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmBookingReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmBookingReport_Load);
            this.Controls.SetChildIndex(this.pnlSearchBylist, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSanctionStatus.ResumeLayout(false);
            this.pnlSanctionStatus.PerformLayout();
            this.pnlCurrencyCriteria.ResumeLayout(false);
            this.pnlCurrencyCriteria.PerformLayout();
            this.pnlSearchByCommon.ResumeLayout(false);
            this.pnlSearchByCommon.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atLabel lblHead;
        private atACCFramework.UserControls.ComboBoxExt cmbGuestType;
        private atACCFramework.UserControls.atLabel lblGuestType;
        private atACCFramework.UserControls.ComboBoxExt cmbRoomType;
        private atACCFramework.UserControls.atLabel lblRoomType;
        private atACCFramework.UserControls.atLabel lblGuest;
        private System.Windows.Forms.Label lblRoom;
        private atACCFramework.UserControls.atLabel lblSource;
        private atACCFramework.UserControls.ComboBoxExt cmbSource;
        private atACCFramework.UserControls.atGroupBox grpCommon;
        private atACCFramework.UserControls.TextBoxExt txtGuest;
        private atACCFramework.UserControls.ucReportCriteria ucReportCriteria;
        private atACCFramework.UserControls.atPanel pnlCurrencyCriteria;
        private System.Windows.Forms.Button btnSeperator8;
        private atACCFramework.UserControls.atRadioButton rbtTransaction;
        private atACCFramework.UserControls.atLabel lblCurrency;
        private atACCFramework.UserControls.atRadioButton rbtCompany;
        private System.Windows.Forms.Button btnSeperator7;
        private atACCFramework.UserControls.atPanel pnlSearchByCommon;
        private atACCFramework.UserControls.atRadioButton rbtAllBooking;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atRadioButton rbtGroupBooking;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.atRadioButton rbtBooking;
        private System.Windows.Forms.Button btnSeperator3;
        private atACCFramework.UserControls.atPanel pnlSanctionStatus;
        private atACCFramework.UserControls.atRadioButton rbtAllRoom;
        private System.Windows.Forms.Button btnSeperator6;
        private atACCFramework.UserControls.atRadioButton rbtHall;
        private atACCFramework.UserControls.atRadioButton rbtRoom;
        private atACCFramework.UserControls.atLabel lblRateType;
        private atACCFramework.UserControls.ComboBoxExt cmbRateType;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployee;
        private atACCFramework.UserControls.atLabel lblAgent;
        private atACCFramework.UserControls.ComboBoxExt cmbAgent;
        private atACCFramework.UserControls.atLabel lblBookingType;
        private atACCFramework.UserControls.ComboBoxExt cmbBookingType;
        private atACCFramework.UserControls.ComboBoxExt cmbRoom;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblRemarks;
        private atACCFramework.UserControls.atLabel lblVoucherNumber;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
    }
}