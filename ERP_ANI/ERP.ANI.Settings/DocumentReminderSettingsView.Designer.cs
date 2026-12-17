namespace atACC.ANI.Settings
{
    partial class DocumentReminderSettingsView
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
            this.btnClose1 = new atACCFramework.UserControls.atButton();
            this.grpLoginUser = new atACCFramework.UserControls.atGroupBox();
            this.cmbLoginUser = new atACCFramework.UserControls.ComboBoxExt();
            this.lblLoginUser = new atACCFramework.UserControls.atLabel();
            this.btnSave = new atACCFramework.UserControls.atButton();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.grpReminderSettings = new atACCFramework.UserControls.atGroupBox();
            this.radInactive = new atACCFramework.UserControls.atRadioButton();
            this.radActive = new atACCFramework.UserControls.atRadioButton();
            this.lblDays = new atACCFramework.UserControls.atLabel();
            this.lblRemindBefore = new atACCFramework.UserControls.atLabel();
            this.txtRemindBeforeDays = new atACCFramework.UserControls.TextBoxExt();
            this.chkPassport = new atACCFramework.UserControls.atCheckBox();
            this.chkVisa = new atACCFramework.UserControls.atCheckBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.chkOtherDocument = new atACCFramework.UserControls.atCheckBox();
            this.grpLoginUser.SuspendLayout();
            this.grpReminderSettings.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose1
            // 
            this.btnClose1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClose1.FlatAppearance.BorderSize = 0;
            this.btnClose1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose1.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.btnClose1.ForeColor = System.Drawing.Color.White;
            this.btnClose1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose1.Location = new System.Drawing.Point(278, 238);
            this.btnClose1.Name = "btnClose1";
            this.btnClose1.Size = new System.Drawing.Size(93, 35);
            this.btnClose1.TabIndex = 129;
            this.btnClose1.Text = "Close";
            this.btnClose1.UseVisualStyleBackColor = false;
            this.btnClose1.Click += new System.EventHandler(this.btnClose1_Click);
            // 
            // grpLoginUser
            // 
            this.grpLoginUser.BackColor = System.Drawing.Color.Transparent;
            this.grpLoginUser.Controls.Add(this.cmbLoginUser);
            this.grpLoginUser.Controls.Add(this.lblLoginUser);
            this.grpLoginUser.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.grpLoginUser.Location = new System.Drawing.Point(8, 47);
            this.grpLoginUser.Name = "grpLoginUser";
            this.grpLoginUser.Size = new System.Drawing.Size(363, 56);
            this.grpLoginUser.TabIndex = 126;
            this.grpLoginUser.TabStop = false;
            // 
            // cmbLoginUser
            // 
            this.cmbLoginUser.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLoginUser.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLoginUser.DropDownHeight = 300;
            this.cmbLoginUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoginUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLoginUser.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbLoginUser.FormattingEnabled = true;
            this.cmbLoginUser.IntegralHeight = false;
            this.cmbLoginUser.Location = new System.Drawing.Point(106, 22);
            this.cmbLoginUser.Name = "cmbLoginUser";
            this.cmbLoginUser.Size = new System.Drawing.Size(230, 26);
            this.cmbLoginUser.TabIndex = 0;
            this.cmbLoginUser.SelectedIndexChanged += new System.EventHandler(this.cmbLoginUser_SelectedIndexChanged);
            // 
            // lblLoginUser
            // 
            this.lblLoginUser.AutoSize = true;
            this.lblLoginUser.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblLoginUser.Location = new System.Drawing.Point(23, 25);
            this.lblLoginUser.Name = "lblLoginUser";
            this.lblLoginUser.RequiredField = false;
            this.lblLoginUser.Size = new System.Drawing.Size(77, 18);
            this.lblLoginUser.TabIndex = 2;
            this.lblLoginUser.Text = "Login User :";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSave.Location = new System.Drawing.Point(179, 238);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(93, 35);
            this.btnSave.TabIndex = 128;
            this.btnSave.Text = "&Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Open Sans", 14.25F);
            this.lblHeading.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblHeading.Location = new System.Drawing.Point(12, 9);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            this.lblHeading.Size = new System.Drawing.Size(276, 26);
            this.lblHeading.TabIndex = 131;
            this.lblHeading.Text = "Document Reminder Settings";
            // 
            // grpReminderSettings
            // 
            this.grpReminderSettings.BackColor = System.Drawing.Color.Transparent;
            this.grpReminderSettings.Controls.Add(this.chkOtherDocument);
            this.grpReminderSettings.Controls.Add(this.radInactive);
            this.grpReminderSettings.Controls.Add(this.radActive);
            this.grpReminderSettings.Controls.Add(this.lblDays);
            this.grpReminderSettings.Controls.Add(this.lblRemindBefore);
            this.grpReminderSettings.Controls.Add(this.txtRemindBeforeDays);
            this.grpReminderSettings.Controls.Add(this.chkPassport);
            this.grpReminderSettings.Controls.Add(this.chkVisa);
            this.grpReminderSettings.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.grpReminderSettings.Location = new System.Drawing.Point(8, 102);
            this.grpReminderSettings.Name = "grpReminderSettings";
            this.grpReminderSettings.Size = new System.Drawing.Size(363, 130);
            this.grpReminderSettings.TabIndex = 127;
            this.grpReminderSettings.TabStop = false;
            // 
            // radInactive
            // 
            this.radInactive.AutoSize = true;
            this.radInactive.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.radInactive.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radInactive.Location = new System.Drawing.Point(126, 91);
            this.radInactive.Name = "radInactive";
            this.radInactive.Size = new System.Drawing.Size(73, 22);
            this.radInactive.TabIndex = 4;
            this.radInactive.Text = "Inactive";
            this.radInactive.UseVisualStyleBackColor = true;
            // 
            // radActive
            // 
            this.radActive.AutoSize = true;
            this.radActive.Checked = true;
            this.radActive.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.radActive.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radActive.Location = new System.Drawing.Point(49, 91);
            this.radActive.Name = "radActive";
            this.radActive.Size = new System.Drawing.Size(62, 22);
            this.radActive.TabIndex = 3;
            this.radActive.TabStop = true;
            this.radActive.Text = "Active";
            this.radActive.UseVisualStyleBackColor = true;
            // 
            // lblDays
            // 
            this.lblDays.AutoSize = true;
            this.lblDays.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblDays.Location = new System.Drawing.Point(242, 27);
            this.lblDays.Name = "lblDays";
            this.lblDays.RequiredField = false;
            this.lblDays.Size = new System.Drawing.Size(37, 18);
            this.lblDays.TabIndex = 6;
            this.lblDays.Text = "Days";
            // 
            // lblRemindBefore
            // 
            this.lblRemindBefore.AutoSize = true;
            this.lblRemindBefore.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblRemindBefore.Location = new System.Drawing.Point(46, 27);
            this.lblRemindBefore.Name = "lblRemindBefore";
            this.lblRemindBefore.RequiredField = false;
            this.lblRemindBefore.Size = new System.Drawing.Size(102, 18);
            this.lblRemindBefore.TabIndex = 5;
            this.lblRemindBefore.Text = "Remind Before :";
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
            this.txtRemindBeforeDays.Location = new System.Drawing.Point(154, 27);
            this.txtRemindBeforeDays.Name = "txtRemindBeforeDays";
            this.txtRemindBeforeDays.Size = new System.Drawing.Size(82, 18);
            this.txtRemindBeforeDays.TabIndex = 0;
            this.txtRemindBeforeDays.Text = "0";
            this.txtRemindBeforeDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRemindBeforeDays.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtRemindBeforeDays.WaterMark = null;
            // 
            // chkPassport
            // 
            this.chkPassport.AutoSize = true;
            this.chkPassport.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkPassport.Location = new System.Drawing.Point(49, 63);
            this.chkPassport.Name = "chkPassport";
            this.chkPassport.Size = new System.Drawing.Size(80, 22);
            this.chkPassport.TabIndex = 1;
            this.chkPassport.Text = "Passport";
            this.chkPassport.UseVisualStyleBackColor = true;
            // 
            // chkVisa
            // 
            this.chkVisa.AutoSize = true;
            this.chkVisa.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkVisa.Location = new System.Drawing.Point(135, 63);
            this.chkVisa.Name = "chkVisa";
            this.chkVisa.Size = new System.Drawing.Size(51, 22);
            this.chkVisa.TabIndex = 2;
            this.chkVisa.Text = "Visa";
            this.chkVisa.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 14.25F);
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(349, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(30, 34);
            this.btnClose.TabIndex = 130;
            this.btnClose.TabStop = false;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // chkOtherDocument
            // 
            this.chkOtherDocument.AutoSize = true;
            this.chkOtherDocument.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkOtherDocument.Location = new System.Drawing.Point(192, 63);
            this.chkOtherDocument.Name = "chkOtherDocument";
            this.chkOtherDocument.Size = new System.Drawing.Size(128, 22);
            this.chkOtherDocument.TabIndex = 7;
            this.chkOtherDocument.Text = "Other Document";
            this.chkOtherDocument.UseVisualStyleBackColor = true;
            // 
            // DocumentReminderSettingsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 282);
            this.Controls.Add(this.btnClose1);
            this.Controls.Add(this.grpLoginUser);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.grpReminderSettings);
            this.Controls.Add(this.btnClose);
            this.Name = "DocumentReminderSettingsView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DocumentReminderSettingsView";
            this.Load += new System.EventHandler(this.DocumentReminderSettingsView_Load);
            this.grpLoginUser.ResumeLayout(false);
            this.grpLoginUser.PerformLayout();
            this.grpReminderSettings.ResumeLayout(false);
            this.grpReminderSettings.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atButton btnClose1;
        private atACCFramework.UserControls.atGroupBox grpLoginUser;
        private atACCFramework.UserControls.ComboBoxExt cmbLoginUser;
        private atACCFramework.UserControls.atLabel lblLoginUser;
        private atACCFramework.UserControls.atButton btnSave;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atGroupBox grpReminderSettings;
        private atACCFramework.UserControls.atRadioButton radInactive;
        private atACCFramework.UserControls.atRadioButton radActive;
        private atACCFramework.UserControls.atLabel lblDays;
        private atACCFramework.UserControls.atLabel lblRemindBefore;
        private atACCFramework.UserControls.TextBoxExt txtRemindBeforeDays;
        private atACCFramework.UserControls.atCheckBox chkPassport;
        private atACCFramework.UserControls.atCheckBox chkVisa;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atCheckBox chkOtherDocument;
    }
}