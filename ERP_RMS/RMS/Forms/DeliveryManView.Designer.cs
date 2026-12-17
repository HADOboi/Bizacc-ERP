namespace RMS.Forms
{
    partial class DeliveryManView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DeliveryManView));
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnclose2 = new System.Windows.Forms.Button();
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblAddress1 = new System.Windows.Forms.Label();
            this.lblAddress2 = new System.Windows.Forms.Label();
            this.lblAddress3 = new System.Windows.Forms.Label();
            this.lblCity = new System.Windows.Forms.Label();
            this.lblPostalCode = new System.Windows.Forms.Label();
            this.lblTelephone = new System.Windows.Forms.Label();
            this.lblMobile = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.imgwaiterimage = new RMS.Controls.SkyAttachFrame();
            this.txtemail = new RMS.Controls.TextBoxEx();
            this.txtmobile = new RMS.Controls.TextBoxEx();
            this.txttelephone = new RMS.Controls.TextBoxEx();
            this.txtpostalcode = new RMS.Controls.TextBoxEx();
            this.txtcity = new RMS.Controls.TextBoxEx();
            this.txtaddress3 = new RMS.Controls.TextBoxEx();
            this.txtaddress2 = new RMS.Controls.TextBoxEx();
            this.txtaddress1 = new RMS.Controls.TextBoxEx();
            this.txtDescription = new RMS.Controls.TextBoxEx();
            this.txtdeliverymanCode = new RMS.Controls.TextBoxEx();
            this.txtdeliverymanName = new RMS.Controls.TextBoxEx();
            this.lblActive = new System.Windows.Forms.Label();
            this.chkactive = new RMS.Controls.CheckBoxTouch();
            this.lblState = new System.Windows.Forms.Label();
            this.txtstate = new RMS.Controls.TextBoxEx();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.pnlFooter.SuspendLayout();
            this.pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.skyPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlFooter.Controls.Add(this.btnSearch);
            this.pnlFooter.Controls.Add(this.btnNew);
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.btnDelete);
            this.pnlFooter.Controls.Add(this.btnclose2);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnNew
            // 
            resources.ApplyResources(this.btnNew, "btnNew");
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnNew.Name = "btnNew";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            resources.ApplyResources(this.btnDelete, "btnDelete");
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnclose2
            // 
            resources.ApplyResources(this.btnclose2, "btnclose2");
            this.btnclose2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnclose2.FlatAppearance.BorderSize = 0;
            this.btnclose2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnclose2.Name = "btnclose2";
            this.btnclose2.UseVisualStyleBackColor = false;
            this.btnclose2.Click += new System.EventHandler(this.btnclose2_Click);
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
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.lblName.ForeColor = System.Drawing.Color.Black;
            this.lblName.Name = "lblName";
            // 
            // lblCode
            // 
            resources.ApplyResources(this.lblCode, "lblCode");
            this.lblCode.ForeColor = System.Drawing.Color.Black;
            this.lblCode.Name = "lblCode";
            // 
            // lblDescription
            // 
            resources.ApplyResources(this.lblDescription, "lblDescription");
            this.lblDescription.ForeColor = System.Drawing.Color.Black;
            this.lblDescription.Name = "lblDescription";
            // 
            // lblAddress1
            // 
            resources.ApplyResources(this.lblAddress1, "lblAddress1");
            this.lblAddress1.ForeColor = System.Drawing.Color.Black;
            this.lblAddress1.Name = "lblAddress1";
            // 
            // lblAddress2
            // 
            resources.ApplyResources(this.lblAddress2, "lblAddress2");
            this.lblAddress2.ForeColor = System.Drawing.Color.Black;
            this.lblAddress2.Name = "lblAddress2";
            // 
            // lblAddress3
            // 
            resources.ApplyResources(this.lblAddress3, "lblAddress3");
            this.lblAddress3.ForeColor = System.Drawing.Color.Black;
            this.lblAddress3.Name = "lblAddress3";
            // 
            // lblCity
            // 
            resources.ApplyResources(this.lblCity, "lblCity");
            this.lblCity.ForeColor = System.Drawing.Color.Black;
            this.lblCity.Name = "lblCity";
            // 
            // lblPostalCode
            // 
            resources.ApplyResources(this.lblPostalCode, "lblPostalCode");
            this.lblPostalCode.ForeColor = System.Drawing.Color.Black;
            this.lblPostalCode.Name = "lblPostalCode";
            // 
            // lblTelephone
            // 
            resources.ApplyResources(this.lblTelephone, "lblTelephone");
            this.lblTelephone.ForeColor = System.Drawing.Color.Black;
            this.lblTelephone.Name = "lblTelephone";
            // 
            // lblMobile
            // 
            resources.ApplyResources(this.lblMobile, "lblMobile");
            this.lblMobile.ForeColor = System.Drawing.Color.Black;
            this.lblMobile.Name = "lblMobile";
            // 
            // lblEmail
            // 
            resources.ApplyResources(this.lblEmail, "lblEmail");
            this.lblEmail.ForeColor = System.Drawing.Color.Black;
            this.lblEmail.Name = "lblEmail";
            // 
            // imgwaiterimage
            // 
            resources.ApplyResources(this.imgwaiterimage, "imgwaiterimage");
            this.imgwaiterimage.AllowDrop = true;
            this.imgwaiterimage.BackColor = System.Drawing.Color.Transparent;
            this.imgwaiterimage.CurrentImage = null;
            this.imgwaiterimage.ImageData = null;
            this.imgwaiterimage.Name = "imgwaiterimage";
            // 
            // txtemail
            // 
            resources.ApplyResources(this.txtemail, "txtemail");
            this.txtemail.Format = null;
            this.txtemail.isAllowNegative = false;
            this.txtemail.isNumeric = false;
            this.txtemail.Name = "txtemail";
            this.txtemail.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtemail.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtemail_KeyDown);
            // 
            // txtmobile
            // 
            resources.ApplyResources(this.txtmobile, "txtmobile");
            this.txtmobile.Format = null;
            this.txtmobile.isAllowNegative = false;
            this.txtmobile.isNumeric = false;
            this.txtmobile.Name = "txtmobile";
            this.txtmobile.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txttelephone
            // 
            resources.ApplyResources(this.txttelephone, "txttelephone");
            this.txttelephone.Format = null;
            this.txttelephone.isAllowNegative = false;
            this.txttelephone.isNumeric = false;
            this.txttelephone.Name = "txttelephone";
            this.txttelephone.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtpostalcode
            // 
            resources.ApplyResources(this.txtpostalcode, "txtpostalcode");
            this.txtpostalcode.Format = null;
            this.txtpostalcode.isAllowNegative = false;
            this.txtpostalcode.isNumeric = false;
            this.txtpostalcode.Name = "txtpostalcode";
            this.txtpostalcode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtcity
            // 
            resources.ApplyResources(this.txtcity, "txtcity");
            this.txtcity.Format = null;
            this.txtcity.isAllowNegative = false;
            this.txtcity.isNumeric = false;
            this.txtcity.Name = "txtcity";
            this.txtcity.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtaddress3
            // 
            resources.ApplyResources(this.txtaddress3, "txtaddress3");
            this.txtaddress3.Format = null;
            this.txtaddress3.isAllowNegative = false;
            this.txtaddress3.isNumeric = false;
            this.txtaddress3.Name = "txtaddress3";
            this.txtaddress3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtaddress2
            // 
            resources.ApplyResources(this.txtaddress2, "txtaddress2");
            this.txtaddress2.Format = null;
            this.txtaddress2.isAllowNegative = false;
            this.txtaddress2.isNumeric = false;
            this.txtaddress2.Name = "txtaddress2";
            this.txtaddress2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtaddress1
            // 
            resources.ApplyResources(this.txtaddress1, "txtaddress1");
            this.txtaddress1.Format = null;
            this.txtaddress1.isAllowNegative = false;
            this.txtaddress1.isNumeric = false;
            this.txtaddress1.Name = "txtaddress1";
            this.txtaddress1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtDescription
            // 
            resources.ApplyResources(this.txtDescription, "txtDescription");
            this.txtDescription.Format = null;
            this.txtDescription.isAllowNegative = false;
            this.txtDescription.isNumeric = false;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtdeliverymanCode
            // 
            resources.ApplyResources(this.txtdeliverymanCode, "txtdeliverymanCode");
            this.txtdeliverymanCode.BackColor = System.Drawing.Color.White;
            this.txtdeliverymanCode.Format = null;
            this.txtdeliverymanCode.isAllowNegative = false;
            this.txtdeliverymanCode.isNumeric = false;
            this.txtdeliverymanCode.Name = "txtdeliverymanCode";
            this.txtdeliverymanCode.ReadOnly = true;
            this.txtdeliverymanCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtdeliverymanName
            // 
            resources.ApplyResources(this.txtdeliverymanName, "txtdeliverymanName");
            this.txtdeliverymanName.Format = null;
            this.txtdeliverymanName.isAllowNegative = false;
            this.txtdeliverymanName.isNumeric = false;
            this.txtdeliverymanName.Name = "txtdeliverymanName";
            this.txtdeliverymanName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblActive
            // 
            resources.ApplyResources(this.lblActive, "lblActive");
            this.lblActive.ForeColor = System.Drawing.Color.Black;
            this.lblActive.Name = "lblActive";
            // 
            // chkactive
            // 
            resources.ApplyResources(this.chkactive, "chkactive");
            this.chkactive.Name = "chkactive";
            this.chkactive.UseVisualStyleBackColor = true;
            // 
            // lblState
            // 
            resources.ApplyResources(this.lblState, "lblState");
            this.lblState.ForeColor = System.Drawing.Color.Black;
            this.lblState.Name = "lblState";
            // 
            // txtstate
            // 
            resources.ApplyResources(this.txtstate, "txtstate");
            this.txtstate.Format = null;
            this.txtstate.isAllowNegative = false;
            this.txtstate.isNumeric = false;
            this.txtstate.Name = "txtstate";
            this.txtstate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtstate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtstate_KeyDown);
            // 
            // skyPanel1
            // 
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.lblActive);
            this.skyPanel1.Controls.Add(this.lblState);
            this.skyPanel1.Controls.Add(this.imgwaiterimage);
            this.skyPanel1.Controls.Add(this.txtstate);
            this.skyPanel1.Controls.Add(this.lblName);
            this.skyPanel1.Controls.Add(this.txtdeliverymanName);
            this.skyPanel1.Controls.Add(this.chkactive);
            this.skyPanel1.Controls.Add(this.lblCode);
            this.skyPanel1.Controls.Add(this.txtdeliverymanCode);
            this.skyPanel1.Controls.Add(this.lblEmail);
            this.skyPanel1.Controls.Add(this.lblDescription);
            this.skyPanel1.Controls.Add(this.txtemail);
            this.skyPanel1.Controls.Add(this.txtDescription);
            this.skyPanel1.Controls.Add(this.lblMobile);
            this.skyPanel1.Controls.Add(this.lblAddress1);
            this.skyPanel1.Controls.Add(this.txtmobile);
            this.skyPanel1.Controls.Add(this.txtaddress1);
            this.skyPanel1.Controls.Add(this.lblTelephone);
            this.skyPanel1.Controls.Add(this.lblAddress2);
            this.skyPanel1.Controls.Add(this.txttelephone);
            this.skyPanel1.Controls.Add(this.txtaddress2);
            this.skyPanel1.Controls.Add(this.lblPostalCode);
            this.skyPanel1.Controls.Add(this.lblAddress3);
            this.skyPanel1.Controls.Add(this.txtpostalcode);
            this.skyPanel1.Controls.Add(this.txtaddress3);
            this.skyPanel1.Controls.Add(this.txtcity);
            this.skyPanel1.Controls.Add(this.lblCity);
            this.skyPanel1.Name = "skyPanel1";
            // 
            // DeliveryManView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.skyPanel1);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DeliveryManView";
            this.Load += new System.EventHandler(this.WaiterView_Load);
            this.pnlFooter.ResumeLayout(false);
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.skyPanel1.ResumeLayout(false);
            this.skyPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnclose2;
        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.Label lbluser;
        public System.Windows.Forms.Button btnClose;
        private Controls.TextBoxEx txtdeliverymanName;
        private System.Windows.Forms.Label lblName;
        private Controls.TextBoxEx txtdeliverymanCode;
        private System.Windows.Forms.Label lblCode;
        private Controls.TextBoxEx txtDescription;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Button btnSearch;
        private Controls.TextBoxEx txtaddress1;
        private System.Windows.Forms.Label lblAddress1;
        private Controls.TextBoxEx txtaddress2;
        private System.Windows.Forms.Label lblAddress2;
        private Controls.TextBoxEx txtaddress3;
        private System.Windows.Forms.Label lblAddress3;
        private Controls.TextBoxEx txtcity;
        private System.Windows.Forms.Label lblCity;
        private Controls.TextBoxEx txtpostalcode;
        private System.Windows.Forms.Label lblPostalCode;
        private System.Windows.Forms.Label lblTelephone;
        private Controls.TextBoxEx txttelephone;
        private System.Windows.Forms.Label lblMobile;
        private Controls.TextBoxEx txtmobile;
        private System.Windows.Forms.Label lblEmail;
        private Controls.TextBoxEx txtemail;
        private Controls.SkyAttachFrame imgwaiterimage;
        private System.Windows.Forms.Label lblActive;
        private Controls.CheckBoxTouch chkactive;
        private System.Windows.Forms.Label lblState;
        private Controls.TextBoxEx txtstate;
        private Controls.SkyPanel skyPanel1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}