namespace atACC.ADM.Masters
{
    partial class LoginUserView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginUserView));
            this.pnlLoginUser = new atACCFramework.UserControls.atPanel();
            this.btnAccountGroupMapping = new atACCFramework.UserControls.atButton();
            this.cmbSanctionLevel = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSanctionLevel = new atACCFramework.UserControls.atLabel();
            this.btnNewUserRole = new atACCFramework.UserControls.atButton();
            this.btnProductGroupMapping = new atACCFramework.UserControls.atButton();
            this.lblPinNumber = new atACCFramework.UserControls.atLabel();
            this.chksupervisor = new atACCFramework.UserControls.atCheckBox();
            this.radInactive = new atACCFramework.UserControls.atRadioButton();
            this.lblAdminRole = new atACCFramework.UserControls.atLabel();
            this.radActive = new atACCFramework.UserControls.atRadioButton();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbUserRole = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbEmployee = new atACCFramework.UserControls.ComboBoxExt();
            this.txtPassword = new atACCFramework.UserControls.TextBoxExt();
            this.txtUserName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblUserRole = new atACCFramework.UserControls.atLabel();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.lblPassword = new atACCFramework.UserControls.atLabel();
            this.lblUserName = new atACCFramework.UserControls.atLabel();
            this.btnNewEmployee = new atACCFramework.UserControls.atButton();
            this.txtPinNumber = new atACCFramework.UserControls.TextBoxExt();
            this.atGradientPanel1 = new atACCFramework.UserControls.atGradientPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlLoginUser.SuspendLayout();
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
            // pnlLoginUser
            // 
            resources.ApplyResources(this.pnlLoginUser, "pnlLoginUser");
            this.pnlLoginUser.BackColor = System.Drawing.SystemColors.Window;
            this.pnlLoginUser.Controls.Add(this.btnAccountGroupMapping);
            this.pnlLoginUser.Controls.Add(this.cmbSanctionLevel);
            this.pnlLoginUser.Controls.Add(this.lblSanctionLevel);
            this.pnlLoginUser.Controls.Add(this.btnNewUserRole);
            this.pnlLoginUser.Controls.Add(this.btnProductGroupMapping);
            this.pnlLoginUser.Controls.Add(this.lblPinNumber);
            this.pnlLoginUser.Controls.Add(this.chksupervisor);
            this.pnlLoginUser.Controls.Add(this.radInactive);
            this.pnlLoginUser.Controls.Add(this.lblAdminRole);
            this.pnlLoginUser.Controls.Add(this.radActive);
            this.pnlLoginUser.Controls.Add(this.lblStatus);
            this.pnlLoginUser.Controls.Add(this.cmbUserRole);
            this.pnlLoginUser.Controls.Add(this.cmbEmployee);
            this.pnlLoginUser.Controls.Add(this.txtPassword);
            this.pnlLoginUser.Controls.Add(this.txtUserName);
            this.pnlLoginUser.Controls.Add(this.lblMandatory1);
            this.pnlLoginUser.Controls.Add(this.lblMandatory4);
            this.pnlLoginUser.Controls.Add(this.lblMandatory2);
            this.pnlLoginUser.Controls.Add(this.lblMandatory3);
            this.pnlLoginUser.Controls.Add(this.lblUserRole);
            this.pnlLoginUser.Controls.Add(this.lblEmployee);
            this.pnlLoginUser.Controls.Add(this.lblPassword);
            this.pnlLoginUser.Controls.Add(this.lblUserName);
            this.pnlLoginUser.Controls.Add(this.btnNewEmployee);
            this.pnlLoginUser.Controls.Add(this.txtPinNumber);
            this.pnlLoginUser.Name = "pnlLoginUser";
            // 
            // btnAccountGroupMapping
            // 
            this.btnAccountGroupMapping.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAccountGroupMapping.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnAccountGroupMapping, "btnAccountGroupMapping");
            this.btnAccountGroupMapping.ForeColor = System.Drawing.Color.White;
            this.btnAccountGroupMapping.Name = "btnAccountGroupMapping";
            this.btnAccountGroupMapping.UseVisualStyleBackColor = false;
            this.btnAccountGroupMapping.Click += new System.EventHandler(this.btnAccountGroupMapping_Click);
            // 
            // cmbSanctionLevel
            // 
            resources.ApplyResources(this.cmbSanctionLevel, "cmbSanctionLevel");
            this.cmbSanctionLevel.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSanctionLevel.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSanctionLevel.DropDownHeight = 300;
            this.cmbSanctionLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSanctionLevel.FormattingEnabled = true;
            this.cmbSanctionLevel.Name = "cmbSanctionLevel";
            // 
            // lblSanctionLevel
            // 
            this.lblSanctionLevel.Editable = false;
            this.lblSanctionLevel.Edited = false;
            resources.ApplyResources(this.lblSanctionLevel, "lblSanctionLevel");
            this.lblSanctionLevel.Name = "lblSanctionLevel";
            this.lblSanctionLevel.RequiredField = false;
            // 
            // btnNewUserRole
            // 
            resources.ApplyResources(this.btnNewUserRole, "btnNewUserRole");
            this.btnNewUserRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewUserRole.FlatAppearance.BorderSize = 0;
            this.btnNewUserRole.ForeColor = System.Drawing.Color.White;
            this.btnNewUserRole.Name = "btnNewUserRole";
            this.btnNewUserRole.TabStop = false;
            this.btnNewUserRole.Tag = "";
            this.btnNewUserRole.UseVisualStyleBackColor = false;
            this.btnNewUserRole.Click += new System.EventHandler(this.btnNewUserRole_Click);
            // 
            // btnProductGroupMapping
            // 
            this.btnProductGroupMapping.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnProductGroupMapping.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnProductGroupMapping, "btnProductGroupMapping");
            this.btnProductGroupMapping.ForeColor = System.Drawing.Color.White;
            this.btnProductGroupMapping.Name = "btnProductGroupMapping";
            this.btnProductGroupMapping.UseVisualStyleBackColor = false;
            this.btnProductGroupMapping.Click += new System.EventHandler(this.btnProductGroupMapping_Click);
            // 
            // lblPinNumber
            // 
            this.lblPinNumber.Editable = false;
            this.lblPinNumber.Edited = false;
            resources.ApplyResources(this.lblPinNumber, "lblPinNumber");
            this.lblPinNumber.Name = "lblPinNumber";
            this.lblPinNumber.RequiredField = false;
            // 
            // chksupervisor
            // 
            resources.ApplyResources(this.chksupervisor, "chksupervisor");
            this.chksupervisor.Name = "chksupervisor";
            this.chksupervisor.UseVisualStyleBackColor = true;
            // 
            // radInactive
            // 
            resources.ApplyResources(this.radInactive, "radInactive");
            this.radInactive.Name = "radInactive";
            this.radInactive.UseVisualStyleBackColor = true;
            this.radInactive.KeyDown += new System.Windows.Forms.KeyEventHandler(this.radInactive_KeyDown);
            // 
            // lblAdminRole
            // 
            resources.ApplyResources(this.lblAdminRole, "lblAdminRole");
            this.lblAdminRole.Editable = false;
            this.lblAdminRole.Edited = false;
            this.lblAdminRole.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblAdminRole.Name = "lblAdminRole";
            this.lblAdminRole.RequiredField = false;
            // 
            // radActive
            // 
            resources.ApplyResources(this.radActive, "radActive");
            this.radActive.Checked = true;
            this.radActive.Name = "radActive";
            this.radActive.TabStop = true;
            this.radActive.UseVisualStyleBackColor = true;
            this.radActive.KeyDown += new System.Windows.Forms.KeyEventHandler(this.radActive_KeyDown);
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.Editable = false;
            this.lblStatus.Edited = false;
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // cmbUserRole
            // 
            resources.ApplyResources(this.cmbUserRole, "cmbUserRole");
            this.cmbUserRole.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserRole.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserRole.DropDownHeight = 300;
            this.cmbUserRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserRole.FormattingEnabled = true;
            this.cmbUserRole.Name = "cmbUserRole";
            this.cmbUserRole.SelectedValueChanged += new System.EventHandler(this.cmbUserRole_SelectedValueChanged);
            // 
            // cmbEmployee
            // 
            resources.ApplyResources(this.cmbEmployee, "cmbEmployee");
            this.cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmployee.DropDownHeight = 300;
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Name = "cmbEmployee";
            // 
            // txtPassword
            // 
            resources.ApplyResources(this.txtPassword, "txtPassword");
            this.txtPassword.BackColor = System.Drawing.SystemColors.Window;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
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
            this.txtPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPassword_KeyDown);
            // 
            // txtUserName
            // 
            resources.ApplyResources(this.txtUserName, "txtUserName");
            this.txtUserName.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserName.BorderStyle = System.Windows.Forms.BorderStyle.None;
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
            // 
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // lblMandatory4
            // 
            resources.ApplyResources(this.lblMandatory4, "lblMandatory4");
            this.lblMandatory4.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory4.Name = "lblMandatory4";
            // 
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory3.Name = "lblMandatory3";
            // 
            // lblUserRole
            // 
            this.lblUserRole.Editable = false;
            this.lblUserRole.Edited = false;
            resources.ApplyResources(this.lblUserRole, "lblUserRole");
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.RequiredField = false;
            // 
            // lblEmployee
            // 
            this.lblEmployee.Editable = false;
            this.lblEmployee.Edited = false;
            resources.ApplyResources(this.lblEmployee, "lblEmployee");
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.RequiredField = false;
            // 
            // lblPassword
            // 
            this.lblPassword.Editable = false;
            this.lblPassword.Edited = false;
            resources.ApplyResources(this.lblPassword, "lblPassword");
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.RequiredField = false;
            // 
            // lblUserName
            // 
            this.lblUserName.Editable = false;
            this.lblUserName.Edited = false;
            resources.ApplyResources(this.lblUserName, "lblUserName");
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.RequiredField = false;
            // 
            // btnNewEmployee
            // 
            resources.ApplyResources(this.btnNewEmployee, "btnNewEmployee");
            this.btnNewEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewEmployee.FlatAppearance.BorderSize = 0;
            this.btnNewEmployee.ForeColor = System.Drawing.Color.White;
            this.btnNewEmployee.Name = "btnNewEmployee";
            this.btnNewEmployee.TabStop = false;
            this.btnNewEmployee.Tag = "";
            this.btnNewEmployee.UseVisualStyleBackColor = false;
            this.btnNewEmployee.Click += new System.EventHandler(this.btnNewEmployee_Click);
            // 
            // txtPinNumber
            // 
            resources.ApplyResources(this.txtPinNumber, "txtPinNumber");
            this.txtPinNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtPinNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPinNumber.Format = null;
            this.txtPinNumber.isAllowNegative = false;
            this.txtPinNumber.isAllowSpecialChar = false;
            this.txtPinNumber.isNumbersOnly = true;
            this.txtPinNumber.isNumeric = false;
            this.txtPinNumber.isReverseSign = false;
            this.txtPinNumber.isTouchable = false;
            this.txtPinNumber.Name = "txtPinNumber";
            this.txtPinNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atGradientPanel1
            // 
            this.atGradientPanel1.AllowMultiSelect = false;
            resources.ApplyResources(this.atGradientPanel1, "atGradientPanel1");
            this.atGradientPanel1.Angle = 120F;
            this.atGradientPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.atGradientPanel1.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(67)))), ((int)(((byte)(108)))));
            this.atGradientPanel1.Name = "atGradientPanel1";
            this.atGradientPanel1.Selected = false;
            this.atGradientPanel1.TextAdjestmentHeight = 0;
            this.atGradientPanel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.atGradientPanel1.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(227)))), ((int)(((byte)(240)))));
            // 
            // LoginUserView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.atGradientPanel1);
            this.Controls.Add(this.pnlLoginUser);
            this.Name = "LoginUserView";
            this.NewRecord = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.LoginUserView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.LoginUserView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.LoginUserView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.LoginUserView_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.LoginUserView_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.LoginUserView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.LoginUserView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.LoginUserView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.LoginUserView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.LoginUserView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.LoginUserView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.LoginUserView_atBeforeSearch);
            this.Controls.SetChildIndex(this.pnlLoginUser, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.atGradientPanel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlLoginUser.ResumeLayout(false);
            this.pnlLoginUser.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlLoginUser;
        private atACCFramework.UserControls.ComboBoxExt cmbUserRole;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployee;
        private atACCFramework.UserControls.TextBoxExt txtPassword;
        private atACCFramework.UserControls.TextBoxExt txtUserName;
        private atACCFramework.UserControls.atLabel lblUserRole;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private atACCFramework.UserControls.atLabel lblPassword;
        private atACCFramework.UserControls.atLabel lblUserName;
        private atACCFramework.UserControls.atButton btnNewEmployee;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.Label lblMandatory4;
        private atACCFramework.UserControls.atLabel lblAdminRole;
        private atACCFramework.UserControls.atRadioButton radInactive;
        private atACCFramework.UserControls.atRadioButton radActive;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.atGradientPanel atGradientPanel1;
        private atACCFramework.UserControls.atCheckBox chksupervisor;
        private atACCFramework.UserControls.atLabel lblPinNumber;
        private atACCFramework.UserControls.TextBoxExt txtPinNumber;
        private atACCFramework.UserControls.atButton btnProductGroupMapping;
        private atACCFramework.UserControls.atButton btnNewUserRole;
        private atACCFramework.UserControls.ComboBoxExt cmbSanctionLevel;
        private atACCFramework.UserControls.atLabel lblSanctionLevel;
        private atACCFramework.UserControls.atButton btnAccountGroupMapping;
    }
}