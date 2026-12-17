namespace atACC.ANI.Reports
{
    partial class frmWACReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmWACReport));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.rbtSummarised = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.rbtDetailed = new atACCFramework.UserControls.atRadioButton();
            this.pnlSearchByCommon = new atACCFramework.UserControls.atPanel();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.rbtAgainstMR = new atACCFramework.UserControls.atRadioButton();
            this.rbtAgainstPurchase = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.CmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.chkReferenceBillDate = new atACCFramework.UserControls.atCheckBox();
            this.dtpReferenceVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblReferenceBillNumber = new atACCFramework.UserControls.atLabel();
            this.txtReferenceVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblDepotName = new atACCFramework.UserControls.atLabel();
            this.CmbDepotName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblPurchaseType = new atACCFramework.UserControls.atLabel();
            this.CmbPurchaseType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblPurchaseAccount = new atACCFramework.UserControls.atLabel();
            this.GrpPartywise = new atACCFramework.UserControls.atGroupBox();
            this.ChkSupplierGroup = new atACCFramework.UserControls.atCheckBox();
            this.txtSupplier = new atACCFramework.UserControls.TextBoxExt();
            this.lblSupplier = new atACCFramework.UserControls.atLabel();
            this.CmbSupplierGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.CmbPurchaseAccount = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlForDetail = new atACCFramework.UserControls.atPanel();
            this.GrpUserTypewise = new atACCFramework.UserControls.atGroupBox();
            this.lblUserType4 = new atACCFramework.UserControls.atLabel();
            this.lblUserType2 = new atACCFramework.UserControls.atLabel();
            this.lblUserType3 = new atACCFramework.UserControls.atLabel();
            this.txtUserType4 = new atACCFramework.UserControls.TextBoxExt();
            this.txtUserType2 = new atACCFramework.UserControls.TextBoxExt();
            this.txtUserType3 = new atACCFramework.UserControls.TextBoxExt();
            this.txtUserType1 = new atACCFramework.UserControls.TextBoxExt();
            this.lblUserType1 = new atACCFramework.UserControls.atLabel();
            this.GrpVoucherNumberwise = new atACCFramework.UserControls.atGroupBox();
            this.txtVoucherNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblVoucherNumber = new atACCFramework.UserControls.atLabel();
            this.GrpProductwise = new atACCFramework.UserControls.atGroupBox();
            this.CmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlProduct = new atACCFramework.UserControls.atPanel();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.ChkIMEI = new atACCFramework.UserControls.atCheckBox();
            this.lblBatchName = new atACCFramework.UserControls.atLabel();
            this.txtIMEI = new atACCFramework.UserControls.TextBoxExt();
            this.CmbBatchName = new atACCFramework.UserControls.ComboBoxExt();
            this.chkProductGroup = new atACCFramework.UserControls.atCheckBox();
            this.pnlPeriod = new atACCFramework.UserControls.atPanel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
            this.pnlSearchByCommon.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.GrpPartywise.SuspendLayout();
            this.pnlForDetail.SuspendLayout();
            this.GrpUserTypewise.SuspendLayout();
            this.GrpVoucherNumberwise.SuspendLayout();
            this.GrpProductwise.SuspendLayout();
            this.pnlProduct.SuspendLayout();
            this.pnlPeriod.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHeading);
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.lblReportFormat);
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchByCommon);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator1);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // pnlFormatslist
            // 
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.rbtSummarised);
            this.pnlFormatslist.Controls.Add(this.btnSeperator2);
            this.pnlFormatslist.Controls.Add(this.rbtDetailed);
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // rbtSummarised
            // 
            resources.ApplyResources(this.rbtSummarised, "rbtSummarised");
            this.rbtSummarised.Checked = true;
            this.rbtSummarised.Name = "rbtSummarised";
            this.rbtSummarised.TabStop = true;
            this.rbtSummarised.UseVisualStyleBackColor = true;
            this.rbtSummarised.CheckedChanged += new System.EventHandler(this.rbtSummarised_CheckedChanged);
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // rbtDetailed
            // 
            resources.ApplyResources(this.rbtDetailed, "rbtDetailed");
            this.rbtDetailed.Name = "rbtDetailed";
            this.rbtDetailed.UseVisualStyleBackColor = true;
            this.rbtDetailed.CheckedChanged += new System.EventHandler(this.rbtDetailed_CheckedChanged);
            // 
            // pnlSearchByCommon
            // 
            this.pnlSearchByCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchByCommon.Controls.Add(this.rbtAll);
            this.pnlSearchByCommon.Controls.Add(this.lblSearchBy);
            this.pnlSearchByCommon.Controls.Add(this.rbtAgainstMR);
            this.pnlSearchByCommon.Controls.Add(this.rbtAgainstPurchase);
            this.pnlSearchByCommon.Controls.Add(this.btnSeperator4);
            this.pnlSearchByCommon.Controls.Add(this.btnSeperator3);
            resources.ApplyResources(this.pnlSearchByCommon, "pnlSearchByCommon");
            this.pnlSearchByCommon.Name = "pnlSearchByCommon";
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // rbtAgainstMR
            // 
            resources.ApplyResources(this.rbtAgainstMR, "rbtAgainstMR");
            this.rbtAgainstMR.Name = "rbtAgainstMR";
            this.rbtAgainstMR.UseVisualStyleBackColor = true;
            this.rbtAgainstMR.CheckedChanged += new System.EventHandler(this.rbtAgainstMR_CheckedChanged);
            // 
            // rbtAgainstPurchase
            // 
            resources.ApplyResources(this.rbtAgainstPurchase, "rbtAgainstPurchase");
            this.rbtAgainstPurchase.Name = "rbtAgainstPurchase";
            this.rbtAgainstPurchase.UseVisualStyleBackColor = true;
            this.rbtAgainstPurchase.CheckedChanged += new System.EventHandler(this.rbtAgainstPurchase_CheckedChanged);
            // 
            // btnSeperator4
            // 
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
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
            // btnSeperator1
            // 
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblBranchName);
            this.pnlMain.Controls.Add(this.CmbBranchName);
            this.pnlMain.Controls.Add(this.chkReferenceBillDate);
            this.pnlMain.Controls.Add(this.dtpReferenceVoucherDate);
            this.pnlMain.Controls.Add(this.lblReferenceBillNumber);
            this.pnlMain.Controls.Add(this.txtReferenceVoucherNo);
            this.pnlMain.Controls.Add(this.lblDepotName);
            this.pnlMain.Controls.Add(this.CmbDepotName);
            this.pnlMain.Controls.Add(this.lblPurchaseType);
            this.pnlMain.Controls.Add(this.CmbPurchaseType);
            this.pnlMain.Controls.Add(this.lblPurchaseAccount);
            this.pnlMain.Controls.Add(this.GrpPartywise);
            this.pnlMain.Controls.Add(this.CmbPurchaseAccount);
            this.pnlMain.Name = "pnlMain";
            // 
            // lblBranchName
            // 
            resources.ApplyResources(this.lblBranchName, "lblBranchName");
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.RequiredField = false;
            // 
            // CmbBranchName
            // 
            resources.ApplyResources(this.CmbBranchName, "CmbBranchName");
            this.CmbBranchName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbBranchName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbBranchName.BackColor = System.Drawing.Color.White;
            this.CmbBranchName.DropDownHeight = 300;
            this.CmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbBranchName.FormattingEnabled = true;
            this.CmbBranchName.Name = "CmbBranchName";
            // 
            // chkReferenceBillDate
            // 
            resources.ApplyResources(this.chkReferenceBillDate, "chkReferenceBillDate");
            this.chkReferenceBillDate.Name = "chkReferenceBillDate";
            this.chkReferenceBillDate.UseVisualStyleBackColor = true;
            this.chkReferenceBillDate.CheckedChanged += new System.EventHandler(this.chkReferenceBillDate_CheckedChanged);
            // 
            // dtpReferenceVoucherDate
            // 
            resources.ApplyResources(this.dtpReferenceVoucherDate, "dtpReferenceVoucherDate");
            this.dtpReferenceVoucherDate.BackColor = System.Drawing.Color.Transparent;
            this.dtpReferenceVoucherDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpReferenceVoucherDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtpReferenceVoucherDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtpReferenceVoucherDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtpReferenceVoucherDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpReferenceVoucherDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtpReferenceVoucherDate.Checked = true;
            this.dtpReferenceVoucherDate.DisbaleDateTimeFormat = false;
            this.dtpReferenceVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReferenceVoucherDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpReferenceVoucherDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpReferenceVoucherDate.Name = "dtpReferenceVoucherDate";
            this.dtpReferenceVoucherDate.Value = new System.DateTime(2019, 6, 27, 8, 53, 46, 400);
            // 
            // lblReferenceBillNumber
            // 
            resources.ApplyResources(this.lblReferenceBillNumber, "lblReferenceBillNumber");
            this.lblReferenceBillNumber.Name = "lblReferenceBillNumber";
            this.lblReferenceBillNumber.RequiredField = false;
            // 
            // txtReferenceVoucherNo
            // 
            resources.ApplyResources(this.txtReferenceVoucherNo, "txtReferenceVoucherNo");
            this.txtReferenceVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtReferenceVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReferenceVoucherNo.Format = null;
            this.txtReferenceVoucherNo.isAllowNegative = false;
            this.txtReferenceVoucherNo.isAllowSpecialChar = false;
            this.txtReferenceVoucherNo.isNumbersOnly = false;
            this.txtReferenceVoucherNo.isNumeric = false;
            this.txtReferenceVoucherNo.isTouchable = false;
            this.txtReferenceVoucherNo.Name = "txtReferenceVoucherNo";
            this.txtReferenceVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblDepotName
            // 
            resources.ApplyResources(this.lblDepotName, "lblDepotName");
            this.lblDepotName.Name = "lblDepotName";
            this.lblDepotName.RequiredField = false;
            // 
            // CmbDepotName
            // 
            resources.ApplyResources(this.CmbDepotName, "CmbDepotName");
            this.CmbDepotName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbDepotName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbDepotName.BackColor = System.Drawing.Color.White;
            this.CmbDepotName.DropDownHeight = 300;
            this.CmbDepotName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbDepotName.FormattingEnabled = true;
            this.CmbDepotName.Name = "CmbDepotName";
            // 
            // lblPurchaseType
            // 
            resources.ApplyResources(this.lblPurchaseType, "lblPurchaseType");
            this.lblPurchaseType.Name = "lblPurchaseType";
            this.lblPurchaseType.RequiredField = false;
            // 
            // CmbPurchaseType
            // 
            resources.ApplyResources(this.CmbPurchaseType, "CmbPurchaseType");
            this.CmbPurchaseType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbPurchaseType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbPurchaseType.BackColor = System.Drawing.Color.White;
            this.CmbPurchaseType.DropDownHeight = 300;
            this.CmbPurchaseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbPurchaseType.FormattingEnabled = true;
            this.CmbPurchaseType.Name = "CmbPurchaseType";
            // 
            // lblPurchaseAccount
            // 
            resources.ApplyResources(this.lblPurchaseAccount, "lblPurchaseAccount");
            this.lblPurchaseAccount.Name = "lblPurchaseAccount";
            this.lblPurchaseAccount.RequiredField = false;
            // 
            // GrpPartywise
            // 
            resources.ApplyResources(this.GrpPartywise, "GrpPartywise");
            this.GrpPartywise.BackColor = System.Drawing.Color.Transparent;
            this.GrpPartywise.Controls.Add(this.ChkSupplierGroup);
            this.GrpPartywise.Controls.Add(this.txtSupplier);
            this.GrpPartywise.Controls.Add(this.lblSupplier);
            this.GrpPartywise.Controls.Add(this.CmbSupplierGroup);
            this.GrpPartywise.Name = "GrpPartywise";
            this.GrpPartywise.TabStop = false;
            // 
            // ChkSupplierGroup
            // 
            resources.ApplyResources(this.ChkSupplierGroup, "ChkSupplierGroup");
            this.ChkSupplierGroup.Name = "ChkSupplierGroup";
            this.ChkSupplierGroup.UseVisualStyleBackColor = true;
            this.ChkSupplierGroup.CheckedChanged += new System.EventHandler(this.ChkSupplierGroup_CheckedChanged);
            // 
            // txtSupplier
            // 
            resources.ApplyResources(this.txtSupplier, "txtSupplier");
            this.txtSupplier.BackColor = System.Drawing.SystemColors.Window;
            this.txtSupplier.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSupplier.Format = null;
            this.txtSupplier.isAllowNegative = false;
            this.txtSupplier.isAllowSpecialChar = false;
            this.txtSupplier.isNumbersOnly = false;
            this.txtSupplier.isNumeric = false;
            this.txtSupplier.isTouchable = false;
            this.txtSupplier.Name = "txtSupplier";
            this.txtSupplier.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSupplier.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSupplier_KeyPress);
            // 
            // lblSupplier
            // 
            resources.ApplyResources(this.lblSupplier, "lblSupplier");
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.RequiredField = false;
            // 
            // CmbSupplierGroup
            // 
            resources.ApplyResources(this.CmbSupplierGroup, "CmbSupplierGroup");
            this.CmbSupplierGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbSupplierGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbSupplierGroup.DropDownHeight = 300;
            this.CmbSupplierGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbSupplierGroup.FormattingEnabled = true;
            this.CmbSupplierGroup.Name = "CmbSupplierGroup";
            // 
            // CmbPurchaseAccount
            // 
            resources.ApplyResources(this.CmbPurchaseAccount, "CmbPurchaseAccount");
            this.CmbPurchaseAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbPurchaseAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbPurchaseAccount.BackColor = System.Drawing.Color.White;
            this.CmbPurchaseAccount.DropDownHeight = 300;
            this.CmbPurchaseAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbPurchaseAccount.FormattingEnabled = true;
            this.CmbPurchaseAccount.Name = "CmbPurchaseAccount";
            // 
            // pnlForDetail
            // 
            resources.ApplyResources(this.pnlForDetail, "pnlForDetail");
            this.pnlForDetail.BackColor = System.Drawing.SystemColors.Window;
            this.pnlForDetail.Controls.Add(this.GrpUserTypewise);
            this.pnlForDetail.Controls.Add(this.GrpVoucherNumberwise);
            this.pnlForDetail.Controls.Add(this.GrpProductwise);
            this.pnlForDetail.Name = "pnlForDetail";
            // 
            // GrpUserTypewise
            // 
            resources.ApplyResources(this.GrpUserTypewise, "GrpUserTypewise");
            this.GrpUserTypewise.BackColor = System.Drawing.Color.Transparent;
            this.GrpUserTypewise.Controls.Add(this.lblUserType4);
            this.GrpUserTypewise.Controls.Add(this.lblUserType2);
            this.GrpUserTypewise.Controls.Add(this.lblUserType3);
            this.GrpUserTypewise.Controls.Add(this.txtUserType4);
            this.GrpUserTypewise.Controls.Add(this.txtUserType2);
            this.GrpUserTypewise.Controls.Add(this.txtUserType3);
            this.GrpUserTypewise.Controls.Add(this.txtUserType1);
            this.GrpUserTypewise.Controls.Add(this.lblUserType1);
            this.GrpUserTypewise.Name = "GrpUserTypewise";
            this.GrpUserTypewise.TabStop = false;
            // 
            // lblUserType4
            // 
            resources.ApplyResources(this.lblUserType4, "lblUserType4");
            this.lblUserType4.Name = "lblUserType4";
            this.lblUserType4.RequiredField = false;
            // 
            // lblUserType2
            // 
            resources.ApplyResources(this.lblUserType2, "lblUserType2");
            this.lblUserType2.Name = "lblUserType2";
            this.lblUserType2.RequiredField = false;
            // 
            // lblUserType3
            // 
            resources.ApplyResources(this.lblUserType3, "lblUserType3");
            this.lblUserType3.Name = "lblUserType3";
            this.lblUserType3.RequiredField = false;
            // 
            // txtUserType4
            // 
            resources.ApplyResources(this.txtUserType4, "txtUserType4");
            this.txtUserType4.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserType4.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUserType4.Format = null;
            this.txtUserType4.isAllowNegative = false;
            this.txtUserType4.isAllowSpecialChar = false;
            this.txtUserType4.isNumbersOnly = false;
            this.txtUserType4.isNumeric = false;
            this.txtUserType4.isTouchable = false;
            this.txtUserType4.Name = "txtUserType4";
            this.txtUserType4.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtUserType2
            // 
            resources.ApplyResources(this.txtUserType2, "txtUserType2");
            this.txtUserType2.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserType2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUserType2.Format = null;
            this.txtUserType2.isAllowNegative = false;
            this.txtUserType2.isAllowSpecialChar = false;
            this.txtUserType2.isNumbersOnly = false;
            this.txtUserType2.isNumeric = false;
            this.txtUserType2.isTouchable = false;
            this.txtUserType2.Name = "txtUserType2";
            this.txtUserType2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtUserType3
            // 
            resources.ApplyResources(this.txtUserType3, "txtUserType3");
            this.txtUserType3.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserType3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUserType3.Format = null;
            this.txtUserType3.isAllowNegative = false;
            this.txtUserType3.isAllowSpecialChar = false;
            this.txtUserType3.isNumbersOnly = false;
            this.txtUserType3.isNumeric = false;
            this.txtUserType3.isTouchable = false;
            this.txtUserType3.Name = "txtUserType3";
            this.txtUserType3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtUserType1
            // 
            resources.ApplyResources(this.txtUserType1, "txtUserType1");
            this.txtUserType1.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserType1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUserType1.Format = null;
            this.txtUserType1.isAllowNegative = false;
            this.txtUserType1.isAllowSpecialChar = false;
            this.txtUserType1.isNumbersOnly = false;
            this.txtUserType1.isNumeric = false;
            this.txtUserType1.isTouchable = false;
            this.txtUserType1.Name = "txtUserType1";
            this.txtUserType1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblUserType1
            // 
            resources.ApplyResources(this.lblUserType1, "lblUserType1");
            this.lblUserType1.Name = "lblUserType1";
            this.lblUserType1.RequiredField = false;
            // 
            // GrpVoucherNumberwise
            // 
            resources.ApplyResources(this.GrpVoucherNumberwise, "GrpVoucherNumberwise");
            this.GrpVoucherNumberwise.BackColor = System.Drawing.Color.Transparent;
            this.GrpVoucherNumberwise.Controls.Add(this.txtVoucherNumber);
            this.GrpVoucherNumberwise.Controls.Add(this.lblVoucherNumber);
            this.GrpVoucherNumberwise.Name = "GrpVoucherNumberwise";
            this.GrpVoucherNumberwise.TabStop = false;
            // 
            // txtVoucherNumber
            // 
            resources.ApplyResources(this.txtVoucherNumber, "txtVoucherNumber");
            this.txtVoucherNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVoucherNumber.Format = null;
            this.txtVoucherNumber.isAllowNegative = false;
            this.txtVoucherNumber.isAllowSpecialChar = false;
            this.txtVoucherNumber.isNumbersOnly = false;
            this.txtVoucherNumber.isNumeric = false;
            this.txtVoucherNumber.isTouchable = false;
            this.txtVoucherNumber.Name = "txtVoucherNumber";
            this.txtVoucherNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblVoucherNumber
            // 
            resources.ApplyResources(this.lblVoucherNumber, "lblVoucherNumber");
            this.lblVoucherNumber.Name = "lblVoucherNumber";
            this.lblVoucherNumber.RequiredField = false;
            // 
            // GrpProductwise
            // 
            resources.ApplyResources(this.GrpProductwise, "GrpProductwise");
            this.GrpProductwise.BackColor = System.Drawing.Color.Transparent;
            this.GrpProductwise.Controls.Add(this.CmbProductGroup);
            this.GrpProductwise.Controls.Add(this.pnlProduct);
            this.GrpProductwise.Controls.Add(this.chkProductGroup);
            this.GrpProductwise.Name = "GrpProductwise";
            this.GrpProductwise.TabStop = false;
            // 
            // CmbProductGroup
            // 
            resources.ApplyResources(this.CmbProductGroup, "CmbProductGroup");
            this.CmbProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbProductGroup.BackColor = System.Drawing.Color.White;
            this.CmbProductGroup.DropDownHeight = 300;
            this.CmbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbProductGroup.FormattingEnabled = true;
            this.CmbProductGroup.Name = "CmbProductGroup";
            // 
            // pnlProduct
            // 
            resources.ApplyResources(this.pnlProduct, "pnlProduct");
            this.pnlProduct.BackColor = System.Drawing.SystemColors.Window;
            this.pnlProduct.Controls.Add(this.txtProductName);
            this.pnlProduct.Controls.Add(this.lblProductName);
            this.pnlProduct.Controls.Add(this.ChkIMEI);
            this.pnlProduct.Controls.Add(this.lblBatchName);
            this.pnlProduct.Controls.Add(this.txtIMEI);
            this.pnlProduct.Controls.Add(this.CmbBatchName);
            this.pnlProduct.Name = "pnlProduct";
            // 
            // txtProductName
            // 
            resources.ApplyResources(this.txtProductName, "txtProductName");
            this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProductName.Format = null;
            this.txtProductName.isAllowNegative = false;
            this.txtProductName.isAllowSpecialChar = false;
            this.txtProductName.isNumbersOnly = false;
            this.txtProductName.isNumeric = false;
            this.txtProductName.isTouchable = false;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductName_KeyPress);
            // 
            // lblProductName
            // 
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
            // 
            // ChkIMEI
            // 
            resources.ApplyResources(this.ChkIMEI, "ChkIMEI");
            this.ChkIMEI.Name = "ChkIMEI";
            this.ChkIMEI.UseVisualStyleBackColor = true;
            this.ChkIMEI.CheckedChanged += new System.EventHandler(this.ChkIMEI_CheckedChanged);
            // 
            // lblBatchName
            // 
            resources.ApplyResources(this.lblBatchName, "lblBatchName");
            this.lblBatchName.Name = "lblBatchName";
            this.lblBatchName.RequiredField = false;
            // 
            // txtIMEI
            // 
            resources.ApplyResources(this.txtIMEI, "txtIMEI");
            this.txtIMEI.BackColor = System.Drawing.SystemColors.Window;
            this.txtIMEI.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtIMEI.Format = null;
            this.txtIMEI.isAllowNegative = false;
            this.txtIMEI.isAllowSpecialChar = false;
            this.txtIMEI.isNumbersOnly = false;
            this.txtIMEI.isNumeric = false;
            this.txtIMEI.isTouchable = false;
            this.txtIMEI.Name = "txtIMEI";
            this.txtIMEI.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // CmbBatchName
            // 
            resources.ApplyResources(this.CmbBatchName, "CmbBatchName");
            this.CmbBatchName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbBatchName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbBatchName.DropDownHeight = 300;
            this.CmbBatchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbBatchName.FormattingEnabled = true;
            this.CmbBatchName.Name = "CmbBatchName";
            // 
            // chkProductGroup
            // 
            resources.ApplyResources(this.chkProductGroup, "chkProductGroup");
            this.chkProductGroup.Name = "chkProductGroup";
            this.chkProductGroup.UseVisualStyleBackColor = true;
            this.chkProductGroup.CheckedChanged += new System.EventHandler(this.chkProductGroup_CheckedChanged);
            // 
            // pnlPeriod
            // 
            resources.ApplyResources(this.pnlPeriod, "pnlPeriod");
            this.pnlPeriod.BackColor = System.Drawing.SystemColors.Window;
            this.pnlPeriod.Controls.Add(this.ucrDatePicker);
            this.pnlPeriod.Name = "pnlPeriod";
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            // 
            // frmWACReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlPeriod);
            this.Controls.Add(this.pnlForDetail);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmWACReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmWACReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmWACReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmWACReport_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmWACReport_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmWACReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmWACReport_Load);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlForDetail, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlPeriod, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.pnlSearchByCommon.ResumeLayout(false);
            this.pnlSearchByCommon.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.GrpPartywise.ResumeLayout(false);
            this.GrpPartywise.PerformLayout();
            this.pnlForDetail.ResumeLayout(false);
            this.GrpUserTypewise.ResumeLayout(false);
            this.GrpUserTypewise.PerformLayout();
            this.GrpVoucherNumberwise.ResumeLayout(false);
            this.GrpVoucherNumberwise.PerformLayout();
            this.GrpProductwise.ResumeLayout(false);
            this.pnlProduct.ResumeLayout(false);
            this.pnlProduct.PerformLayout();
            this.pnlPeriod.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private atACCFramework.UserControls.atRadioButton rbtSummarised;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atRadioButton rbtDetailed;
        private atACCFramework.UserControls.atPanel pnlSearchByCommon;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atRadioButton rbtAgainstMR;
        private atACCFramework.UserControls.atRadioButton rbtAgainstPurchase;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator3;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.atCheckBox chkReferenceBillDate;
        private atACCFramework.UserControls.atDateTimePicker dtpReferenceVoucherDate;
        private atACCFramework.UserControls.atLabel lblReferenceBillNumber;
        private atACCFramework.UserControls.TextBoxExt txtReferenceVoucherNo;
        private atACCFramework.UserControls.atLabel lblDepotName;
        private atACCFramework.UserControls.ComboBoxExt CmbDepotName;
        private atACCFramework.UserControls.atLabel lblPurchaseType;
        private atACCFramework.UserControls.ComboBoxExt CmbPurchaseType;
        private atACCFramework.UserControls.atLabel lblPurchaseAccount;
        private atACCFramework.UserControls.atGroupBox GrpPartywise;
        private atACCFramework.UserControls.atCheckBox ChkSupplierGroup;
        private atACCFramework.UserControls.TextBoxExt txtSupplier;
        private atACCFramework.UserControls.atLabel lblSupplier;
        private atACCFramework.UserControls.ComboBoxExt CmbSupplierGroup;
        private atACCFramework.UserControls.ComboBoxExt CmbPurchaseAccount;
        private atACCFramework.UserControls.atPanel pnlForDetail;
        private atACCFramework.UserControls.atGroupBox GrpUserTypewise;
        private atACCFramework.UserControls.atLabel lblUserType4;
        private atACCFramework.UserControls.atLabel lblUserType2;
        private atACCFramework.UserControls.atLabel lblUserType3;
        private atACCFramework.UserControls.TextBoxExt txtUserType4;
        private atACCFramework.UserControls.TextBoxExt txtUserType2;
        private atACCFramework.UserControls.TextBoxExt txtUserType3;
        private atACCFramework.UserControls.TextBoxExt txtUserType1;
        private atACCFramework.UserControls.atLabel lblUserType1;
        private atACCFramework.UserControls.atGroupBox GrpVoucherNumberwise;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNumber;
        private atACCFramework.UserControls.atLabel lblVoucherNumber;
        private atACCFramework.UserControls.atGroupBox GrpProductwise;
        private atACCFramework.UserControls.ComboBoxExt CmbProductGroup;
        private atACCFramework.UserControls.atPanel pnlProduct;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atLabel lblProductName;
        private atACCFramework.UserControls.atCheckBox ChkIMEI;
        private atACCFramework.UserControls.atLabel lblBatchName;
        private atACCFramework.UserControls.TextBoxExt txtIMEI;
        private atACCFramework.UserControls.ComboBoxExt CmbBatchName;
        private atACCFramework.UserControls.atCheckBox chkProductGroup;
        private atACCFramework.UserControls.atPanel pnlPeriod;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.ComboBoxExt CmbBranchName;
    }
}