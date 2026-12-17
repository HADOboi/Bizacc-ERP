namespace RMS.Forms
{
    partial class SearchInvoiceView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SearchInvoiceView));
            this.pnlfooter = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.lstbills = new System.Windows.Forms.ListView();
            this.hdrissuecode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrVno = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrVoucherDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrPartyName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrBillAmount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrkottype = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrTableName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrMobileNumber = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrTockenNumber = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrpaid = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrWaiter = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnltop = new System.Windows.Forms.Panel();
            this.label40 = new System.Windows.Forms.Label();
            this.chkAll = new RMS.Controls.CheckBoxTouch();
            this.btnWaiter = new System.Windows.Forms.Button();
            this.skyPanel2 = new RMS.Controls.SkyPanel();
            this.btnAll = new RMS.Controls.FocusButton();
            this.btnQuickServe = new RMS.Controls.FocusButton();
            this.btnDriveThru = new RMS.Controls.FocusButton();
            this.btnDelivery = new RMS.Controls.FocusButton();
            this.btnDineIn = new RMS.Controls.FocusButton();
            this.btnTakeAway = new RMS.Controls.FocusButton();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.btnHolded = new RMS.Controls.FocusButton();
            this.btnOrder = new RMS.Controls.FocusButton();
            this.btnBill = new RMS.Controls.FocusButton();
            this.label3 = new System.Windows.Forms.Label();
            this.txtsearch = new RMS.Controls.TextBoxEx();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtto = new RMS.Controls.SkyDateTimePicker();
            this.dtfrom = new RMS.Controls.SkyDateTimePicker();
            this.pnlHeader.SuspendLayout();
            this.pnlfooter.SuspendLayout();
            this.pnltop.SuspendLayout();
            this.skyPanel2.SuspendLayout();
            this.skyPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblcaption
            // 
            resources.ApplyResources(this.lblcaption, "lblcaption");
            this.lblcaption.ForeColor = System.Drawing.Color.White;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHeader.Controls.Add(this.dtfrom);
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Controls.Add(this.dtto);
            this.pnlHeader.Controls.Add(this.label2);
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.Controls.SetChildIndex(this.label2, 0);
            this.pnlHeader.Controls.SetChildIndex(this.dtto, 0);
            this.pnlHeader.Controls.SetChildIndex(this.label1, 0);
            this.pnlHeader.Controls.SetChildIndex(this.dtfrom, 0);
            this.pnlHeader.Controls.SetChildIndex(this.btnClose, 0);
            this.pnlHeader.Controls.SetChildIndex(this.btnMaximize, 0);
            this.pnlHeader.Controls.SetChildIndex(this.btnMinimize, 0);
            this.pnlHeader.Controls.SetChildIndex(this.lblcaption, 0);
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            resources.ApplyResources(this.btnClose, "btnClose");
            // 
            // btnMaximize
            // 
            this.btnMaximize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.btnMaximize, "btnMaximize");
            // 
            // btnMinimize
            // 
            this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.btnMinimize, "btnMinimize");
            // 
            // pnlfooter
            // 
            this.pnlfooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlfooter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlfooter.Controls.Add(this.btnCancel);
            this.pnlfooter.Controls.Add(this.btnOk);
            resources.ApplyResources(this.pnlfooter, "pnlfooter");
            this.pnlfooter.Name = "pnlfooter";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOk
            // 
            this.btnOk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOk.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnOk, "btnOk");
            this.btnOk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnOk.Name = "btnOk";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // lstbills
            // 
            this.lstbills.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.lstbills.BackColor = System.Drawing.Color.White;
            this.lstbills.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstbills.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.hdrissuecode,
            this.hdrVno,
            this.hdrVoucherDate,
            this.hdrPartyName,
            this.hdrBillAmount,
            this.hdrkottype,
            this.hdrTableName,
            this.hdrMobileNumber,
            this.hdrTockenNumber,
            this.hdrpaid,
            this.hdrWaiter});
            resources.ApplyResources(this.lstbills, "lstbills");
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
            // hdrissuecode
            // 
            resources.ApplyResources(this.hdrissuecode, "hdrissuecode");
            // 
            // hdrVno
            // 
            resources.ApplyResources(this.hdrVno, "hdrVno");
            // 
            // hdrVoucherDate
            // 
            resources.ApplyResources(this.hdrVoucherDate, "hdrVoucherDate");
            // 
            // hdrPartyName
            // 
            resources.ApplyResources(this.hdrPartyName, "hdrPartyName");
            // 
            // hdrBillAmount
            // 
            resources.ApplyResources(this.hdrBillAmount, "hdrBillAmount");
            // 
            // hdrkottype
            // 
            resources.ApplyResources(this.hdrkottype, "hdrkottype");
            // 
            // hdrTableName
            // 
            resources.ApplyResources(this.hdrTableName, "hdrTableName");
            // 
            // hdrMobileNumber
            // 
            resources.ApplyResources(this.hdrMobileNumber, "hdrMobileNumber");
            // 
            // hdrTockenNumber
            // 
            resources.ApplyResources(this.hdrTockenNumber, "hdrTockenNumber");
            // 
            // hdrpaid
            // 
            resources.ApplyResources(this.hdrpaid, "hdrpaid");
            // 
            // hdrWaiter
            // 
            resources.ApplyResources(this.hdrWaiter, "hdrWaiter");
            // 
            // pnltop
            // 
            this.pnltop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnltop.Controls.Add(this.label40);
            this.pnltop.Controls.Add(this.chkAll);
            this.pnltop.Controls.Add(this.btnWaiter);
            this.pnltop.Controls.Add(this.skyPanel2);
            this.pnltop.Controls.Add(this.skyPanel1);
            this.pnltop.Controls.Add(this.label3);
            this.pnltop.Controls.Add(this.txtsearch);
            resources.ApplyResources(this.pnltop, "pnltop");
            this.pnltop.Name = "pnltop";
            // 
            // label40
            // 
            resources.ApplyResources(this.label40, "label40");
            this.label40.ForeColor = System.Drawing.Color.Black;
            this.label40.Name = "label40";
            // 
            // chkAll
            // 
            resources.ApplyResources(this.chkAll, "chkAll");
            this.chkAll.Name = "chkAll";
            this.chkAll.UseVisualStyleBackColor = true;
            this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
            // 
            // btnWaiter
            // 
            this.btnWaiter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnWaiter.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnWaiter.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnWaiter, "btnWaiter");
            this.btnWaiter.ForeColor = System.Drawing.Color.White;
            this.btnWaiter.Name = "btnWaiter";
            this.btnWaiter.UseVisualStyleBackColor = false;
            this.btnWaiter.Click += new System.EventHandler(this.btnWaiter_Click);
            // 
            // skyPanel2
            // 
            this.skyPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel2.Controls.Add(this.btnAll);
            this.skyPanel2.Controls.Add(this.btnQuickServe);
            this.skyPanel2.Controls.Add(this.btnDriveThru);
            this.skyPanel2.Controls.Add(this.btnDelivery);
            this.skyPanel2.Controls.Add(this.btnDineIn);
            this.skyPanel2.Controls.Add(this.btnTakeAway);
            resources.ApplyResources(this.skyPanel2, "skyPanel2");
            this.skyPanel2.Name = "skyPanel2";
            // 
            // btnAll
            // 
            this.btnAll.AllowMultiSelect = false;
            this.btnAll.BackColor = System.Drawing.Color.Gainsboro;
            this.btnAll.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnAll, "btnAll");
            this.btnAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAll.Name = "btnAll";
            this.btnAll.Selected = false;
            this.btnAll.UseVisualStyleBackColor = false;
            this.btnAll.Click += new System.EventHandler(this.btnAll_Click);
            // 
            // btnQuickServe
            // 
            this.btnQuickServe.AllowMultiSelect = false;
            this.btnQuickServe.BackColor = System.Drawing.Color.Gainsboro;
            this.btnQuickServe.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnQuickServe, "btnQuickServe");
            this.btnQuickServe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnQuickServe.Name = "btnQuickServe";
            this.btnQuickServe.Selected = false;
            this.btnQuickServe.UseVisualStyleBackColor = false;
            this.btnQuickServe.Click += new System.EventHandler(this.btnQuickServe_Click);
            // 
            // btnDriveThru
            // 
            this.btnDriveThru.AllowMultiSelect = false;
            this.btnDriveThru.BackColor = System.Drawing.Color.Gainsboro;
            this.btnDriveThru.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDriveThru, "btnDriveThru");
            this.btnDriveThru.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDriveThru.Name = "btnDriveThru";
            this.btnDriveThru.Selected = false;
            this.btnDriveThru.UseVisualStyleBackColor = false;
            this.btnDriveThru.Click += new System.EventHandler(this.btnDriveThru_Click);
            // 
            // btnDelivery
            // 
            this.btnDelivery.AllowMultiSelect = false;
            this.btnDelivery.BackColor = System.Drawing.Color.Gainsboro;
            this.btnDelivery.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDelivery, "btnDelivery");
            this.btnDelivery.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDelivery.Name = "btnDelivery";
            this.btnDelivery.Selected = false;
            this.btnDelivery.UseVisualStyleBackColor = false;
            this.btnDelivery.Click += new System.EventHandler(this.btnDelivery_Click);
            // 
            // btnDineIn
            // 
            this.btnDineIn.AllowMultiSelect = false;
            this.btnDineIn.BackColor = System.Drawing.Color.Gainsboro;
            this.btnDineIn.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDineIn, "btnDineIn");
            this.btnDineIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDineIn.Name = "btnDineIn";
            this.btnDineIn.Selected = false;
            this.btnDineIn.UseVisualStyleBackColor = false;
            this.btnDineIn.Click += new System.EventHandler(this.btnDineIn_Click);
            // 
            // btnTakeAway
            // 
            this.btnTakeAway.AllowMultiSelect = false;
            this.btnTakeAway.BackColor = System.Drawing.Color.Gainsboro;
            this.btnTakeAway.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnTakeAway, "btnTakeAway");
            this.btnTakeAway.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnTakeAway.Name = "btnTakeAway";
            this.btnTakeAway.Selected = false;
            this.btnTakeAway.UseVisualStyleBackColor = false;
            this.btnTakeAway.Click += new System.EventHandler(this.btnTakeAway_Click);
            // 
            // skyPanel1
            // 
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.btnHolded);
            this.skyPanel1.Controls.Add(this.btnOrder);
            this.skyPanel1.Controls.Add(this.btnBill);
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.Name = "skyPanel1";
            // 
            // btnHolded
            // 
            this.btnHolded.AllowMultiSelect = false;
            this.btnHolded.BackColor = System.Drawing.Color.Gainsboro;
            this.btnHolded.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnHolded, "btnHolded");
            this.btnHolded.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnHolded.Name = "btnHolded";
            this.btnHolded.Selected = false;
            this.btnHolded.UseVisualStyleBackColor = false;
            this.btnHolded.Click += new System.EventHandler(this.btnHolded_Click);
            // 
            // btnOrder
            // 
            this.btnOrder.AllowMultiSelect = false;
            this.btnOrder.BackColor = System.Drawing.Color.Gainsboro;
            this.btnOrder.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnOrder, "btnOrder");
            this.btnOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Selected = false;
            this.btnOrder.UseVisualStyleBackColor = false;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // btnBill
            // 
            this.btnBill.AllowMultiSelect = false;
            this.btnBill.BackColor = System.Drawing.Color.Gainsboro;
            this.btnBill.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnBill, "btnBill");
            this.btnBill.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnBill.Name = "btnBill";
            this.btnBill.Selected = false;
            this.btnBill.UseVisualStyleBackColor = false;
            this.btnBill.Click += new System.EventHandler(this.btnBill_Click);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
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
            this.txtsearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsearch_KeyDown);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Name = "label1";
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
            // SearchInvoiceView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lstbills);
            this.Controls.Add(this.pnlfooter);
            this.Controls.Add(this.pnltop);
            this.KeyPreview = true;
            this.Name = "SearchInvoiceView";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SearchInvoiceView_KeyDown);
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.Controls.SetChildIndex(this.pnltop, 0);
            this.Controls.SetChildIndex(this.pnlfooter, 0);
            this.Controls.SetChildIndex(this.lstbills, 0);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlfooter.ResumeLayout(false);
            this.pnltop.ResumeLayout(false);
            this.pnltop.PerformLayout();
            this.skyPanel2.ResumeLayout(false);
            this.skyPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlfooter;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.ListView lstbills;
        private System.Windows.Forms.ColumnHeader hdrissuecode;
        private System.Windows.Forms.ColumnHeader hdrVno;
        private System.Windows.Forms.Panel pnltop;
        private RMS.Controls.SkyDateTimePicker dtto;
        private RMS.Controls.SkyDateTimePicker dtfrom;
        private RMS.Controls.TextBoxEx txtsearch;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ColumnHeader hdrVoucherDate;
        private System.Windows.Forms.ColumnHeader hdrPartyName;
        private System.Windows.Forms.ColumnHeader hdrBillAmount;
        private System.Windows.Forms.ColumnHeader hdrkottype;
        private System.Windows.Forms.ColumnHeader hdrTableName;
        private Controls.SkyPanel skyPanel1;
        private Controls.FocusButton btnHolded;
        private Controls.FocusButton btnOrder;
        private Controls.FocusButton btnBill;
        private Controls.SkyPanel skyPanel2;
        private Controls.FocusButton btnDelivery;
        private Controls.FocusButton btnDineIn;
        private Controls.FocusButton btnTakeAway;
        private Controls.FocusButton btnDriveThru;
        private Controls.FocusButton btnQuickServe;
        private Controls.FocusButton btnAll;
        private System.Windows.Forms.ColumnHeader hdrMobileNumber;
        private System.Windows.Forms.ColumnHeader hdrTockenNumber;
        private System.Windows.Forms.ColumnHeader hdrpaid;
        public System.Windows.Forms.Button btnWaiter;
        private System.Windows.Forms.Label label40;
        private Controls.CheckBoxTouch chkAll;
        private System.Windows.Forms.ColumnHeader hdrWaiter;
    }
}