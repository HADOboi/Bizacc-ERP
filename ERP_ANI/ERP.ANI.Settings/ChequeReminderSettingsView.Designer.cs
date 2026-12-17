namespace atACC.ANI.Settings
{
    partial class ChequeReminderSettingsView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChequeReminderSettingsView));
            this.btnClose = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose1 = new atACCFramework.UserControls.atButton();
            this.btnSave = new atACCFramework.UserControls.atButton();
            this.grpReminderSettings = new atACCFramework.UserControls.atGroupBox();
            this.radInactive = new atACCFramework.UserControls.atRadioButton();
            this.radActive = new atACCFramework.UserControls.atRadioButton();
            this.lblDays = new atACCFramework.UserControls.atLabel();
            this.lblRemindBefore = new atACCFramework.UserControls.atLabel();
            this.txtRemindBeforeDays = new atACCFramework.UserControls.TextBoxExt();
            this.chkReceipt = new atACCFramework.UserControls.atCheckBox();
            this.chkPayment = new atACCFramework.UserControls.atCheckBox();
            this.lblLoginUser = new atACCFramework.UserControls.atLabel();
            this.cmbLoginUser = new atACCFramework.UserControls.ComboBoxExt();
            this.grpLoginUser = new atACCFramework.UserControls.atGroupBox();
            this.bindChequeReminderSettings = new System.Windows.Forms.BindingSource(this.components);
            this.bindLoginUser = new System.Windows.Forms.BindingSource(this.components);
            this.grpReminderSettings.SuspendLayout();
            this.grpLoginUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindChequeReminderSettings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindLoginUser)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.TabStop = false;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // btnClose1
            // 
            this.btnClose1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClose1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnClose1, "btnClose1");
            this.btnClose1.ForeColor = System.Drawing.Color.White;
            this.btnClose1.Name = "btnClose1";
            this.btnClose1.UseVisualStyleBackColor = false;
            this.btnClose1.Click += new System.EventHandler(this.btnClose1_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // grpReminderSettings
            // 
            this.grpReminderSettings.BackColor = System.Drawing.Color.Transparent;
            this.grpReminderSettings.Controls.Add(this.radInactive);
            this.grpReminderSettings.Controls.Add(this.radActive);
            this.grpReminderSettings.Controls.Add(this.lblDays);
            this.grpReminderSettings.Controls.Add(this.lblRemindBefore);
            this.grpReminderSettings.Controls.Add(this.txtRemindBeforeDays);
            this.grpReminderSettings.Controls.Add(this.chkReceipt);
            this.grpReminderSettings.Controls.Add(this.chkPayment);
            resources.ApplyResources(this.grpReminderSettings, "grpReminderSettings");
            this.grpReminderSettings.Name = "grpReminderSettings";
            this.grpReminderSettings.TabStop = false;
            // 
            // radInactive
            // 
            resources.ApplyResources(this.radInactive, "radInactive");
            this.radInactive.Name = "radInactive";
            this.radInactive.UseVisualStyleBackColor = true;
            // 
            // radActive
            // 
            resources.ApplyResources(this.radActive, "radActive");
            this.radActive.Checked = true;
            this.radActive.Name = "radActive";
            this.radActive.TabStop = true;
            this.radActive.UseVisualStyleBackColor = true;
            // 
            // lblDays
            // 
            resources.ApplyResources(this.lblDays, "lblDays");
            this.lblDays.Name = "lblDays";
            this.lblDays.RequiredField = false;
            // 
            // lblRemindBefore
            // 
            resources.ApplyResources(this.lblRemindBefore, "lblRemindBefore");
            this.lblRemindBefore.Name = "lblRemindBefore";
            this.lblRemindBefore.RequiredField = false;
            // 
            // txtRemindBeforeDays
            // 
            this.txtRemindBeforeDays.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemindBeforeDays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRemindBeforeDays.Format = null;
            this.txtRemindBeforeDays.isAllowNegative = false;
            this.txtRemindBeforeDays.isAllowSpecialChar = false;
            this.txtRemindBeforeDays.isNumbersOnly = true;
            this.txtRemindBeforeDays.isNumeric = false;
            this.txtRemindBeforeDays.isTouchable = false;
            resources.ApplyResources(this.txtRemindBeforeDays, "txtRemindBeforeDays");
            this.txtRemindBeforeDays.Name = "txtRemindBeforeDays";
            this.txtRemindBeforeDays.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // chkReceipt
            // 
            resources.ApplyResources(this.chkReceipt, "chkReceipt");
            this.chkReceipt.Name = "chkReceipt";
            this.chkReceipt.UseVisualStyleBackColor = true;
            // 
            // chkPayment
            // 
            resources.ApplyResources(this.chkPayment, "chkPayment");
            this.chkPayment.Name = "chkPayment";
            this.chkPayment.UseVisualStyleBackColor = true;
            // 
            // lblLoginUser
            // 
            resources.ApplyResources(this.lblLoginUser, "lblLoginUser");
            this.lblLoginUser.Name = "lblLoginUser";
            this.lblLoginUser.RequiredField = false;
            // 
            // cmbLoginUser
            // 
            this.cmbLoginUser.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLoginUser.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLoginUser.DropDownHeight = 300;
            this.cmbLoginUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbLoginUser, "cmbLoginUser");
            this.cmbLoginUser.FormattingEnabled = true;
            this.cmbLoginUser.Name = "cmbLoginUser";
            this.cmbLoginUser.SelectedIndexChanged += new System.EventHandler(this.cmbLoginUser_SelectedIndexChanged);
            // 
            // grpLoginUser
            // 
            this.grpLoginUser.BackColor = System.Drawing.Color.Transparent;
            this.grpLoginUser.Controls.Add(this.cmbLoginUser);
            this.grpLoginUser.Controls.Add(this.lblLoginUser);
            resources.ApplyResources(this.grpLoginUser, "grpLoginUser");
            this.grpLoginUser.Name = "grpLoginUser";
            this.grpLoginUser.TabStop = false;
            // 
            // ChequeReminderSettingsView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose1);
            this.Controls.Add(this.grpLoginUser);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.grpReminderSettings);
            this.Controls.Add(this.btnClose);
            this.Name = "ChequeReminderSettingsView";
            this.Load += new System.EventHandler(this.ChequeReminderSettingsView_Load);
            this.grpReminderSettings.ResumeLayout(false);
            this.grpReminderSettings.PerformLayout();
            this.grpLoginUser.ResumeLayout(false);
            this.grpLoginUser.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindChequeReminderSettings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindLoginUser)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atGroupBox grpReminderSettings;
        private atACCFramework.UserControls.atRadioButton radInactive;
        private atACCFramework.UserControls.atRadioButton radActive;
        private atACCFramework.UserControls.atCheckBox chkPayment;
        private atACCFramework.UserControls.atCheckBox chkReceipt;
        private atACCFramework.UserControls.atLabel lblDays;
        private atACCFramework.UserControls.atLabel lblRemindBefore;
        private atACCFramework.UserControls.TextBoxExt txtRemindBeforeDays;
        private atACCFramework.UserControls.atLabel lblLoginUser;
        private atACCFramework.UserControls.ComboBoxExt cmbLoginUser;
        private atACCFramework.UserControls.atButton btnSave;
        private atACCFramework.UserControls.atButton btnClose1;
        private atACCFramework.UserControls.atGroupBox grpLoginUser;
        private System.Windows.Forms.BindingSource bindChequeReminderSettings;
        private System.Windows.Forms.BindingSource bindLoginUser;
    }
}