namespace atACC.ANI.Settings
{
    partial class SMSSettingsView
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
            this.btnClose = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.lblSMSProvider = new atACCFramework.UserControls.atLabel();
            this.cmbsmsprovider = new atACCFramework.UserControls.ComboBoxExt();
            this.lblUserName = new atACCFramework.UserControls.atLabel();
            this.txtusername = new atACCFramework.UserControls.TextBoxExt();
            this.txtpassword = new atACCFramework.UserControls.TextBoxExt();
            this.lblPassword = new atACCFramework.UserControls.atLabel();
            this.txtsenderid = new atACCFramework.UserControls.TextBoxExt();
            this.lblSenderID = new atACCFramework.UserControls.atLabel();
            this.cmbpriority = new atACCFramework.UserControls.ComboBoxExt();
            this.lblPriority = new atACCFramework.UserControls.atLabel();
            this.chksendsmstoparty = new atACCFramework.UserControls.atCheckBox();
            this.chksendsmstoagent = new atACCFramework.UserControls.atCheckBox();
            this.txtpartysmstemplate = new atACCFramework.UserControls.TextBoxExt();
            this.lblPartySMSTemplate = new atACCFramework.UserControls.atLabel();
            this.btnPartySMSTemplate = new atACCFramework.UserControls.atButton();
            this.btnAgentSMSTemplate = new atACCFramework.UserControls.atButton();
            this.txtagentsmstemplate = new atACCFramework.UserControls.TextBoxExt();
            this.lblAgentSMSTemplate = new atACCFramework.UserControls.atLabel();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.listBox2 = new System.Windows.Forms.ListBox();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 14F);
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(659, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(28, 34);
            this.btnClose.TabIndex = 14;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Open Sans", 14.25F);
            this.lblHeading.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblHeading.Location = new System.Drawing.Point(12, 9);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            this.lblHeading.Size = new System.Drawing.Size(125, 26);
            this.lblHeading.TabIndex = 13;
            this.lblHeading.Text = "SMS Settings";
            // 
            // lblSMSProvider
            // 
            this.lblSMSProvider.AutoSize = true;
            this.lblSMSProvider.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.lblSMSProvider.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSMSProvider.Location = new System.Drawing.Point(33, 57);
            this.lblSMSProvider.Name = "lblSMSProvider";
            this.lblSMSProvider.RequiredField = false;
            this.lblSMSProvider.Size = new System.Drawing.Size(94, 18);
            this.lblSMSProvider.TabIndex = 15;
            this.lblSMSProvider.Text = "SMS Provider :";
            // 
            // cmbsmsprovider
            // 
            this.cmbsmsprovider.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbsmsprovider.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbsmsprovider.DropDownHeight = 300;
            this.cmbsmsprovider.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbsmsprovider.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbsmsprovider.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbsmsprovider.FormattingEnabled = true;
            this.cmbsmsprovider.IntegralHeight = false;
            this.cmbsmsprovider.Items.AddRange(new object[] {
            "BhashSMS",
            "QatarSMS",
            "MobishastraUAE",
            "Magnus",
            "Infobip"});
            this.cmbsmsprovider.Location = new System.Drawing.Point(133, 54);
            this.cmbsmsprovider.Name = "cmbsmsprovider";
            this.cmbsmsprovider.Size = new System.Drawing.Size(329, 26);
            this.cmbsmsprovider.TabIndex = 0;
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.lblUserName.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblUserName.Location = new System.Drawing.Point(47, 89);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.RequiredField = false;
            this.lblUserName.Size = new System.Drawing.Size(80, 18);
            this.lblUserName.TabIndex = 17;
            this.lblUserName.Text = "User Name :";
            // 
            // txtusername
            // 
            this.txtusername.BackColor = System.Drawing.SystemColors.Window;
            this.txtusername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtusername.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtusername.Format = null;
            this.txtusername.isAllowNegative = false;
            this.txtusername.isAllowSpecialChar = false;
            this.txtusername.isNumbersOnly = false;
            this.txtusername.isNumeric = false;
            this.txtusername.isTouchable = false;
            this.txtusername.Location = new System.Drawing.Point(133, 89);
            this.txtusername.Name = "txtusername";
            this.txtusername.Size = new System.Drawing.Size(329, 18);
            this.txtusername.TabIndex = 1;
            this.txtusername.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtusername.WaterMark = null;
            // 
            // txtpassword
            // 
            this.txtpassword.BackColor = System.Drawing.SystemColors.Window;
            this.txtpassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtpassword.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpassword.Format = null;
            this.txtpassword.isAllowNegative = false;
            this.txtpassword.isAllowSpecialChar = false;
            this.txtpassword.isNumbersOnly = false;
            this.txtpassword.isNumeric = false;
            this.txtpassword.isTouchable = false;
            this.txtpassword.Location = new System.Drawing.Point(133, 116);
            this.txtpassword.Name = "txtpassword";
            this.txtpassword.PasswordChar = '*';
            this.txtpassword.Size = new System.Drawing.Size(329, 18);
            this.txtpassword.TabIndex = 2;
            this.txtpassword.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtpassword.WaterMark = null;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.lblPassword.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblPassword.Location = new System.Drawing.Point(55, 116);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.RequiredField = false;
            this.lblPassword.Size = new System.Drawing.Size(72, 18);
            this.lblPassword.TabIndex = 19;
            this.lblPassword.Text = "Password :";
            // 
            // txtsenderid
            // 
            this.txtsenderid.BackColor = System.Drawing.SystemColors.Window;
            this.txtsenderid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtsenderid.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsenderid.Format = null;
            this.txtsenderid.isAllowNegative = false;
            this.txtsenderid.isAllowSpecialChar = false;
            this.txtsenderid.isNumbersOnly = false;
            this.txtsenderid.isNumeric = false;
            this.txtsenderid.isTouchable = false;
            this.txtsenderid.Location = new System.Drawing.Point(133, 143);
            this.txtsenderid.Name = "txtsenderid";
            this.txtsenderid.Size = new System.Drawing.Size(329, 18);
            this.txtsenderid.TabIndex = 3;
            this.txtsenderid.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtsenderid.WaterMark = null;
            // 
            // lblSenderID
            // 
            this.lblSenderID.AutoSize = true;
            this.lblSenderID.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.lblSenderID.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSenderID.Location = new System.Drawing.Point(55, 143);
            this.lblSenderID.Name = "lblSenderID";
            this.lblSenderID.RequiredField = false;
            this.lblSenderID.Size = new System.Drawing.Size(72, 18);
            this.lblSenderID.TabIndex = 21;
            this.lblSenderID.Text = "Sender ID :";
            // 
            // cmbpriority
            // 
            this.cmbpriority.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbpriority.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbpriority.DropDownHeight = 300;
            this.cmbpriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbpriority.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbpriority.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbpriority.FormattingEnabled = true;
            this.cmbpriority.IntegralHeight = false;
            this.cmbpriority.Items.AddRange(new object[] {
            "Promotional",
            "Transactional"});
            this.cmbpriority.Location = new System.Drawing.Point(133, 166);
            this.cmbpriority.Name = "cmbpriority";
            this.cmbpriority.Size = new System.Drawing.Size(329, 26);
            this.cmbpriority.TabIndex = 4;
            // 
            // lblPriority
            // 
            this.lblPriority.AutoSize = true;
            this.lblPriority.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.lblPriority.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblPriority.Location = new System.Drawing.Point(69, 170);
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.RequiredField = false;
            this.lblPriority.Size = new System.Drawing.Size(58, 18);
            this.lblPriority.TabIndex = 23;
            this.lblPriority.Text = "Priority :";
            // 
            // chksendsmstoparty
            // 
            this.chksendsmstoparty.AutoSize = true;
            this.chksendsmstoparty.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chksendsmstoparty.Location = new System.Drawing.Point(17, 204);
            this.chksendsmstoparty.Name = "chksendsmstoparty";
            this.chksendsmstoparty.Size = new System.Drawing.Size(209, 22);
            this.chksendsmstoparty.TabIndex = 5;
            this.chksendsmstoparty.Text = "Send sms to party while selling";
            this.chksendsmstoparty.UseVisualStyleBackColor = true;
            // 
            // chksendsmstoagent
            // 
            this.chksendsmstoagent.AutoSize = true;
            this.chksendsmstoagent.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chksendsmstoagent.Location = new System.Drawing.Point(17, 232);
            this.chksendsmstoagent.Name = "chksendsmstoagent";
            this.chksendsmstoagent.Size = new System.Drawing.Size(211, 22);
            this.chksendsmstoagent.TabIndex = 6;
            this.chksendsmstoagent.Text = "Send sms to agent while selling";
            this.chksendsmstoagent.UseVisualStyleBackColor = true;
            // 
            // txtpartysmstemplate
            // 
            this.txtpartysmstemplate.BackColor = System.Drawing.SystemColors.Window;
            this.txtpartysmstemplate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtpartysmstemplate.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpartysmstemplate.Format = null;
            this.txtpartysmstemplate.isAllowNegative = false;
            this.txtpartysmstemplate.isAllowSpecialChar = false;
            this.txtpartysmstemplate.isNumbersOnly = false;
            this.txtpartysmstemplate.isNumeric = false;
            this.txtpartysmstemplate.isTouchable = false;
            this.txtpartysmstemplate.Location = new System.Drawing.Point(149, 284);
            this.txtpartysmstemplate.Name = "txtpartysmstemplate";
            this.txtpartysmstemplate.Size = new System.Drawing.Size(291, 18);
            this.txtpartysmstemplate.TabIndex = 7;
            this.txtpartysmstemplate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtpartysmstemplate.WaterMark = null;
            // 
            // lblPartySMSTemplate
            // 
            this.lblPartySMSTemplate.AutoSize = true;
            this.lblPartySMSTemplate.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.lblPartySMSTemplate.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblPartySMSTemplate.Location = new System.Drawing.Point(9, 284);
            this.lblPartySMSTemplate.Name = "lblPartySMSTemplate";
            this.lblPartySMSTemplate.RequiredField = false;
            this.lblPartySMSTemplate.Size = new System.Drawing.Size(134, 18);
            this.lblPartySMSTemplate.TabIndex = 27;
            this.lblPartySMSTemplate.Text = "Party SMS Template :";
            // 
            // btnPartySMSTemplate
            // 
            this.btnPartySMSTemplate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnPartySMSTemplate.FlatAppearance.BorderSize = 0;
            this.btnPartySMSTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPartySMSTemplate.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPartySMSTemplate.Location = new System.Drawing.Point(448, 278);
            this.btnPartySMSTemplate.Name = "btnPartySMSTemplate";
            this.btnPartySMSTemplate.Size = new System.Drawing.Size(29, 24);
            this.btnPartySMSTemplate.TabIndex = 29;
            this.btnPartySMSTemplate.Text = "...";
            this.btnPartySMSTemplate.UseVisualStyleBackColor = false;
            this.btnPartySMSTemplate.Click += new System.EventHandler(this.btnPartySMSTemplate_Click);
            // 
            // btnAgentSMSTemplate
            // 
            this.btnAgentSMSTemplate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAgentSMSTemplate.FlatAppearance.BorderSize = 0;
            this.btnAgentSMSTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgentSMSTemplate.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgentSMSTemplate.Location = new System.Drawing.Point(448, 305);
            this.btnAgentSMSTemplate.Name = "btnAgentSMSTemplate";
            this.btnAgentSMSTemplate.Size = new System.Drawing.Size(29, 24);
            this.btnAgentSMSTemplate.TabIndex = 32;
            this.btnAgentSMSTemplate.Text = "...";
            this.btnAgentSMSTemplate.UseVisualStyleBackColor = false;
            this.btnAgentSMSTemplate.Click += new System.EventHandler(this.btnAgentSMSTemplate_Click);
            // 
            // txtagentsmstemplate
            // 
            this.txtagentsmstemplate.BackColor = System.Drawing.SystemColors.Window;
            this.txtagentsmstemplate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtagentsmstemplate.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtagentsmstemplate.Format = null;
            this.txtagentsmstemplate.isAllowNegative = false;
            this.txtagentsmstemplate.isAllowSpecialChar = false;
            this.txtagentsmstemplate.isNumbersOnly = false;
            this.txtagentsmstemplate.isNumeric = false;
            this.txtagentsmstemplate.isTouchable = false;
            this.txtagentsmstemplate.Location = new System.Drawing.Point(149, 311);
            this.txtagentsmstemplate.Name = "txtagentsmstemplate";
            this.txtagentsmstemplate.Size = new System.Drawing.Size(291, 18);
            this.txtagentsmstemplate.TabIndex = 8;
            this.txtagentsmstemplate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtagentsmstemplate.WaterMark = null;
            // 
            // lblAgentSMSTemplate
            // 
            this.lblAgentSMSTemplate.AutoSize = true;
            this.lblAgentSMSTemplate.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.lblAgentSMSTemplate.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblAgentSMSTemplate.Location = new System.Drawing.Point(6, 311);
            this.lblAgentSMSTemplate.Name = "lblAgentSMSTemplate";
            this.lblAgentSMSTemplate.RequiredField = false;
            this.lblAgentSMSTemplate.Size = new System.Drawing.Size(137, 18);
            this.lblAgentSMSTemplate.TabIndex = 30;
            this.lblAgentSMSTemplate.Text = "Agent SMS Template :";
            // 
            // pnlFooter
            // 
            this.pnlFooter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Location = new System.Drawing.Point(2, 352);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(684, 45);
            this.pnlFooter.TabIndex = 33;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnCancel.Location = new System.Drawing.Point(587, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(93, 35);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Cance&l";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOK.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnOK.Location = new System.Drawing.Point(490, 3);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(93, 35);
            this.btnOK.TabIndex = 8;
            this.btnOK.Text = "&OK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // listBox1
            // 
            this.listBox1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 18;
            this.listBox1.Items.AddRange(new object[] {
            "@CustomerName@",
            "@BillAmt@",
            "@BillDate@",
            "@VoucherNo@",
            "@Discount@"});
            this.listBox1.Location = new System.Drawing.Point(500, 67);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(177, 112);
            this.listBox1.TabIndex = 34;
            // 
            // atLabel1
            // 
            this.atLabel1.AutoSize = true;
            this.atLabel1.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel1.Location = new System.Drawing.Point(501, 46);
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            this.atLabel1.Size = new System.Drawing.Size(128, 18);
            this.atLabel1.TabIndex = 35;
            this.atLabel1.Text = "SMS Template Party";
            // 
            // atLabel2
            // 
            this.atLabel2.AutoSize = true;
            this.atLabel2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel2.Location = new System.Drawing.Point(501, 205);
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            this.atLabel2.Size = new System.Drawing.Size(131, 18);
            this.atLabel2.TabIndex = 37;
            this.atLabel2.Text = "SMS Template Agent";
            // 
            // listBox2
            // 
            this.listBox2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox2.FormattingEnabled = true;
            this.listBox2.ItemHeight = 18;
            this.listBox2.Items.AddRange(new object[] {
            "@Party@",
            "@AgentName@",
            "@CommissionAmt@",
            "@BillDate@",
            "@VoucherNo@"});
            this.listBox2.Location = new System.Drawing.Point(500, 227);
            this.listBox2.Name = "listBox2";
            this.listBox2.Size = new System.Drawing.Size(177, 112);
            this.listBox2.TabIndex = 36;
            // 
            // SMSSettingsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(688, 399);
            this.Controls.Add(this.atLabel2);
            this.Controls.Add(this.listBox2);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.btnAgentSMSTemplate);
            this.Controls.Add(this.txtagentsmstemplate);
            this.Controls.Add(this.lblAgentSMSTemplate);
            this.Controls.Add(this.btnPartySMSTemplate);
            this.Controls.Add(this.txtpartysmstemplate);
            this.Controls.Add(this.lblPartySMSTemplate);
            this.Controls.Add(this.chksendsmstoagent);
            this.Controls.Add(this.chksendsmstoparty);
            this.Controls.Add(this.cmbpriority);
            this.Controls.Add(this.lblPriority);
            this.Controls.Add(this.txtsenderid);
            this.Controls.Add(this.lblSenderID);
            this.Controls.Add(this.txtpassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtusername);
            this.Controls.Add(this.lblUserName);
            this.Controls.Add(this.cmbsmsprovider);
            this.Controls.Add(this.lblSMSProvider);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Name = "SMSSettingsView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SMSSettingsView";
            this.Load += new System.EventHandler(this.SMSSettingsView_Load);
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atLabel lblSMSProvider;
        private atACCFramework.UserControls.ComboBoxExt cmbsmsprovider;
        private atACCFramework.UserControls.atLabel lblUserName;
        private atACCFramework.UserControls.TextBoxExt txtusername;
        private atACCFramework.UserControls.TextBoxExt txtpassword;
        private atACCFramework.UserControls.atLabel lblPassword;
        private atACCFramework.UserControls.TextBoxExt txtsenderid;
        private atACCFramework.UserControls.atLabel lblSenderID;
        private atACCFramework.UserControls.ComboBoxExt cmbpriority;
        private atACCFramework.UserControls.atLabel lblPriority;
        private atACCFramework.UserControls.atCheckBox chksendsmstoparty;
        private atACCFramework.UserControls.atCheckBox chksendsmstoagent;
        private atACCFramework.UserControls.TextBoxExt txtpartysmstemplate;
        private atACCFramework.UserControls.atLabel lblPartySMSTemplate;
        private atACCFramework.UserControls.atButton btnPartySMSTemplate;
        private atACCFramework.UserControls.atButton btnAgentSMSTemplate;
        private atACCFramework.UserControls.TextBoxExt txtagentsmstemplate;
        private atACCFramework.UserControls.atLabel lblAgentSMSTemplate;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.ListBox listBox1;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atLabel atLabel2;
        private System.Windows.Forms.ListBox listBox2;
    }
}