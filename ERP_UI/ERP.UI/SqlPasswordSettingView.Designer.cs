namespace atACC.UI
{
    partial class SqlPasswordSettingView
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
            this.txtPassword = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.txtUserName = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.btnDBManager = new atACCFramework.UserControls.atButton();
            this.btnServerType = new atACCFramework.UserControls.atButton();
            this.btnSqlAuthentication = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.txtCurrentPassword = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.txtCurrentUserName = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.errPvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblHead = new atACCFramework.UserControls.atLabel();
            this.atPanel2 = new atACCFramework.UserControls.atPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlManager = new atACCFramework.UserControls.atPanel();
            this.btnSeparator = new System.Windows.Forms.Button();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPvdr)).BeginInit();
            this.atPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.SystemColors.Window;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.Format = null;
            this.txtPassword.isAllowNegative = false;
            this.txtPassword.isAllowSpecialChar = false;
            this.txtPassword.isNumbersOnly = false;
            this.txtPassword.isNumeric = false;
            this.txtPassword.isReverseSign = false;
            this.txtPassword.isTouchable = false;
            this.txtPassword.Location = new System.Drawing.Point(144, 95);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(300, 18);
            this.txtPassword.TabIndex = 3;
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
            this.txtPassword.WaterMark = null;
            // 
            // atLabel2
            // 
            this.atLabel2.AutoSize = true;
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.atLabel2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.atLabel2.Location = new System.Drawing.Point(64, 95);
            this.atLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            this.atLabel2.Size = new System.Drawing.Size(72, 18);
            this.atLabel2.TabIndex = 6;
            this.atLabel2.Text = "Password :";
            // 
            // txtUserName
            // 
            this.txtUserName.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUserName.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserName.Format = null;
            this.txtUserName.isAllowNegative = false;
            this.txtUserName.isAllowSpecialChar = false;
            this.txtUserName.isNumbersOnly = false;
            this.txtUserName.isNumeric = false;
            this.txtUserName.isReverseSign = false;
            this.txtUserName.isTouchable = false;
            this.txtUserName.Location = new System.Drawing.Point(144, 69);
            this.txtUserName.Margin = new System.Windows.Forms.Padding(4);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(300, 18);
            this.txtUserName.TabIndex = 2;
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
            this.txtUserName.WaterMark = null;
            // 
            // atLabel1
            // 
            this.atLabel1.AutoSize = true;
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.atLabel1.Location = new System.Drawing.Point(56, 69);
            this.atLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            this.atLabel1.Size = new System.Drawing.Size(80, 18);
            this.atLabel1.TabIndex = 4;
            this.atLabel1.Text = "User Name :";
            // 
            // pnlMain
            // 
            this.pnlMain.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.btnDBManager);
            this.pnlMain.Controls.Add(this.btnServerType);
            this.pnlMain.Controls.Add(this.btnSqlAuthentication);
            this.pnlMain.Controls.Add(this.btnOK);
            this.pnlMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMain.Location = new System.Drawing.Point(3, 217);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(548, 43);
            this.pnlMain.TabIndex = 1;
            // 
            // btnDBManager
            // 
            this.btnDBManager.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDBManager.FlatAppearance.BorderSize = 0;
            this.btnDBManager.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDBManager.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDBManager.ForeColor = System.Drawing.Color.White;
            this.btnDBManager.Location = new System.Drawing.Point(450, 2);
            this.btnDBManager.Name = "btnDBManager";
            this.btnDBManager.Size = new System.Drawing.Size(89, 35);
            this.btnDBManager.TabIndex = 23;
            this.btnDBManager.Text = "DB";
            this.btnDBManager.UseVisualStyleBackColor = false;
            this.btnDBManager.Visible = false;
            this.btnDBManager.Click += new System.EventHandler(this.btnDBManager_Click);
            // 
            // btnServerType
            // 
            this.btnServerType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnServerType.FlatAppearance.BorderSize = 0;
            this.btnServerType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServerType.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnServerType.ForeColor = System.Drawing.Color.White;
            this.btnServerType.Location = new System.Drawing.Point(317, 2);
            this.btnServerType.Name = "btnServerType";
            this.btnServerType.Size = new System.Drawing.Size(127, 35);
            this.btnServerType.TabIndex = 22;
            this.btnServerType.Text = "Server Type";
            this.btnServerType.UseVisualStyleBackColor = false;
            this.btnServerType.Visible = false;
            this.btnServerType.Click += new System.EventHandler(this.btnServerType_Click);
            // 
            // btnSqlAuthentication
            // 
            this.btnSqlAuthentication.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSqlAuthentication.FlatAppearance.BorderSize = 0;
            this.btnSqlAuthentication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSqlAuthentication.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.btnSqlAuthentication.ForeColor = System.Drawing.Color.White;
            this.btnSqlAuthentication.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSqlAuthentication.Location = new System.Drawing.Point(122, 2);
            this.btnSqlAuthentication.Name = "btnSqlAuthentication";
            this.btnSqlAuthentication.Size = new System.Drawing.Size(189, 35);
            this.btnSqlAuthentication.TabIndex = 21;
            this.btnSqlAuthentication.Text = "Enable Sql Authentication";
            this.btnSqlAuthentication.UseVisualStyleBackColor = false;
            this.btnSqlAuthentication.Click += new System.EventHandler(this.btnSqlAuthentication_Click);
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOK.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Location = new System.Drawing.Point(9, 2);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(107, 35);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(227, 118);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(121, 35);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Visible = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // txtCurrentPassword
            // 
            this.txtCurrentPassword.BackColor = System.Drawing.SystemColors.Window;
            this.txtCurrentPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCurrentPassword.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurrentPassword.Format = null;
            this.txtCurrentPassword.isAllowNegative = false;
            this.txtCurrentPassword.isAllowSpecialChar = false;
            this.txtCurrentPassword.isNumbersOnly = false;
            this.txtCurrentPassword.isNumeric = false;
            this.txtCurrentPassword.isReverseSign = false;
            this.txtCurrentPassword.isTouchable = false;
            this.txtCurrentPassword.Location = new System.Drawing.Point(144, 41);
            this.txtCurrentPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.Size = new System.Drawing.Size(300, 18);
            this.txtCurrentPassword.TabIndex = 1;
            this.txtCurrentPassword.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCurrentPassword.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCurrentPassword.WaterMark = null;
            // 
            // atLabel3
            // 
            this.atLabel3.AutoSize = true;
            this.atLabel3.Editable = false;
            this.atLabel3.Edited = false;
            this.atLabel3.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.atLabel3.Location = new System.Drawing.Point(16, 41);
            this.atLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            this.atLabel3.Size = new System.Drawing.Size(121, 18);
            this.atLabel3.TabIndex = 13;
            this.atLabel3.Text = "Current Password :";
            // 
            // txtCurrentUserName
            // 
            this.txtCurrentUserName.BackColor = System.Drawing.SystemColors.Window;
            this.txtCurrentUserName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCurrentUserName.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurrentUserName.Format = null;
            this.txtCurrentUserName.isAllowNegative = false;
            this.txtCurrentUserName.isAllowSpecialChar = false;
            this.txtCurrentUserName.isNumbersOnly = false;
            this.txtCurrentUserName.isNumeric = false;
            this.txtCurrentUserName.isReverseSign = false;
            this.txtCurrentUserName.isTouchable = false;
            this.txtCurrentUserName.Location = new System.Drawing.Point(144, 15);
            this.txtCurrentUserName.Margin = new System.Windows.Forms.Padding(4);
            this.txtCurrentUserName.Name = "txtCurrentUserName";
            this.txtCurrentUserName.Size = new System.Drawing.Size(300, 18);
            this.txtCurrentUserName.TabIndex = 0;
            this.txtCurrentUserName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCurrentUserName.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCurrentUserName.WaterMark = null;
            // 
            // atLabel4
            // 
            this.atLabel4.AutoSize = true;
            this.atLabel4.Editable = false;
            this.atLabel4.Edited = false;
            this.atLabel4.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.atLabel4.Location = new System.Drawing.Point(7, 15);
            this.atLabel4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            this.atLabel4.Size = new System.Drawing.Size(129, 18);
            this.atLabel4.TabIndex = 11;
            this.atLabel4.Text = "Current User Name :";
            // 
            // errPvdr
            // 
            this.errPvdr.ContainerControl = this;
            // 
            // lblHead
            // 
            this.lblHead.AutoSize = true;
            this.lblHead.Editable = false;
            this.lblHead.Edited = false;
            this.lblHead.Font = new System.Drawing.Font("Open Sans", 14.25F);
            this.lblHead.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblHead.Location = new System.Drawing.Point(10, 10);
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            this.lblHead.Size = new System.Drawing.Size(223, 26);
            this.lblHead.TabIndex = 0;
            this.lblHead.Text = "SQL Database Manager";
            // 
            // atPanel2
            // 
            this.atPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.atPanel2.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel2.Controls.Add(this.txtPassword);
            this.atPanel2.Controls.Add(this.btnCancel);
            this.atPanel2.Controls.Add(this.atLabel3);
            this.atPanel2.Controls.Add(this.atLabel2);
            this.atPanel2.Controls.Add(this.txtCurrentPassword);
            this.atPanel2.Controls.Add(this.atLabel1);
            this.atPanel2.Controls.Add(this.atLabel4);
            this.atPanel2.Controls.Add(this.txtUserName);
            this.atPanel2.Controls.Add(this.txtCurrentUserName);
            this.atPanel2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.atPanel2.Location = new System.Drawing.Point(3, 46);
            this.atPanel2.Name = "atPanel2";
            this.atPanel2.Size = new System.Drawing.Size(548, 169);
            this.atPanel2.TabIndex = 0;
            this.atPanel2.Paint += new System.Windows.Forms.PaintEventHandler(this.atPanel2_Paint);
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
            this.btnClose.Location = new System.Drawing.Point(523, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(30, 35);
            this.btnClose.TabIndex = 126;
            this.btnClose.TabStop = false;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // pnlManager
            // 
            this.pnlManager.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlManager.BackColor = System.Drawing.SystemColors.Window;
            this.pnlManager.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.pnlManager.Location = new System.Drawing.Point(3, 268);
            this.pnlManager.Name = "pnlManager";
            this.pnlManager.Size = new System.Drawing.Size(548, 267);
            this.pnlManager.TabIndex = 127;
            // 
            // btnSeparator
            // 
            this.btnSeparator.BackColor = System.Drawing.Color.LightGray;
            this.btnSeparator.FlatAppearance.BorderSize = 0;
            this.btnSeparator.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeparator.Location = new System.Drawing.Point(5, 264);
            this.btnSeparator.Name = "btnSeparator";
            this.btnSeparator.Size = new System.Drawing.Size(540, 1);
            this.btnSeparator.TabIndex = 128;
            this.btnSeparator.UseVisualStyleBackColor = false;
            // 
            // SqlPasswordSettingView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(554, 263);
            this.Controls.Add(this.btnSeparator);
            this.Controls.Add(this.pnlManager);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHead);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.atPanel2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SqlPasswordSettingView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SQL Authentication";
            this.Load += new System.EventHandler(this.SqlPasswordSettingView_Load);
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errPvdr)).EndInit();
            this.atPanel2.ResumeLayout(false);
            this.atPanel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.TextBoxExt txtPassword;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.TextBoxExt txtUserName;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.TextBoxExt txtCurrentPassword;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.TextBoxExt txtCurrentUserName;
        private atACCFramework.UserControls.atLabel atLabel4;
        private System.Windows.Forms.ErrorProvider errPvdr;
        private atACCFramework.UserControls.atPanel atPanel2;
        private atACCFramework.UserControls.atLabel lblHead;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atButton btnSqlAuthentication;
        private atACCFramework.UserControls.atButton btnServerType;
        private atACCFramework.UserControls.atButton btnDBManager;
        private atACCFramework.UserControls.atPanel pnlManager;
        private System.Windows.Forms.Button btnSeparator;
    }
}