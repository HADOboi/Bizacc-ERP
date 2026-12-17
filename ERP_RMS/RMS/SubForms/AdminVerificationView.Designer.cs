namespace RMS.Forms
{
    partial class AdminVerificationView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminVerificationView));
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.numkeypad = new atACCFramework.UserControls.NumKeyBoardPOS();
            this.txtUserName = new RMS.Controls.TextBoxEx();
            this.txtPassword = new RMS.Controls.TextBoxEx();
            this.atPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            this.SuspendLayout();
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errPrvdr.SetError(this.atLabel1, resources.GetString("atLabel1.Error"));
            this.errPrvdr.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.atLabel1, ((int)(resources.GetObject("atLabel1.IconPadding"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.errPrvdr.SetError(this.atLabel4, resources.GetString("atLabel4.Error"));
            this.errPrvdr.SetIconAlignment(this.atLabel4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel4.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.atLabel4, ((int)(resources.GetObject("atLabel4.IconPadding"))));
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.errPrvdr.SetError(this.atLabel5, resources.GetString("atLabel5.Error"));
            this.errPrvdr.SetIconAlignment(this.atLabel5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel5.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.atLabel5, ((int)(resources.GetObject("atLabel5.IconPadding"))));
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // atPanel1
            // 
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.btnCancel);
            this.atPanel1.Controls.Add(this.btnOK);
            this.errPrvdr.SetError(this.atPanel1, resources.GetString("atPanel1.Error"));
            this.errPrvdr.SetIconAlignment(this.atPanel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel1.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.atPanel1, ((int)(resources.GetObject("atPanel1.IconPadding"))));
            this.atPanel1.Name = "atPanel1";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errPrvdr.SetError(this.btnCancel, resources.GetString("btnCancel.Error"));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.errPrvdr.SetIconAlignment(this.btnCancel, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCancel.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.btnCancel, ((int)(resources.GetObject("btnCancel.IconPadding"))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errPrvdr.SetError(this.btnOK, resources.GetString("btnOK.Error"));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.errPrvdr.SetIconAlignment(this.btnOK, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnOK.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.btnOK, ((int)(resources.GetObject("btnOK.IconPadding"))));
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            resources.ApplyResources(this.errPrvdr, "errPrvdr");
            // 
            // numkeypad
            // 
            resources.ApplyResources(this.numkeypad, "numkeypad");
            this.numkeypad.BackColor = System.Drawing.Color.Transparent;
            this.errPrvdr.SetError(this.numkeypad, resources.GetString("numkeypad.Error"));
            this.errPrvdr.SetIconAlignment(this.numkeypad, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("numkeypad.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.numkeypad, ((int)(resources.GetObject("numkeypad.IconPadding"))));
            this.numkeypad.Name = "numkeypad";
            // 
            // txtUserName
            // 
            resources.ApplyResources(this.txtUserName, "txtUserName");
            this.errPrvdr.SetError(this.txtUserName, resources.GetString("txtUserName.Error"));
            this.txtUserName.Format = null;
            this.errPrvdr.SetIconAlignment(this.txtUserName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtUserName.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.txtUserName, ((int)(resources.GetObject("txtUserName.IconPadding"))));
            this.txtUserName.isAllowNegative = false;
            this.txtUserName.isNumeric = false;
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtPassword
            // 
            resources.ApplyResources(this.txtPassword, "txtPassword");
            this.errPrvdr.SetError(this.txtPassword, resources.GetString("txtPassword.Error"));
            this.txtPassword.Format = null;
            this.errPrvdr.SetIconAlignment(this.txtPassword, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtPassword.IconAlignment"))));
            this.errPrvdr.SetIconPadding(this.txtPassword, ((int)(resources.GetObject("txtPassword.IconPadding"))));
            this.txtPassword.isAllowNegative = false;
            this.txtPassword.isNumeric = false;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // AdminVerificationView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUserName);
            this.Controls.Add(this.numkeypad);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.atPanel1);
            this.Controls.Add(this.atLabel4);
            this.Controls.Add(this.atLabel5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "AdminVerificationView";
            this.atPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.atPanel atPanel1;
        private System.Windows.Forms.ErrorProvider errPrvdr;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.NumKeyBoardPOS numkeypad;
        private Controls.TextBoxEx txtPassword;
        private Controls.TextBoxEx txtUserName;
    }
}