namespace atACC.Common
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dgItems = new System.Windows.Forms.DataGridView();
            this.colslno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colpcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colpname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Batch = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFreeQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVAT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.skyPanel4 = new atACCFramework.UserControls.atPanel();
            this.lblTotalTax = new atACCFramework.UserControls.atNumericLabel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblgrossamount = new atACCFramework.UserControls.atNumericLabel();
            this.lblGrossAmountCap = new System.Windows.Forms.Label();
            this.lbltotdiscount = new atACCFramework.UserControls.atNumericLabel();
            this.lblTotalDiscountCap = new System.Windows.Forms.Label();
            this.lbltotqty = new atACCFramework.UserControls.atNumericLabel();
            this.lblTotalQtyCap = new System.Windows.Forms.Label();
            this.lblBillAmount = new atACCFramework.UserControls.atNumericLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.picimage = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pnlheader = new atACCFramework.UserControls.atPanel2();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblcurrentdatetime = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.bindgrd = new System.Windows.Forms.BindingSource(this.components);
            this.bindVariablesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.salesInvoiceBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).BeginInit();
            this.skyPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picimage)).BeginInit();
            this.pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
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
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgItems.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgItems.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgItems.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgItems.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
            this.col_Batch,
            this.colQty,
            this.colUnit,
            this.colFreeQty,
            this.colRate,
            this.colCGST,
            this.colSGST,
            this.colIGST,
            this.colVAT,
            this.colNetAmount});
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Open Sans", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgItems.DefaultCellStyle = dataGridViewCellStyle12;
            this.dgItems.GridColor = System.Drawing.SystemColors.Control;
            this.dgItems.Name = "dgItems";
            this.dgItems.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgItems.RowHeadersVisible = false;
            this.dgItems.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgItems.RowTemplate.Height = 35;
            // 
            // colslno
            // 
            this.colslno.DataPropertyName = "SlNo";
            this.colslno.FillWeight = 30.18542F;
            resources.ApplyResources(this.colslno, "colslno");
            this.colslno.Name = "colslno";
            this.colslno.ReadOnly = true;
            // 
            // colpcode
            // 
            this.colpcode.DataPropertyName = "ProductCode";
            resources.ApplyResources(this.colpcode, "colpcode");
            this.colpcode.Name = "colpcode";
            this.colpcode.ReadOnly = true;
            // 
            // colpname
            // 
            this.colpname.DataPropertyName = "ProductName";
            this.colpname.FillWeight = 174.3004F;
            resources.ApplyResources(this.colpname, "colpname");
            this.colpname.Name = "colpname";
            this.colpname.ReadOnly = true;
            // 
            // col_Batch
            // 
            this.col_Batch.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.col_Batch.DataPropertyName = "FK_BatchID";
            this.col_Batch.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            resources.ApplyResources(this.col_Batch, "col_Batch");
            this.col_Batch.Name = "col_Batch";
            this.col_Batch.ReadOnly = true;
            // 
            // colQty
            // 
            this.colQty.DataPropertyName = "Qty";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colQty.DefaultCellStyle = dataGridViewCellStyle3;
            this.colQty.FillWeight = 71.59125F;
            resources.ApplyResources(this.colQty, "colQty");
            this.colQty.Name = "colQty";
            // 
            // colUnit
            // 
            this.colUnit.DataPropertyName = "UnitName";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colUnit.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.colUnit, "colUnit");
            this.colUnit.Name = "colUnit";
            this.colUnit.ReadOnly = true;
            // 
            // colFreeQty
            // 
            this.colFreeQty.DataPropertyName = "FreeQty";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colFreeQty.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.colFreeQty, "colFreeQty");
            this.colFreeQty.Name = "colFreeQty";
            // 
            // colRate
            // 
            this.colRate.DataPropertyName = "Rate";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colRate.DefaultCellStyle = dataGridViewCellStyle6;
            this.colRate.FillWeight = 97.0194F;
            resources.ApplyResources(this.colRate, "colRate");
            this.colRate.Name = "colRate";
            // 
            // colCGST
            // 
            this.colCGST.DataPropertyName = "CGSTAmount";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colCGST.DefaultCellStyle = dataGridViewCellStyle7;
            resources.ApplyResources(this.colCGST, "colCGST");
            this.colCGST.Name = "colCGST";
            this.colCGST.ReadOnly = true;
            // 
            // colSGST
            // 
            this.colSGST.DataPropertyName = "SGSTAmount";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colSGST.DefaultCellStyle = dataGridViewCellStyle8;
            resources.ApplyResources(this.colSGST, "colSGST");
            this.colSGST.Name = "colSGST";
            this.colSGST.ReadOnly = true;
            // 
            // colIGST
            // 
            this.colIGST.DataPropertyName = "IGSTAmount";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colIGST.DefaultCellStyle = dataGridViewCellStyle9;
            resources.ApplyResources(this.colIGST, "colIGST");
            this.colIGST.Name = "colIGST";
            this.colIGST.ReadOnly = true;
            // 
            // colVAT
            // 
            this.colVAT.DataPropertyName = "VATAmount";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colVAT.DefaultCellStyle = dataGridViewCellStyle10;
            resources.ApplyResources(this.colVAT, "colVAT");
            this.colVAT.Name = "colVAT";
            this.colVAT.ReadOnly = true;
            // 
            // colNetAmount
            // 
            this.colNetAmount.DataPropertyName = "NetAmount";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colNetAmount.DefaultCellStyle = dataGridViewCellStyle11;
            this.colNetAmount.FillWeight = 126.9036F;
            resources.ApplyResources(this.colNetAmount, "colNetAmount");
            this.colNetAmount.Name = "colNetAmount";
            this.colNetAmount.ReadOnly = true;
            // 
            // skyPanel4
            // 
            this.skyPanel4.BackColor = System.Drawing.SystemColors.Window;
            this.skyPanel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel4.Controls.Add(this.lblTotalTax);
            this.skyPanel4.Controls.Add(this.label2);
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
            // lblTotalTax
            // 
            resources.ApplyResources(this.lblTotalTax, "lblTotalTax");
            this.lblTotalTax.Format = null;
            this.lblTotalTax.Name = "lblTotalTax";
            this.lblTotalTax.RequiredField = false;
            this.lblTotalTax.Value = new decimal(new int[] {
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
            // lblgrossamount
            // 
            resources.ApplyResources(this.lblgrossamount, "lblgrossamount");
            this.lblgrossamount.Format = null;
            this.lblgrossamount.Name = "lblgrossamount";
            this.lblgrossamount.RequiredField = false;
            this.lblgrossamount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            this.lbltotdiscount.Format = null;
            this.lbltotdiscount.Name = "lbltotdiscount";
            this.lbltotdiscount.RequiredField = false;
            this.lbltotdiscount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            this.lbltotqty.Format = null;
            this.lbltotqty.Name = "lbltotqty";
            this.lbltotqty.RequiredField = false;
            this.lbltotqty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            this.lblBillAmount.Format = null;
            this.lblBillAmount.Name = "lblBillAmount";
            this.lblBillAmount.RequiredField = false;
            this.lblBillAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // picimage
            // 
            resources.ApplyResources(this.picimage, "picimage");
            this.picimage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picimage.Name = "picimage";
            this.picimage.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // pnlheader
            // 
            this.pnlheader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlheader.Controls.Add(this.picLogo);
            this.pnlheader.Controls.Add(this.lblcurrentdatetime);
            this.pnlheader.Controls.Add(this.btnClose);
            resources.ApplyResources(this.pnlheader, "pnlheader");
            this.pnlheader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlheader.Name = "pnlheader";
            this.pnlheader.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.skyPanel1_MouseDoubleClick);
            this.pnlheader.MouseMove += new System.Windows.Forms.MouseEventHandler(this.skyPanel1_MouseMove);
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.picLogo, "picLogo");
            this.picLogo.Name = "picLogo";
            this.picLogo.TabStop = false;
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
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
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
            // SecondDisplayView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.pnlheader);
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
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindgrd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindVariablesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salesInvoiceBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel2 pnlheader;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atPanel skyPanel4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.BindingSource bindgrd;
        private System.Windows.Forms.BindingSource salesInvoiceBindingSource;
        private System.Windows.Forms.BindingSource bindVariablesBindingSource;
        private System.Windows.Forms.Label lblcurrentdatetime;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.PictureBox picimage;
        private atACCFramework.UserControls.atNumericLabel lbltotqty;
        private System.Windows.Forms.Label lblTotalQtyCap;
        private atACCFramework.UserControls.atNumericLabel lbltotdiscount;
        private System.Windows.Forms.Label lblTotalDiscountCap;
        private atACCFramework.UserControls.atNumericLabel lblgrossamount;
        private System.Windows.Forms.Label lblGrossAmountCap;
        private atACCFramework.UserControls.atNumericLabel lblBillAmount;
        private System.Windows.Forms.DataGridView dgItems;
        private atACCFramework.UserControls.atNumericLabel lblTotalTax;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colslno;
        private System.Windows.Forms.DataGridViewTextBoxColumn colpcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colpname;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Batch;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFreeQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVAT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetAmount;
    }
}