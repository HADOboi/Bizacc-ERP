namespace RMS.SubForms
{
    partial class SearchBookingView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SearchBookingView));
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtsearch = new RMS.Controls.TextBoxEx();
            this.dtto = new RMS.Controls.SkyDateTimePicker();
            this.dtfrom = new RMS.Controls.SkyDateTimePicker();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.skyGroupBox1 = new RMS.Controls.SkyGroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.radInActive = new RMS.Controls.RadioButtonTouch();
            this.label4 = new System.Windows.Forms.Label();
            this.radActive = new RMS.Controls.RadioButtonTouch();
            this.radAll = new RMS.Controls.RadioButtonTouch();
            this.lstbills = new System.Windows.Forms.ListView();
            this.hdid = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrVoucherNo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrVoucherDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrCustomerName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrBookingDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrTable = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnlfooter = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.skyPanel1.SuspendLayout();
            this.skyGroupBox1.SuspendLayout();
            this.pnlfooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblcaption
            // 
            resources.ApplyResources(this.lblcaption, "lblcaption");
            this.lblcaption.ForeColor = System.Drawing.Color.White;
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            // 
            // btnMaximize
            // 
            resources.ApplyResources(this.btnMaximize, "btnMaximize");
            this.btnMaximize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            // 
            // btnMinimize
            // 
            resources.ApplyResources(this.btnMinimize, "btnMinimize");
            this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // txtsearch
            // 
            resources.ApplyResources(this.txtsearch, "txtsearch");
            this.txtsearch.Format = null;
            this.txtsearch.isAllowNegative = false;
            this.txtsearch.isNumeric = false;
            this.txtsearch.Name = "txtsearch";
            this.txtsearch.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtsearch.TextChanged += new System.EventHandler(this.txtsearch_TextChanged);
            // 
            // dtto
            // 
            resources.ApplyResources(this.dtto, "dtto");
            this.dtto.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtto.Name = "dtto";
            this.dtto.ValueChanged += new System.EventHandler(this.dtto_ValueChanged);
            // 
            // dtfrom
            // 
            resources.ApplyResources(this.dtfrom, "dtfrom");
            this.dtfrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtfrom.Name = "dtfrom";
            this.dtfrom.ValueChanged += new System.EventHandler(this.dtfrom_ValueChanged);
            // 
            // skyPanel1
            // 
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.skyGroupBox1);
            this.skyPanel1.Controls.Add(this.label3);
            this.skyPanel1.Controls.Add(this.dtfrom);
            this.skyPanel1.Controls.Add(this.dtto);
            this.skyPanel1.Controls.Add(this.label2);
            this.skyPanel1.Controls.Add(this.txtsearch);
            this.skyPanel1.Controls.Add(this.label1);
            this.skyPanel1.Name = "skyPanel1";
            // 
            // skyGroupBox1
            // 
            resources.ApplyResources(this.skyGroupBox1, "skyGroupBox1");
            this.skyGroupBox1.Controls.Add(this.label5);
            this.skyGroupBox1.Controls.Add(this.label6);
            this.skyGroupBox1.Controls.Add(this.radInActive);
            this.skyGroupBox1.Controls.Add(this.label4);
            this.skyGroupBox1.Controls.Add(this.radActive);
            this.skyGroupBox1.Controls.Add(this.radAll);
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
            this.radInActive.CheckedChanged += new System.EventHandler(this.radInActive_CheckedChanged);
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
            this.radActive.CheckedChanged += new System.EventHandler(this.radActive_CheckedChanged);
            // 
            // radAll
            // 
            resources.ApplyResources(this.radAll, "radAll");
            this.radAll.Checked = true;
            this.radAll.Name = "radAll";
            this.radAll.TabStop = true;
            this.radAll.UseVisualStyleBackColor = true;
            this.radAll.CheckedChanged += new System.EventHandler(this.radAll_CheckedChanged);
            // 
            // lstbills
            // 
            resources.ApplyResources(this.lstbills, "lstbills");
            this.lstbills.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.lstbills.BackColor = System.Drawing.Color.White;
            this.lstbills.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstbills.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.hdid,
            this.hdrVoucherNo,
            this.hdrVoucherDate,
            this.hdrCustomerName,
            this.hdrBookingDate,
            this.hdrTable,
            this.hdrStatus});
            this.lstbills.FullRowSelect = true;
            this.lstbills.GridLines = true;
            this.lstbills.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lstbills.HideSelection = false;
            this.lstbills.HoverSelection = true;
            this.lstbills.Name = "lstbills";
            this.lstbills.ShowItemToolTips = true;
            this.lstbills.UseCompatibleStateImageBehavior = false;
            this.lstbills.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstbills_MouseDoubleClick);
            // 
            // hdid
            // 
            resources.ApplyResources(this.hdid, "hdid");
            // 
            // hdrVoucherNo
            // 
            resources.ApplyResources(this.hdrVoucherNo, "hdrVoucherNo");
            // 
            // hdrVoucherDate
            // 
            resources.ApplyResources(this.hdrVoucherDate, "hdrVoucherDate");
            // 
            // hdrCustomerName
            // 
            resources.ApplyResources(this.hdrCustomerName, "hdrCustomerName");
            // 
            // hdrBookingDate
            // 
            resources.ApplyResources(this.hdrBookingDate, "hdrBookingDate");
            // 
            // hdrTable
            // 
            resources.ApplyResources(this.hdrTable, "hdrTable");
            // 
            // hdrStatus
            // 
            resources.ApplyResources(this.hdrStatus, "hdrStatus");
            // 
            // pnlfooter
            // 
            resources.ApplyResources(this.pnlfooter, "pnlfooter");
            this.pnlfooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlfooter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlfooter.Controls.Add(this.btnCancel);
            this.pnlfooter.Controls.Add(this.btnOk);
            this.pnlfooter.Name = "pnlfooter";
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
            // btnOk
            // 
            resources.ApplyResources(this.btnOk, "btnOk");
            this.btnOk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOk.FlatAppearance.BorderSize = 0;
            this.btnOk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnOk.Name = "btnOk";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // SearchBookingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lstbills);
            this.Controls.Add(this.pnlfooter);
            this.Controls.Add(this.skyPanel1);
            this.KeyPreview = true;
            this.Name = "SearchBookingView";
            this.Load += new System.EventHandler(this.SearchBookingView_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SearchBookingView_KeyDown);
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.Controls.SetChildIndex(this.skyPanel1, 0);
            this.Controls.SetChildIndex(this.pnlfooter, 0);
            this.Controls.SetChildIndex(this.lstbills, 0);
            this.pnlHeader.ResumeLayout(false);
            this.skyPanel1.ResumeLayout(false);
            this.skyPanel1.PerformLayout();
            this.skyGroupBox1.ResumeLayout(false);
            this.skyGroupBox1.PerformLayout();
            this.pnlfooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private Controls.TextBoxEx txtsearch;
        private Controls.SkyDateTimePicker dtto;
        private Controls.SkyDateTimePicker dtfrom;
        private Controls.SkyPanel skyPanel1;
        private System.Windows.Forms.ListView lstbills;
        private System.Windows.Forms.ColumnHeader hdid;
        private System.Windows.Forms.ColumnHeader hdrVoucherNo;
        private System.Windows.Forms.ColumnHeader hdrVoucherDate;
        private System.Windows.Forms.ColumnHeader hdrCustomerName;
        private System.Windows.Forms.Panel pnlfooter;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOk;
        private Controls.SkyGroupBox skyGroupBox1;
        private System.Windows.Forms.Label label6;
        private Controls.RadioButtonTouch radInActive;
        private System.Windows.Forms.Label label4;
        private Controls.RadioButtonTouch radActive;
        private System.Windows.Forms.Label label5;
        private Controls.RadioButtonTouch radAll;
        private System.Windows.Forms.ColumnHeader hdrBookingDate;
        private System.Windows.Forms.ColumnHeader hdrTable;
        private System.Windows.Forms.ColumnHeader hdrStatus;
    }
}