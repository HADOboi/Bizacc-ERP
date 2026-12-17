namespace RMS.Forms
{
    partial class BookingView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookingView));
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnclose2 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lbltablename = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtnoofguests = new atACCFramework.UserControls.TextBoxExt();
            this.chkactive = new RMS.Controls.CheckBoxTouch();
            this.dtvoucherdate = new RMS.Controls.SkyDateTimePicker();
            this.txtVoucherNo = new RMS.Controls.TextBoxEx();
            this.dtbookingdate = new RMS.Controls.SkyDateTimePicker();
            this.txtemail = new RMS.Controls.TextBoxEx();
            this.txtmobile = new RMS.Controls.TextBoxEx();
            this.txtcustomername = new RMS.Controls.TextBoxEx();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.btnTable = new System.Windows.Forms.Button();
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
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Name = "label12";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Name = "label11";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Name = "label7";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Name = "label8";
            // 
            // lbltablename
            // 
            resources.ApplyResources(this.lbltablename, "lbltablename");
            this.lbltablename.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltablename.ForeColor = System.Drawing.Color.Black;
            this.lbltablename.Name = "lbltablename";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Name = "label10";
            // 
            // txtnoofguests
            // 
            resources.ApplyResources(this.txtnoofguests, "txtnoofguests");
            this.txtnoofguests.BackColor = System.Drawing.SystemColors.Window;
            this.txtnoofguests.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtnoofguests.ForeColor = System.Drawing.Color.Gray;
            this.txtnoofguests.Format = null;
            this.txtnoofguests.isAllowNegative = false;
            this.txtnoofguests.isAllowSpecialChar = false;
            this.txtnoofguests.isNumbersOnly = false;
            this.txtnoofguests.isNumeric = true;
            this.txtnoofguests.isTouchable = true;
            this.txtnoofguests.Name = "txtnoofguests";
            this.txtnoofguests.ReadOnly = true;
            this.txtnoofguests.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // chkactive
            // 
            resources.ApplyResources(this.chkactive, "chkactive");
            this.chkactive.Name = "chkactive";
            this.chkactive.UseVisualStyleBackColor = true;
            // 
            // dtvoucherdate
            // 
            resources.ApplyResources(this.dtvoucherdate, "dtvoucherdate");
            this.dtvoucherdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtvoucherdate.Name = "dtvoucherdate";
            // 
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.Format = null;
            this.txtVoucherNo.isAllowNegative = false;
            this.txtVoucherNo.isNumeric = false;
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // dtbookingdate
            // 
            resources.ApplyResources(this.dtbookingdate, "dtbookingdate");
            this.dtbookingdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtbookingdate.Name = "dtbookingdate";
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
            // txtcustomername
            // 
            resources.ApplyResources(this.txtcustomername, "txtcustomername");
            this.txtcustomername.Format = null;
            this.txtcustomername.isAllowNegative = false;
            this.txtcustomername.isNumeric = false;
            this.txtcustomername.Name = "txtcustomername";
            this.txtcustomername.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // skyPanel1
            // 
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.label7);
            this.skyPanel1.Controls.Add(this.txtnoofguests);
            this.skyPanel1.Controls.Add(this.txtcustomername);
            this.skyPanel1.Controls.Add(this.label10);
            this.skyPanel1.Controls.Add(this.label2);
            this.skyPanel1.Controls.Add(this.chkactive);
            this.skyPanel1.Controls.Add(this.txtmobile);
            this.skyPanel1.Controls.Add(this.label4);
            this.skyPanel1.Controls.Add(this.label11);
            this.skyPanel1.Controls.Add(this.label3);
            this.skyPanel1.Controls.Add(this.txtemail);
            this.skyPanel1.Controls.Add(this.lbltablename);
            this.skyPanel1.Controls.Add(this.label12);
            this.skyPanel1.Controls.Add(this.btnTable);
            this.skyPanel1.Controls.Add(this.dtbookingdate);
            this.skyPanel1.Controls.Add(this.label8);
            this.skyPanel1.Controls.Add(this.label1);
            this.skyPanel1.Controls.Add(this.dtvoucherdate);
            this.skyPanel1.Controls.Add(this.txtVoucherNo);
            this.skyPanel1.Name = "skyPanel1";
            // 
            // btnTable
            // 
            resources.ApplyResources(this.btnTable, "btnTable");
            this.btnTable.BackColor = System.Drawing.Color.Transparent;
            this.btnTable.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnTable.FlatAppearance.BorderSize = 0;
            this.btnTable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnTable.Name = "btnTable";
            this.btnTable.UseVisualStyleBackColor = false;
            this.btnTable.Click += new System.EventHandler(this.btnTable_Click);
            // 
            // BookingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.skyPanel1);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "BookingView";
            this.Load += new System.EventHandler(this.BookingView_Load);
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
        private System.Windows.Forms.Label lbluser;
        public System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnclose2;
        private System.Windows.Forms.Label label2;
        private Controls.TextBoxEx txtcustomername;
        private System.Windows.Forms.Label label12;
        private Controls.TextBoxEx txtemail;
        private System.Windows.Forms.Label label11;
        private Controls.TextBoxEx txtmobile;
        private System.Windows.Forms.Label label1;
        private Controls.SkyDateTimePicker dtbookingdate;
        private System.Windows.Forms.Label label7;
        private Controls.TextBoxEx txtVoucherNo;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label8;
        private Controls.SkyDateTimePicker dtvoucherdate;
        private System.Windows.Forms.Button btnTable;
        private System.Windows.Forms.Label lbltablename;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label10;
        private Controls.CheckBoxTouch chkactive;
        private atACCFramework.UserControls.TextBoxExt txtnoofguests;
        private Controls.SkyPanel skyPanel1;
    }
}