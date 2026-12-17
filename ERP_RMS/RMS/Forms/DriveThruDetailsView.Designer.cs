namespace RMS.Forms
{
    partial class DriveThruDetailsView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DriveThruDetailsView));
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblVehicleName = new System.Windows.Forms.Label();
            this.txtvehicleName = new RMS.Controls.TextBoxEx();
            this.lblVehicleNumber = new System.Windows.Forms.Label();
            this.txtvehicleNo = new RMS.Controls.TextBoxEx();
            this.lblMobileNumber = new System.Windows.Forms.Label();
            this.txtmobileNo = new RMS.Controls.TextBoxEx();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.numKeyBoardPOS1 = new atACCFramework.UserControls.NumKeyBoardPOS();
            this.pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.skyPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlheader
            // 
            resources.ApplyResources(this.pnlheader, "pnlheader");
            this.pnlheader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlheader.Controls.Add(this.pictureBox1);
            this.pnlheader.Controls.Add(this.lbluser);
            this.pnlheader.Controls.Add(this.btnClose);
            this.pnlheader.Name = "pnlheader";
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // lbluser
            // 
            resources.ApplyResources(this.lbluser, "lbluser");
            this.lbluser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lbluser.Name = "lbluser";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.Red;
            this.btnClose.Name = "btnClose";
            this.btnClose.TabStop = false;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblVehicleName
            // 
            resources.ApplyResources(this.lblVehicleName, "lblVehicleName");
            this.lblVehicleName.ForeColor = System.Drawing.Color.Black;
            this.lblVehicleName.Name = "lblVehicleName";
            // 
            // txtvehicleName
            // 
            resources.ApplyResources(this.txtvehicleName, "txtvehicleName");
            this.txtvehicleName.BackColor = System.Drawing.Color.White;
            this.txtvehicleName.Format = null;
            this.txtvehicleName.isAllowNegative = false;
            this.txtvehicleName.isNumeric = false;
            this.txtvehicleName.Name = "txtvehicleName";
            this.txtvehicleName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblVehicleNumber
            // 
            resources.ApplyResources(this.lblVehicleNumber, "lblVehicleNumber");
            this.lblVehicleNumber.ForeColor = System.Drawing.Color.Black;
            this.lblVehicleNumber.Name = "lblVehicleNumber";
            // 
            // txtvehicleNo
            // 
            resources.ApplyResources(this.txtvehicleNo, "txtvehicleNo");
            this.txtvehicleNo.BackColor = System.Drawing.Color.White;
            this.txtvehicleNo.Format = null;
            this.txtvehicleNo.isAllowNegative = false;
            this.txtvehicleNo.isNumeric = false;
            this.txtvehicleNo.Name = "txtvehicleNo";
            this.txtvehicleNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMobileNumber
            // 
            resources.ApplyResources(this.lblMobileNumber, "lblMobileNumber");
            this.lblMobileNumber.ForeColor = System.Drawing.Color.Black;
            this.lblMobileNumber.Name = "lblMobileNumber";
            // 
            // txtmobileNo
            // 
            resources.ApplyResources(this.txtmobileNo, "txtmobileNo");
            this.txtmobileNo.BackColor = System.Drawing.Color.White;
            this.txtmobileNo.Format = null;
            this.txtmobileNo.isAllowNegative = false;
            this.txtmobileNo.isNumeric = false;
            this.txtmobileNo.Name = "txtmobileNo";
            this.txtmobileNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtmobileNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtmobileNo_KeyDown);
            // 
            // skyPanel1
            // 
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.BackColor = System.Drawing.Color.White;
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.numKeyBoardPOS1);
            this.skyPanel1.Controls.Add(this.lblVehicleName);
            this.skyPanel1.Controls.Add(this.txtvehicleName);
            this.skyPanel1.Controls.Add(this.txtvehicleNo);
            this.skyPanel1.Controls.Add(this.lblVehicleNumber);
            this.skyPanel1.Controls.Add(this.txtmobileNo);
            this.skyPanel1.Controls.Add(this.lblMobileNumber);
            this.skyPanel1.Name = "skyPanel1";
            // 
            // numKeyBoardPOS1
            // 
            resources.ApplyResources(this.numKeyBoardPOS1, "numKeyBoardPOS1");
            this.numKeyBoardPOS1.BackColor = System.Drawing.Color.Transparent;
            this.numKeyBoardPOS1.Name = "numKeyBoardPOS1";
            // 
            // DriveThruDetailsView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.skyPanel1);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DriveThruDetailsView";
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.skyPanel1.ResumeLayout(false);
            this.skyPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.Label lbluser;
        public System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblVehicleName;
        private Controls.TextBoxEx txtvehicleName;
        private System.Windows.Forms.Label lblVehicleNumber;
        private Controls.TextBoxEx txtvehicleNo;
        private System.Windows.Forms.Label lblMobileNumber;
        private Controls.TextBoxEx txtmobileNo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Controls.SkyPanel skyPanel1;
        private atACCFramework.UserControls.NumKeyBoardPOS numKeyBoardPOS1;
    }
}