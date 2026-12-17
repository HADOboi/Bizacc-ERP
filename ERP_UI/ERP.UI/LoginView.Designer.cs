namespace atACC.UI
{
    partial class LoginView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginView));
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnPanel = new atACCFramework.UserControls.atPOSButton2();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblLogin = new atACCFramework.UserControls.atLabel();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.btnSepearator1 = new System.Windows.Forms.Button();
            this.lblLogintoContinue = new atACCFramework.UserControls.atLabel();
            this.cmbLocation = new atACCFramework.UserControls.ComboBoxExt();
            this.txtUserName = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.cmbFinancialPeriod = new atACCFramework.UserControls.ComboBoxExt();
            this.txtPassword = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.btnPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            this.errProvider.ContainerControl = this;
            // 
            // btnPanel
            // 
            this.btnPanel.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.btnPanel.AllowMultiSelect = false;
            this.btnPanel.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.btnPanel, "btnPanel");
            this.btnPanel.Color = System.Drawing.Color.White;
            this.btnPanel.Controls.Add(this.btnCancel);
            this.btnPanel.Controls.Add(this.btnClose);
            this.btnPanel.Controls.Add(this.lblLogin);
            this.btnPanel.Controls.Add(this.btnOK);
            this.btnPanel.Controls.Add(this.btnSepearator1);
            this.btnPanel.Controls.Add(this.lblLogintoContinue);
            this.btnPanel.Controls.Add(this.cmbLocation);
            this.btnPanel.Controls.Add(this.txtUserName);
            this.btnPanel.Controls.Add(this.atLabel1);
            this.btnPanel.Controls.Add(this.atLabel4);
            this.btnPanel.Controls.Add(this.atLabel2);
            this.btnPanel.Controls.Add(this.cmbFinancialPeriod);
            this.btnPanel.Controls.Add(this.txtPassword);
            this.btnPanel.Controls.Add(this.atLabel3);
            this.btnPanel.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnPanel.Disabled = false;
            this.btnPanel.DisabledColor = System.Drawing.SystemColors.InactiveBorder;
            this.btnPanel.Icon = null;
            this.btnPanel.IconAdjestmentHeight = 0;
            this.btnPanel.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPanel.InColor = System.Drawing.Color.White;
            this.btnPanel.Name = "btnPanel";
            this.btnPanel.Selected = false;
            this.btnPanel.SelectTypeButton = false;
            this.btnPanel.TextAdjestmentHeight = 0;
            this.btnPanel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.TabStop = false;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // lblLogin
            // 
            resources.ApplyResources(this.lblLogin, "lblLogin");
            this.lblLogin.BackColor = System.Drawing.Color.Transparent;
            this.lblLogin.Editable = false;
            this.lblLogin.Edited = false;
            this.lblLogin.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.RequiredField = false;
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnSepearator1
            // 
            this.btnSepearator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSepearator1.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSepearator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSepearator1, "btnSepearator1");
            this.btnSepearator1.Name = "btnSepearator1";
            this.btnSepearator1.UseVisualStyleBackColor = false;
            // 
            // lblLogintoContinue
            // 
            resources.ApplyResources(this.lblLogintoContinue, "lblLogintoContinue");
            this.lblLogintoContinue.BackColor = System.Drawing.Color.Transparent;
            this.lblLogintoContinue.Editable = false;
            this.lblLogintoContinue.Edited = false;
            this.lblLogintoContinue.ForeColor = System.Drawing.Color.Gray;
            this.lblLogintoContinue.Name = "lblLogintoContinue";
            this.lblLogintoContinue.RequiredField = false;
            // 
            // cmbLocation
            // 
            this.cmbLocation.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLocation.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLocation.DropDownHeight = 300;
            this.cmbLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbLocation, "cmbLocation");
            this.cmbLocation.FormattingEnabled = true;
            this.cmbLocation.Name = "cmbLocation";
            // 
            // txtUserName
            // 
            this.txtUserName.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtUserName, "txtUserName");
            this.txtUserName.Format = null;
            this.txtUserName.isAllowNegative = false;
            this.txtUserName.isAllowSpecialChar = false;
            this.txtUserName.isNumbersOnly = false;
            this.txtUserName.isNumeric = false;
            this.txtUserName.isReverseSign = false;
            this.txtUserName.isTouchable = false;
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtUserName.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtUserName.Validating += new System.ComponentModel.CancelEventHandler(this.txtUserName_Validating);
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.atLabel4.Editable = false;
            this.atLabel4.Edited = false;
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // cmbFinancialPeriod
            // 
            this.cmbFinancialPeriod.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFinancialPeriod.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFinancialPeriod.DropDownHeight = 300;
            this.cmbFinancialPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbFinancialPeriod, "cmbFinancialPeriod");
            this.cmbFinancialPeriod.FormattingEnabled = true;
            this.cmbFinancialPeriod.Name = "cmbFinancialPeriod";
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.SystemColors.Window;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtPassword, "txtPassword");
            this.txtPassword.Format = null;
            this.txtPassword.isAllowNegative = false;
            this.txtPassword.isAllowSpecialChar = false;
            this.txtPassword.isNumbersOnly = false;
            this.txtPassword.isNumeric = false;
            this.txtPassword.isReverseSign = false;
            this.txtPassword.isTouchable = false;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPassword.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Editable = false;
            this.atLabel3.Edited = false;
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Editable = false;
            this.atLabel5.Edited = false;
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Name = "pnlFooter";
            // 
            // LoginView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.Controls.Add(this.btnPanel);
            this.Controls.Add(this.atLabel5);
            this.Controls.Add(this.pnlFooter);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginView";
            this.Activated += new System.EventHandler(this.LoginView_Activated);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LoginView_FormClosing);
            this.Load += new System.EventHandler(this.LoginView_Load);
            this.Shown += new System.EventHandler(this.LoginView_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LoginView_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.btnPanel.ResumeLayout(false);
            this.btnPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtUserName;
        private atACCFramework.UserControls.TextBoxExt txtPassword;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.ComboBoxExt cmbFinancialPeriod;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.ErrorProvider errProvider;
        private atACCFramework.UserControls.ComboBoxExt cmbLocation;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.atPOSButton2 btnPanel;
        private atACCFramework.UserControls.atLabel lblLogin;
        private System.Windows.Forms.Button btnSepearator1;
        private atACCFramework.UserControls.atLabel lblLogintoContinue;
    }
}