namespace atACC.UI
{
    partial class OneTimeRegistrationWizard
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
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnFinish = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pnlWelcome = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlOnline = new System.Windows.Forms.Panel();
            this.pnlCustomerDetails = new atACCFramework.UserControls.atGroupBox();
            this.txtCustomerName = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.cmbEditions = new atACCFramework.UserControls.ComboBoxExt();
            this.txtBusinessType = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel8 = new atACCFramework.UserControls.atLabel();
            this.txtProductID = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            this.txtAddress = new atACCFramework.UserControls.TextBoxExt();
            this.lblCode = new atACCFramework.UserControls.atLabel();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.txtCDKey = new atACCFramework.UserControls.TextBoxExt();
            this.txtCity = new atACCFramework.UserControls.TextBoxExt();
            this.txtMobile = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.lblTelephone = new atACCFramework.UserControls.atLabel();
            this.txtState = new atACCFramework.UserControls.TextBoxExt();
            this.txtTelephone = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.txtEmail = new atACCFramework.UserControls.TextBoxExt();
            this.CmbCountry = new atACCFramework.UserControls.ComboBoxExt();
            this.lblEmail = new atACCFramework.UserControls.atLabel();
            this.lblCountry = new atACCFramework.UserControls.atLabel();
            this.lblMobileNumber = new atACCFramework.UserControls.atLabel();
            this.pnlActivate = new System.Windows.Forms.Panel();
            this.txtProductIDActivate = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel9 = new atACCFramework.UserControls.atLabel();
            this.txtRegistrationNo = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel7 = new atACCFramework.UserControls.atLabel();
            this.pnlFinish = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.radOnline = new System.Windows.Forms.RadioButton();
            this.radOffline = new System.Windows.Forms.RadioButton();
            this.cmbEditionActivate = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel10 = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlWelcome.SuspendLayout();
            this.pnlOnline.SuspendLayout();
            this.pnlCustomerDetails.SuspendLayout();
            this.pnlActivate.SuspendLayout();
            this.pnlFinish.SuspendLayout();
            this.SuspendLayout();
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnCancel);
            this.panel1.Controls.Add(this.btnFinish);
            this.panel1.Controls.Add(this.btnNext);
            this.panel1.Controls.Add(this.btnBack);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(143, 301);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(496, 36);
            this.panel1.TabIndex = 0;
            // 
            // btnBack
            // 
            this.btnBack.Enabled = false;
            this.btnBack.Location = new System.Drawing.Point(186, 4);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(87, 27);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "&Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnNext
            // 
            this.btnNext.Location = new System.Drawing.Point(273, 4);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(87, 27);
            this.btnNext.TabIndex = 1;
            this.btnNext.Text = "&Next";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnFinish
            // 
            this.btnFinish.Location = new System.Drawing.Point(384, 4);
            this.btnFinish.Name = "btnFinish";
            this.btnFinish.Size = new System.Drawing.Size(87, 27);
            this.btnFinish.TabIndex = 2;
            this.btnFinish.Text = "&Finish";
            this.btnFinish.UseVisualStyleBackColor = true;
            this.btnFinish.Visible = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(67, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(87, 27);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(143, 337);
            this.panel2.TabIndex = 1;
            // 
            // pnlWelcome
            // 
            this.pnlWelcome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlWelcome.Controls.Add(this.radOffline);
            this.pnlWelcome.Controls.Add(this.radOnline);
            this.pnlWelcome.Controls.Add(this.label1);
            this.pnlWelcome.Location = new System.Drawing.Point(148, 4);
            this.pnlWelcome.Name = "pnlWelcome";
            this.pnlWelcome.Size = new System.Drawing.Size(479, 287);
            this.pnlWelcome.TabIndex = 2;
            this.pnlWelcome.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Welcome";
            // 
            // pnlOnline
            // 
            this.pnlOnline.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOnline.Controls.Add(this.pnlCustomerDetails);
            this.pnlOnline.Location = new System.Drawing.Point(146, 0);
            this.pnlOnline.Name = "pnlOnline";
            this.pnlOnline.Size = new System.Drawing.Size(490, 298);
            this.pnlOnline.TabIndex = 0;
            this.pnlOnline.Visible = false;
            // 
            // pnlCustomerDetails
            // 
            this.pnlCustomerDetails.BackColor = System.Drawing.Color.Transparent;
            this.pnlCustomerDetails.Controls.Add(this.txtCustomerName);
            this.pnlCustomerDetails.Controls.Add(this.atLabel1);
            this.pnlCustomerDetails.Controls.Add(this.cmbEditions);
            this.pnlCustomerDetails.Controls.Add(this.txtBusinessType);
            this.pnlCustomerDetails.Controls.Add(this.atLabel8);
            this.pnlCustomerDetails.Controls.Add(this.txtProductID);
            this.pnlCustomerDetails.Controls.Add(this.atLabel2);
            this.pnlCustomerDetails.Controls.Add(this.atLabel6);
            this.pnlCustomerDetails.Controls.Add(this.txtAddress);
            this.pnlCustomerDetails.Controls.Add(this.lblCode);
            this.pnlCustomerDetails.Controls.Add(this.atLabel3);
            this.pnlCustomerDetails.Controls.Add(this.txtCDKey);
            this.pnlCustomerDetails.Controls.Add(this.txtCity);
            this.pnlCustomerDetails.Controls.Add(this.txtMobile);
            this.pnlCustomerDetails.Controls.Add(this.atLabel4);
            this.pnlCustomerDetails.Controls.Add(this.lblTelephone);
            this.pnlCustomerDetails.Controls.Add(this.txtState);
            this.pnlCustomerDetails.Controls.Add(this.txtTelephone);
            this.pnlCustomerDetails.Controls.Add(this.atLabel5);
            this.pnlCustomerDetails.Controls.Add(this.txtEmail);
            this.pnlCustomerDetails.Controls.Add(this.CmbCountry);
            this.pnlCustomerDetails.Controls.Add(this.lblEmail);
            this.pnlCustomerDetails.Controls.Add(this.lblCountry);
            this.pnlCustomerDetails.Controls.Add(this.lblMobileNumber);
            this.pnlCustomerDetails.Location = new System.Drawing.Point(5, 9);
            this.pnlCustomerDetails.Name = "pnlCustomerDetails";
            this.pnlCustomerDetails.Size = new System.Drawing.Size(475, 278);
            this.pnlCustomerDetails.TabIndex = 0;
            this.pnlCustomerDetails.TabStop = false;
            this.pnlCustomerDetails.Text = "Online Registration";
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCustomerName.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCustomerName.Format = null;
            this.txtCustomerName.isAllowNegative = false;
            this.txtCustomerName.isAllowSpecialChar = false;
            this.txtCustomerName.isNumeric = false;
            this.txtCustomerName.isTouchable = false;
            this.txtCustomerName.Location = new System.Drawing.Point(115, 64);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(354, 20);
            this.txtCustomerName.TabIndex = 2;
            this.txtCustomerName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel1
            // 
            this.atLabel1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel1.Location = new System.Drawing.Point(17, 66);
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            this.atLabel1.Size = new System.Drawing.Size(94, 18);
            this.atLabel1.TabIndex = 16;
            this.atLabel1.Text = "Customer Name";
            this.atLabel1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // cmbEditions
            // 
            this.cmbEditions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbEditions.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEditions.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEditions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEditions.FormattingEnabled = true;
            this.cmbEditions.Location = new System.Drawing.Point(115, 36);
            this.cmbEditions.Name = "cmbEditions";
            this.cmbEditions.Size = new System.Drawing.Size(354, 21);
            this.cmbEditions.TabIndex = 1;
            // 
            // txtBusinessType
            // 
            this.txtBusinessType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBusinessType.BackColor = System.Drawing.SystemColors.Window;
            this.txtBusinessType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBusinessType.Format = null;
            this.txtBusinessType.isAllowNegative = false;
            this.txtBusinessType.isAllowSpecialChar = false;
            this.txtBusinessType.isNumeric = false;
            this.txtBusinessType.isTouchable = false;
            this.txtBusinessType.Location = new System.Drawing.Point(115, 83);
            this.txtBusinessType.Name = "txtBusinessType";
            this.txtBusinessType.Size = new System.Drawing.Size(354, 20);
            this.txtBusinessType.TabIndex = 3;
            this.txtBusinessType.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel8
            // 
            this.atLabel8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel8.Location = new System.Drawing.Point(56, 40);
            this.atLabel8.Name = "atLabel8";
            this.atLabel8.RequiredField = false;
            this.atLabel8.Size = new System.Drawing.Size(54, 15);
            this.atLabel8.TabIndex = 44;
            this.atLabel8.Text = "Edition";
            this.atLabel8.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtProductID
            // 
            this.txtProductID.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProductID.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProductID.Format = null;
            this.txtProductID.isAllowNegative = false;
            this.txtProductID.isAllowSpecialChar = false;
            this.txtProductID.isNumeric = false;
            this.txtProductID.isTouchable = false;
            this.txtProductID.Location = new System.Drawing.Point(115, 243);
            this.txtProductID.Name = "txtProductID";
            this.txtProductID.ReadOnly = true;
            this.txtProductID.Size = new System.Drawing.Size(354, 20);
            this.txtProductID.TabIndex = 11;
            this.txtProductID.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel2
            // 
            this.atLabel2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel2.Location = new System.Drawing.Point(17, 85);
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            this.atLabel2.Size = new System.Drawing.Size(94, 18);
            this.atLabel2.TabIndex = 18;
            this.atLabel2.Text = "Business Type";
            this.atLabel2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // atLabel6
            // 
            this.atLabel6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel6.Location = new System.Drawing.Point(49, 247);
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            this.atLabel6.Size = new System.Drawing.Size(61, 15);
            this.atLabel6.TabIndex = 36;
            this.atLabel6.Text = "Product ID";
            this.atLabel6.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtAddress
            // 
            this.txtAddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAddress.BackColor = System.Drawing.SystemColors.Window;
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.Format = null;
            this.txtAddress.isAllowNegative = false;
            this.txtAddress.isAllowSpecialChar = false;
            this.txtAddress.isNumeric = false;
            this.txtAddress.isTouchable = false;
            this.txtAddress.Location = new System.Drawing.Point(115, 102);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(354, 20);
            this.txtAddress.TabIndex = 4;
            this.txtAddress.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblCode
            // 
            this.lblCode.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCode.Location = new System.Drawing.Point(16, 17);
            this.lblCode.Name = "lblCode";
            this.lblCode.RequiredField = false;
            this.lblCode.Size = new System.Drawing.Size(94, 18);
            this.lblCode.TabIndex = 14;
            this.lblCode.Text = "CD Key";
            this.lblCode.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // atLabel3
            // 
            this.atLabel3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel3.Location = new System.Drawing.Point(17, 104);
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            this.atLabel3.Size = new System.Drawing.Size(94, 18);
            this.atLabel3.TabIndex = 20;
            this.atLabel3.Text = "Address";
            this.atLabel3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtCDKey
            // 
            this.txtCDKey.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCDKey.BackColor = System.Drawing.SystemColors.Window;
            this.txtCDKey.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCDKey.Format = null;
            this.txtCDKey.isAllowNegative = false;
            this.txtCDKey.isAllowSpecialChar = false;
            this.txtCDKey.isNumeric = false;
            this.txtCDKey.isTouchable = false;
            this.txtCDKey.Location = new System.Drawing.Point(115, 15);
            this.txtCDKey.Name = "txtCDKey";
            this.txtCDKey.Size = new System.Drawing.Size(354, 20);
            this.txtCDKey.TabIndex = 0;
            this.txtCDKey.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtCity
            // 
            this.txtCity.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCity.BackColor = System.Drawing.SystemColors.Window;
            this.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCity.Format = null;
            this.txtCity.isAllowNegative = false;
            this.txtCity.isAllowSpecialChar = false;
            this.txtCity.isNumeric = false;
            this.txtCity.isTouchable = false;
            this.txtCity.Location = new System.Drawing.Point(115, 121);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(354, 20);
            this.txtCity.TabIndex = 5;
            this.txtCity.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtMobile
            // 
            this.txtMobile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMobile.BackColor = System.Drawing.SystemColors.Window;
            this.txtMobile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMobile.Format = null;
            this.txtMobile.isAllowNegative = false;
            this.txtMobile.isAllowSpecialChar = true;
            this.txtMobile.isNumeric = true;
            this.txtMobile.isTouchable = false;
            this.txtMobile.Location = new System.Drawing.Point(115, 204);
            this.txtMobile.Name = "txtMobile";
            this.txtMobile.Size = new System.Drawing.Size(354, 20);
            this.txtMobile.TabIndex = 9;
            this.txtMobile.Text = "0";
            this.txtMobile.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel4
            // 
            this.atLabel4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel4.Location = new System.Drawing.Point(17, 123);
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            this.atLabel4.Size = new System.Drawing.Size(94, 18);
            this.atLabel4.TabIndex = 22;
            this.atLabel4.Text = "City";
            this.atLabel4.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblTelephone
            // 
            this.lblTelephone.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTelephone.Location = new System.Drawing.Point(45, 188);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.RequiredField = false;
            this.lblTelephone.Size = new System.Drawing.Size(66, 15);
            this.lblTelephone.TabIndex = 32;
            this.lblTelephone.Text = "Telephone";
            this.lblTelephone.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtState
            // 
            this.txtState.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtState.BackColor = System.Drawing.SystemColors.Window;
            this.txtState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtState.Format = null;
            this.txtState.isAllowNegative = false;
            this.txtState.isAllowSpecialChar = false;
            this.txtState.isNumeric = false;
            this.txtState.isTouchable = false;
            this.txtState.Location = new System.Drawing.Point(115, 140);
            this.txtState.Name = "txtState";
            this.txtState.Size = new System.Drawing.Size(354, 20);
            this.txtState.TabIndex = 6;
            this.txtState.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtTelephone
            // 
            this.txtTelephone.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTelephone.BackColor = System.Drawing.SystemColors.Window;
            this.txtTelephone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelephone.Format = null;
            this.txtTelephone.isAllowNegative = false;
            this.txtTelephone.isAllowSpecialChar = true;
            this.txtTelephone.isNumeric = true;
            this.txtTelephone.isTouchable = false;
            this.txtTelephone.Location = new System.Drawing.Point(115, 185);
            this.txtTelephone.Name = "txtTelephone";
            this.txtTelephone.Size = new System.Drawing.Size(354, 20);
            this.txtTelephone.TabIndex = 8;
            this.txtTelephone.Text = "0";
            this.txtTelephone.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel5
            // 
            this.atLabel5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel5.Location = new System.Drawing.Point(17, 142);
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            this.atLabel5.Size = new System.Drawing.Size(94, 18);
            this.atLabel5.TabIndex = 24;
            this.atLabel5.Text = "State";
            this.atLabel5.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.BackColor = System.Drawing.SystemColors.Window;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Format = null;
            this.txtEmail.isAllowNegative = false;
            this.txtEmail.isAllowSpecialChar = false;
            this.txtEmail.isNumeric = false;
            this.txtEmail.isTouchable = false;
            this.txtEmail.Location = new System.Drawing.Point(115, 223);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(354, 20);
            this.txtEmail.TabIndex = 10;
            this.txtEmail.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // CmbCountry
            // 
            this.CmbCountry.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CmbCountry.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbCountry.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbCountry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CmbCountry.FormattingEnabled = true;
            this.CmbCountry.Location = new System.Drawing.Point(115, 162);
            this.CmbCountry.Name = "CmbCountry";
            this.CmbCountry.Size = new System.Drawing.Size(354, 21);
            this.CmbCountry.TabIndex = 7;
            // 
            // lblEmail
            // 
            this.lblEmail.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblEmail.Location = new System.Drawing.Point(72, 227);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.RequiredField = false;
            this.lblEmail.Size = new System.Drawing.Size(39, 15);
            this.lblEmail.TabIndex = 34;
            this.lblEmail.Text = "Email";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblCountry
            // 
            this.lblCountry.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCountry.Location = new System.Drawing.Point(57, 165);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.RequiredField = false;
            this.lblCountry.Size = new System.Drawing.Size(54, 15);
            this.lblCountry.TabIndex = 28;
            this.lblCountry.Text = "Country";
            this.lblCountry.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblMobileNumber
            // 
            this.lblMobileNumber.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblMobileNumber.Location = new System.Drawing.Point(66, 207);
            this.lblMobileNumber.Name = "lblMobileNumber";
            this.lblMobileNumber.RequiredField = false;
            this.lblMobileNumber.Size = new System.Drawing.Size(45, 15);
            this.lblMobileNumber.TabIndex = 33;
            this.lblMobileNumber.Text = "Mobile";
            this.lblMobileNumber.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pnlActivate
            // 
            this.pnlActivate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlActivate.Controls.Add(this.cmbEditionActivate);
            this.pnlActivate.Controls.Add(this.atLabel10);
            this.pnlActivate.Controls.Add(this.txtProductIDActivate);
            this.pnlActivate.Controls.Add(this.atLabel9);
            this.pnlActivate.Controls.Add(this.txtRegistrationNo);
            this.pnlActivate.Controls.Add(this.atLabel7);
            this.pnlActivate.Location = new System.Drawing.Point(147, 7);
            this.pnlActivate.Name = "pnlActivate";
            this.pnlActivate.Size = new System.Drawing.Size(489, 273);
            this.pnlActivate.TabIndex = 0;
            this.pnlActivate.Visible = false;
            // 
            // txtProductIDActivate
            // 
            this.txtProductIDActivate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProductIDActivate.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductIDActivate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProductIDActivate.Format = null;
            this.txtProductIDActivate.isAllowNegative = false;
            this.txtProductIDActivate.isAllowSpecialChar = false;
            this.txtProductIDActivate.isNumeric = false;
            this.txtProductIDActivate.isTouchable = false;
            this.txtProductIDActivate.Location = new System.Drawing.Point(108, 104);
            this.txtProductIDActivate.Name = "txtProductIDActivate";
            this.txtProductIDActivate.ReadOnly = true;
            this.txtProductIDActivate.Size = new System.Drawing.Size(359, 20);
            this.txtProductIDActivate.TabIndex = 1;
            this.txtProductIDActivate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel9
            // 
            this.atLabel9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel9.Location = new System.Drawing.Point(42, 108);
            this.atLabel9.Name = "atLabel9";
            this.atLabel9.RequiredField = false;
            this.atLabel9.Size = new System.Drawing.Size(61, 15);
            this.atLabel9.TabIndex = 44;
            this.atLabel9.Text = "Product ID";
            this.atLabel9.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtRegistrationNo
            // 
            this.txtRegistrationNo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRegistrationNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtRegistrationNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRegistrationNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRegistrationNo.Format = null;
            this.txtRegistrationNo.isAllowNegative = false;
            this.txtRegistrationNo.isAllowSpecialChar = false;
            this.txtRegistrationNo.isNumeric = false;
            this.txtRegistrationNo.isTouchable = false;
            this.txtRegistrationNo.Location = new System.Drawing.Point(108, 123);
            this.txtRegistrationNo.Name = "txtRegistrationNo";
            this.txtRegistrationNo.Size = new System.Drawing.Size(359, 20);
            this.txtRegistrationNo.TabIndex = 2;
            this.txtRegistrationNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel7
            // 
            this.atLabel7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel7.Location = new System.Drawing.Point(13, 127);
            this.atLabel7.Name = "atLabel7";
            this.atLabel7.RequiredField = false;
            this.atLabel7.Size = new System.Drawing.Size(90, 16);
            this.atLabel7.TabIndex = 42;
            this.atLabel7.Text = "Registration No";
            this.atLabel7.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pnlFinish
            // 
            this.pnlFinish.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFinish.Controls.Add(this.label2);
            this.pnlFinish.Location = new System.Drawing.Point(173, 39);
            this.pnlFinish.Name = "pnlFinish";
            this.pnlFinish.Size = new System.Drawing.Size(410, 273);
            this.pnlFinish.TabIndex = 5;
            this.pnlFinish.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(25, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 31);
            this.label2.TabIndex = 0;
            this.label2.Text = "Thank You";
            // 
            // radOnline
            // 
            this.radOnline.AutoSize = true;
            this.radOnline.Checked = true;
            this.radOnline.Location = new System.Drawing.Point(15, 253);
            this.radOnline.Name = "radOnline";
            this.radOnline.Size = new System.Drawing.Size(55, 17);
            this.radOnline.TabIndex = 1;
            this.radOnline.TabStop = true;
            this.radOnline.Text = "Online";
            this.radOnline.UseVisualStyleBackColor = true;
            // 
            // radOffline
            // 
            this.radOffline.AutoSize = true;
            this.radOffline.Location = new System.Drawing.Point(76, 253);
            this.radOffline.Name = "radOffline";
            this.radOffline.Size = new System.Drawing.Size(55, 17);
            this.radOffline.TabIndex = 2;
            this.radOffline.Text = "Offline";
            this.radOffline.UseVisualStyleBackColor = true;
            // 
            // cmbEditionActivate
            // 
            this.cmbEditionActivate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbEditionActivate.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEditionActivate.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEditionActivate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEditionActivate.FormattingEnabled = true;
            this.cmbEditionActivate.Location = new System.Drawing.Point(108, 80);
            this.cmbEditionActivate.Name = "cmbEditionActivate";
            this.cmbEditionActivate.Size = new System.Drawing.Size(359, 21);
            this.cmbEditionActivate.TabIndex = 0;
            // 
            // atLabel10
            // 
            this.atLabel10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel10.Location = new System.Drawing.Point(49, 84);
            this.atLabel10.Name = "atLabel10";
            this.atLabel10.RequiredField = false;
            this.atLabel10.Size = new System.Drawing.Size(54, 15);
            this.atLabel10.TabIndex = 46;
            this.atLabel10.Text = "Edition";
            this.atLabel10.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // OneTimeRegistrationWizard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(639, 337);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnlOnline);
            this.Controls.Add(this.pnlActivate);
            this.Controls.Add(this.pnlFinish);
            this.Controls.Add(this.pnlWelcome);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "OneTimeRegistrationWizard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OneTime License";
            this.Load += new System.EventHandler(this.OneTimeRegistrationWizard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            this.panel1.ResumeLayout(false);
            this.pnlWelcome.ResumeLayout(false);
            this.pnlWelcome.PerformLayout();
            this.pnlOnline.ResumeLayout(false);
            this.pnlCustomerDetails.ResumeLayout(false);
            this.pnlCustomerDetails.PerformLayout();
            this.pnlActivate.ResumeLayout(false);
            this.pnlActivate.PerformLayout();
            this.pnlFinish.ResumeLayout(false);
            this.pnlFinish.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ErrorProvider errPrvdr;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnFinish;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel pnlWelcome;
        private System.Windows.Forms.Panel pnlOnline;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atGroupBox pnlCustomerDetails;
        private atACCFramework.UserControls.TextBoxExt txtCustomerName;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.ComboBoxExt cmbEditions;
        private atACCFramework.UserControls.TextBoxExt txtBusinessType;
        private atACCFramework.UserControls.atLabel atLabel8;
        private atACCFramework.UserControls.TextBoxExt txtProductID;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atLabel atLabel6;
        private atACCFramework.UserControls.TextBoxExt txtAddress;
        private atACCFramework.UserControls.atLabel lblCode;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.TextBoxExt txtCDKey;
        private atACCFramework.UserControls.TextBoxExt txtCity;
        private atACCFramework.UserControls.TextBoxExt txtMobile;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atLabel lblTelephone;
        private atACCFramework.UserControls.TextBoxExt txtState;
        private atACCFramework.UserControls.TextBoxExt txtTelephone;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.TextBoxExt txtEmail;
        private atACCFramework.UserControls.ComboBoxExt CmbCountry;
        private atACCFramework.UserControls.atLabel lblEmail;
        private atACCFramework.UserControls.atLabel lblCountry;
        private atACCFramework.UserControls.atLabel lblMobileNumber;
        private System.Windows.Forms.Panel pnlActivate;
        private atACCFramework.UserControls.TextBoxExt txtProductIDActivate;
        private atACCFramework.UserControls.atLabel atLabel9;
        private atACCFramework.UserControls.TextBoxExt txtRegistrationNo;
        private atACCFramework.UserControls.atLabel atLabel7;
        private System.Windows.Forms.Panel pnlFinish;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton radOffline;
        private System.Windows.Forms.RadioButton radOnline;
        private atACCFramework.UserControls.ComboBoxExt cmbEditionActivate;
        private atACCFramework.UserControls.atLabel atLabel10;
    }
}