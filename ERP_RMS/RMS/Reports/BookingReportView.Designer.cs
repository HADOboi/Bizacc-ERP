namespace RMS.Reports
{
    partial class BookingReportView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookingReportView));
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.dtto = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.dtfrom = new System.Windows.Forms.DateTimePicker();
            this.lbltablename = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.skyGroupBox1 = new RMS.Controls.SkyGroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.radInActive = new RMS.Controls.RadioButtonTouch();
            this.radAll = new RMS.Controls.RadioButtonTouch();
            this.label4 = new System.Windows.Forms.Label();
            this.radActive = new RMS.Controls.RadioButtonTouch();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.label7 = new System.Windows.Forms.Label();
            this.chktime = new RMS.Controls.CheckBoxTouch();
            this.btncleartable = new System.Windows.Forms.Button();
            this.btnTable = new System.Windows.Forms.Button();
            this.pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.skyGroupBox1.SuspendLayout();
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
            this.pnlFooter.Controls.Add(this.btnPreview);
            this.pnlFooter.Controls.Add(this.btnCancel);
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
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // dtto
            // 
            resources.ApplyResources(this.dtto, "dtto");
            this.dtto.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtto.Name = "dtto";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // dtfrom
            // 
            resources.ApplyResources(this.dtfrom, "dtfrom");
            this.dtfrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtfrom.Name = "dtfrom";
            // 
            // lbltablename
            // 
            resources.ApplyResources(this.lbltablename, "lbltablename");
            this.lbltablename.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltablename.ForeColor = System.Drawing.Color.Black;
            this.lbltablename.Name = "lbltablename";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // skyGroupBox1
            // 
            resources.ApplyResources(this.skyGroupBox1, "skyGroupBox1");
            this.skyGroupBox1.Controls.Add(this.label5);
            this.skyGroupBox1.Controls.Add(this.label6);
            this.skyGroupBox1.Controls.Add(this.radInActive);
            this.skyGroupBox1.Controls.Add(this.radAll);
            this.skyGroupBox1.Controls.Add(this.label4);
            this.skyGroupBox1.Controls.Add(this.radActive);
            this.skyGroupBox1.Name = "skyGroupBox1";
            this.skyGroupBox1.TabStop = false;
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Name = "label5";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Name = "label6";
            // 
            // radInActive
            // 
            resources.ApplyResources(this.radInActive, "radInActive");
            this.radInActive.Name = "radInActive";
            this.radInActive.UseVisualStyleBackColor = true;
            // 
            // radAll
            // 
            resources.ApplyResources(this.radAll, "radAll");
            this.radAll.Checked = true;
            this.radAll.Name = "radAll";
            this.radAll.TabStop = true;
            this.radAll.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            // 
            // radActive
            // 
            resources.ApplyResources(this.radActive, "radActive");
            this.radActive.Name = "radActive";
            this.radActive.UseVisualStyleBackColor = true;
            // 
            // skyPanel1
            // 
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.label7);
            this.skyPanel1.Controls.Add(this.chktime);
            this.skyPanel1.Controls.Add(this.btncleartable);
            this.skyPanel1.Controls.Add(this.skyGroupBox1);
            this.skyPanel1.Controls.Add(this.dtfrom);
            this.skyPanel1.Controls.Add(this.label1);
            this.skyPanel1.Controls.Add(this.label3);
            this.skyPanel1.Controls.Add(this.lbltablename);
            this.skyPanel1.Controls.Add(this.dtto);
            this.skyPanel1.Controls.Add(this.btnTable);
            this.skyPanel1.Controls.Add(this.label2);
            this.skyPanel1.Name = "skyPanel1";
            this.skyPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.skyPanel1_Paint);
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Name = "label7";
            // 
            // chktime
            // 
            resources.ApplyResources(this.chktime, "chktime");
            this.chktime.Name = "chktime";
            this.chktime.UseVisualStyleBackColor = true;
            this.chktime.CheckedChanged += new System.EventHandler(this.chktime_CheckedChanged);
            // 
            // btncleartable
            // 
            resources.ApplyResources(this.btncleartable, "btncleartable");
            this.btncleartable.BackColor = System.Drawing.Color.Transparent;
            this.btncleartable.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btncleartable.FlatAppearance.BorderSize = 0;
            this.btncleartable.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btncleartable.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btncleartable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btncleartable.Name = "btncleartable";
            this.btncleartable.TabStop = false;
            this.btncleartable.UseVisualStyleBackColor = false;
            this.btncleartable.Click += new System.EventHandler(this.btncleartable_Click);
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
            // BookingReportView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.skyPanel1);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "BookingReportView";
            this.Load += new System.EventHandler(this.BookingReportView_Load);
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.skyGroupBox1.ResumeLayout(false);
            this.skyGroupBox1.PerformLayout();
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
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtto;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtfrom;
        private System.Windows.Forms.Label lbltablename;
        private System.Windows.Forms.Button btnTable;
        private System.Windows.Forms.Label label1;
        private Controls.SkyGroupBox skyGroupBox1;
        private System.Windows.Forms.Label label5;
        private Controls.RadioButtonTouch radAll;
        private System.Windows.Forms.Label label6;
        private Controls.RadioButtonTouch radInActive;
        private System.Windows.Forms.Label label4;
        private Controls.RadioButtonTouch radActive;
        private Controls.SkyPanel skyPanel1;
        public System.Windows.Forms.Button btncleartable;
        private System.Windows.Forms.Label label7;
        private Controls.CheckBoxTouch chktime;
    }
}