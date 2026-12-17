namespace atACC.ADM.Masters
{
    partial class ManufaturerView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManufaturerView));
            this.txtCode = new atACCFramework.UserControls.TextBoxExt();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.txtAddress = new atACCFramework.UserControls.TextBoxExt();
            this.txtCity = new atACCFramework.UserControls.TextBoxExt();
            this.txtState = new atACCFramework.UserControls.TextBoxExt();
            this.txtPinCode = new atACCFramework.UserControls.TextBoxExt();
            this.txtTelephone = new atACCFramework.UserControls.TextBoxExt();
            this.txtMobileNo = new atACCFramework.UserControls.TextBoxExt();
            this.txtEmail = new atACCFramework.UserControls.TextBoxExt();
            this.txtLicenseNo = new atACCFramework.UserControls.TextBoxExt();
            this.CmbCountry = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlManufacturer = new atACCFramework.UserControls.atPanel();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblLicenseNo = new atACCFramework.UserControls.atLabel();
            this.lblEmail = new atACCFramework.UserControls.atLabel();
            this.lblMobile = new atACCFramework.UserControls.atLabel();
            this.lblTelephone = new atACCFramework.UserControls.atLabel();
            this.lblPostalCode = new atACCFramework.UserControls.atLabel();
            this.lblCountry = new atACCFramework.UserControls.atLabel();
            this.lblState = new atACCFramework.UserControls.atLabel();
            this.lblCity = new atACCFramework.UserControls.atLabel();
            this.lblAddress = new atACCFramework.UserControls.atLabel();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.lblCode = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlManufacturer.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // txtCode
            // 
            resources.ApplyResources(this.txtCode, "txtCode");
            this.txtCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtCode, resources.GetString("txtCode.Error"));
            this.txtCode.Format = null;
            this.errProvider.SetIconAlignment(this.txtCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCode, ((int)(resources.GetObject("txtCode.IconPadding"))));
            this.txtCode.isAllowNegative = false;
            this.txtCode.isAllowSpecialChar = false;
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
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtName, resources.GetString("txtName.Error"));
            this.txtName.Format = null;
            this.errProvider.SetIconAlignment(this.txtName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtName, ((int)(resources.GetObject("txtName.IconPadding"))));
            this.txtName.isAllowNegative = false;
            this.txtName.isAllowSpecialChar = false;
            this.txtName.isNumeric = false;
            this.txtName.isTouchable = false;
            this.txtName.Name = "txtName";
            this.txtName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtAddress
            // 
            resources.ApplyResources(this.txtAddress, "txtAddress");
            this.txtAddress.BackColor = System.Drawing.SystemColors.Window;
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtAddress, resources.GetString("txtAddress.Error"));
            this.txtAddress.Format = null;
            this.errProvider.SetIconAlignment(this.txtAddress, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtAddress.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtAddress, ((int)(resources.GetObject("txtAddress.IconPadding"))));
            this.txtAddress.isAllowNegative = false;
            this.txtAddress.isAllowSpecialChar = false;
            this.txtAddress.isNumeric = false;
            this.txtAddress.isTouchable = false;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Value = new decimal(new int[] {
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
            this.errProvider.SetError(this.txtCity, resources.GetString("txtCity.Error"));
            this.txtCity.Format = null;
            this.errProvider.SetIconAlignment(this.txtCity, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCity.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCity, ((int)(resources.GetObject("txtCity.IconPadding"))));
            this.txtCity.isAllowNegative = false;
            this.txtCity.isAllowSpecialChar = false;
            this.txtCity.isNumeric = false;
            this.txtCity.isTouchable = false;
            this.txtCity.Name = "txtCity";
            this.txtCity.Value = new decimal(new int[] {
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
            this.errProvider.SetError(this.txtState, resources.GetString("txtState.Error"));
            this.txtState.Format = null;
            this.errProvider.SetIconAlignment(this.txtState, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtState.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtState, ((int)(resources.GetObject("txtState.IconPadding"))));
            this.txtState.isAllowNegative = false;
            this.txtState.isAllowSpecialChar = false;
            this.txtState.isNumeric = false;
            this.txtState.isTouchable = false;
            this.txtState.Name = "txtState";
            this.txtState.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtPinCode
            // 
            resources.ApplyResources(this.txtPinCode, "txtPinCode");
            this.txtPinCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtPinCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtPinCode, resources.GetString("txtPinCode.Error"));
            this.txtPinCode.Format = null;
            this.errProvider.SetIconAlignment(this.txtPinCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtPinCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtPinCode, ((int)(resources.GetObject("txtPinCode.IconPadding"))));
            this.txtPinCode.isAllowNegative = false;
            this.txtPinCode.isAllowSpecialChar = true;
            this.txtPinCode.isNumeric = true;
            this.txtPinCode.isTouchable = false;
            this.txtPinCode.Name = "txtPinCode";
            this.txtPinCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtTelephone
            // 
            resources.ApplyResources(this.txtTelephone, "txtTelephone");
            this.txtTelephone.BackColor = System.Drawing.SystemColors.Window;
            this.txtTelephone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtTelephone, resources.GetString("txtTelephone.Error"));
            this.txtTelephone.Format = null;
            this.errProvider.SetIconAlignment(this.txtTelephone, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtTelephone.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtTelephone, ((int)(resources.GetObject("txtTelephone.IconPadding"))));
            this.txtTelephone.isAllowNegative = false;
            this.txtTelephone.isAllowSpecialChar = true;
            this.txtTelephone.isNumeric = true;
            this.txtTelephone.isTouchable = false;
            this.txtTelephone.Name = "txtTelephone";
            this.txtTelephone.Value = new decimal(new int[] {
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
            this.errProvider.SetError(this.txtMobileNo, resources.GetString("txtMobileNo.Error"));
            this.txtMobileNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtMobileNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtMobileNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtMobileNo, ((int)(resources.GetObject("txtMobileNo.IconPadding"))));
            this.txtMobileNo.isAllowNegative = false;
            this.txtMobileNo.isAllowSpecialChar = true;
            this.txtMobileNo.isNumeric = true;
            this.txtMobileNo.isTouchable = false;
            this.txtMobileNo.Name = "txtMobileNo";
            this.txtMobileNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtEmail
            // 
            resources.ApplyResources(this.txtEmail, "txtEmail");
            this.txtEmail.BackColor = System.Drawing.SystemColors.Window;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtEmail, resources.GetString("txtEmail.Error"));
            this.txtEmail.Format = null;
            this.errProvider.SetIconAlignment(this.txtEmail, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtEmail.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtEmail, ((int)(resources.GetObject("txtEmail.IconPadding"))));
            this.txtEmail.isAllowNegative = false;
            this.txtEmail.isAllowSpecialChar = false;
            this.txtEmail.isNumeric = false;
            this.txtEmail.isTouchable = false;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtLicenseNo
            // 
            resources.ApplyResources(this.txtLicenseNo, "txtLicenseNo");
            this.txtLicenseNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtLicenseNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtLicenseNo, resources.GetString("txtLicenseNo.Error"));
            this.txtLicenseNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtLicenseNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtLicenseNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtLicenseNo, ((int)(resources.GetObject("txtLicenseNo.IconPadding"))));
            this.txtLicenseNo.isAllowNegative = false;
            this.txtLicenseNo.isAllowSpecialChar = false;
            this.txtLicenseNo.isNumeric = false;
            this.txtLicenseNo.isTouchable = false;
            this.txtLicenseNo.Name = "txtLicenseNo";
            this.txtLicenseNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtLicenseNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtLicenseNo_KeyDown);
            // 
            // CmbCountry
            // 
            resources.ApplyResources(this.CmbCountry, "CmbCountry");
            this.CmbCountry.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbCountry.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbCountry.DropDownHeight = 300;
            this.CmbCountry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.CmbCountry, resources.GetString("CmbCountry.Error"));
            this.CmbCountry.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.CmbCountry, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("CmbCountry.IconAlignment"))));
            this.errProvider.SetIconPadding(this.CmbCountry, ((int)(resources.GetObject("CmbCountry.IconPadding"))));
            this.CmbCountry.Name = "CmbCountry";
            // 
            // pnlManufacturer
            // 
            resources.ApplyResources(this.pnlManufacturer, "pnlManufacturer");
            this.pnlManufacturer.BackColor = System.Drawing.SystemColors.Window;
            this.pnlManufacturer.Controls.Add(this.txtPinCode);
            this.pnlManufacturer.Controls.Add(this.CmbCountry);
            this.pnlManufacturer.Controls.Add(this.txtCode);
            this.pnlManufacturer.Controls.Add(this.txtName);
            this.pnlManufacturer.Controls.Add(this.txtLicenseNo);
            this.pnlManufacturer.Controls.Add(this.txtAddress);
            this.pnlManufacturer.Controls.Add(this.txtEmail);
            this.pnlManufacturer.Controls.Add(this.txtCity);
            this.pnlManufacturer.Controls.Add(this.txtMobileNo);
            this.pnlManufacturer.Controls.Add(this.txtState);
            this.pnlManufacturer.Controls.Add(this.txtTelephone);
            this.pnlManufacturer.Controls.Add(this.lblMandatory1);
            this.pnlManufacturer.Controls.Add(this.lblMandatory2);
            this.pnlManufacturer.Controls.Add(this.lblLicenseNo);
            this.pnlManufacturer.Controls.Add(this.lblEmail);
            this.pnlManufacturer.Controls.Add(this.lblMobile);
            this.pnlManufacturer.Controls.Add(this.lblTelephone);
            this.pnlManufacturer.Controls.Add(this.lblPostalCode);
            this.pnlManufacturer.Controls.Add(this.lblCountry);
            this.pnlManufacturer.Controls.Add(this.lblState);
            this.pnlManufacturer.Controls.Add(this.lblCity);
            this.pnlManufacturer.Controls.Add(this.lblAddress);
            this.pnlManufacturer.Controls.Add(this.lblName);
            this.pnlManufacturer.Controls.Add(this.lblCode);
            this.errProvider.SetError(this.pnlManufacturer, resources.GetString("pnlManufacturer.Error"));
            this.errProvider.SetIconAlignment(this.pnlManufacturer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlManufacturer.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlManufacturer, ((int)(resources.GetObject("pnlManufacturer.IconPadding"))));
            this.pnlManufacturer.Name = "pnlManufacturer";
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
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.errProvider.SetError(this.lblMandatory2, resources.GetString("lblMandatory2.Error"));
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory2, ((int)(resources.GetObject("lblMandatory2.IconPadding"))));
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // lblLicenseNo
            // 
            resources.ApplyResources(this.lblLicenseNo, "lblLicenseNo");
            this.errProvider.SetError(this.lblLicenseNo, resources.GetString("lblLicenseNo.Error"));
            this.errProvider.SetIconAlignment(this.lblLicenseNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLicenseNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblLicenseNo, ((int)(resources.GetObject("lblLicenseNo.IconPadding"))));
            this.lblLicenseNo.Name = "lblLicenseNo";
            this.lblLicenseNo.RequiredField = false;
            // 
            // lblEmail
            // 
            resources.ApplyResources(this.lblEmail, "lblEmail");
            this.errProvider.SetError(this.lblEmail, resources.GetString("lblEmail.Error"));
            this.errProvider.SetIconAlignment(this.lblEmail, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmail.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmail, ((int)(resources.GetObject("lblEmail.IconPadding"))));
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.RequiredField = false;
            // 
            // lblMobile
            // 
            resources.ApplyResources(this.lblMobile, "lblMobile");
            this.errProvider.SetError(this.lblMobile, resources.GetString("lblMobile.Error"));
            this.errProvider.SetIconAlignment(this.lblMobile, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMobile.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMobile, ((int)(resources.GetObject("lblMobile.IconPadding"))));
            this.lblMobile.Name = "lblMobile";
            this.lblMobile.RequiredField = false;
            // 
            // lblTelephone
            // 
            resources.ApplyResources(this.lblTelephone, "lblTelephone");
            this.errProvider.SetError(this.lblTelephone, resources.GetString("lblTelephone.Error"));
            this.errProvider.SetIconAlignment(this.lblTelephone, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTelephone.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTelephone, ((int)(resources.GetObject("lblTelephone.IconPadding"))));
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.RequiredField = false;
            // 
            // lblPostalCode
            // 
            resources.ApplyResources(this.lblPostalCode, "lblPostalCode");
            this.errProvider.SetError(this.lblPostalCode, resources.GetString("lblPostalCode.Error"));
            this.errProvider.SetIconAlignment(this.lblPostalCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPostalCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblPostalCode, ((int)(resources.GetObject("lblPostalCode.IconPadding"))));
            this.lblPostalCode.Name = "lblPostalCode";
            this.lblPostalCode.RequiredField = false;
            // 
            // lblCountry
            // 
            resources.ApplyResources(this.lblCountry, "lblCountry");
            this.errProvider.SetError(this.lblCountry, resources.GetString("lblCountry.Error"));
            this.errProvider.SetIconAlignment(this.lblCountry, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCountry.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCountry, ((int)(resources.GetObject("lblCountry.IconPadding"))));
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.RequiredField = false;
            // 
            // lblState
            // 
            resources.ApplyResources(this.lblState, "lblState");
            this.errProvider.SetError(this.lblState, resources.GetString("lblState.Error"));
            this.errProvider.SetIconAlignment(this.lblState, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblState.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblState, ((int)(resources.GetObject("lblState.IconPadding"))));
            this.lblState.Name = "lblState";
            this.lblState.RequiredField = false;
            // 
            // lblCity
            // 
            resources.ApplyResources(this.lblCity, "lblCity");
            this.errProvider.SetError(this.lblCity, resources.GetString("lblCity.Error"));
            this.errProvider.SetIconAlignment(this.lblCity, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCity.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCity, ((int)(resources.GetObject("lblCity.IconPadding"))));
            this.lblCity.Name = "lblCity";
            this.lblCity.RequiredField = false;
            // 
            // lblAddress
            // 
            resources.ApplyResources(this.lblAddress, "lblAddress");
            this.errProvider.SetError(this.lblAddress, resources.GetString("lblAddress.Error"));
            this.errProvider.SetIconAlignment(this.lblAddress, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAddress.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAddress, ((int)(resources.GetObject("lblAddress.IconPadding"))));
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.RequiredField = false;
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.errProvider.SetError(this.lblName, resources.GetString("lblName.Error"));
            this.errProvider.SetIconAlignment(this.lblName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblName, ((int)(resources.GetObject("lblName.IconPadding"))));
            this.lblName.Name = "lblName";
            this.lblName.RequiredField = false;
            // 
            // lblCode
            // 
            resources.ApplyResources(this.lblCode, "lblCode");
            this.errProvider.SetError(this.lblCode, resources.GetString("lblCode.Error"));
            this.errProvider.SetIconAlignment(this.lblCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCode, ((int)(resources.GetObject("lblCode.IconPadding"))));
            this.lblCode.Name = "lblCode";
            this.lblCode.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.AllowMultiSelect = false;
            this.pnlOptionalBar.Angle = 120F;
            this.pnlOptionalBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.pnlOptionalBar.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(67)))), ((int)(((byte)(108)))));
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            this.pnlOptionalBar.Selected = false;
            this.pnlOptionalBar.TextAdjestmentHeight = 0;
            this.pnlOptionalBar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlOptionalBar.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(227)))), ((int)(((byte)(240)))));
            // 
            // ManufaturerView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlManufacturer);
            this.Name = "ManufaturerView";
            this.NewRecord = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.ManufaturerView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.ManufaturerView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.ManufaturerView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.ManufaturerView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.ManufaturerView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.ManufaturerView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.ManufaturerView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.ManufaturerView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.ManufaturerView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.ManufaturerView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.ManufaturerView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlManufacturer, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlManufacturer.ResumeLayout(false);
            this.pnlManufacturer.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.TextBoxExt txtCode;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.TextBoxExt txtAddress;
        private atACCFramework.UserControls.TextBoxExt txtCity;
        private atACCFramework.UserControls.TextBoxExt txtState;
        private atACCFramework.UserControls.TextBoxExt txtPinCode;
        private atACCFramework.UserControls.TextBoxExt txtTelephone;
        private atACCFramework.UserControls.TextBoxExt txtMobileNo;
        private atACCFramework.UserControls.TextBoxExt txtEmail;
        private atACCFramework.UserControls.TextBoxExt txtLicenseNo;
        private atACCFramework.UserControls.ComboBoxExt CmbCountry;
        private atACCFramework.UserControls.atPanel pnlManufacturer;
        private atACCFramework.UserControls.atLabel lblLicenseNo;
        private atACCFramework.UserControls.atLabel lblEmail;
        private atACCFramework.UserControls.atLabel lblMobile;
        private atACCFramework.UserControls.atLabel lblTelephone;
        private atACCFramework.UserControls.atLabel lblPostalCode;
        private atACCFramework.UserControls.atLabel lblCountry;
        private atACCFramework.UserControls.atLabel lblState;
        private atACCFramework.UserControls.atLabel lblCity;
        private atACCFramework.UserControls.atLabel lblAddress;
        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.atLabel lblCode;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
    }
}