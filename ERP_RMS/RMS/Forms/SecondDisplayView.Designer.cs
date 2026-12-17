namespace RMS.Forms
{
    partial class SecondDisplayView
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SecondDisplayView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dgItems = new System.Windows.Forms.DataGridView();
            this.skyPanel4 = new RMS.Controls.SkyPanel();
            this.lblgrossamount = new RMS.Controls.SkyLabel();
            this.lblGrossAmountCap = new System.Windows.Forms.Label();
            this.lbltotdiscount = new RMS.Controls.SkyLabel();
            this.lblTotalDiscountCap = new System.Windows.Forms.Label();
            this.lbltotqty = new RMS.Controls.SkyLabel();
            this.lblTotalQtyCap = new System.Windows.Forms.Label();
            this.lblBillAmount = new RMS.Controls.SkyLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.picimage = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.lblcurrentdatetime = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.bindgrd = new System.Windows.Forms.BindingSource(this.components);
            this.bindVariablesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.salesInvoiceBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.colslno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colpcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colpname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFreeQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).BeginInit();
            this.skyPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picimage)).BeginInit();
            this.skyPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindgrd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindVariablesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.salesInvoiceBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            resources.ApplyResources(this.splitContainer1, "splitContainer1");
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dgItems);
            this.splitContainer1.Panel1.Controls.Add(this.skyPanel4);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.picimage);
            this.splitContainer1.Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel2_Paint);
            // 
            // dgItems
            // 
            this.dgItems.AllowUserToAddRows = false;
            this.dgItems.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgItems.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgItems.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgItems.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgItems.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.dgItems, "dgItems");
            this.dgItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colslno,
            this.colpcode,
            this.colpname,
            this.colQty,
            this.colUnit,
            this.colFreeQty,
            this.colRate,
            this.colNetAmount});
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgItems.DefaultCellStyle = dataGridViewCellStyle11;
            this.dgItems.GridColor = System.Drawing.SystemColors.Control;
            this.dgItems.Name = "dgItems";
            this.dgItems.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgItems.RowHeadersVisible = false;
            this.dgItems.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgItems.RowTemplate.Height = 35;
            // 
            // skyPanel4
            // 
            this.skyPanel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel4.Controls.Add(this.lblgrossamount);
            this.skyPanel4.Controls.Add(this.lblGrossAmountCap);
            this.skyPanel4.Controls.Add(this.lbltotdiscount);
            this.skyPanel4.Controls.Add(this.lblTotalDiscountCap);
            this.skyPanel4.Controls.Add(this.lbltotqty);
            this.skyPanel4.Controls.Add(this.lblTotalQtyCap);
            this.skyPanel4.Controls.Add(this.lblBillAmount);
            this.skyPanel4.Controls.Add(this.label1);
            resources.ApplyResources(this.skyPanel4, "skyPanel4");
            this.skyPanel4.Name = "skyPanel4";
            // 
            // lblgrossamount
            // 
            resources.ApplyResources(this.lblgrossamount, "lblgrossamount");
            this.lblgrossamount.Name = "lblgrossamount";
            // 
            // lblGrossAmountCap
            // 
            resources.ApplyResources(this.lblGrossAmountCap, "lblGrossAmountCap");
            this.lblGrossAmountCap.ForeColor = System.Drawing.Color.Black;
            this.lblGrossAmountCap.Name = "lblGrossAmountCap";
            // 
            // lbltotdiscount
            // 
            resources.ApplyResources(this.lbltotdiscount, "lbltotdiscount");
            this.lbltotdiscount.Name = "lbltotdiscount";
            // 
            // lblTotalDiscountCap
            // 
            resources.ApplyResources(this.lblTotalDiscountCap, "lblTotalDiscountCap");
            this.lblTotalDiscountCap.ForeColor = System.Drawing.Color.Black;
            this.lblTotalDiscountCap.Name = "lblTotalDiscountCap";
            // 
            // lbltotqty
            // 
            resources.ApplyResources(this.lbltotqty, "lbltotqty");
            this.lbltotqty.Name = "lbltotqty";
            // 
            // lblTotalQtyCap
            // 
            resources.ApplyResources(this.lblTotalQtyCap, "lblTotalQtyCap");
            this.lblTotalQtyCap.ForeColor = System.Drawing.Color.Black;
            this.lblTotalQtyCap.Name = "lblTotalQtyCap";
            // 
            // lblBillAmount
            // 
            resources.ApplyResources(this.lblBillAmount, "lblBillAmount");
            this.lblBillAmount.Name = "lblBillAmount";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // picimage
            // 
            this.picimage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.picimage, "picimage");
            this.picimage.Name = "picimage";
            this.picimage.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // skyPanel1
            // 
            this.skyPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.skyPanel1.Controls.Add(this.lblcurrentdatetime);
            this.skyPanel1.Controls.Add(this.btnClose);
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.Name = "skyPanel1";
            this.skyPanel1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.skyPanel1_MouseDoubleClick);
            this.skyPanel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.skyPanel1_MouseMove);
            // 
            // lblcurrentdatetime
            // 
            resources.ApplyResources(this.lblcurrentdatetime, "lblcurrentdatetime");
            this.lblcurrentdatetime.ForeColor = System.Drawing.Color.White;
            this.lblcurrentdatetime.Name = "lblcurrentdatetime";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // bindgrd
            // 
            this.bindgrd.AllowNew = false;
            // 
            // timer2
            // 
            this.timer2.Interval = 3000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // colslno
            // 
            this.colslno.DataPropertyName = "slno";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colslno.DefaultCellStyle = dataGridViewCellStyle3;
            this.colslno.FillWeight = 30.18542F;
            resources.ApplyResources(this.colslno, "colslno");
            this.colslno.Name = "colslno";
            this.colslno.ReadOnly = true;
            // 
            // colpcode
            // 
            this.colpcode.DataPropertyName = "ProductCode";
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colpcode.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.colpcode, "colpcode");
            this.colpcode.Name = "colpcode";
            this.colpcode.ReadOnly = true;
            // 
            // colpname
            // 
            this.colpname.DataPropertyName = "ProductName";
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Open Sans", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colpname.DefaultCellStyle = dataGridViewCellStyle5;
            this.colpname.FillWeight = 174.3004F;
            resources.ApplyResources(this.colpname, "colpname");
            this.colpname.Name = "colpname";
            this.colpname.ReadOnly = true;
            // 
            // colQty
            // 
            this.colQty.DataPropertyName = "qty";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.NullValue = null;
            this.colQty.DefaultCellStyle = dataGridViewCellStyle6;
            this.colQty.FillWeight = 71.59125F;
            resources.ApplyResources(this.colQty, "colQty");
            this.colQty.Name = "colQty";
            this.colQty.ReadOnly = true;
            // 
            // colUnit
            // 
            this.colUnit.DataPropertyName = "unit";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colUnit.DefaultCellStyle = dataGridViewCellStyle7;
            resources.ApplyResources(this.colUnit, "colUnit");
            this.colUnit.Name = "colUnit";
            this.colUnit.ReadOnly = true;
            // 
            // colFreeQty
            // 
            this.colFreeQty.DataPropertyName = "freeqty";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colFreeQty.DefaultCellStyle = dataGridViewCellStyle8;
            resources.ApplyResources(this.colFreeQty, "colFreeQty");
            this.colFreeQty.Name = "colFreeQty";
            this.colFreeQty.ReadOnly = true;
            // 
            // colRate
            // 
            this.colRate.DataPropertyName = "rate";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle9.Format = "N2";
            dataGridViewCellStyle9.NullValue = null;
            this.colRate.DefaultCellStyle = dataGridViewCellStyle9;
            this.colRate.FillWeight = 97.0194F;
            resources.ApplyResources(this.colRate, "colRate");
            this.colRate.Name = "colRate";
            this.colRate.ReadOnly = true;
            // 
            // colNetAmount
            // 
            this.colNetAmount.DataPropertyName = "NetAmount";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle10.Format = "N2";
            dataGridViewCellStyle10.NullValue = null;
            this.colNetAmount.DefaultCellStyle = dataGridViewCellStyle10;
            this.colNetAmount.FillWeight = 126.9036F;
            resources.ApplyResources(this.colNetAmount, "colNetAmount");
            this.colNetAmount.Name = "colNetAmount";
            this.colNetAmount.ReadOnly = true;
            // 
            // SecondDisplayView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.skyPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SecondDisplayView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SecondDisplayView_FormClosing);
            this.Load += new System.EventHandler(this.SecondDisplayView_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).EndInit();
            this.skyPanel4.ResumeLayout(false);
            this.skyPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picimage)).EndInit();
            this.skyPanel1.ResumeLayout(false);
            this.skyPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindgrd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindVariablesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salesInvoiceBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private RMS.Controls.SkyPanel skyPanel1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridView dgItems;
        private RMS.Controls.SkyPanel skyPanel4;
        private System.Windows.Forms.Label label1;
        private RMS.Controls.SkyLabel lblBillAmount;
        private System.Windows.Forms.BindingSource bindgrd;
        private System.Windows.Forms.BindingSource salesInvoiceBindingSource;
        private System.Windows.Forms.BindingSource bindVariablesBindingSource;
        private System.Windows.Forms.Label lblcurrentdatetime;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.PictureBox picimage;
        private RMS.Controls.SkyLabel lbltotqty;
        private System.Windows.Forms.Label lblTotalQtyCap;
        private RMS.Controls.SkyLabel lbltotdiscount;
        private System.Windows.Forms.Label lblTotalDiscountCap;
        private RMS.Controls.SkyLabel lblgrossamount;
        private System.Windows.Forms.Label lblGrossAmountCap;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colslno;
        private System.Windows.Forms.DataGridViewTextBoxColumn colpcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colpname;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFreeQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetAmount;
    }
}