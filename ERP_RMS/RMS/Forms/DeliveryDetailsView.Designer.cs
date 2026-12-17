namespace RMS.Forms
{
    partial class DeliveryDetailsView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DeliveryDetailsView));
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.label7 = new System.Windows.Forms.Label();
            this.txtflat = new RMS.Controls.TextBoxEx();
            this.label6 = new System.Windows.Forms.Label();
            this.txtbuilding = new RMS.Controls.TextBoxEx();
            this.label5 = new System.Windows.Forms.Label();
            this.txtroad = new RMS.Controls.TextBoxEx();
            this.btnSearch = new System.Windows.Forms.Button();
            this.numKeyBoardPOS1 = new atACCFramework.UserControls.NumKeyBoardPOS();
            this.label1 = new System.Windows.Forms.Label();
            this.txtcustomerName = new RMS.Controls.TextBoxEx();
            this.txtmobileNumber = new RMS.Controls.TextBoxEx();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtLocation = new RMS.Controls.TextBoxEx();
            this.txtAddress = new RMS.Controls.TextBoxEx();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.skyPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlheader
            // 
            this.pnlheader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlheader.Controls.Add(this.pictureBox1);
            this.pnlheader.Controls.Add(this.lbluser);
            this.pnlheader.Controls.Add(this.btnClose);
            resources.ApplyResources(this.pnlheader, "pnlheader");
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
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Controls.Add(this.btnCancel);
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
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
            // skyPanel1
            // 
            this.skyPanel1.BackColor = System.Drawing.Color.White;
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.label7);
            this.skyPanel1.Controls.Add(this.txtflat);
            this.skyPanel1.Controls.Add(this.label6);
            this.skyPanel1.Controls.Add(this.txtbuilding);
            this.skyPanel1.Controls.Add(this.label5);
            this.skyPanel1.Controls.Add(this.txtroad);
            this.skyPanel1.Controls.Add(this.btnSearch);
            this.skyPanel1.Controls.Add(this.numKeyBoardPOS1);
            this.skyPanel1.Controls.Add(this.label1);
            this.skyPanel1.Controls.Add(this.txtcustomerName);
            this.skyPanel1.Controls.Add(this.txtmobileNumber);
            this.skyPanel1.Controls.Add(this.label2);
            this.skyPanel1.Controls.Add(this.label4);
            this.skyPanel1.Controls.Add(this.txtLocation);
            this.skyPanel1.Controls.Add(this.txtAddress);
            this.skyPanel1.Controls.Add(this.label3);
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.Name = "skyPanel1";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Name = "label7";
            // 
            // txtflat
            // 
            this.txtflat.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.txtflat, "txtflat");
            this.txtflat.Format = null;
            this.txtflat.isAllowNegative = false;
            this.txtflat.isNumeric = false;
            this.txtflat.Name = "txtflat";
            this.txtflat.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Name = "label6";
            // 
            // txtbuilding
            // 
            this.txtbuilding.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.txtbuilding, "txtbuilding");
            this.txtbuilding.Format = null;
            this.txtbuilding.isAllowNegative = false;
            this.txtbuilding.isNumeric = false;
            this.txtbuilding.Name = "txtbuilding";
            this.txtbuilding.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Name = "label5";
            // 
            // txtroad
            // 
            this.txtroad.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.txtroad, "txtroad");
            this.txtroad.Format = null;
            this.txtroad.isAllowNegative = false;
            this.txtroad.isNumeric = false;
            this.txtroad.Name = "txtroad";
            this.txtroad.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.BackColor = System.Drawing.Color.Transparent;
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // numKeyBoardPOS1
            // 
            this.numKeyBoardPOS1.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.numKeyBoardPOS1, "numKeyBoardPOS1");
            this.numKeyBoardPOS1.Name = "numKeyBoardPOS1";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // txtcustomerName
            // 
            this.txtcustomerName.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.txtcustomerName, "txtcustomerName");
            this.txtcustomerName.Format = null;
            this.txtcustomerName.isAllowNegative = false;
            this.txtcustomerName.isNumeric = false;
            this.txtcustomerName.Name = "txtcustomerName";
            this.txtcustomerName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtmobileNumber
            // 
            this.txtmobileNumber.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.txtmobileNumber, "txtmobileNumber");
            this.txtmobileNumber.Format = null;
            this.txtmobileNumber.isAllowNegative = false;
            this.txtmobileNumber.isNumeric = false;
            this.txtmobileNumber.Name = "txtmobileNumber";
            this.txtmobileNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtmobileNumber.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtmobileNumber_KeyDown);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            // 
            // txtLocation
            // 
            this.txtLocation.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.txtLocation, "txtLocation");
            this.txtLocation.Format = null;
            this.txtLocation.isAllowNegative = false;
            this.txtLocation.isNumeric = false;
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtAddress
            // 
            this.txtAddress.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.txtAddress, "txtAddress");
            this.txtAddress.Format = null;
            this.txtAddress.isAllowNegative = false;
            this.txtAddress.isNumeric = false;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // DeliveryDetailsView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.skyPanel1);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DeliveryDetailsView";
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
        private System.Windows.Forms.Label label1;
        private Controls.TextBoxEx txtcustomerName;
        private System.Windows.Forms.Label label2;
        private Controls.TextBoxEx txtmobileNumber;
        private System.Windows.Forms.Label label3;
        private Controls.TextBoxEx txtLocation;
        private System.Windows.Forms.Label label4;
        private Controls.TextBoxEx txtAddress;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Controls.SkyPanel skyPanel1;
        private atACCFramework.UserControls.NumKeyBoardPOS numKeyBoardPOS1;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label7;
        private Controls.TextBoxEx txtflat;
        private System.Windows.Forms.Label label6;
        private Controls.TextBoxEx txtbuilding;
        private System.Windows.Forms.Label label5;
        private Controls.TextBoxEx txtroad;
    }
}