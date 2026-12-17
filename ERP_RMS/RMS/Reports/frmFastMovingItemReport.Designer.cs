namespace RMS.Reports
{
    partial class frmFastMovingItemReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFastMovingItemReport));
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblHeading = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.lblGroup = new System.Windows.Forms.Label();
            this.btnClearGroup = new System.Windows.Forms.Button();
            this.btnFindGroup = new System.Windows.Forms.Button();
            this.txtGroup = new RMS.Controls.TextBoxEx();
            this.btnClearServiceProvider = new System.Windows.Forms.Button();
            this.btnFindServiceProvider = new System.Windows.Forms.Button();
            this.lblServiceProvider = new System.Windows.Forms.Label();
            this.txtServiceProvider = new RMS.Controls.TextBoxEx();
            this.btnClearKOTType = new System.Windows.Forms.Button();
            this.dtfrom = new System.Windows.Forms.DateTimePicker();
            this.txtkottype = new RMS.Controls.TextBoxEx();
            this.btnKottype = new System.Windows.Forms.Button();
            this.dtto = new System.Windows.Forms.DateTimePicker();
            this.btnclearbranch = new System.Windows.Forms.Button();
            this.txtbranch = new RMS.Controls.TextBoxEx();
            this.btnbranchsearch = new System.Windows.Forms.Button();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.lblKOTType = new System.Windows.Forms.Label();
            this.lblToDate = new System.Windows.Forms.Label();
            this.lblBranch = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.chktime = new RMS.Controls.CheckBoxTouch();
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
            this.pnlheader.Controls.Add(this.lblHeading);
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
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblHeading.Name = "lblHeading";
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
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlFooter.Controls.Add(this.btnPreview);
            this.pnlFooter.Controls.Add(this.btnCancel);
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnPreview
            // 
            resources.ApplyResources(this.btnPreview, "btnPreview");
            this.btnPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnPreview.FlatAppearance.BorderSize = 0;
            this.btnPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.UseVisualStyleBackColor = false;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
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
            this.skyPanel1.Controls.Add(this.label1);
            this.skyPanel1.Controls.Add(this.chktime);
            this.skyPanel1.Controls.Add(this.lblGroup);
            this.skyPanel1.Controls.Add(this.btnClearGroup);
            this.skyPanel1.Controls.Add(this.btnFindGroup);
            this.skyPanel1.Controls.Add(this.txtGroup);
            this.skyPanel1.Controls.Add(this.btnClearServiceProvider);
            this.skyPanel1.Controls.Add(this.btnFindServiceProvider);
            this.skyPanel1.Controls.Add(this.lblServiceProvider);
            this.skyPanel1.Controls.Add(this.txtServiceProvider);
            this.skyPanel1.Controls.Add(this.btnClearKOTType);
            this.skyPanel1.Controls.Add(this.dtfrom);
            this.skyPanel1.Controls.Add(this.txtkottype);
            this.skyPanel1.Controls.Add(this.btnKottype);
            this.skyPanel1.Controls.Add(this.dtto);
            this.skyPanel1.Controls.Add(this.btnclearbranch);
            this.skyPanel1.Controls.Add(this.txtbranch);
            this.skyPanel1.Controls.Add(this.btnbranchsearch);
            this.skyPanel1.Controls.Add(this.lblFromDate);
            this.skyPanel1.Controls.Add(this.lblKOTType);
            this.skyPanel1.Controls.Add(this.lblToDate);
            this.skyPanel1.Controls.Add(this.lblBranch);
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.Name = "skyPanel1";
            // 
            // lblGroup
            // 
            resources.ApplyResources(this.lblGroup, "lblGroup");
            this.lblGroup.ForeColor = System.Drawing.Color.Black;
            this.lblGroup.Name = "lblGroup";
            // 
            // btnClearGroup
            // 
            resources.ApplyResources(this.btnClearGroup, "btnClearGroup");
            this.btnClearGroup.BackColor = System.Drawing.Color.Transparent;
            this.btnClearGroup.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClearGroup.FlatAppearance.BorderSize = 0;
            this.btnClearGroup.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClearGroup.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClearGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClearGroup.Name = "btnClearGroup";
            this.btnClearGroup.TabStop = false;
            this.btnClearGroup.UseVisualStyleBackColor = false;
            this.btnClearGroup.Click += new System.EventHandler(this.btnClearGroup_Click);
            // 
            // btnFindGroup
            // 
            resources.ApplyResources(this.btnFindGroup, "btnFindGroup");
            this.btnFindGroup.BackColor = System.Drawing.Color.Transparent;
            this.btnFindGroup.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnFindGroup.FlatAppearance.BorderSize = 0;
            this.btnFindGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnFindGroup.Name = "btnFindGroup";
            this.btnFindGroup.UseVisualStyleBackColor = false;
            this.btnFindGroup.Click += new System.EventHandler(this.btnFindGroup_Click);
            // 
            // txtGroup
            // 
            resources.ApplyResources(this.txtGroup, "txtGroup");
            this.txtGroup.Format = null;
            this.txtGroup.isAllowNegative = false;
            this.txtGroup.isNumeric = false;
            this.txtGroup.Name = "txtGroup";
            this.txtGroup.ReadOnly = true;
            this.txtGroup.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnClearServiceProvider
            // 
            resources.ApplyResources(this.btnClearServiceProvider, "btnClearServiceProvider");
            this.btnClearServiceProvider.BackColor = System.Drawing.Color.Transparent;
            this.btnClearServiceProvider.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClearServiceProvider.FlatAppearance.BorderSize = 0;
            this.btnClearServiceProvider.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClearServiceProvider.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClearServiceProvider.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClearServiceProvider.Name = "btnClearServiceProvider";
            this.btnClearServiceProvider.TabStop = false;
            this.btnClearServiceProvider.UseVisualStyleBackColor = false;
            // 
            // btnFindServiceProvider
            // 
            resources.ApplyResources(this.btnFindServiceProvider, "btnFindServiceProvider");
            this.btnFindServiceProvider.BackColor = System.Drawing.Color.Transparent;
            this.btnFindServiceProvider.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnFindServiceProvider.FlatAppearance.BorderSize = 0;
            this.btnFindServiceProvider.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnFindServiceProvider.Name = "btnFindServiceProvider";
            this.btnFindServiceProvider.UseVisualStyleBackColor = false;
            this.btnFindServiceProvider.Click += new System.EventHandler(this.btnFindServiceProvider_Click);
            // 
            // lblServiceProvider
            // 
            resources.ApplyResources(this.lblServiceProvider, "lblServiceProvider");
            this.lblServiceProvider.ForeColor = System.Drawing.Color.Black;
            this.lblServiceProvider.Name = "lblServiceProvider";
            // 
            // txtServiceProvider
            // 
            resources.ApplyResources(this.txtServiceProvider, "txtServiceProvider");
            this.txtServiceProvider.Format = null;
            this.txtServiceProvider.isAllowNegative = false;
            this.txtServiceProvider.isNumeric = false;
            this.txtServiceProvider.Name = "txtServiceProvider";
            this.txtServiceProvider.ReadOnly = true;
            this.txtServiceProvider.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnClearKOTType
            // 
            resources.ApplyResources(this.btnClearKOTType, "btnClearKOTType");
            this.btnClearKOTType.BackColor = System.Drawing.Color.Transparent;
            this.btnClearKOTType.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClearKOTType.FlatAppearance.BorderSize = 0;
            this.btnClearKOTType.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClearKOTType.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClearKOTType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClearKOTType.Name = "btnClearKOTType";
            this.btnClearKOTType.TabStop = false;
            this.btnClearKOTType.UseVisualStyleBackColor = false;
            this.btnClearKOTType.Click += new System.EventHandler(this.button1_Click);
            // 
            // dtfrom
            // 
            resources.ApplyResources(this.dtfrom, "dtfrom");
            this.dtfrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtfrom.Name = "dtfrom";
            // 
            // txtkottype
            // 
            resources.ApplyResources(this.txtkottype, "txtkottype");
            this.txtkottype.Format = null;
            this.txtkottype.isAllowNegative = false;
            this.txtkottype.isNumeric = false;
            this.txtkottype.Name = "txtkottype";
            this.txtkottype.ReadOnly = true;
            this.txtkottype.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnKottype
            // 
            resources.ApplyResources(this.btnKottype, "btnKottype");
            this.btnKottype.BackColor = System.Drawing.Color.Transparent;
            this.btnKottype.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnKottype.FlatAppearance.BorderSize = 0;
            this.btnKottype.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnKottype.Name = "btnKottype";
            this.btnKottype.UseVisualStyleBackColor = false;
            this.btnKottype.Click += new System.EventHandler(this.btnKottype_Click);
            // 
            // dtto
            // 
            resources.ApplyResources(this.dtto, "dtto");
            this.dtto.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtto.Name = "dtto";
            // 
            // btnclearbranch
            // 
            resources.ApplyResources(this.btnclearbranch, "btnclearbranch");
            this.btnclearbranch.BackColor = System.Drawing.Color.Transparent;
            this.btnclearbranch.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnclearbranch.FlatAppearance.BorderSize = 0;
            this.btnclearbranch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnclearbranch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnclearbranch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnclearbranch.Name = "btnclearbranch";
            this.btnclearbranch.TabStop = false;
            this.btnclearbranch.UseVisualStyleBackColor = false;
            this.btnclearbranch.Click += new System.EventHandler(this.btnclearbranch_Click);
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
            // lblFromDate
            // 
            resources.ApplyResources(this.lblFromDate, "lblFromDate");
            this.lblFromDate.ForeColor = System.Drawing.Color.Black;
            this.lblFromDate.Name = "lblFromDate";
            // 
            // lblKOTType
            // 
            resources.ApplyResources(this.lblKOTType, "lblKOTType");
            this.lblKOTType.ForeColor = System.Drawing.Color.Black;
            this.lblKOTType.Name = "lblKOTType";
            // 
            // lblToDate
            // 
            resources.ApplyResources(this.lblToDate, "lblToDate");
            this.lblToDate.ForeColor = System.Drawing.Color.Black;
            this.lblToDate.Name = "lblToDate";
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.lblBranch.ForeColor = System.Drawing.Color.Black;
            this.lblBranch.Name = "lblBranch";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // chktime
            // 
            resources.ApplyResources(this.chktime, "chktime");
            this.chktime.Name = "chktime";
            this.chktime.UseVisualStyleBackColor = true;
            this.chktime.CheckedChanged += new System.EventHandler(this.chktime_CheckedChanged);
            // 
            // frmFastMovingItemReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.skyPanel1);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmFastMovingItemReport";
            this.Load += new System.EventHandler(this.SalesReportView_Load);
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
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblHeading;
        public System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Button btnCancel;
        public System.Windows.Forms.Button btnclearbranch;
        private Controls.TextBoxEx txtbranch;
        private System.Windows.Forms.Button btnbranchsearch;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.DateTimePicker dtto;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtfrom;
        public System.Windows.Forms.Button btnClearKOTType;
        private Controls.TextBoxEx txtkottype;
        private System.Windows.Forms.Button btnKottype;
        private System.Windows.Forms.Label lblKOTType;
        private Controls.SkyPanel skyPanel1;
        public System.Windows.Forms.Button btnClearServiceProvider;
        private System.Windows.Forms.Button btnFindServiceProvider;
        private System.Windows.Forms.Label lblServiceProvider;
        private Controls.TextBoxEx txtServiceProvider;
        private System.Windows.Forms.Label lblGroup;
        public System.Windows.Forms.Button btnClearGroup;
        private System.Windows.Forms.Button btnFindGroup;
        private Controls.TextBoxEx txtGroup;
        private System.Windows.Forms.Label label1;
        private Controls.CheckBoxTouch chktime;
    }
}