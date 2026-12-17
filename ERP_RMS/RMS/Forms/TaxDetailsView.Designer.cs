namespace RMS.Forms
{
    partial class TaxDetailsView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TaxDetailsView));
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnOK = new System.Windows.Forms.Button();
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.lbltotvat = new atACCFramework.UserControls.atNumericLabel();
            this.lblvatcap = new System.Windows.Forms.Label();
            this.lblcgst = new atACCFramework.UserControls.atNumericLabel();
            this.lblcgstcap = new System.Windows.Forms.Label();
            this.lblsgst = new atACCFramework.UserControls.atNumericLabel();
            this.lblsgstcap = new System.Windows.Forms.Label();
            this.lbligst = new atACCFramework.UserControls.atNumericLabel();
            this.lbligstcap = new System.Windows.Forms.Label();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.lbltax3 = new atACCFramework.UserControls.atNumericLabel();
            this.lbltax3cap = new System.Windows.Forms.Label();
            this.lbltax2 = new atACCFramework.UserControls.atNumericLabel();
            this.lbltax2cap = new System.Windows.Forms.Label();
            this.lbltax1 = new atACCFramework.UserControls.atNumericLabel();
            this.lbltax1cap = new System.Windows.Forms.Label();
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
            this.pnlFooter.Controls.Add(this.btnOK);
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
            // 
            // lbltotvat
            // 
            resources.ApplyResources(this.lbltotvat, "lbltotvat");
            this.lbltotvat.BackColor = System.Drawing.Color.White;
            this.lbltotvat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotvat.Format = "N2";
            this.lbltotvat.Name = "lbltotvat";
            this.lbltotvat.RequiredField = false;
            this.lbltotvat.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            this.lbltotvat.Click += new System.EventHandler(this.lbltotvat_Click);
            // 
            // lblvatcap
            // 
            resources.ApplyResources(this.lblvatcap, "lblvatcap");
            this.lblvatcap.ForeColor = System.Drawing.Color.Black;
            this.lblvatcap.Name = "lblvatcap";
            this.lblvatcap.Click += new System.EventHandler(this.lblvatcap_Click);
            // 
            // lblcgst
            // 
            resources.ApplyResources(this.lblcgst, "lblcgst");
            this.lblcgst.BackColor = System.Drawing.Color.White;
            this.lblcgst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblcgst.Format = "N2";
            this.lblcgst.Name = "lblcgst";
            this.lblcgst.RequiredField = false;
            this.lblcgst.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            this.lblcgst.Click += new System.EventHandler(this.lblcgst_Click);
            // 
            // lblcgstcap
            // 
            resources.ApplyResources(this.lblcgstcap, "lblcgstcap");
            this.lblcgstcap.ForeColor = System.Drawing.Color.Black;
            this.lblcgstcap.Name = "lblcgstcap";
            this.lblcgstcap.Click += new System.EventHandler(this.lblcgstcap_Click);
            // 
            // lblsgst
            // 
            resources.ApplyResources(this.lblsgst, "lblsgst");
            this.lblsgst.BackColor = System.Drawing.Color.White;
            this.lblsgst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblsgst.Format = "N2";
            this.lblsgst.Name = "lblsgst";
            this.lblsgst.RequiredField = false;
            this.lblsgst.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            this.lblsgst.Click += new System.EventHandler(this.lblsgst_Click);
            // 
            // lblsgstcap
            // 
            resources.ApplyResources(this.lblsgstcap, "lblsgstcap");
            this.lblsgstcap.ForeColor = System.Drawing.Color.Black;
            this.lblsgstcap.Name = "lblsgstcap";
            this.lblsgstcap.Click += new System.EventHandler(this.lblsgstcap_Click);
            // 
            // lbligst
            // 
            resources.ApplyResources(this.lbligst, "lbligst");
            this.lbligst.BackColor = System.Drawing.Color.White;
            this.lbligst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbligst.Format = "N2";
            this.lbligst.Name = "lbligst";
            this.lbligst.RequiredField = false;
            this.lbligst.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            this.lbligst.Click += new System.EventHandler(this.lbligst_Click);
            // 
            // lbligstcap
            // 
            resources.ApplyResources(this.lbligstcap, "lbligstcap");
            this.lbligstcap.ForeColor = System.Drawing.Color.Black;
            this.lbligstcap.Name = "lbligstcap";
            this.lbligstcap.Click += new System.EventHandler(this.lbligstcap_Click);
            // 
            // skyPanel1
            // 
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.lbltax3);
            this.skyPanel1.Controls.Add(this.lbltax3cap);
            this.skyPanel1.Controls.Add(this.lbltax2);
            this.skyPanel1.Controls.Add(this.lbltax2cap);
            this.skyPanel1.Controls.Add(this.lbltax1);
            this.skyPanel1.Controls.Add(this.lbltax1cap);
            this.skyPanel1.Controls.Add(this.lbligst);
            this.skyPanel1.Controls.Add(this.lbltotvat);
            this.skyPanel1.Controls.Add(this.lbligstcap);
            this.skyPanel1.Controls.Add(this.lblvatcap);
            this.skyPanel1.Controls.Add(this.lblsgst);
            this.skyPanel1.Controls.Add(this.lblcgstcap);
            this.skyPanel1.Controls.Add(this.lblsgstcap);
            this.skyPanel1.Controls.Add(this.lblcgst);
            this.skyPanel1.Name = "skyPanel1";
            this.skyPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.skyPanel1_Paint);
            // 
            // lbltax3
            // 
            resources.ApplyResources(this.lbltax3, "lbltax3");
            this.lbltax3.BackColor = System.Drawing.Color.White;
            this.lbltax3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltax3.Format = "N2";
            this.lbltax3.Name = "lbltax3";
            this.lbltax3.RequiredField = false;
            this.lbltax3.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            this.lbltax3.Click += new System.EventHandler(this.atNumericLabel3_Click);
            // 
            // lbltax3cap
            // 
            resources.ApplyResources(this.lbltax3cap, "lbltax3cap");
            this.lbltax3cap.ForeColor = System.Drawing.Color.Black;
            this.lbltax3cap.Name = "lbltax3cap";
            this.lbltax3cap.Click += new System.EventHandler(this.label3_Click);
            // 
            // lbltax2
            // 
            resources.ApplyResources(this.lbltax2, "lbltax2");
            this.lbltax2.BackColor = System.Drawing.Color.White;
            this.lbltax2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltax2.Format = "N2";
            this.lbltax2.Name = "lbltax2";
            this.lbltax2.RequiredField = false;
            this.lbltax2.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            this.lbltax2.Click += new System.EventHandler(this.atNumericLabel2_Click);
            // 
            // lbltax2cap
            // 
            resources.ApplyResources(this.lbltax2cap, "lbltax2cap");
            this.lbltax2cap.ForeColor = System.Drawing.Color.Black;
            this.lbltax2cap.Name = "lbltax2cap";
            this.lbltax2cap.Click += new System.EventHandler(this.label2_Click);
            // 
            // lbltax1
            // 
            resources.ApplyResources(this.lbltax1, "lbltax1");
            this.lbltax1.BackColor = System.Drawing.Color.White;
            this.lbltax1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltax1.Format = "N2";
            this.lbltax1.Name = "lbltax1";
            this.lbltax1.RequiredField = false;
            this.lbltax1.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            this.lbltax1.Click += new System.EventHandler(this.atNumericLabel1_Click);
            // 
            // lbltax1cap
            // 
            resources.ApplyResources(this.lbltax1cap, "lbltax1cap");
            this.lbltax1cap.ForeColor = System.Drawing.Color.Black;
            this.lbltax1cap.Name = "lbltax1cap";
            this.lbltax1cap.Click += new System.EventHandler(this.label1_Click);
            // 
            // TaxDetailsView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlheader);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.skyPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "TaxDetailsView";
            this.pnlFooter.ResumeLayout(false);
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.skyPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.Label lbluser;
        public System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.PictureBox pictureBox1;
        private atACCFramework.UserControls.atNumericLabel lbltotvat;
        private System.Windows.Forms.Label lblvatcap;
        private atACCFramework.UserControls.atNumericLabel lblcgst;
        private System.Windows.Forms.Label lblcgstcap;
        private atACCFramework.UserControls.atNumericLabel lblsgst;
        private System.Windows.Forms.Label lblsgstcap;
        private atACCFramework.UserControls.atNumericLabel lbligst;
        private System.Windows.Forms.Label lbligstcap;
        private Controls.SkyPanel skyPanel1;
        private atACCFramework.UserControls.atNumericLabel lbltax3;
        private System.Windows.Forms.Label lbltax3cap;
        private atACCFramework.UserControls.atNumericLabel lbltax2;
        private System.Windows.Forms.Label lbltax2cap;
        private atACCFramework.UserControls.atNumericLabel lbltax1;
        private System.Windows.Forms.Label lbltax1cap;
    }
}