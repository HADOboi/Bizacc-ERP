namespace atACC.ADM.Masters
{
    partial class BankView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BankView));
            this.chkMerchantAccount = new atACCFramework.UserControls.atCheckBox();
            this.txtBankName = new atACCFramework.UserControls.TextBoxExt();
            this.txtCode = new atACCFramework.UserControls.TextBoxExt();
            this.CmbCountry = new atACCFramework.UserControls.ComboBoxExt();
            this.txtMICR = new atACCFramework.UserControls.TextBoxExt();
            this.lblMICRCode = new atACCFramework.UserControls.atLabel();
            this.txtSWIFTCode = new atACCFramework.UserControls.TextBoxExt();
            this.lblSWIFTCode = new atACCFramework.UserControls.atLabel();
            this.txtBranchCode = new atACCFramework.UserControls.TextBoxExt();
            this.lblBranchCode = new atACCFramework.UserControls.atLabel();
            this.txtEmail = new atACCFramework.UserControls.TextBoxExt();
            this.lblEmail = new atACCFramework.UserControls.atLabel();
            this.txtMobile = new atACCFramework.UserControls.TextBoxExt();
            this.lblMobile = new atACCFramework.UserControls.atLabel();
            this.txtTelephone = new atACCFramework.UserControls.TextBoxExt();
            this.lblTelephone = new atACCFramework.UserControls.atLabel();
            this.txtPostalCode = new atACCFramework.UserControls.TextBoxExt();
            this.lblPostalCode = new atACCFramework.UserControls.atLabel();
            this.lblCountry = new atACCFramework.UserControls.atLabel();
            this.txtState = new atACCFramework.UserControls.TextBoxExt();
            this.lblState = new atACCFramework.UserControls.atLabel();
            this.txtCity = new atACCFramework.UserControls.TextBoxExt();
            this.lblCity = new atACCFramework.UserControls.atLabel();
            this.txtAddress3 = new atACCFramework.UserControls.TextBoxExt();
            this.lblAddress3 = new atACCFramework.UserControls.atLabel();
            this.txtAddress2 = new atACCFramework.UserControls.TextBoxExt();
            this.lblAddress2 = new atACCFramework.UserControls.atLabel();
            this.txtAddress1 = new atACCFramework.UserControls.TextBoxExt();
            this.lblAddress1 = new atACCFramework.UserControls.atLabel();
            this.CmbCurrency = new atACCFramework.UserControls.ComboBoxExt();
            this.txtAccount = new atACCFramework.UserControls.TextBoxExt();
            this.rbtInactive = new atACCFramework.UserControls.atRadioButton();
            this.rbtActive = new atACCFramework.UserControls.atRadioButton();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblCode = new atACCFramework.UserControls.atLabel();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.lblAccount = new atACCFramework.UserControls.atLabel();
            this.lblCurrency = new atACCFramework.UserControls.atLabel();
            this.lblAccountNumber = new atACCFramework.UserControls.atLabel();
            this.txtAccountNumber = new atACCFramework.UserControls.TextBoxExt();
            this.atPanel3 = new atACCFramework.UserControls.atPanel();
            this.lblAccountDescription = new atACCFramework.UserControls.atLabel();
            this.txtAccountDescription = new atACCFramework.UserControls.TextBoxExt();
            this.lblExRate = new atACCFramework.UserControls.atLabel();
            this.txtExRate = new atACCFramework.UserControls.TextBoxExt();
            this.atGroupBox1 = new atACCFramework.UserControls.atGroupBox();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.atGradientPanel1 = new atACCFramework.UserControls.atGradientPanel();
            this.atImageframe = new atACCFramework.UserControls.atImageFrame();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.atPanel3.SuspendLayout();
            this.atGroupBox1.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.atGradientPanel1.SuspendLayout();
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
            // chkMerchantAccount
            // 
            resources.ApplyResources(this.chkMerchantAccount, "chkMerchantAccount");
            this.chkMerchantAccount.Name = "chkMerchantAccount";
            this.chkMerchantAccount.UseVisualStyleBackColor = true;
            // 
            // txtBankName
            // 
            this.txtBankName.BackColor = System.Drawing.SystemColors.Window;
            this.txtBankName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtBankName, "txtBankName");
            this.txtBankName.Format = null;
            this.txtBankName.isAllowNegative = false;
            this.txtBankName.isAllowSpecialChar = false;
            this.txtBankName.isNumbersOnly = false;
            this.txtBankName.isNumeric = false;
            this.txtBankName.isTouchable = false;
            this.txtBankName.Name = "txtBankName";
            this.txtBankName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtBankName.TextChanged += new System.EventHandler(this.txtBankName_TextChanged);
            // 
            // txtCode
            // 
            this.txtCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtCode, "txtCode");
            this.txtCode.Format = null;
            this.txtCode.isAllowNegative = false;
            this.txtCode.isAllowSpecialChar = false;
            this.txtCode.isNumbersOnly = false;
            this.txtCode.isNumeric = false;
            this.txtCode.isTouchable = false;
            this.txtCode.Name = "txtCode";
            this.txtCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCode.Validated += new System.EventHandler(this.txtCode_Validated);
            // 
            // CmbCountry
            // 
            this.CmbCountry.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbCountry.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbCountry.BackColor = System.Drawing.SystemColors.Window;
            this.CmbCountry.DropDownHeight = 300;
            this.CmbCountry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.CmbCountry, "CmbCountry");
            this.CmbCountry.FormattingEnabled = true;
            this.CmbCountry.Name = "CmbCountry";
            // 
            // txtMICR
            // 
            this.txtMICR.BackColor = System.Drawing.SystemColors.Window;
            this.txtMICR.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtMICR, "txtMICR");
            this.txtMICR.Format = null;
            this.txtMICR.isAllowNegative = false;
            this.txtMICR.isAllowSpecialChar = false;
            this.txtMICR.isNumbersOnly = false;
            this.txtMICR.isNumeric = false;
            this.txtMICR.isTouchable = false;
            this.txtMICR.Name = "txtMICR";
            this.txtMICR.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtMICR.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMICR_KeyDown);
            // 
            // lblMICRCode
            // 
            resources.ApplyResources(this.lblMICRCode, "lblMICRCode");
            this.lblMICRCode.Name = "lblMICRCode";
            this.lblMICRCode.RequiredField = false;
            // 
            // txtSWIFTCode
            // 
            this.txtSWIFTCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtSWIFTCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtSWIFTCode, "txtSWIFTCode");
            this.txtSWIFTCode.Format = null;
            this.txtSWIFTCode.isAllowNegative = false;
            this.txtSWIFTCode.isAllowSpecialChar = false;
            this.txtSWIFTCode.isNumbersOnly = false;
            this.txtSWIFTCode.isNumeric = false;
            this.txtSWIFTCode.isTouchable = false;
            this.txtSWIFTCode.Name = "txtSWIFTCode";
            this.txtSWIFTCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblSWIFTCode
            // 
            resources.ApplyResources(this.lblSWIFTCode, "lblSWIFTCode");
            this.lblSWIFTCode.Name = "lblSWIFTCode";
            this.lblSWIFTCode.RequiredField = false;
            // 
            // txtBranchCode
            // 
            this.txtBranchCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtBranchCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtBranchCode, "txtBranchCode");
            this.txtBranchCode.Format = null;
            this.txtBranchCode.isAllowNegative = false;
            this.txtBranchCode.isAllowSpecialChar = false;
            this.txtBranchCode.isNumbersOnly = false;
            this.txtBranchCode.isNumeric = false;
            this.txtBranchCode.isTouchable = false;
            this.txtBranchCode.Name = "txtBranchCode";
            this.txtBranchCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBranchCode
            // 
            resources.ApplyResources(this.lblBranchCode, "lblBranchCode");
            this.lblBranchCode.Name = "lblBranchCode";
            this.lblBranchCode.RequiredField = false;
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.SystemColors.Window;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtEmail, "txtEmail");
            this.txtEmail.Format = null;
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
            // lblEmail
            // 
            resources.ApplyResources(this.lblEmail, "lblEmail");
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.RequiredField = false;
            // 
            // txtMobile
            // 
            this.txtMobile.BackColor = System.Drawing.SystemColors.Window;
            this.txtMobile.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtMobile, "txtMobile");
            this.txtMobile.Format = null;
            this.txtMobile.isAllowNegative = false;
            this.txtMobile.isAllowSpecialChar = true;
            this.txtMobile.isNumbersOnly = false;
            this.txtMobile.isNumeric = true;
            this.txtMobile.isTouchable = false;
            this.txtMobile.Name = "txtMobile";
            this.txtMobile.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMobile
            // 
            resources.ApplyResources(this.lblMobile, "lblMobile");
            this.lblMobile.Name = "lblMobile";
            this.lblMobile.RequiredField = false;
            // 
            // txtTelephone
            // 
            this.txtTelephone.BackColor = System.Drawing.SystemColors.Window;
            this.txtTelephone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtTelephone, "txtTelephone");
            this.txtTelephone.Format = null;
            this.txtTelephone.isAllowNegative = false;
            this.txtTelephone.isAllowSpecialChar = true;
            this.txtTelephone.isNumbersOnly = false;
            this.txtTelephone.isNumeric = true;
            this.txtTelephone.isTouchable = false;
            this.txtTelephone.Name = "txtTelephone";
            this.txtTelephone.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblTelephone
            // 
            resources.ApplyResources(this.lblTelephone, "lblTelephone");
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.RequiredField = false;
            // 
            // txtPostalCode
            // 
            this.txtPostalCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtPostalCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtPostalCode, "txtPostalCode");
            this.txtPostalCode.Format = null;
            this.txtPostalCode.isAllowNegative = false;
            this.txtPostalCode.isAllowSpecialChar = true;
            this.txtPostalCode.isNumbersOnly = false;
            this.txtPostalCode.isNumeric = true;
            this.txtPostalCode.isTouchable = false;
            this.txtPostalCode.Name = "txtPostalCode";
            this.txtPostalCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblPostalCode
            // 
            resources.ApplyResources(this.lblPostalCode, "lblPostalCode");
            this.lblPostalCode.Name = "lblPostalCode";
            this.lblPostalCode.RequiredField = false;
            // 
            // lblCountry
            // 
            resources.ApplyResources(this.lblCountry, "lblCountry");
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.RequiredField = false;
            // 
            // txtState
            // 
            this.txtState.BackColor = System.Drawing.SystemColors.Window;
            this.txtState.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtState, "txtState");
            this.txtState.Format = null;
            this.txtState.isAllowNegative = false;
            this.txtState.isAllowSpecialChar = false;
            this.txtState.isNumbersOnly = false;
            this.txtState.isNumeric = false;
            this.txtState.isTouchable = false;
            this.txtState.Name = "txtState";
            this.txtState.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblState
            // 
            resources.ApplyResources(this.lblState, "lblState");
            this.lblState.Name = "lblState";
            this.lblState.RequiredField = false;
            // 
            // txtCity
            // 
            this.txtCity.BackColor = System.Drawing.SystemColors.Window;
            this.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtCity, "txtCity");
            this.txtCity.Format = null;
            this.txtCity.isAllowNegative = false;
            this.txtCity.isAllowSpecialChar = false;
            this.txtCity.isNumbersOnly = false;
            this.txtCity.isNumeric = false;
            this.txtCity.isTouchable = false;
            this.txtCity.Name = "txtCity";
            this.txtCity.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblCity
            // 
            resources.ApplyResources(this.lblCity, "lblCity");
            this.lblCity.Name = "lblCity";
            this.lblCity.RequiredField = false;
            // 
            // txtAddress3
            // 
            this.txtAddress3.BackColor = System.Drawing.SystemColors.Window;
            this.txtAddress3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtAddress3, "txtAddress3");
            this.txtAddress3.Format = null;
            this.txtAddress3.isAllowNegative = false;
            this.txtAddress3.isAllowSpecialChar = false;
            this.txtAddress3.isNumbersOnly = false;
            this.txtAddress3.isNumeric = false;
            this.txtAddress3.isTouchable = false;
            this.txtAddress3.Name = "txtAddress3";
            this.txtAddress3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblAddress3
            // 
            resources.ApplyResources(this.lblAddress3, "lblAddress3");
            this.lblAddress3.Name = "lblAddress3";
            this.lblAddress3.RequiredField = false;
            // 
            // txtAddress2
            // 
            this.txtAddress2.BackColor = System.Drawing.SystemColors.Window;
            this.txtAddress2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtAddress2, "txtAddress2");
            this.txtAddress2.Format = null;
            this.txtAddress2.isAllowNegative = false;
            this.txtAddress2.isAllowSpecialChar = false;
            this.txtAddress2.isNumbersOnly = false;
            this.txtAddress2.isNumeric = false;
            this.txtAddress2.isTouchable = false;
            this.txtAddress2.Name = "txtAddress2";
            this.txtAddress2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblAddress2
            // 
            resources.ApplyResources(this.lblAddress2, "lblAddress2");
            this.lblAddress2.Name = "lblAddress2";
            this.lblAddress2.RequiredField = false;
            // 
            // txtAddress1
            // 
            this.txtAddress1.BackColor = System.Drawing.SystemColors.Window;
            this.txtAddress1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtAddress1, "txtAddress1");
            this.txtAddress1.Format = null;
            this.txtAddress1.isAllowNegative = false;
            this.txtAddress1.isAllowSpecialChar = false;
            this.txtAddress1.isNumbersOnly = false;
            this.txtAddress1.isNumeric = false;
            this.txtAddress1.isTouchable = false;
            this.txtAddress1.Name = "txtAddress1";
            this.txtAddress1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblAddress1
            // 
            resources.ApplyResources(this.lblAddress1, "lblAddress1");
            this.lblAddress1.Name = "lblAddress1";
            this.lblAddress1.RequiredField = false;
            // 
            // CmbCurrency
            // 
            this.CmbCurrency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbCurrency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbCurrency.DropDownHeight = 300;
            this.CmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.CmbCurrency, "CmbCurrency");
            this.CmbCurrency.FormattingEnabled = true;
            this.CmbCurrency.Name = "CmbCurrency";
            this.CmbCurrency.SelectedIndexChanged += new System.EventHandler(this.CmbCurrency_SelectedIndexChanged);
            this.CmbCurrency.SelectedValueChanged += new System.EventHandler(this.CmbCurrency_SelectedValueChanged);
            // 
            // txtAccount
            // 
            this.txtAccount.BackColor = System.Drawing.SystemColors.Window;
            this.txtAccount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtAccount, "txtAccount");
            this.txtAccount.Format = null;
            this.txtAccount.isAllowNegative = false;
            this.txtAccount.isAllowSpecialChar = false;
            this.txtAccount.isNumbersOnly = false;
            this.txtAccount.isNumeric = false;
            this.txtAccount.isTouchable = false;
            this.txtAccount.Name = "txtAccount";
            this.txtAccount.ReadOnly = true;
            this.txtAccount.TabStop = false;
            this.txtAccount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // rbtInactive
            // 
            resources.ApplyResources(this.rbtInactive, "rbtInactive");
            this.rbtInactive.Name = "rbtInactive";
            this.rbtInactive.UseVisualStyleBackColor = true;
            // 
            // rbtActive
            // 
            resources.ApplyResources(this.rbtActive, "rbtActive");
            this.rbtActive.Checked = true;
            this.rbtActive.Name = "rbtActive";
            this.rbtActive.TabStop = true;
            this.rbtActive.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory2.Name = "lblMandatory2";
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
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // lblCode
            // 
            resources.ApplyResources(this.lblCode, "lblCode");
            this.lblCode.Name = "lblCode";
            this.lblCode.RequiredField = false;
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.lblName.Name = "lblName";
            this.lblName.RequiredField = false;
            // 
            // lblAccount
            // 
            resources.ApplyResources(this.lblAccount, "lblAccount");
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.RequiredField = false;
            // 
            // lblCurrency
            // 
            resources.ApplyResources(this.lblCurrency, "lblCurrency");
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.RequiredField = false;
            // 
            // lblAccountNumber
            // 
            resources.ApplyResources(this.lblAccountNumber, "lblAccountNumber");
            this.lblAccountNumber.Name = "lblAccountNumber";
            this.lblAccountNumber.RequiredField = false;
            // 
            // txtAccountNumber
            // 
            this.txtAccountNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtAccountNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtAccountNumber, "txtAccountNumber");
            this.txtAccountNumber.Format = null;
            this.txtAccountNumber.isAllowNegative = false;
            this.txtAccountNumber.isAllowSpecialChar = false;
            this.txtAccountNumber.isNumbersOnly = false;
            this.txtAccountNumber.isNumeric = false;
            this.txtAccountNumber.isTouchable = false;
            this.txtAccountNumber.Name = "txtAccountNumber";
            this.txtAccountNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atPanel3
            // 
            this.atPanel3.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel3.Controls.Add(this.lblAccountDescription);
            this.atPanel3.Controls.Add(this.txtAccountDescription);
            this.atPanel3.Controls.Add(this.lblExRate);
            this.atPanel3.Controls.Add(this.txtExRate);
            this.atPanel3.Controls.Add(this.rbtInactive);
            this.atPanel3.Controls.Add(this.rbtActive);
            this.atPanel3.Controls.Add(this.CmbCurrency);
            this.atPanel3.Controls.Add(this.lblStatus);
            this.atPanel3.Controls.Add(this.lblMandatory4);
            this.atPanel3.Controls.Add(this.lblMandatory2);
            this.atPanel3.Controls.Add(this.lblMandatory3);
            this.atPanel3.Controls.Add(this.txtAccount);
            this.atPanel3.Controls.Add(this.txtCode);
            this.atPanel3.Controls.Add(this.lblMandatory1);
            this.atPanel3.Controls.Add(this.txtBankName);
            this.atPanel3.Controls.Add(this.lblCode);
            this.atPanel3.Controls.Add(this.lblName);
            this.atPanel3.Controls.Add(this.lblAccount);
            this.atPanel3.Controls.Add(this.lblCurrency);
            this.atPanel3.Controls.Add(this.atGroupBox1);
            resources.ApplyResources(this.atPanel3, "atPanel3");
            this.atPanel3.Name = "atPanel3";
            // 
            // lblAccountDescription
            // 
            resources.ApplyResources(this.lblAccountDescription, "lblAccountDescription");
            this.lblAccountDescription.Name = "lblAccountDescription";
            this.lblAccountDescription.RequiredField = false;
            // 
            // txtAccountDescription
            // 
            this.txtAccountDescription.BackColor = System.Drawing.SystemColors.Window;
            this.txtAccountDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtAccountDescription, "txtAccountDescription");
            this.txtAccountDescription.Format = null;
            this.txtAccountDescription.isAllowNegative = false;
            this.txtAccountDescription.isAllowSpecialChar = false;
            this.txtAccountDescription.isNumbersOnly = false;
            this.txtAccountDescription.isNumeric = false;
            this.txtAccountDescription.isTouchable = false;
            this.txtAccountDescription.Name = "txtAccountDescription";
            this.txtAccountDescription.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblExRate
            // 
            resources.ApplyResources(this.lblExRate, "lblExRate");
            this.lblExRate.Name = "lblExRate";
            this.lblExRate.RequiredField = false;
            // 
            // txtExRate
            // 
            resources.ApplyResources(this.txtExRate, "txtExRate");
            this.txtExRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtExRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtExRate.Format = null;
            this.txtExRate.isAllowNegative = false;
            this.txtExRate.isAllowSpecialChar = false;
            this.txtExRate.isNumbersOnly = false;
            this.txtExRate.isNumeric = true;
            this.txtExRate.isTouchable = false;
            this.txtExRate.Name = "txtExRate";
            this.txtExRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atGroupBox1
            // 
            this.atGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox1.Controls.Add(this.chkMerchantAccount);
            resources.ApplyResources(this.atGroupBox1, "atGroupBox1");
            this.atGroupBox1.Name = "atGroupBox1";
            this.atGroupBox1.TabStop = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblAccountNumber);
            this.pnlMain.Controls.Add(this.txtAccountNumber);
            this.pnlMain.Controls.Add(this.lblCity);
            this.pnlMain.Controls.Add(this.lblMICRCode);
            this.pnlMain.Controls.Add(this.txtPostalCode);
            this.pnlMain.Controls.Add(this.txtMICR);
            this.pnlMain.Controls.Add(this.lblCountry);
            this.pnlMain.Controls.Add(this.lblSWIFTCode);
            this.pnlMain.Controls.Add(this.lblState);
            this.pnlMain.Controls.Add(this.CmbCountry);
            this.pnlMain.Controls.Add(this.txtTelephone);
            this.pnlMain.Controls.Add(this.lblBranchCode);
            this.pnlMain.Controls.Add(this.lblAddress3);
            this.pnlMain.Controls.Add(this.txtAddress1);
            this.pnlMain.Controls.Add(this.txtMobile);
            this.pnlMain.Controls.Add(this.lblEmail);
            this.pnlMain.Controls.Add(this.lblAddress2);
            this.pnlMain.Controls.Add(this.txtSWIFTCode);
            this.pnlMain.Controls.Add(this.lblAddress1);
            this.pnlMain.Controls.Add(this.lblMobile);
            this.pnlMain.Controls.Add(this.txtEmail);
            this.pnlMain.Controls.Add(this.txtAddress2);
            this.pnlMain.Controls.Add(this.txtState);
            this.pnlMain.Controls.Add(this.lblTelephone);
            this.pnlMain.Controls.Add(this.txtCity);
            this.pnlMain.Controls.Add(this.txtAddress3);
            this.pnlMain.Controls.Add(this.txtBranchCode);
            this.pnlMain.Controls.Add(this.lblPostalCode);
            this.pnlMain.Name = "pnlMain";
            // 
            // atGradientPanel1
            // 
            this.atGradientPanel1.AllowMultiSelect = false;
            resources.ApplyResources(this.atGradientPanel1, "atGradientPanel1");
            this.atGradientPanel1.Angle = 120F;
            this.atGradientPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.atGradientPanel1.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(67)))), ((int)(((byte)(108)))));
            this.atGradientPanel1.Controls.Add(this.atImageframe);
            this.atGradientPanel1.Name = "atGradientPanel1";
            this.atGradientPanel1.Selected = false;
            this.atGradientPanel1.TextAdjestmentHeight = 0;
            this.atGradientPanel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.atGradientPanel1.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(227)))), ((int)(((byte)(240)))));
            // 
            // atImageframe
            // 
            this.atImageframe.AllowDrop = true;
            this.atImageframe.BackColor = System.Drawing.Color.Transparent;
            this.atImageframe.CurrentImage = null;
            resources.ApplyResources(this.atImageframe, "atImageframe");
            this.atImageframe.ForeColor = System.Drawing.Color.Transparent;
            this.atImageframe.ImageData = null;
            this.atImageframe.Name = "atImageframe";
            // 
            // BankView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.atGradientPanel1);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.atPanel3);
            this.Name = "BankView";
            this.NewRecord = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.BankView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.BankView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.BankView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.BankView_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.BankView_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.BankView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.BankView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.BankView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.BankView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.BankView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.BankView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.BankView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.atPanel3, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.atGradientPanel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.atPanel3.ResumeLayout(false);
            this.atPanel3.PerformLayout();
            this.atGroupBox1.ResumeLayout(false);
            this.atGroupBox1.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.atGradientPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.TextBoxExt txtBankName;
        private atACCFramework.UserControls.TextBoxExt txtCode;
        private atACCFramework.UserControls.TextBoxExt txtMICR;
        private atACCFramework.UserControls.atLabel lblMICRCode;
        private atACCFramework.UserControls.TextBoxExt txtSWIFTCode;
        private atACCFramework.UserControls.atLabel lblSWIFTCode;
        private atACCFramework.UserControls.TextBoxExt txtBranchCode;
        private atACCFramework.UserControls.atLabel lblBranchCode;
        private atACCFramework.UserControls.TextBoxExt txtEmail;
        private atACCFramework.UserControls.atLabel lblEmail;
        private atACCFramework.UserControls.TextBoxExt txtMobile;
        private atACCFramework.UserControls.atLabel lblMobile;
        private atACCFramework.UserControls.TextBoxExt txtTelephone;
        private atACCFramework.UserControls.atLabel lblTelephone;
        private atACCFramework.UserControls.TextBoxExt txtPostalCode;
        private atACCFramework.UserControls.atLabel lblPostalCode;
        private atACCFramework.UserControls.atLabel lblCountry;
        private atACCFramework.UserControls.TextBoxExt txtState;
        private atACCFramework.UserControls.atLabel lblState;
        private atACCFramework.UserControls.TextBoxExt txtCity;
        private atACCFramework.UserControls.atLabel lblCity;
        private atACCFramework.UserControls.TextBoxExt txtAddress3;
        private atACCFramework.UserControls.atLabel lblAddress3;
        private atACCFramework.UserControls.TextBoxExt txtAddress2;
        private atACCFramework.UserControls.atLabel lblAddress2;
        private atACCFramework.UserControls.TextBoxExt txtAddress1;
        private atACCFramework.UserControls.atLabel lblAddress1;
        private atACCFramework.UserControls.ComboBoxExt CmbCountry;
        private atACCFramework.UserControls.atCheckBox chkMerchantAccount;
        private atACCFramework.UserControls.atRadioButton rbtInactive;
        private atACCFramework.UserControls.atRadioButton rbtActive;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.TextBoxExt txtAccount;
        private atACCFramework.UserControls.atLabel lblCurrency;
        private atACCFramework.UserControls.ComboBoxExt CmbCurrency;
        private atACCFramework.UserControls.atLabel lblAccount;
        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.atLabel lblCode;
        private atACCFramework.UserControls.atPanel atPanel3;
        private atACCFramework.UserControls.atPanel pnlMain;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.Label lblMandatory4;
        private atACCFramework.UserControls.TextBoxExt txtAccountNumber;
        private atACCFramework.UserControls.atLabel lblAccountNumber;
        private atACCFramework.UserControls.atGradientPanel atGradientPanel1;
        private atACCFramework.UserControls.atLabel lblExRate;
        private atACCFramework.UserControls.TextBoxExt txtExRate;
        private atACCFramework.UserControls.atGroupBox atGroupBox1;
        private atACCFramework.UserControls.atImageFrame atImageframe;
        private atACCFramework.UserControls.atLabel lblAccountDescription;
        private atACCFramework.UserControls.TextBoxExt txtAccountDescription;




    }
}