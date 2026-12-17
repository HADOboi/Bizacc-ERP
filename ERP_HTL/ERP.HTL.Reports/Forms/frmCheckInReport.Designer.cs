namespace atACC.HTL.Reports
{
    partial class frmCheckInReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckInReport));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.ucReportCriteria = new atACCFramework.UserControls.ucReportCriteria();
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
            this.lblRoom = new System.Windows.Forms.Label();
            this.lblRoomType = new atACCFramework.UserControls.atLabel();
            this.cmbRoomType = new atACCFramework.UserControls.ComboBoxExt();
            this.txtGuest = new atACCFramework.UserControls.TextBoxExt();
            this.lblSource = new atACCFramework.UserControls.atLabel();
            this.lblGuest = new atACCFramework.UserControls.atLabel();
            this.cmbSource = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbGuestType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblGuestType = new atACCFramework.UserControls.atLabel();
            this.lblHead = new atACCFramework.UserControls.atLabel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.rbtPeriodWise = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.rbtInHouse = new atACCFramework.UserControls.atRadioButton();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.rbtSummarised = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.rbtDetailed = new atACCFramework.UserControls.atRadioButton();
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
            this.rbtAllCheckIn = new atACCFramework.UserControls.atRadioButton();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.rbtGroupCheckIn = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.rbtCheckIn = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpCommon.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.atPanel1.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
            this.pnlSanctionStatus.SuspendLayout();
            this.pnlCurrencyCriteria.SuspendLayout();
            this.pnlSearchByCommon.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.errProvider.SetError(this.pnlBottom, resources.GetString("pnlBottom.Error"));
            this.errProvider.SetIconAlignment(this.pnlBottom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlBottom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlBottom, ((int)(resources.GetObject("pnlBottom.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.lblHead);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.ucReportCriteria);
            this.pnlMain.Controls.Add(this.grpCommon);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // ucReportCriteria
            // 
            resources.ApplyResources(this.ucReportCriteria, "ucReportCriteria");
            this.ucReportCriteria.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.ucReportCriteria, resources.GetString("ucReportCriteria.Error"));
            this.ucReportCriteria.FromDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 428);
            this.errProvider.SetIconAlignment(this.ucReportCriteria, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ucReportCriteria.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ucReportCriteria, ((int)(resources.GetObject("ucReportCriteria.IconPadding"))));
            this.ucReportCriteria.Name = "ucReportCriteria";
            this.ucReportCriteria.ToDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 430);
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
            this.grpCommon.Controls.Add(this.lblRoom);
            this.grpCommon.Controls.Add(this.lblRoomType);
            this.grpCommon.Controls.Add(this.cmbRoomType);
            this.grpCommon.Controls.Add(this.txtGuest);
            this.grpCommon.Controls.Add(this.lblSource);
            this.grpCommon.Controls.Add(this.lblGuest);
            this.grpCommon.Controls.Add(this.cmbSource);
            this.grpCommon.Controls.Add(this.cmbGuestType);
            this.grpCommon.Controls.Add(this.lblGuestType);
            this.errProvider.SetError(this.grpCommon, resources.GetString("grpCommon.Error"));
            this.errProvider.SetIconAlignment(this.grpCommon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpCommon.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpCommon, ((int)(resources.GetObject("grpCommon.IconPadding"))));
            this.grpCommon.Name = "grpCommon";
            this.grpCommon.TabStop = false;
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
            // lblVoucherNumber
            // 
            resources.ApplyResources(this.lblVoucherNumber, "lblVoucherNumber");
            this.errProvider.SetError(this.lblVoucherNumber, resources.GetString("lblVoucherNumber.Error"));
            this.errProvider.SetIconAlignment(this.lblVoucherNumber, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherNumber.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblVoucherNumber, ((int)(resources.GetObject("lblVoucherNumber.IconPadding"))));
            this.lblVoucherNumber.Name = "lblVoucherNumber";
            this.lblVoucherNumber.RequiredField = false;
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
            // 
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtVoucherNo, resources.GetString("txtVoucherNo.Error"));
            this.txtVoucherNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtVoucherNo, ((int)(resources.GetObject("txtVoucherNo.IconPadding"))));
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
            resources.ApplyResources(this.cmbRoom, "cmbRoom");
            this.cmbRoom.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRoom.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRoom.DropDownHeight = 300;
            this.cmbRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbRoom, resources.GetString("cmbRoom.Error"));
            this.cmbRoom.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbRoom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbRoom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbRoom, ((int)(resources.GetObject("cmbRoom.IconPadding"))));
            this.cmbRoom.Name = "cmbRoom";
            // 
            // lblRateType
            // 
            resources.ApplyResources(this.lblRateType, "lblRateType");
            this.errProvider.SetError(this.lblRateType, resources.GetString("lblRateType.Error"));
            this.errProvider.SetIconAlignment(this.lblRateType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRateType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRateType, ((int)(resources.GetObject("lblRateType.IconPadding"))));
            this.lblRateType.Name = "lblRateType";
            this.lblRateType.RequiredField = false;
            // 
            // cmbRateType
            // 
            resources.ApplyResources(this.cmbRateType, "cmbRateType");
            this.cmbRateType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRateType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRateType.DropDownHeight = 300;
            this.cmbRateType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbRateType, resources.GetString("cmbRateType.Error"));
            this.cmbRateType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbRateType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbRateType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbRateType, ((int)(resources.GetObject("cmbRateType.IconPadding"))));
            this.cmbRateType.Name = "cmbRateType";
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.errProvider.SetError(this.lblBranch, resources.GetString("lblBranch.Error"));
            this.errProvider.SetIconAlignment(this.lblBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBranch, ((int)(resources.GetObject("lblBranch.IconPadding"))));
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
            // 
            // cmbBranch
            // 
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBranch, resources.GetString("cmbBranch.Error"));
            this.cmbBranch.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBranch, ((int)(resources.GetObject("cmbBranch.IconPadding"))));
            this.cmbBranch.Name = "cmbBranch";
            // 
            // lblEmployee
            // 
            resources.ApplyResources(this.lblEmployee, "lblEmployee");
            this.errProvider.SetError(this.lblEmployee, resources.GetString("lblEmployee.Error"));
            this.errProvider.SetIconAlignment(this.lblEmployee, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmployee.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmployee, ((int)(resources.GetObject("lblEmployee.IconPadding"))));
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.RequiredField = false;
            // 
            // cmbEmployee
            // 
            resources.ApplyResources(this.cmbEmployee, "cmbEmployee");
            this.cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmployee.DropDownHeight = 300;
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbEmployee, resources.GetString("cmbEmployee.Error"));
            this.cmbEmployee.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbEmployee, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbEmployee.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbEmployee, ((int)(resources.GetObject("cmbEmployee.IconPadding"))));
            this.cmbEmployee.Name = "cmbEmployee";
            // 
            // lblAgent
            // 
            resources.ApplyResources(this.lblAgent, "lblAgent");
            this.errProvider.SetError(this.lblAgent, resources.GetString("lblAgent.Error"));
            this.errProvider.SetIconAlignment(this.lblAgent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAgent.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAgent, ((int)(resources.GetObject("lblAgent.IconPadding"))));
            this.lblAgent.Name = "lblAgent";
            this.lblAgent.RequiredField = false;
            // 
            // cmbAgent
            // 
            resources.ApplyResources(this.cmbAgent, "cmbAgent");
            this.cmbAgent.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAgent.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAgent.DropDownHeight = 300;
            this.cmbAgent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbAgent, resources.GetString("cmbAgent.Error"));
            this.cmbAgent.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAgent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAgent.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAgent, ((int)(resources.GetObject("cmbAgent.IconPadding"))));
            this.cmbAgent.Name = "cmbAgent";
            // 
            // lblBookingType
            // 
            resources.ApplyResources(this.lblBookingType, "lblBookingType");
            this.errProvider.SetError(this.lblBookingType, resources.GetString("lblBookingType.Error"));
            this.errProvider.SetIconAlignment(this.lblBookingType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBookingType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBookingType, ((int)(resources.GetObject("lblBookingType.IconPadding"))));
            this.lblBookingType.Name = "lblBookingType";
            this.lblBookingType.RequiredField = false;
            // 
            // cmbBookingType
            // 
            resources.ApplyResources(this.cmbBookingType, "cmbBookingType");
            this.cmbBookingType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBookingType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBookingType.DropDownHeight = 300;
            this.cmbBookingType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBookingType, resources.GetString("cmbBookingType.Error"));
            this.cmbBookingType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBookingType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBookingType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBookingType, ((int)(resources.GetObject("cmbBookingType.IconPadding"))));
            this.cmbBookingType.Name = "cmbBookingType";
            // 
            // lblRoom
            // 
            resources.ApplyResources(this.lblRoom, "lblRoom");
            this.errProvider.SetError(this.lblRoom, resources.GetString("lblRoom.Error"));
            this.errProvider.SetIconAlignment(this.lblRoom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRoom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRoom, ((int)(resources.GetObject("lblRoom.IconPadding"))));
            this.lblRoom.Name = "lblRoom";
            // 
            // lblRoomType
            // 
            resources.ApplyResources(this.lblRoomType, "lblRoomType");
            this.errProvider.SetError(this.lblRoomType, resources.GetString("lblRoomType.Error"));
            this.errProvider.SetIconAlignment(this.lblRoomType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRoomType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRoomType, ((int)(resources.GetObject("lblRoomType.IconPadding"))));
            this.lblRoomType.Name = "lblRoomType";
            this.lblRoomType.RequiredField = false;
            // 
            // cmbRoomType
            // 
            resources.ApplyResources(this.cmbRoomType, "cmbRoomType");
            this.cmbRoomType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRoomType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRoomType.DropDownHeight = 300;
            this.cmbRoomType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbRoomType, resources.GetString("cmbRoomType.Error"));
            this.cmbRoomType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbRoomType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbRoomType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbRoomType, ((int)(resources.GetObject("cmbRoomType.IconPadding"))));
            this.cmbRoomType.Name = "cmbRoomType";
            // 
            // txtGuest
            // 
            resources.ApplyResources(this.txtGuest, "txtGuest");
            this.txtGuest.BackColor = System.Drawing.SystemColors.Window;
            this.txtGuest.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtGuest, resources.GetString("txtGuest.Error"));
            this.txtGuest.Format = null;
            this.errProvider.SetIconAlignment(this.txtGuest, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtGuest.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtGuest, ((int)(resources.GetObject("txtGuest.IconPadding"))));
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
            this.errProvider.SetError(this.lblSource, resources.GetString("lblSource.Error"));
            this.errProvider.SetIconAlignment(this.lblSource, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSource.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSource, ((int)(resources.GetObject("lblSource.IconPadding"))));
            this.lblSource.Name = "lblSource";
            this.lblSource.RequiredField = false;
            // 
            // lblGuest
            // 
            resources.ApplyResources(this.lblGuest, "lblGuest");
            this.errProvider.SetError(this.lblGuest, resources.GetString("lblGuest.Error"));
            this.errProvider.SetIconAlignment(this.lblGuest, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGuest.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblGuest, ((int)(resources.GetObject("lblGuest.IconPadding"))));
            this.lblGuest.Name = "lblGuest";
            this.lblGuest.RequiredField = false;
            // 
            // cmbSource
            // 
            resources.ApplyResources(this.cmbSource, "cmbSource");
            this.cmbSource.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSource.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSource.DropDownHeight = 300;
            this.cmbSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbSource, resources.GetString("cmbSource.Error"));
            this.cmbSource.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbSource, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbSource.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbSource, ((int)(resources.GetObject("cmbSource.IconPadding"))));
            this.cmbSource.Name = "cmbSource";
            // 
            // cmbGuestType
            // 
            resources.ApplyResources(this.cmbGuestType, "cmbGuestType");
            this.cmbGuestType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbGuestType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbGuestType.DropDownHeight = 300;
            this.cmbGuestType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbGuestType, resources.GetString("cmbGuestType.Error"));
            this.cmbGuestType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbGuestType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbGuestType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbGuestType, ((int)(resources.GetObject("cmbGuestType.IconPadding"))));
            this.cmbGuestType.Name = "cmbGuestType";
            // 
            // lblGuestType
            // 
            resources.ApplyResources(this.lblGuestType, "lblGuestType");
            this.errProvider.SetError(this.lblGuestType, resources.GetString("lblGuestType.Error"));
            this.errProvider.SetIconAlignment(this.lblGuestType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGuestType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblGuestType, ((int)(resources.GetObject("lblGuestType.IconPadding"))));
            this.lblGuestType.Name = "lblGuestType";
            this.lblGuestType.RequiredField = false;
            // 
            // lblHead
            // 
            resources.ApplyResources(this.lblHead, "lblHead");
            this.errProvider.SetError(this.lblHead, resources.GetString("lblHead.Error"));
            this.errProvider.SetIconAlignment(this.lblHead, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHead.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHead, ((int)(resources.GetObject("lblHead.IconPadding"))));
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            // 
            // pnlSearchBylist
            // 
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.atPanel1);
            this.pnlSearchBylist.Controls.Add(this.pnlFormatslist);
            this.pnlSearchBylist.Controls.Add(this.pnlSanctionStatus);
            this.pnlSearchBylist.Controls.Add(this.pnlCurrencyCriteria);
            this.pnlSearchBylist.Controls.Add(this.pnlSearchByCommon);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlSearchBylist, resources.GetString("pnlSearchBylist.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBylist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBylist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBylist, ((int)(resources.GetObject("pnlSearchBylist.IconPadding"))));
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // atPanel1
            // 
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.rbtPeriodWise);
            this.atPanel1.Controls.Add(this.button1);
            this.atPanel1.Controls.Add(this.rbtInHouse);
            this.errProvider.SetError(this.atPanel1, resources.GetString("atPanel1.Error"));
            this.errProvider.SetIconAlignment(this.atPanel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel1, ((int)(resources.GetObject("atPanel1.IconPadding"))));
            this.atPanel1.Name = "atPanel1";
            // 
            // rbtPeriodWise
            // 
            resources.ApplyResources(this.rbtPeriodWise, "rbtPeriodWise");
            this.rbtPeriodWise.Checked = true;
            this.errProvider.SetError(this.rbtPeriodWise, resources.GetString("rbtPeriodWise.Error"));
            this.errProvider.SetIconAlignment(this.rbtPeriodWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtPeriodWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtPeriodWise, ((int)(resources.GetObject("rbtPeriodWise.IconPadding"))));
            this.rbtPeriodWise.Name = "rbtPeriodWise";
            this.rbtPeriodWise.TabStop = true;
            this.rbtPeriodWise.UseVisualStyleBackColor = true;
            this.rbtPeriodWise.CheckedChanged += new System.EventHandler(this.rbtPeriodWise_CheckedChanged);
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.button1, resources.GetString("button1.Error"));
            this.button1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.button1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("button1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.button1, ((int)(resources.GetObject("button1.IconPadding"))));
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // rbtInHouse
            // 
            resources.ApplyResources(this.rbtInHouse, "rbtInHouse");
            this.errProvider.SetError(this.rbtInHouse, resources.GetString("rbtInHouse.Error"));
            this.errProvider.SetIconAlignment(this.rbtInHouse, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtInHouse.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtInHouse, ((int)(resources.GetObject("rbtInHouse.IconPadding"))));
            this.rbtInHouse.Name = "rbtInHouse";
            this.rbtInHouse.UseVisualStyleBackColor = true;
            this.rbtInHouse.CheckedChanged += new System.EventHandler(this.rbtInHouse_CheckedChanged);
            // 
            // pnlFormatslist
            // 
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.lblReportFormat);
            this.pnlFormatslist.Controls.Add(this.btnSeperator1);
            this.pnlFormatslist.Controls.Add(this.rbtSummarised);
            this.pnlFormatslist.Controls.Add(this.btnSeperator2);
            this.pnlFormatslist.Controls.Add(this.rbtDetailed);
            this.errProvider.SetError(this.pnlFormatslist, resources.GetString("pnlFormatslist.Error"));
            this.errProvider.SetIconAlignment(this.pnlFormatslist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlFormatslist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlFormatslist, ((int)(resources.GetObject("pnlFormatslist.IconPadding"))));
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.errProvider.SetError(this.lblReportFormat, resources.GetString("lblReportFormat.Error"));
            this.errProvider.SetIconAlignment(this.lblReportFormat, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblReportFormat.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblReportFormat, ((int)(resources.GetObject("lblReportFormat.IconPadding"))));
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // btnSeperator1
            // 
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator1, resources.GetString("btnSeperator1.Error"));
            this.btnSeperator1.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator1, ((int)(resources.GetObject("btnSeperator1.IconPadding"))));
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // rbtSummarised
            // 
            resources.ApplyResources(this.rbtSummarised, "rbtSummarised");
            this.rbtSummarised.Checked = true;
            this.errProvider.SetError(this.rbtSummarised, resources.GetString("rbtSummarised.Error"));
            this.errProvider.SetIconAlignment(this.rbtSummarised, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtSummarised.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtSummarised, ((int)(resources.GetObject("rbtSummarised.IconPadding"))));
            this.rbtSummarised.Name = "rbtSummarised";
            this.rbtSummarised.TabStop = true;
            this.rbtSummarised.UseVisualStyleBackColor = true;
            // 
            // btnSeperator2
            // 
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator2, resources.GetString("btnSeperator2.Error"));
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator2, ((int)(resources.GetObject("btnSeperator2.IconPadding"))));
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // rbtDetailed
            // 
            resources.ApplyResources(this.rbtDetailed, "rbtDetailed");
            this.errProvider.SetError(this.rbtDetailed, resources.GetString("rbtDetailed.Error"));
            this.errProvider.SetIconAlignment(this.rbtDetailed, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtDetailed.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtDetailed, ((int)(resources.GetObject("rbtDetailed.IconPadding"))));
            this.rbtDetailed.Name = "rbtDetailed";
            this.rbtDetailed.UseVisualStyleBackColor = true;
            // 
            // pnlSanctionStatus
            // 
            resources.ApplyResources(this.pnlSanctionStatus, "pnlSanctionStatus");
            this.pnlSanctionStatus.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSanctionStatus.Controls.Add(this.rbtAllRoom);
            this.pnlSanctionStatus.Controls.Add(this.btnSeperator6);
            this.pnlSanctionStatus.Controls.Add(this.rbtHall);
            this.pnlSanctionStatus.Controls.Add(this.rbtRoom);
            this.errProvider.SetError(this.pnlSanctionStatus, resources.GetString("pnlSanctionStatus.Error"));
            this.errProvider.SetIconAlignment(this.pnlSanctionStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSanctionStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSanctionStatus, ((int)(resources.GetObject("pnlSanctionStatus.IconPadding"))));
            this.pnlSanctionStatus.Name = "pnlSanctionStatus";
            // 
            // rbtAllRoom
            // 
            resources.ApplyResources(this.rbtAllRoom, "rbtAllRoom");
            this.rbtAllRoom.Checked = true;
            this.errProvider.SetError(this.rbtAllRoom, resources.GetString("rbtAllRoom.Error"));
            this.errProvider.SetIconAlignment(this.rbtAllRoom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAllRoom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAllRoom, ((int)(resources.GetObject("rbtAllRoom.IconPadding"))));
            this.rbtAllRoom.Name = "rbtAllRoom";
            this.rbtAllRoom.TabStop = true;
            this.rbtAllRoom.UseVisualStyleBackColor = true;
            // 
            // btnSeperator6
            // 
            resources.ApplyResources(this.btnSeperator6, "btnSeperator6");
            this.btnSeperator6.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator6, resources.GetString("btnSeperator6.Error"));
            this.btnSeperator6.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator6, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator6.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator6, ((int)(resources.GetObject("btnSeperator6.IconPadding"))));
            this.btnSeperator6.Name = "btnSeperator6";
            this.btnSeperator6.UseVisualStyleBackColor = false;
            // 
            // rbtHall
            // 
            resources.ApplyResources(this.rbtHall, "rbtHall");
            this.errProvider.SetError(this.rbtHall, resources.GetString("rbtHall.Error"));
            this.errProvider.SetIconAlignment(this.rbtHall, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtHall.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtHall, ((int)(resources.GetObject("rbtHall.IconPadding"))));
            this.rbtHall.Name = "rbtHall";
            this.rbtHall.UseVisualStyleBackColor = true;
            // 
            // rbtRoom
            // 
            resources.ApplyResources(this.rbtRoom, "rbtRoom");
            this.errProvider.SetError(this.rbtRoom, resources.GetString("rbtRoom.Error"));
            this.errProvider.SetIconAlignment(this.rbtRoom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtRoom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtRoom, ((int)(resources.GetObject("rbtRoom.IconPadding"))));
            this.rbtRoom.Name = "rbtRoom";
            this.rbtRoom.UseVisualStyleBackColor = true;
            // 
            // pnlCurrencyCriteria
            // 
            resources.ApplyResources(this.pnlCurrencyCriteria, "pnlCurrencyCriteria");
            this.pnlCurrencyCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCurrencyCriteria.Controls.Add(this.btnSeperator8);
            this.pnlCurrencyCriteria.Controls.Add(this.rbtTransaction);
            this.pnlCurrencyCriteria.Controls.Add(this.lblCurrency);
            this.pnlCurrencyCriteria.Controls.Add(this.rbtCompany);
            this.pnlCurrencyCriteria.Controls.Add(this.btnSeperator7);
            this.errProvider.SetError(this.pnlCurrencyCriteria, resources.GetString("pnlCurrencyCriteria.Error"));
            this.errProvider.SetIconAlignment(this.pnlCurrencyCriteria, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlCurrencyCriteria.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlCurrencyCriteria, ((int)(resources.GetObject("pnlCurrencyCriteria.IconPadding"))));
            this.pnlCurrencyCriteria.Name = "pnlCurrencyCriteria";
            // 
            // btnSeperator8
            // 
            resources.ApplyResources(this.btnSeperator8, "btnSeperator8");
            this.btnSeperator8.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator8, resources.GetString("btnSeperator8.Error"));
            this.btnSeperator8.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator8, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator8.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator8, ((int)(resources.GetObject("btnSeperator8.IconPadding"))));
            this.btnSeperator8.Name = "btnSeperator8";
            this.btnSeperator8.UseVisualStyleBackColor = false;
            // 
            // rbtTransaction
            // 
            resources.ApplyResources(this.rbtTransaction, "rbtTransaction");
            this.errProvider.SetError(this.rbtTransaction, resources.GetString("rbtTransaction.Error"));
            this.errProvider.SetIconAlignment(this.rbtTransaction, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtTransaction.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtTransaction, ((int)(resources.GetObject("rbtTransaction.IconPadding"))));
            this.rbtTransaction.Name = "rbtTransaction";
            this.rbtTransaction.UseVisualStyleBackColor = true;
            // 
            // lblCurrency
            // 
            resources.ApplyResources(this.lblCurrency, "lblCurrency");
            this.errProvider.SetError(this.lblCurrency, resources.GetString("lblCurrency.Error"));
            this.errProvider.SetIconAlignment(this.lblCurrency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCurrency.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCurrency, ((int)(resources.GetObject("lblCurrency.IconPadding"))));
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.RequiredField = false;
            // 
            // rbtCompany
            // 
            resources.ApplyResources(this.rbtCompany, "rbtCompany");
            this.rbtCompany.Checked = true;
            this.errProvider.SetError(this.rbtCompany, resources.GetString("rbtCompany.Error"));
            this.errProvider.SetIconAlignment(this.rbtCompany, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtCompany.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtCompany, ((int)(resources.GetObject("rbtCompany.IconPadding"))));
            this.rbtCompany.Name = "rbtCompany";
            this.rbtCompany.TabStop = true;
            this.rbtCompany.UseVisualStyleBackColor = true;
            // 
            // btnSeperator7
            // 
            resources.ApplyResources(this.btnSeperator7, "btnSeperator7");
            this.btnSeperator7.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator7, resources.GetString("btnSeperator7.Error"));
            this.btnSeperator7.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator7, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator7.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator7, ((int)(resources.GetObject("btnSeperator7.IconPadding"))));
            this.btnSeperator7.Name = "btnSeperator7";
            this.btnSeperator7.UseVisualStyleBackColor = false;
            // 
            // pnlSearchByCommon
            // 
            resources.ApplyResources(this.pnlSearchByCommon, "pnlSearchByCommon");
            this.pnlSearchByCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchByCommon.Controls.Add(this.rbtAllCheckIn);
            this.pnlSearchByCommon.Controls.Add(this.lblSearchBy);
            this.pnlSearchByCommon.Controls.Add(this.rbtGroupCheckIn);
            this.pnlSearchByCommon.Controls.Add(this.btnSeperator4);
            this.pnlSearchByCommon.Controls.Add(this.rbtCheckIn);
            this.pnlSearchByCommon.Controls.Add(this.btnSeperator3);
            this.errProvider.SetError(this.pnlSearchByCommon, resources.GetString("pnlSearchByCommon.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchByCommon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchByCommon.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchByCommon, ((int)(resources.GetObject("pnlSearchByCommon.IconPadding"))));
            this.pnlSearchByCommon.Name = "pnlSearchByCommon";
            // 
            // rbtAllCheckIn
            // 
            resources.ApplyResources(this.rbtAllCheckIn, "rbtAllCheckIn");
            this.rbtAllCheckIn.Checked = true;
            this.errProvider.SetError(this.rbtAllCheckIn, resources.GetString("rbtAllCheckIn.Error"));
            this.errProvider.SetIconAlignment(this.rbtAllCheckIn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAllCheckIn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAllCheckIn, ((int)(resources.GetObject("rbtAllCheckIn.IconPadding"))));
            this.rbtAllCheckIn.Name = "rbtAllCheckIn";
            this.rbtAllCheckIn.TabStop = true;
            this.rbtAllCheckIn.UseVisualStyleBackColor = true;
            this.rbtAllCheckIn.CheckedChanged += new System.EventHandler(this.rbtAllCheckIn_CheckedChanged);
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.errProvider.SetError(this.lblSearchBy, resources.GetString("lblSearchBy.Error"));
            this.errProvider.SetIconAlignment(this.lblSearchBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSearchBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSearchBy, ((int)(resources.GetObject("lblSearchBy.IconPadding"))));
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // rbtGroupCheckIn
            // 
            resources.ApplyResources(this.rbtGroupCheckIn, "rbtGroupCheckIn");
            this.errProvider.SetError(this.rbtGroupCheckIn, resources.GetString("rbtGroupCheckIn.Error"));
            this.errProvider.SetIconAlignment(this.rbtGroupCheckIn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtGroupCheckIn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtGroupCheckIn, ((int)(resources.GetObject("rbtGroupCheckIn.IconPadding"))));
            this.rbtGroupCheckIn.Name = "rbtGroupCheckIn";
            this.rbtGroupCheckIn.UseVisualStyleBackColor = true;
            this.rbtGroupCheckIn.CheckedChanged += new System.EventHandler(this.rbtGroupCheckIn_CheckedChanged);
            // 
            // btnSeperator4
            // 
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator4, resources.GetString("btnSeperator4.Error"));
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator4, ((int)(resources.GetObject("btnSeperator4.IconPadding"))));
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // rbtCheckIn
            // 
            resources.ApplyResources(this.rbtCheckIn, "rbtCheckIn");
            this.errProvider.SetError(this.rbtCheckIn, resources.GetString("rbtCheckIn.Error"));
            this.errProvider.SetIconAlignment(this.rbtCheckIn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtCheckIn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtCheckIn, ((int)(resources.GetObject("rbtCheckIn.IconPadding"))));
            this.rbtCheckIn.Name = "rbtCheckIn";
            this.rbtCheckIn.UseVisualStyleBackColor = true;
            this.rbtCheckIn.CheckedChanged += new System.EventHandler(this.rbtCheckIn_CheckedChanged);
            // 
            // btnSeperator3
            // 
            resources.ApplyResources(this.btnSeperator3, "btnSeperator3");
            this.btnSeperator3.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator3, resources.GetString("btnSeperator3.Error"));
            this.btnSeperator3.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator3, ((int)(resources.GetObject("btnSeperator3.IconPadding"))));
            this.btnSeperator3.Name = "btnSeperator3";
            this.btnSeperator3.UseVisualStyleBackColor = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator0, resources.GetString("btnSeperator0.Error"));
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator0, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator0.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator0, ((int)(resources.GetObject("btnSeperator0.IconPadding"))));
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // frmCheckInReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlSearchBylist);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmCheckInReport";
            this.atPreviewClick += new atACC.HTL.UI.PreviewClickEventHandler(this.frmCheckInReport_atPreviewClick);
            this.atDesignClick += new atACC.HTL.UI.DesignClickEventHandler(this.frmCheckInReport_atDesignClick);
            this.atValidate += new atACC.HTL.UI.ValidateEventHandler(this.frmCheckInReport_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmCheckInReport_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCheckInReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmCheckInReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlSearchBylist, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.pnlSearchBylist.ResumeLayout(false);
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.pnlSanctionStatus.ResumeLayout(false);
            this.pnlSanctionStatus.PerformLayout();
            this.pnlCurrencyCriteria.ResumeLayout(false);
            this.pnlCurrencyCriteria.PerformLayout();
            this.pnlSearchByCommon.ResumeLayout(false);
            this.pnlSearchByCommon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.ComboBoxExt cmbGuestType;
        private atACCFramework.UserControls.atLabel lblGuestType;
        private atACCFramework.UserControls.atLabel lblGuest;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atLabel lblHead;
        private atACCFramework.UserControls.atLabel lblSource;
        private atACCFramework.UserControls.ComboBoxExt cmbSource;
        private atACCFramework.UserControls.atGroupBox grpCommon;
        private atACCFramework.UserControls.TextBoxExt txtGuest;
        private atACCFramework.UserControls.ucReportCriteria ucReportCriteria;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atPanel pnlSanctionStatus;
        private atACCFramework.UserControls.atRadioButton rbtAllRoom;
        private System.Windows.Forms.Button btnSeperator6;
        private atACCFramework.UserControls.atRadioButton rbtHall;
        private atACCFramework.UserControls.atRadioButton rbtRoom;
        private atACCFramework.UserControls.atPanel pnlCurrencyCriteria;
        private System.Windows.Forms.Button btnSeperator8;
        private atACCFramework.UserControls.atRadioButton rbtTransaction;
        private atACCFramework.UserControls.atLabel lblCurrency;
        private atACCFramework.UserControls.atRadioButton rbtCompany;
        private System.Windows.Forms.Button btnSeperator7;
        private atACCFramework.UserControls.atPanel pnlSearchByCommon;
        private atACCFramework.UserControls.atRadioButton rbtAllCheckIn;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atRadioButton rbtGroupCheckIn;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.atRadioButton rbtCheckIn;
        private System.Windows.Forms.Button btnSeperator3;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel lblRemarks;
        private atACCFramework.UserControls.atLabel lblVoucherNumber;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNo;
        private atACCFramework.UserControls.ComboBoxExt cmbRoom;
        private atACCFramework.UserControls.atLabel lblRateType;
        private atACCFramework.UserControls.ComboBoxExt cmbRateType;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployee;
        private atACCFramework.UserControls.atLabel lblAgent;
        private atACCFramework.UserControls.ComboBoxExt cmbAgent;
        private System.Windows.Forms.Label lblRoom;
        private atACCFramework.UserControls.atLabel lblRoomType;
        private atACCFramework.UserControls.ComboBoxExt cmbRoomType;
        private atACCFramework.UserControls.atLabel lblBookingType;
        private atACCFramework.UserControls.ComboBoxExt cmbBookingType;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atRadioButton rbtSummarised;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atRadioButton rbtDetailed;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atRadioButton rbtPeriodWise;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atRadioButton rbtInHouse;
    }
}