
namespace RMS.Forms
{
    partial class SearchProductionView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SearchProductionView));
            this.lblhead = new RMS.Controls.SkyLabel();
            this.dtfrom = new RMS.Controls.SkyDateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.dtto = new RMS.Controls.SkyDateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlfooter = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.txtsearch = new RMS.Controls.TextBoxEx();
            this.lstbills = new System.Windows.Forms.ListView();
            this.hdrid = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrVno = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrVoucherDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrProductCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrProductName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrdcmQty = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrRate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrAmount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnlfooter.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblhead
            // 
            resources.ApplyResources(this.lblhead, "lblhead");
            this.lblhead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblhead.ForeColor = System.Drawing.Color.White;
            this.lblhead.Name = "lblhead";
            // 
            // dtfrom
            // 
            resources.ApplyResources(this.dtfrom, "dtfrom");
            this.dtfrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtfrom.Name = "dtfrom";
            this.dtfrom.ValueChanged += new System.EventHandler(this.dtfrom_ValueChanged);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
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
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Name = "label2";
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
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtsearch);
            this.panel1.Name = "panel1";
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
            // lstbills
            // 
            resources.ApplyResources(this.lstbills, "lstbills");
            this.lstbills.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.lstbills.BackColor = System.Drawing.Color.White;
            this.lstbills.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstbills.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.hdrid,
            this.hdrVno,
            this.hdrVoucherDate,
            this.hdrProductCode,
            this.hdrProductName,
            this.hdrdcmQty,
            this.hdrRate,
            this.hdrAmount});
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
            // hdrid
            // 
            resources.ApplyResources(this.hdrid, "hdrid");
            // 
            // hdrVno
            // 
            resources.ApplyResources(this.hdrVno, "hdrVno");
            // 
            // hdrVoucherDate
            // 
            resources.ApplyResources(this.hdrVoucherDate, "hdrVoucherDate");
            // 
            // hdrProductCode
            // 
            resources.ApplyResources(this.hdrProductCode, "hdrProductCode");
            // 
            // hdrProductName
            // 
            resources.ApplyResources(this.hdrProductName, "hdrProductName");
            // 
            // hdrdcmQty
            // 
            resources.ApplyResources(this.hdrdcmQty, "hdrdcmQty");
            // 
            // hdrRate
            // 
            resources.ApplyResources(this.hdrRate, "hdrRate");
            // 
            // hdrAmount
            // 
            resources.ApplyResources(this.hdrAmount, "hdrAmount");
            // 
            // SearchProductionView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lstbills);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlfooter);
            this.Controls.Add(this.dtfrom);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtto);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblhead);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SearchProductionView";
            this.pnlfooter.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.SkyLabel lblhead;
        private Controls.SkyDateTimePicker dtfrom;
        private System.Windows.Forms.Label label1;
        private Controls.SkyDateTimePicker dtto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnlfooter;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private Controls.TextBoxEx txtsearch;
        private System.Windows.Forms.ListView lstbills;
        private System.Windows.Forms.ColumnHeader hdrid;
        private System.Windows.Forms.ColumnHeader hdrVno;
        private System.Windows.Forms.ColumnHeader hdrVoucherDate;
        private System.Windows.Forms.ColumnHeader hdrProductCode;
        private System.Windows.Forms.ColumnHeader hdrProductName;
        private System.Windows.Forms.ColumnHeader hdrdcmQty;
        private System.Windows.Forms.ColumnHeader hdrRate;
        private System.Windows.Forms.ColumnHeader hdrAmount;
    }
}