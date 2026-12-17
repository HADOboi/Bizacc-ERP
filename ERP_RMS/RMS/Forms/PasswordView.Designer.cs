namespace RMS.Forms
{
    partial class PasswordView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PasswordView));
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.txtpassword = new RMS.Controls.TextBoxEx();
            this.lblCap = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtfinancialperiod = new RMS.Controls.TextBoxEx();
            this.txtbranch = new RMS.Controls.TextBoxEx();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.btnbranchsearch = new System.Windows.Forms.Button();
            this.btnfinancialperiodsearch = new System.Windows.Forms.Button();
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
            // txtpassword
            // 
            resources.ApplyResources(this.txtpassword, "txtpassword");
            this.txtpassword.Format = null;
            this.txtpassword.isAllowNegative = false;
            this.txtpassword.isNumeric = false;
            this.txtpassword.Name = "txtpassword";
            this.txtpassword.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtpassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtpassword_KeyDown);
            // 
            // lblCap
            // 
            resources.ApplyResources(this.lblCap, "lblCap");
            this.lblCap.ForeColor = System.Drawing.Color.Black;
            this.lblCap.Name = "lblCap";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // txtfinancialperiod
            // 
            resources.ApplyResources(this.txtfinancialperiod, "txtfinancialperiod");
            this.txtfinancialperiod.Format = null;
            this.txtfinancialperiod.isAllowNegative = false;
            this.txtfinancialperiod.isNumeric = false;
            this.txtfinancialperiod.Name = "txtfinancialperiod";
            this.txtfinancialperiod.ReadOnly = true;
            this.txtfinancialperiod.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtbranch
            // 
            resources.ApplyResources(this.txtbranch, "txtbranch");
            this.txtbranch.Format = null;
            this.txtbranch.isAllowNegative = false;
            this.txtbranch.isNumeric = false;
            this.txtbranch.Name = "txtbranch";
            this.txtbranch.ReadOnly = true;
            this.txtbranch.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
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
            // skyPanel1
            // 
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.BackColor = System.Drawing.Color.White;
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.txtbranch);
            this.skyPanel1.Controls.Add(this.btnbranchsearch);
            this.skyPanel1.Controls.Add(this.txtpassword);
            this.skyPanel1.Controls.Add(this.lblCap);
            this.skyPanel1.Controls.Add(this.label2);
            this.skyPanel1.Controls.Add(this.label1);
            this.skyPanel1.Controls.Add(this.btnfinancialperiodsearch);
            this.skyPanel1.Controls.Add(this.txtfinancialperiod);
            this.skyPanel1.Name = "skyPanel1";
            // 
            // btnbranchsearch
            // 
            resources.ApplyResources(this.btnbranchsearch, "btnbranchsearch");
            this.btnbranchsearch.BackColor = System.Drawing.Color.Transparent;
            this.btnbranchsearch.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnbranchsearch.FlatAppearance.BorderSize = 0;
            this.btnbranchsearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnbranchsearch.Name = "btnbranchsearch";
            this.btnbranchsearch.UseVisualStyleBackColor = false;
            this.btnbranchsearch.Click += new System.EventHandler(this.btnbranchsearch_Click);
            // 
            // btnfinancialperiodsearch
            // 
            resources.ApplyResources(this.btnfinancialperiodsearch, "btnfinancialperiodsearch");
            this.btnfinancialperiodsearch.BackColor = System.Drawing.Color.Transparent;
            this.btnfinancialperiodsearch.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnfinancialperiodsearch.FlatAppearance.BorderSize = 0;
            this.btnfinancialperiodsearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnfinancialperiodsearch.Name = "btnfinancialperiodsearch";
            this.btnfinancialperiodsearch.UseVisualStyleBackColor = false;
            this.btnfinancialperiodsearch.Click += new System.EventHandler(this.btnfinancialperiodsearch_Click);
            // 
            // PasswordView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.skyPanel1);
            this.Controls.Add(this.pnlheader);
            this.Controls.Add(this.pnlFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PasswordView";
            this.pnlFooter.ResumeLayout(false);
            this.pnlheader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.skyPanel1.ResumeLayout(false);
            this.skyPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private Controls.TextBoxEx txtpassword;
        private System.Windows.Forms.Label lblCap;
        private System.Windows.Forms.Label label1;
        private Controls.TextBoxEx txtfinancialperiod;
        private System.Windows.Forms.Button btnfinancialperiodsearch;
        private System.Windows.Forms.Button btnbranchsearch;
        private Controls.TextBoxEx txtbranch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.Label lbluser;
        public System.Windows.Forms.Button btnClose;
        private Controls.SkyPanel skyPanel1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}