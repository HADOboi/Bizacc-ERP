namespace atACC.ADM.Masters
{
    partial class AgentView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AgentView));
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            this.atImageframe = new atACCFramework.UserControls.atImageFrame();
            this.pnlBackground = new atACCFramework.UserControls.atPanel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblAccountDescription = new atACCFramework.UserControls.atLabel();
            this.txtAccountDescription = new atACCFramework.UserControls.TextBoxExt();
            this.lblCommissionPercentage = new atACCFramework.UserControls.atLabel();
            this.txtCommissionPercentage = new atACCFramework.UserControls.TextBoxExt();
            this.rbtInactive = new atACCFramework.UserControls.atRadioButton();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.rbtActive = new atACCFramework.UserControls.atRadioButton();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblExRate = new atACCFramework.UserControls.atLabel();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.txtAccount = new atACCFramework.UserControls.TextBoxExt();
            this.txtCode = new atACCFramework.UserControls.TextBoxExt();
            this.txtExRate = new atACCFramework.UserControls.TextBoxExt();
            this.lblCode = new atACCFramework.UserControls.atLabel();
            this.cmbCurrency = new atACCFramework.UserControls.ComboBoxExt();
            this.lblAccount = new atACCFramework.UserControls.atLabel();
            this.lblCurrency = new atACCFramework.UserControls.atLabel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory5 = new System.Windows.Forms.Label();
            this.tabAgentView = new atACCFramework.UserControls.atTabControl();
            this.tabContactDetails = new System.Windows.Forms.TabPage();
            this.lblAgentGroup = new atACCFramework.UserControls.atLabel();
            this.lblCountry = new atACCFramework.UserControls.atLabel();
            this.CmbCountry = new atACCFramework.UserControls.ComboBoxExt();
            this.txtMobile = new atACCFramework.UserControls.TextBoxExt();
            this.txtState = new atACCFramework.UserControls.TextBoxExt();
            this.lblState = new atACCFramework.UserControls.atLabel();
            this.lblContactPerson = new atACCFramework.UserControls.atLabel();
            this.txtAdd3 = new atACCFramework.UserControls.TextBoxExt();
            this.lblAddress2 = new atACCFramework.UserControls.atLabel();
            this.lblTelephone = new atACCFramework.UserControls.atLabel();
            this.lblCity = new atACCFramework.UserControls.atLabel();
            this.lblPostalCode = new atACCFramework.UserControls.atLabel();
            this.lblAddress1 = new atACCFramework.UserControls.atLabel();
            this.txtTelephone = new atACCFramework.UserControls.TextBoxExt();
            this.txtCity = new atACCFramework.UserControls.TextBoxExt();
            this.txtPcode = new atACCFramework.UserControls.TextBoxExt();
            this.lblMobileNumber = new atACCFramework.UserControls.atLabel();
            this.txtAdd2 = new atACCFramework.UserControls.TextBoxExt();
            this.lblEmail = new atACCFramework.UserControls.atLabel();
            this.txtContPerson = new atACCFramework.UserControls.TextBoxExt();
            this.txtEmail = new atACCFramework.UserControls.TextBoxExt();
            this.lblAddress3 = new atACCFramework.UserControls.atLabel();
            this.txtAdd1 = new atACCFramework.UserControls.TextBoxExt();
            this.CmbAgentGroup = new atACCFramework.UserControls.ComboBoxExt();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlBackground.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.tabAgentView.SuspendLayout();
            this.tabContactDetails.SuspendLayout();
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
            // pnlOptionalBar
            // 
            this.pnlOptionalBar.AllowMultiSelect = false;
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.Angle = 120F;
            this.pnlOptionalBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.pnlOptionalBar.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(67)))), ((int)(((byte)(108)))));
            this.pnlOptionalBar.Controls.Add(this.atImageframe);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            this.pnlOptionalBar.Selected = false;
            this.pnlOptionalBar.TextAdjestmentHeight = 0;
            this.pnlOptionalBar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlOptionalBar.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(227)))), ((int)(((byte)(240)))));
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
            // pnlBackground
            // 
            resources.ApplyResources(this.pnlBackground, "pnlBackground");
            this.pnlBackground.BackColor = System.Drawing.SystemColors.Window;
            this.pnlBackground.Controls.Add(this.pnlMain);
            this.pnlBackground.Controls.Add(this.tabAgentView);
            this.pnlBackground.Name = "pnlBackground";
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblAccountDescription);
            this.pnlMain.Controls.Add(this.txtAccountDescription);
            this.pnlMain.Controls.Add(this.lblCommissionPercentage);
            this.pnlMain.Controls.Add(this.txtCommissionPercentage);
            this.pnlMain.Controls.Add(this.rbtInactive);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.lblMandatory4);
            this.pnlMain.Controls.Add(this.rbtActive);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.pnlMain.Controls.Add(this.lblMandatory2);
            this.pnlMain.Controls.Add(this.lblExRate);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblName);
            this.pnlMain.Controls.Add(this.txtAccount);
            this.pnlMain.Controls.Add(this.txtCode);
            this.pnlMain.Controls.Add(this.txtExRate);
            this.pnlMain.Controls.Add(this.lblCode);
            this.pnlMain.Controls.Add(this.cmbCurrency);
            this.pnlMain.Controls.Add(this.lblAccount);
            this.pnlMain.Controls.Add(this.lblCurrency);
            this.pnlMain.Controls.Add(this.txtName);
            this.pnlMain.Controls.Add(this.lblMandatory5);
            this.pnlMain.Name = "pnlMain";
            // 
            // lblAccountDescription
            // 
            resources.ApplyResources(this.lblAccountDescription, "lblAccountDescription");
            this.lblAccountDescription.Name = "lblAccountDescription";
            this.lblAccountDescription.RequiredField = false;
            // 
            // txtAccountDescription
            // 
            resources.ApplyResources(this.txtAccountDescription, "txtAccountDescription");
            this.txtAccountDescription.BackColor = System.Drawing.SystemColors.Window;
            this.txtAccountDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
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
            // lblCommissionPercentage
            // 
            resources.ApplyResources(this.lblCommissionPercentage, "lblCommissionPercentage");
            this.lblCommissionPercentage.Name = "lblCommissionPercentage";
            this.lblCommissionPercentage.RequiredField = false;
            // 
            // txtCommissionPercentage
            // 
            resources.ApplyResources(this.txtCommissionPercentage, "txtCommissionPercentage");
            this.txtCommissionPercentage.BackColor = System.Drawing.SystemColors.Window;
            this.txtCommissionPercentage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCommissionPercentage.Format = null;
            this.txtCommissionPercentage.isAllowNegative = false;
            this.txtCommissionPercentage.isAllowSpecialChar = false;
            this.txtCommissionPercentage.isNumbersOnly = false;
            this.txtCommissionPercentage.isNumeric = true;
            this.txtCommissionPercentage.isTouchable = false;
            this.txtCommissionPercentage.Name = "txtCommissionPercentage";
            this.txtCommissionPercentage.Value = new decimal(new int[] {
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
            this.rbtInactive.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rbtInactive_KeyDown);
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // lblMandatory4
            // 
            resources.ApplyResources(this.lblMandatory4, "lblMandatory4");
            this.lblMandatory4.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory4.Name = "lblMandatory4";
            // 
            // rbtActive
            // 
            resources.ApplyResources(this.rbtActive, "rbtActive");
            this.rbtActive.Checked = true;
            this.rbtActive.Name = "rbtActive";
            this.rbtActive.TabStop = true;
            this.rbtActive.UseVisualStyleBackColor = true;
            this.rbtActive.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rbtActive_KeyDown);
            // 
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory3.Name = "lblMandatory3";
            // 
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // lblExRate
            // 
            resources.ApplyResources(this.lblExRate, "lblExRate");
            this.lblExRate.Name = "lblExRate";
            this.lblExRate.RequiredField = false;
            // 
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.lblName.Name = "lblName";
            this.lblName.RequiredField = false;
            // 
            // txtAccount
            // 
            resources.ApplyResources(this.txtAccount, "txtAccount");
            this.txtAccount.BackColor = System.Drawing.SystemColors.Window;
            this.txtAccount.BorderStyle = System.Windows.Forms.BorderStyle.None;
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
            // txtCode
            // 
            resources.ApplyResources(this.txtCode, "txtCode");
            this.txtCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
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
            // lblCode
            // 
            resources.ApplyResources(this.lblCode, "lblCode");
            this.lblCode.Name = "lblCode";
            this.lblCode.RequiredField = false;
            // 
            // cmbCurrency
            // 
            resources.ApplyResources(this.cmbCurrency, "cmbCurrency");
            this.cmbCurrency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCurrency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCurrency.DropDownHeight = 300;
            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCurrency.FormattingEnabled = true;
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.SelectedIndexChanged += new System.EventHandler(this.cmbCurrency_SelectedIndexChanged);
            this.cmbCurrency.SelectedValueChanged += new System.EventHandler(this.cmbCurrency_SelectedValueChanged);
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
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Format = null;
            this.txtName.isAllowNegative = false;
            this.txtName.isAllowSpecialChar = false;
            this.txtName.isNumbersOnly = false;
            this.txtName.isNumeric = false;
            this.txtName.isTouchable = false;
            this.txtName.Name = "txtName";
            this.txtName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // lblMandatory5
            // 
            resources.ApplyResources(this.lblMandatory5, "lblMandatory5");
            this.lblMandatory5.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory5.Name = "lblMandatory5";
            // 
            // tabAgentView
            // 
            resources.ApplyResources(this.tabAgentView, "tabAgentView");
            this.tabAgentView.Controls.Add(this.tabContactDetails);
            this.tabAgentView.Name = "tabAgentView";
            this.tabAgentView.SelectedIndex = 0;
            // 
            // tabContactDetails
            // 
            this.tabContactDetails.BackColor = System.Drawing.SystemColors.Window;
            this.tabContactDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabContactDetails.Controls.Add(this.lblAgentGroup);
            this.tabContactDetails.Controls.Add(this.lblCountry);
            this.tabContactDetails.Controls.Add(this.CmbCountry);
            this.tabContactDetails.Controls.Add(this.txtMobile);
            this.tabContactDetails.Controls.Add(this.txtState);
            this.tabContactDetails.Controls.Add(this.lblState);
            this.tabContactDetails.Controls.Add(this.lblContactPerson);
            this.tabContactDetails.Controls.Add(this.txtAdd3);
            this.tabContactDetails.Controls.Add(this.lblAddress2);
            this.tabContactDetails.Controls.Add(this.lblTelephone);
            this.tabContactDetails.Controls.Add(this.lblCity);
            this.tabContactDetails.Controls.Add(this.lblPostalCode);
            this.tabContactDetails.Controls.Add(this.lblAddress1);
            this.tabContactDetails.Controls.Add(this.txtTelephone);
            this.tabContactDetails.Controls.Add(this.txtCity);
            this.tabContactDetails.Controls.Add(this.txtPcode);
            this.tabContactDetails.Controls.Add(this.lblMobileNumber);
            this.tabContactDetails.Controls.Add(this.txtAdd2);
            this.tabContactDetails.Controls.Add(this.lblEmail);
            this.tabContactDetails.Controls.Add(this.txtContPerson);
            this.tabContactDetails.Controls.Add(this.txtEmail);
            this.tabContactDetails.Controls.Add(this.lblAddress3);
            this.tabContactDetails.Controls.Add(this.txtAdd1);
            this.tabContactDetails.Controls.Add(this.CmbAgentGroup);
            resources.ApplyResources(this.tabContactDetails, "tabContactDetails");
            this.tabContactDetails.Name = "tabContactDetails";
            // 
            // lblAgentGroup
            // 
            resources.ApplyResources(this.lblAgentGroup, "lblAgentGroup");
            this.lblAgentGroup.Name = "lblAgentGroup";
            this.lblAgentGroup.RequiredField = false;
            // 
            // lblCountry
            // 
            resources.ApplyResources(this.lblCountry, "lblCountry");
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.RequiredField = false;
            // 
            // CmbCountry
            // 
            resources.ApplyResources(this.CmbCountry, "CmbCountry");
            this.CmbCountry.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbCountry.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbCountry.DropDownHeight = 300;
            this.CmbCountry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbCountry.FormattingEnabled = true;
            this.CmbCountry.Name = "CmbCountry";
            // 
            // txtMobile
            // 
            resources.ApplyResources(this.txtMobile, "txtMobile");
            this.txtMobile.BackColor = System.Drawing.SystemColors.Window;
            this.txtMobile.BorderStyle = System.Windows.Forms.BorderStyle.None;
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
            // txtState
            // 
            resources.ApplyResources(this.txtState, "txtState");
            this.txtState.BackColor = System.Drawing.SystemColors.Window;
            this.txtState.BorderStyle = System.Windows.Forms.BorderStyle.None;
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
            // lblContactPerson
            // 
            resources.ApplyResources(this.lblContactPerson, "lblContactPerson");
            this.lblContactPerson.Name = "lblContactPerson";
            this.lblContactPerson.RequiredField = false;
            // 
            // txtAdd3
            // 
            resources.ApplyResources(this.txtAdd3, "txtAdd3");
            this.txtAdd3.BackColor = System.Drawing.SystemColors.Window;
            this.txtAdd3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAdd3.Format = null;
            this.txtAdd3.isAllowNegative = false;
            this.txtAdd3.isAllowSpecialChar = false;
            this.txtAdd3.isNumbersOnly = false;
            this.txtAdd3.isNumeric = false;
            this.txtAdd3.isTouchable = false;
            this.txtAdd3.Name = "txtAdd3";
            this.txtAdd3.Value = new decimal(new int[] {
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
            // lblTelephone
            // 
            resources.ApplyResources(this.lblTelephone, "lblTelephone");
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.RequiredField = false;
            // 
            // lblCity
            // 
            resources.ApplyResources(this.lblCity, "lblCity");
            this.lblCity.Name = "lblCity";
            this.lblCity.RequiredField = false;
            // 
            // lblPostalCode
            // 
            resources.ApplyResources(this.lblPostalCode, "lblPostalCode");
            this.lblPostalCode.Name = "lblPostalCode";
            this.lblPostalCode.RequiredField = false;
            // 
            // lblAddress1
            // 
            resources.ApplyResources(this.lblAddress1, "lblAddress1");
            this.lblAddress1.Name = "lblAddress1";
            this.lblAddress1.RequiredField = false;
            // 
            // txtTelephone
            // 
            resources.ApplyResources(this.txtTelephone, "txtTelephone");
            this.txtTelephone.BackColor = System.Drawing.SystemColors.Window;
            this.txtTelephone.BorderStyle = System.Windows.Forms.BorderStyle.None;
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
            // txtCity
            // 
            resources.ApplyResources(this.txtCity, "txtCity");
            this.txtCity.BackColor = System.Drawing.SystemColors.Window;
            this.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.None;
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
            // txtPcode
            // 
            resources.ApplyResources(this.txtPcode, "txtPcode");
            this.txtPcode.BackColor = System.Drawing.SystemColors.Window;
            this.txtPcode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPcode.Format = null;
            this.txtPcode.isAllowNegative = false;
            this.txtPcode.isAllowSpecialChar = true;
            this.txtPcode.isNumbersOnly = false;
            this.txtPcode.isNumeric = true;
            this.txtPcode.isTouchable = false;
            this.txtPcode.Name = "txtPcode";
            this.txtPcode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMobileNumber
            // 
            resources.ApplyResources(this.lblMobileNumber, "lblMobileNumber");
            this.lblMobileNumber.Name = "lblMobileNumber";
            this.lblMobileNumber.RequiredField = false;
            // 
            // txtAdd2
            // 
            resources.ApplyResources(this.txtAdd2, "txtAdd2");
            this.txtAdd2.BackColor = System.Drawing.SystemColors.Window;
            this.txtAdd2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAdd2.Format = null;
            this.txtAdd2.isAllowNegative = false;
            this.txtAdd2.isAllowSpecialChar = false;
            this.txtAdd2.isNumbersOnly = false;
            this.txtAdd2.isNumeric = false;
            this.txtAdd2.isTouchable = false;
            this.txtAdd2.Name = "txtAdd2";
            this.txtAdd2.Value = new decimal(new int[] {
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
            // txtContPerson
            // 
            resources.ApplyResources(this.txtContPerson, "txtContPerson");
            this.txtContPerson.BackColor = System.Drawing.SystemColors.Window;
            this.txtContPerson.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtContPerson.Format = null;
            this.txtContPerson.isAllowNegative = false;
            this.txtContPerson.isAllowSpecialChar = false;
            this.txtContPerson.isNumbersOnly = false;
            this.txtContPerson.isNumeric = false;
            this.txtContPerson.isTouchable = false;
            this.txtContPerson.Name = "txtContPerson";
            this.txtContPerson.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtContPerson.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtContPerson_KeyDown);
            // 
            // txtEmail
            // 
            resources.ApplyResources(this.txtEmail, "txtEmail");
            this.txtEmail.BackColor = System.Drawing.SystemColors.Window;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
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
            // lblAddress3
            // 
            resources.ApplyResources(this.lblAddress3, "lblAddress3");
            this.lblAddress3.Name = "lblAddress3";
            this.lblAddress3.RequiredField = false;
            // 
            // txtAdd1
            // 
            resources.ApplyResources(this.txtAdd1, "txtAdd1");
            this.txtAdd1.BackColor = System.Drawing.SystemColors.Window;
            this.txtAdd1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAdd1.Format = null;
            this.txtAdd1.isAllowNegative = false;
            this.txtAdd1.isAllowSpecialChar = false;
            this.txtAdd1.isNumbersOnly = false;
            this.txtAdd1.isNumeric = false;
            this.txtAdd1.isTouchable = false;
            this.txtAdd1.Name = "txtAdd1";
            this.txtAdd1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // CmbAgentGroup
            // 
            resources.ApplyResources(this.CmbAgentGroup, "CmbAgentGroup");
            this.CmbAgentGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbAgentGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbAgentGroup.DropDownHeight = 300;
            this.CmbAgentGroup.FormattingEnabled = true;
            this.CmbAgentGroup.Name = "CmbAgentGroup";
            this.CmbAgentGroup.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CmbAgentGroup_KeyDown);
            // 
            // AgentView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlBackground);
            this.Name = "AgentView";
            this.NewRecord = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.AgentView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.AgentView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.AgentView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.AgentView_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.AgentView_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.AgentView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.AgentView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.AgentView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.AgentView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.AgentView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.AgentView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.AgentView_atBeforeSearch);
            this.Controls.SetChildIndex(this.pnlBackground, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlBackground.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.tabAgentView.ResumeLayout(false);
            this.tabContactDetails.ResumeLayout(false);
            this.tabContactDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.atLabel lblCode;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.TextBoxExt txtCode;
        private atACCFramework.UserControls.atLabel lblAccount;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.atRadioButton rbtInactive;
        private atACCFramework.UserControls.atRadioButton rbtActive;
        private atACCFramework.UserControls.atTabControl tabAgentView;
        private System.Windows.Forms.TabPage tabContactDetails;
        private atACCFramework.UserControls.TextBoxExt txtExRate;
        private atACCFramework.UserControls.atLabel lblExRate;
        private atACCFramework.UserControls.ComboBoxExt cmbCurrency;
        private atACCFramework.UserControls.atLabel lblCurrency;
        private atACCFramework.UserControls.TextBoxExt txtAccount;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblCountry;
        private atACCFramework.UserControls.TextBoxExt txtMobile;
        private atACCFramework.UserControls.atLabel lblState;
        private atACCFramework.UserControls.TextBoxExt txtAdd3;
        private atACCFramework.UserControls.atLabel lblTelephone;
        private atACCFramework.UserControls.atLabel lblPostalCode;
        private atACCFramework.UserControls.TextBoxExt txtTelephone;
        private atACCFramework.UserControls.TextBoxExt txtPcode;
        private atACCFramework.UserControls.TextBoxExt txtAdd2;
        private atACCFramework.UserControls.TextBoxExt txtContPerson;
        private atACCFramework.UserControls.atLabel lblAddress3;
        private atACCFramework.UserControls.TextBoxExt txtAdd1;
        private atACCFramework.UserControls.TextBoxExt txtEmail;
        private atACCFramework.UserControls.atLabel lblEmail;
        private atACCFramework.UserControls.atLabel lblMobileNumber;
        private atACCFramework.UserControls.TextBoxExt txtCity;
        private atACCFramework.UserControls.atLabel lblAddress1;
        private atACCFramework.UserControls.atLabel lblCity;
        private atACCFramework.UserControls.atLabel lblAddress2;
        private atACCFramework.UserControls.atLabel lblContactPerson;
        private atACCFramework.UserControls.TextBoxExt txtState;
        private atACCFramework.UserControls.ComboBoxExt CmbCountry;
        private atACCFramework.UserControls.atLabel lblAgentGroup;
        private atACCFramework.UserControls.ComboBoxExt CmbAgentGroup;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.Label lblMandatory4;
        private atACCFramework.UserControls.atImageFrame atImageframe;
        private atACCFramework.UserControls.atPanel pnlBackground;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
        private atACCFramework.UserControls.atLabel lblCommissionPercentage;
        private atACCFramework.UserControls.TextBoxExt txtCommissionPercentage;
        private System.Windows.Forms.Label lblMandatory5;
        private atACCFramework.UserControls.atLabel lblAccountDescription;
        private atACCFramework.UserControls.TextBoxExt txtAccountDescription;
    }
}