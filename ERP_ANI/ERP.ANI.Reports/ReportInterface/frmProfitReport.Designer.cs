namespace atACC.ANI.Reports
{
    partial class frmProfitReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProfitReport));
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.rbtProductWise = new atACCFramework.UserControls.atRadioButton();
            this.rbtBillWise = new atACCFramework.UserControls.atRadioButton();
            this.lblProfitReport = new atACCFramework.UserControls.atLabel();
            this.pnlBillwise = new atACCFramework.UserControls.atPanel();
            this.lblJobCardNo = new atACCFramework.UserControls.atLabel();
            this.cmbJobCardNo = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbSalesman = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSalesman = new atACCFramework.UserControls.atLabel();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.grpPartywise = new atACCFramework.UserControls.atGroupBox();
            this.lblParty = new atACCFramework.UserControls.atLabel();
            this.chkPartyGroup = new atACCFramework.UserControls.atCheckBox();
            this.cmbPartyGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.txtParty = new atACCFramework.UserControls.TextBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpProductWise = new atACCFramework.UserControls.atGroupBox();
            this.txtProduct = new atACCFramework.UserControls.TextBoxExt();
            this.lblproduct = new atACCFramework.UserControls.atLabel();
            this.cmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.chkProductGroup = new atACCFramework.UserControls.atCheckBox();
            this.grpUserFields = new atACCFramework.UserControls.atGroupBox();
            this.lblUserField10 = new atACCFramework.UserControls.atLabel();
            this.lblUserField9 = new atACCFramework.UserControls.atLabel();
            this.lblUserField8 = new atACCFramework.UserControls.atLabel();
            this.lblUserField7 = new atACCFramework.UserControls.atLabel();
            this.lblUserField6 = new atACCFramework.UserControls.atLabel();
            this.lblUserField5 = new atACCFramework.UserControls.atLabel();
            this.lblUserField4 = new atACCFramework.UserControls.atLabel();
            this.lblUserField3 = new atACCFramework.UserControls.atLabel();
            this.lblUserField2 = new atACCFramework.UserControls.atLabel();
            this.lblUserField1 = new atACCFramework.UserControls.atLabel();
            this.cmbUserField10 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField9 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField8 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField7 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField6 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField5 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField4 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField3 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField2 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField1 = new atACCFramework.UserControls.ComboBoxExt();
            this.atPanel2 = new atACCFramework.UserControls.atPanel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.chkJobCard = new atACCFramework.UserControls.atCheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.chkOtherTransaction = new atACCFramework.UserControls.atCheckBox();
            this.pnlFormats = new atACCFramework.UserControls.atPanel();
            this.rbtGroupWise = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlReportFormat = new atACCFramework.UserControls.atPanel();
            this.rbtSummary = new atACCFramework.UserControls.atRadioButton();
            this.rbtDetail = new atACCFramework.UserControls.atRadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlBillwise.SuspendLayout();
            this.grpPartywise.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpProductWise.SuspendLayout();
            this.grpUserFields.SuspendLayout();
            this.atPanel2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlFormats.SuspendLayout();
            this.pnlReportFormat.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblProfitReport);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.lblReportFormat.Editable = false;
            this.lblReportFormat.Edited = false;
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // rbtProductWise
            // 
            resources.ApplyResources(this.rbtProductWise, "rbtProductWise");
            this.rbtProductWise.Checked = true;
            this.rbtProductWise.Name = "rbtProductWise";
            this.rbtProductWise.TabStop = true;
            this.rbtProductWise.UseVisualStyleBackColor = true;
            this.rbtProductWise.CheckedChanged += new System.EventHandler(this.rbtProductWise_CheckedChanged);
            // 
            // rbtBillWise
            // 
            resources.ApplyResources(this.rbtBillWise, "rbtBillWise");
            this.rbtBillWise.Name = "rbtBillWise";
            this.rbtBillWise.UseVisualStyleBackColor = true;
            this.rbtBillWise.CheckedChanged += new System.EventHandler(this.rbtBillWise_CheckedChanged);
            // 
            // lblProfitReport
            // 
            resources.ApplyResources(this.lblProfitReport, "lblProfitReport");
            this.lblProfitReport.Editable = false;
            this.lblProfitReport.Edited = false;
            this.lblProfitReport.Name = "lblProfitReport";
            this.lblProfitReport.RequiredField = false;
            // 
            // pnlBillwise
            // 
            resources.ApplyResources(this.pnlBillwise, "pnlBillwise");
            this.pnlBillwise.BackColor = System.Drawing.SystemColors.Window;
            this.pnlBillwise.Controls.Add(this.lblJobCardNo);
            this.pnlBillwise.Controls.Add(this.cmbJobCardNo);
            this.pnlBillwise.Controls.Add(this.cmbSalesman);
            this.pnlBillwise.Controls.Add(this.cmbBranchName);
            this.pnlBillwise.Controls.Add(this.lblSalesman);
            this.pnlBillwise.Controls.Add(this.lblBranch);
            this.pnlBillwise.Controls.Add(this.txtVoucherNo);
            this.pnlBillwise.Controls.Add(this.lblVoucherNo);
            this.pnlBillwise.Name = "pnlBillwise";
            // 
            // lblJobCardNo
            // 
            resources.ApplyResources(this.lblJobCardNo, "lblJobCardNo");
            this.lblJobCardNo.Editable = false;
            this.lblJobCardNo.Edited = false;
            this.lblJobCardNo.Name = "lblJobCardNo";
            this.lblJobCardNo.RequiredField = false;
            // 
            // cmbJobCardNo
            // 
            resources.ApplyResources(this.cmbJobCardNo, "cmbJobCardNo");
            this.cmbJobCardNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbJobCardNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbJobCardNo.DropDownHeight = 300;
            this.cmbJobCardNo.FormattingEnabled = true;
            this.cmbJobCardNo.Name = "cmbJobCardNo";
            // 
            // cmbSalesman
            // 
            resources.ApplyResources(this.cmbSalesman, "cmbSalesman");
            this.cmbSalesman.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalesman.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalesman.DropDownHeight = 300;
            this.cmbSalesman.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSalesman.FormattingEnabled = true;
            this.cmbSalesman.Name = "cmbSalesman";
            // 
            // cmbBranchName
            // 
            resources.ApplyResources(this.cmbBranchName, "cmbBranchName");
            this.cmbBranchName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranchName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranchName.DropDownHeight = 300;
            this.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranchName.FormattingEnabled = true;
            this.cmbBranchName.Name = "cmbBranchName";
            // 
            // lblSalesman
            // 
            resources.ApplyResources(this.lblSalesman, "lblSalesman");
            this.lblSalesman.Editable = false;
            this.lblSalesman.Edited = false;
            this.lblSalesman.Name = "lblSalesman";
            this.lblSalesman.RequiredField = false;
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.lblBranch.Editable = false;
            this.lblBranch.Edited = false;
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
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
            this.txtVoucherNo.isReverseSign = false;
            this.txtVoucherNo.isTouchable = false;
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtVoucherNo.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.lblVoucherNo.Editable = false;
            this.lblVoucherNo.Edited = false;
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // grpPartywise
            // 
            this.grpPartywise.BackColor = System.Drawing.Color.Transparent;
            this.grpPartywise.Controls.Add(this.lblParty);
            this.grpPartywise.Controls.Add(this.chkPartyGroup);
            this.grpPartywise.Controls.Add(this.cmbPartyGroup);
            this.grpPartywise.Controls.Add(this.txtParty);
            resources.ApplyResources(this.grpPartywise, "grpPartywise");
            this.grpPartywise.Name = "grpPartywise";
            this.grpPartywise.TabStop = false;
            // 
            // lblParty
            // 
            resources.ApplyResources(this.lblParty, "lblParty");
            this.lblParty.Editable = false;
            this.lblParty.Edited = false;
            this.lblParty.Name = "lblParty";
            this.lblParty.RequiredField = false;
            // 
            // chkPartyGroup
            // 
            resources.ApplyResources(this.chkPartyGroup, "chkPartyGroup");
            this.chkPartyGroup.Name = "chkPartyGroup";
            this.chkPartyGroup.UseVisualStyleBackColor = true;
            this.chkPartyGroup.CheckedChanged += new System.EventHandler(this.chkPartyGroup_CheckedChanged);
            // 
            // cmbPartyGroup
            // 
            resources.ApplyResources(this.cmbPartyGroup, "cmbPartyGroup");
            this.cmbPartyGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPartyGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPartyGroup.DropDownHeight = 300;
            this.cmbPartyGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPartyGroup.FormattingEnabled = true;
            this.cmbPartyGroup.Name = "cmbPartyGroup";
            // 
            // txtParty
            // 
            resources.ApplyResources(this.txtParty, "txtParty");
            this.txtParty.BackColor = System.Drawing.SystemColors.Window;
            this.txtParty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtParty.Format = null;
            this.txtParty.isAllowNegative = false;
            this.txtParty.isAllowSpecialChar = false;
            this.txtParty.isNumbersOnly = false;
            this.txtParty.isNumeric = false;
            this.txtParty.isReverseSign = false;
            this.txtParty.isTouchable = false;
            this.txtParty.Name = "txtParty";
            this.txtParty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtParty.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtParty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtParty_KeyPress);
            this.txtParty.Leave += new System.EventHandler(this.txtParty_Leave);
            // 
            // ucrDatePicker
            // 
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 2, 15, 16, 40, 30, 0);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 2, 15, 16, 40, 30, 997);
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpProductWise);
            this.pnlMain.Controls.Add(this.grpUserFields);
            this.pnlMain.Name = "pnlMain";
            // 
            // grpProductWise
            // 
            this.grpProductWise.BackColor = System.Drawing.Color.Transparent;
            this.grpProductWise.Controls.Add(this.txtProduct);
            this.grpProductWise.Controls.Add(this.lblproduct);
            this.grpProductWise.Controls.Add(this.cmbProductGroup);
            this.grpProductWise.Controls.Add(this.chkProductGroup);
            resources.ApplyResources(this.grpProductWise, "grpProductWise");
            this.grpProductWise.Name = "grpProductWise";
            this.grpProductWise.TabStop = false;
            // 
            // txtProduct
            // 
            resources.ApplyResources(this.txtProduct, "txtProduct");
            this.txtProduct.BackColor = System.Drawing.SystemColors.Window;
            this.txtProduct.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProduct.Format = null;
            this.txtProduct.isAllowNegative = false;
            this.txtProduct.isAllowSpecialChar = false;
            this.txtProduct.isNumbersOnly = false;
            this.txtProduct.isNumeric = false;
            this.txtProduct.isReverseSign = false;
            this.txtProduct.isTouchable = false;
            this.txtProduct.Name = "txtProduct";
            this.txtProduct.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProduct.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProduct.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProduct_KeyPress);
            // 
            // lblproduct
            // 
            resources.ApplyResources(this.lblproduct, "lblproduct");
            this.lblproduct.Editable = false;
            this.lblproduct.Edited = false;
            this.lblproduct.Name = "lblproduct";
            this.lblproduct.RequiredField = false;
            // 
            // cmbProductGroup
            // 
            resources.ApplyResources(this.cmbProductGroup, "cmbProductGroup");
            this.cmbProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProductGroup.DropDownHeight = 300;
            this.cmbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProductGroup.FormattingEnabled = true;
            this.cmbProductGroup.Name = "cmbProductGroup";
            // 
            // chkProductGroup
            // 
            resources.ApplyResources(this.chkProductGroup, "chkProductGroup");
            this.chkProductGroup.Name = "chkProductGroup";
            this.chkProductGroup.UseVisualStyleBackColor = true;
            this.chkProductGroup.CheckedChanged += new System.EventHandler(this.chkProductGroup_CheckedChanged);
            // 
            // grpUserFields
            // 
            this.grpUserFields.BackColor = System.Drawing.Color.Transparent;
            this.grpUserFields.Controls.Add(this.lblUserField10);
            this.grpUserFields.Controls.Add(this.lblUserField9);
            this.grpUserFields.Controls.Add(this.lblUserField8);
            this.grpUserFields.Controls.Add(this.lblUserField7);
            this.grpUserFields.Controls.Add(this.lblUserField6);
            this.grpUserFields.Controls.Add(this.lblUserField5);
            this.grpUserFields.Controls.Add(this.lblUserField4);
            this.grpUserFields.Controls.Add(this.lblUserField3);
            this.grpUserFields.Controls.Add(this.lblUserField2);
            this.grpUserFields.Controls.Add(this.lblUserField1);
            this.grpUserFields.Controls.Add(this.cmbUserField10);
            this.grpUserFields.Controls.Add(this.cmbUserField9);
            this.grpUserFields.Controls.Add(this.cmbUserField8);
            this.grpUserFields.Controls.Add(this.cmbUserField7);
            this.grpUserFields.Controls.Add(this.cmbUserField6);
            this.grpUserFields.Controls.Add(this.cmbUserField5);
            this.grpUserFields.Controls.Add(this.cmbUserField4);
            this.grpUserFields.Controls.Add(this.cmbUserField3);
            this.grpUserFields.Controls.Add(this.cmbUserField2);
            this.grpUserFields.Controls.Add(this.cmbUserField1);
            resources.ApplyResources(this.grpUserFields, "grpUserFields");
            this.grpUserFields.Name = "grpUserFields";
            this.grpUserFields.TabStop = false;
            // 
            // lblUserField10
            // 
            resources.ApplyResources(this.lblUserField10, "lblUserField10");
            this.lblUserField10.Editable = false;
            this.lblUserField10.Edited = false;
            this.lblUserField10.Name = "lblUserField10";
            this.lblUserField10.RequiredField = false;
            // 
            // lblUserField9
            // 
            resources.ApplyResources(this.lblUserField9, "lblUserField9");
            this.lblUserField9.Editable = false;
            this.lblUserField9.Edited = false;
            this.lblUserField9.Name = "lblUserField9";
            this.lblUserField9.RequiredField = false;
            // 
            // lblUserField8
            // 
            resources.ApplyResources(this.lblUserField8, "lblUserField8");
            this.lblUserField8.Editable = false;
            this.lblUserField8.Edited = false;
            this.lblUserField8.Name = "lblUserField8";
            this.lblUserField8.RequiredField = false;
            // 
            // lblUserField7
            // 
            resources.ApplyResources(this.lblUserField7, "lblUserField7");
            this.lblUserField7.Editable = false;
            this.lblUserField7.Edited = false;
            this.lblUserField7.Name = "lblUserField7";
            this.lblUserField7.RequiredField = false;
            // 
            // lblUserField6
            // 
            resources.ApplyResources(this.lblUserField6, "lblUserField6");
            this.lblUserField6.Editable = false;
            this.lblUserField6.Edited = false;
            this.lblUserField6.Name = "lblUserField6";
            this.lblUserField6.RequiredField = false;
            // 
            // lblUserField5
            // 
            this.lblUserField5.Editable = false;
            this.lblUserField5.Edited = false;
            resources.ApplyResources(this.lblUserField5, "lblUserField5");
            this.lblUserField5.Name = "lblUserField5";
            this.lblUserField5.RequiredField = false;
            // 
            // lblUserField4
            // 
            this.lblUserField4.Editable = false;
            this.lblUserField4.Edited = false;
            resources.ApplyResources(this.lblUserField4, "lblUserField4");
            this.lblUserField4.Name = "lblUserField4";
            this.lblUserField4.RequiredField = false;
            // 
            // lblUserField3
            // 
            this.lblUserField3.Editable = false;
            this.lblUserField3.Edited = false;
            resources.ApplyResources(this.lblUserField3, "lblUserField3");
            this.lblUserField3.Name = "lblUserField3";
            this.lblUserField3.RequiredField = false;
            // 
            // lblUserField2
            // 
            this.lblUserField2.Editable = false;
            this.lblUserField2.Edited = false;
            resources.ApplyResources(this.lblUserField2, "lblUserField2");
            this.lblUserField2.Name = "lblUserField2";
            this.lblUserField2.RequiredField = false;
            // 
            // lblUserField1
            // 
            this.lblUserField1.Editable = false;
            this.lblUserField1.Edited = false;
            resources.ApplyResources(this.lblUserField1, "lblUserField1");
            this.lblUserField1.Name = "lblUserField1";
            this.lblUserField1.RequiredField = false;
            // 
            // cmbUserField10
            // 
            resources.ApplyResources(this.cmbUserField10, "cmbUserField10");
            this.cmbUserField10.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField10.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField10.DropDownHeight = 300;
            this.cmbUserField10.FormattingEnabled = true;
            this.cmbUserField10.Name = "cmbUserField10";
            // 
            // cmbUserField9
            // 
            resources.ApplyResources(this.cmbUserField9, "cmbUserField9");
            this.cmbUserField9.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField9.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField9.DropDownHeight = 300;
            this.cmbUserField9.FormattingEnabled = true;
            this.cmbUserField9.Name = "cmbUserField9";
            // 
            // cmbUserField8
            // 
            resources.ApplyResources(this.cmbUserField8, "cmbUserField8");
            this.cmbUserField8.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField8.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField8.DropDownHeight = 300;
            this.cmbUserField8.FormattingEnabled = true;
            this.cmbUserField8.Name = "cmbUserField8";
            // 
            // cmbUserField7
            // 
            resources.ApplyResources(this.cmbUserField7, "cmbUserField7");
            this.cmbUserField7.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField7.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField7.DropDownHeight = 300;
            this.cmbUserField7.FormattingEnabled = true;
            this.cmbUserField7.Name = "cmbUserField7";
            // 
            // cmbUserField6
            // 
            resources.ApplyResources(this.cmbUserField6, "cmbUserField6");
            this.cmbUserField6.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField6.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField6.DropDownHeight = 300;
            this.cmbUserField6.FormattingEnabled = true;
            this.cmbUserField6.Name = "cmbUserField6";
            // 
            // cmbUserField5
            // 
            this.cmbUserField5.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField5.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField5.DropDownHeight = 300;
            resources.ApplyResources(this.cmbUserField5, "cmbUserField5");
            this.cmbUserField5.FormattingEnabled = true;
            this.cmbUserField5.Name = "cmbUserField5";
            // 
            // cmbUserField4
            // 
            this.cmbUserField4.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField4.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField4.DropDownHeight = 300;
            resources.ApplyResources(this.cmbUserField4, "cmbUserField4");
            this.cmbUserField4.FormattingEnabled = true;
            this.cmbUserField4.Name = "cmbUserField4";
            // 
            // cmbUserField3
            // 
            this.cmbUserField3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField3.DropDownHeight = 300;
            resources.ApplyResources(this.cmbUserField3, "cmbUserField3");
            this.cmbUserField3.FormattingEnabled = true;
            this.cmbUserField3.Name = "cmbUserField3";
            // 
            // cmbUserField2
            // 
            this.cmbUserField2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField2.DropDownHeight = 300;
            resources.ApplyResources(this.cmbUserField2, "cmbUserField2");
            this.cmbUserField2.FormattingEnabled = true;
            this.cmbUserField2.Name = "cmbUserField2";
            // 
            // cmbUserField1
            // 
            this.cmbUserField1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField1.DropDownHeight = 300;
            resources.ApplyResources(this.cmbUserField1, "cmbUserField1");
            this.cmbUserField1.FormattingEnabled = true;
            this.cmbUserField1.Name = "cmbUserField1";
            // 
            // atPanel2
            // 
            resources.ApplyResources(this.atPanel2, "atPanel2");
            this.atPanel2.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel2.Controls.Add(this.ucrDatePicker);
            this.atPanel2.Name = "atPanel2";
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlReportFormat);
            this.pnlOptionalBar.Controls.Add(this.chkJobCard);
            this.pnlOptionalBar.Controls.Add(this.button1);
            this.pnlOptionalBar.Controls.Add(this.chkOtherTransaction);
            this.pnlOptionalBar.Controls.Add(this.lblReportFormat);
            this.pnlOptionalBar.Controls.Add(this.pnlFormats);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // chkJobCard
            // 
            resources.ApplyResources(this.chkJobCard, "chkJobCard");
            this.chkJobCard.Name = "chkJobCard";
            this.chkJobCard.UseVisualStyleBackColor = true;
            this.chkJobCard.CheckedChanged += new System.EventHandler(this.chkJobCard_CheckedChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // chkOtherTransaction
            // 
            resources.ApplyResources(this.chkOtherTransaction, "chkOtherTransaction");
            this.chkOtherTransaction.Name = "chkOtherTransaction";
            this.chkOtherTransaction.UseVisualStyleBackColor = true;
            // 
            // pnlFormats
            // 
            this.pnlFormats.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormats.Controls.Add(this.rbtGroupWise);
            this.pnlFormats.Controls.Add(this.rbtProductWise);
            this.pnlFormats.Controls.Add(this.btnSeperator2);
            this.pnlFormats.Controls.Add(this.rbtBillWise);
            resources.ApplyResources(this.pnlFormats, "pnlFormats");
            this.pnlFormats.Name = "pnlFormats";
            // 
            // rbtGroupWise
            // 
            resources.ApplyResources(this.rbtGroupWise, "rbtGroupWise");
            this.rbtGroupWise.Name = "rbtGroupWise";
            this.rbtGroupWise.UseVisualStyleBackColor = true;
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlReportFormat
            // 
            this.pnlReportFormat.BackColor = System.Drawing.SystemColors.Window;
            this.pnlReportFormat.Controls.Add(this.rbtSummary);
            this.pnlReportFormat.Controls.Add(this.rbtDetail);
            resources.ApplyResources(this.pnlReportFormat, "pnlReportFormat");
            this.errProvider.SetIconAlignment(this.pnlReportFormat, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlReportFormat.IconAlignment"))));
            this.pnlReportFormat.Name = "pnlReportFormat";
            // 
            // rbtSummary
            // 
            resources.ApplyResources(this.rbtSummary, "rbtSummary");
            this.rbtSummary.Checked = true;
            this.errProvider.SetIconAlignment(this.rbtSummary, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtSummary.IconAlignment"))));
            this.rbtSummary.Name = "rbtSummary";
            this.rbtSummary.TabStop = true;
            this.rbtSummary.UseVisualStyleBackColor = true;
            // 
            // rbtDetail
            // 
            resources.ApplyResources(this.rbtDetail, "rbtDetail");
            this.errProvider.SetIconAlignment(this.rbtDetail, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtDetail.IconAlignment"))));
            this.rbtDetail.Name = "rbtDetail";
            this.rbtDetail.UseVisualStyleBackColor = true;
            // 
            // frmProfitReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.atPanel2);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlBillwise);
            this.Controls.Add(this.grpPartywise);
            this.KeyPreview = true;
            this.Name = "frmProfitReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmProfitReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmProfitReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmProfitReport_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmProfitReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmProfitReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.grpPartywise, 0);
            this.Controls.SetChildIndex(this.pnlBillwise, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.atPanel2, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlBillwise.ResumeLayout(false);
            this.pnlBillwise.PerformLayout();
            this.grpPartywise.ResumeLayout(false);
            this.grpPartywise.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpProductWise.ResumeLayout(false);
            this.grpProductWise.PerformLayout();
            this.grpUserFields.ResumeLayout(false);
            this.atPanel2.ResumeLayout(false);
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlFormats.ResumeLayout(false);
            this.pnlFormats.PerformLayout();
            this.pnlReportFormat.ResumeLayout(false);
            this.pnlReportFormat.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblProfitReport;
        private atACCFramework.UserControls.atRadioButton rbtProductWise;
        private atACCFramework.UserControls.atRadioButton rbtBillWise;
        private atACCFramework.UserControls.atPanel pnlBillwise;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atLabel lblSalesman;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.TextBoxExt txtParty;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblParty;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.TextBoxExt txtProduct;
        private atACCFramework.UserControls.atLabel lblproduct;
        private atACCFramework.UserControls.atPanel atPanel2;
        private atACCFramework.UserControls.ComboBoxExt cmbProductGroup;
        private atACCFramework.UserControls.atGroupBox grpPartywise;
        private atACCFramework.UserControls.ComboBoxExt cmbPartyGroup;
        private atACCFramework.UserControls.atCheckBox chkProductGroup;
        private atACCFramework.UserControls.atCheckBox chkPartyGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbSalesman;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlFormats;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atCheckBox chkOtherTransaction;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atCheckBox chkJobCard;
        private atACCFramework.UserControls.atLabel lblJobCardNo;
        private atACCFramework.UserControls.ComboBoxExt cmbJobCardNo;
        private atACCFramework.UserControls.atGroupBox grpUserFields;
        private atACCFramework.UserControls.atLabel lblUserField10;
        private atACCFramework.UserControls.atLabel lblUserField9;
        private atACCFramework.UserControls.atLabel lblUserField8;
        private atACCFramework.UserControls.atLabel lblUserField7;
        private atACCFramework.UserControls.atLabel lblUserField6;
        private atACCFramework.UserControls.atLabel lblUserField5;
        private atACCFramework.UserControls.atLabel lblUserField4;
        private atACCFramework.UserControls.atLabel lblUserField3;
        private atACCFramework.UserControls.atLabel lblUserField2;
        private atACCFramework.UserControls.atLabel lblUserField1;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField10;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField9;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField8;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField7;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField6;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField5;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField4;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField3;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField2;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField1;
        private atACCFramework.UserControls.atRadioButton rbtGroupWise;
        private atACCFramework.UserControls.atGroupBox grpProductWise;
        private atACCFramework.UserControls.atPanel pnlReportFormat;
        private atACCFramework.UserControls.atRadioButton rbtSummary;
        private atACCFramework.UserControls.atRadioButton rbtDetail;
    }
}