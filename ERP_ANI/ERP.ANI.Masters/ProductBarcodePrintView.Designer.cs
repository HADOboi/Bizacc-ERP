namespace atACC.ANI.Masters
{
    partial class ProductBarcodePrintView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductBarcodePrintView));
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnPrint = new atACCFramework.UserControls.atButton();
            this.btnNew = new atACCFramework.UserControls.atButton();
            this.txtBarcodeCode = new atACCFramework.UserControls.TextBoxExt();
            this.lblBarcode = new atACCFramework.UserControls.atLabel();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.cmbUints = new atACCFramework.UserControls.ComboBoxExt();
            this.lblUnit = new atACCFramework.UserControls.atLabel();
            this.txtSalesRate = new atACCFramework.UserControls.TextBoxExt();
            this.lblPurchaseRate = new atACCFramework.UserControls.atLabel();
            this.txtQty = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblCode = new atACCFramework.UserControls.atLabel();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.gbInfo = new System.Windows.Forms.GroupBox();
            this.pnInfo = new System.Windows.Forms.Panel();
            this.pnlHeader2.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.pnInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.label1);
            // 
            // pnlFooter
            // 
            this.pnlFooter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnPrint);
            this.pnlFooter.Controls.Add(this.btnNew);
            this.pnlFooter.Location = new System.Drawing.Point(2, 238);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(554, 43);
            this.pnlFooter.TabIndex = 6;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Image = ((System.Drawing.Image)(resources.GetObject("btnPrint.Image")));
            this.btnPrint.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnPrint.Location = new System.Drawing.Point(102, 4);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(93, 35);
            this.btnPrint.TabIndex = 5;
            this.btnPrint.Text = " &Print";
            this.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Image = ((System.Drawing.Image)(resources.GetObject("btnNew.Image")));
            this.btnNew.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnNew.Location = new System.Drawing.Point(6, 4);
            this.btnNew.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(93, 35);
            this.btnNew.TabIndex = 4;
            this.btnNew.Text = " &New";
            this.btnNew.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // txtBarcodeCode
            // 
            this.txtBarcodeCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtBarcodeCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBarcodeCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtBarcodeCode.Format = null;
            this.txtBarcodeCode.isAllowNegative = false;
            this.txtBarcodeCode.isAllowSpecialChar = false;
            this.txtBarcodeCode.isNumbersOnly = false;
            this.txtBarcodeCode.isNumeric = false;
            this.txtBarcodeCode.isReverseSign = false;
            this.txtBarcodeCode.isTouchable = false;
            this.txtBarcodeCode.Location = new System.Drawing.Point(122, 65);
            this.txtBarcodeCode.Name = "txtBarcodeCode";
            this.txtBarcodeCode.Size = new System.Drawing.Size(145, 15);
            this.txtBarcodeCode.TabIndex = 0;
            this.txtBarcodeCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtBarcodeCode.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtBarcodeCode.WaterMark = null;
            this.txtBarcodeCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcodeCode_KeyDown);
            // 
            // lblBarcode
            // 
            this.lblBarcode.Editable = false;
            this.lblBarcode.Edited = false;
            this.lblBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblBarcode.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblBarcode.Location = new System.Drawing.Point(23, 65);
            this.lblBarcode.Name = "lblBarcode";
            this.lblBarcode.RequiredField = false;
            this.lblBarcode.Size = new System.Drawing.Size(91, 19);
            this.lblBarcode.TabIndex = 5;
            this.lblBarcode.Text = "Barcode :";
            this.lblBarcode.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblName
            // 
            this.lblName.Editable = false;
            this.lblName.Edited = false;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblName.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblName.Location = new System.Drawing.Point(23, 42);
            this.lblName.Name = "lblName";
            this.lblName.RequiredField = false;
            this.lblName.Size = new System.Drawing.Size(52, 19);
            this.lblName.TabIndex = 7;
            this.lblName.Text = "Name :";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // cmbUints
            // 
            this.cmbUints.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUints.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUints.DisplayMember = "Name";
            this.cmbUints.DropDownHeight = 300;
            this.cmbUints.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUints.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbUints.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.cmbUints.FormattingEnabled = true;
            this.cmbUints.IntegralHeight = false;
            this.cmbUints.Location = new System.Drawing.Point(122, 125);
            this.cmbUints.Name = "cmbUints";
            this.cmbUints.Size = new System.Drawing.Size(74, 24);
            this.cmbUints.TabIndex = 4;
            this.cmbUints.ValueMember = "id";
            this.cmbUints.SelectedValueChanged += new System.EventHandler(this.cmbUints_SelectedValueChanged);
            // 
            // lblUnit
            // 
            this.lblUnit.Editable = false;
            this.lblUnit.Edited = false;
            this.lblUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblUnit.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblUnit.Location = new System.Drawing.Point(13, 132);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.RequiredField = false;
            this.lblUnit.Size = new System.Drawing.Size(103, 19);
            this.lblUnit.TabIndex = 9;
            this.lblUnit.Text = "Unit :";
            this.lblUnit.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtSalesRate
            // 
            this.txtSalesRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSalesRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtSalesRate.Format = null;
            this.txtSalesRate.isAllowNegative = false;
            this.txtSalesRate.isAllowSpecialChar = false;
            this.txtSalesRate.isNumbersOnly = false;
            this.txtSalesRate.isNumeric = true;
            this.txtSalesRate.isReverseSign = false;
            this.txtSalesRate.isTouchable = false;
            this.txtSalesRate.Location = new System.Drawing.Point(122, 165);
            this.txtSalesRate.Name = "txtSalesRate";
            this.txtSalesRate.Size = new System.Drawing.Size(145, 15);
            this.txtSalesRate.TabIndex = 5;
            this.txtSalesRate.Text = "0";
            this.txtSalesRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtSalesRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSalesRate.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSalesRate.WaterMark = null;
            // 
            // lblPurchaseRate
            // 
            this.lblPurchaseRate.Editable = false;
            this.lblPurchaseRate.Edited = false;
            this.lblPurchaseRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblPurchaseRate.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblPurchaseRate.Location = new System.Drawing.Point(10, 168);
            this.lblPurchaseRate.Name = "lblPurchaseRate";
            this.lblPurchaseRate.RequiredField = false;
            this.lblPurchaseRate.Size = new System.Drawing.Size(104, 19);
            this.lblPurchaseRate.TabIndex = 11;
            this.lblPurchaseRate.Text = "Sales Rate :";
            this.lblPurchaseRate.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtQty
            // 
            this.txtQty.BackColor = System.Drawing.SystemColors.Window;
            this.txtQty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtQty.Format = null;
            this.txtQty.isAllowNegative = false;
            this.txtQty.isAllowSpecialChar = false;
            this.txtQty.isNumbersOnly = false;
            this.txtQty.isNumeric = true;
            this.txtQty.isReverseSign = false;
            this.txtQty.isTouchable = false;
            this.txtQty.Location = new System.Drawing.Point(122, 95);
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(74, 15);
            this.txtQty.TabIndex = 3;
            this.txtQty.Text = "0";
            this.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtQty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtQty.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtQty.WaterMark = null;
            // 
            // atLabel1
            // 
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.atLabel1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel1.Location = new System.Drawing.Point(10, 96);
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            this.atLabel1.Size = new System.Drawing.Size(104, 19);
            this.atLabel1.TabIndex = 13;
            this.atLabel1.Text = "Qty :";
            this.atLabel1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // atLabel2
            // 
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.atLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.atLabel2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel2.Location = new System.Drawing.Point(22, 13);
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            this.atLabel2.Size = new System.Drawing.Size(52, 19);
            this.atLabel2.TabIndex = 15;
            this.atLabel2.Text = "Code :";
            this.atLabel2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Product Barcode Print";
            // 
            // lblCode
            // 
            this.lblCode.Editable = false;
            this.lblCode.Edited = false;
            this.lblCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblCode.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCode.Location = new System.Drawing.Point(81, 13);
            this.lblCode.Name = "lblCode";
            this.lblCode.RequiredField = false;
            this.lblCode.Size = new System.Drawing.Size(157, 20);
            this.lblCode.TabIndex = 16;
            this.lblCode.Text = "Code :";
            this.lblCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCode.TextChanged += new System.EventHandler(this.lblCode_TextChanged);
            // 
            // lblProductName
            // 
            this.lblProductName.Editable = false;
            this.lblProductName.Edited = false;
            this.lblProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblProductName.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblProductName.Location = new System.Drawing.Point(81, 42);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
            this.lblProductName.Size = new System.Drawing.Size(157, 115);
            this.lblProductName.TabIndex = 17;
            this.lblProductName.Text = "Code :";
            // 
            // gbInfo
            // 
            this.gbInfo.Location = new System.Drawing.Point(3, 13);
            this.gbInfo.Name = "gbInfo";
            this.gbInfo.Size = new System.Drawing.Size(2, 132);
            this.gbInfo.TabIndex = 18;
            this.gbInfo.TabStop = false;
            this.gbInfo.Visible = false;
            // 
            // pnInfo
            // 
            this.pnInfo.Controls.Add(this.atLabel2);
            this.pnInfo.Controls.Add(this.lblProductName);
            this.pnInfo.Controls.Add(this.lblCode);
            this.pnInfo.Controls.Add(this.lblName);
            this.pnInfo.Controls.Add(this.gbInfo);
            this.pnInfo.Location = new System.Drawing.Point(303, 51);
            this.pnInfo.Name = "pnInfo";
            this.pnInfo.Size = new System.Drawing.Size(248, 163);
            this.pnInfo.TabIndex = 19;
            // 
            // ProductBarcodePrintView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(557, 284);
            this.Controls.Add(this.pnInfo);
            this.Controls.Add(this.txtQty);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.txtSalesRate);
            this.Controls.Add(this.lblPurchaseRate);
            this.Controls.Add(this.cmbUints);
            this.Controls.Add(this.lblUnit);
            this.Controls.Add(this.txtBarcodeCode);
            this.Controls.Add(this.lblBarcode);
            this.Controls.Add(this.pnlFooter);
            this.Name = "ProductBarcodePrintView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Product Barcode Print";
            this.Controls.SetChildIndex(this.pnlFooter, 0);
            this.Controls.SetChildIndex(this.lblBarcode, 0);
            this.Controls.SetChildIndex(this.txtBarcodeCode, 0);
            this.Controls.SetChildIndex(this.lblUnit, 0);
            this.Controls.SetChildIndex(this.cmbUints, 0);
            this.Controls.SetChildIndex(this.lblPurchaseRate, 0);
            this.Controls.SetChildIndex(this.txtSalesRate, 0);
            this.Controls.SetChildIndex(this.atLabel1, 0);
            this.Controls.SetChildIndex(this.txtQty, 0);
            this.Controls.SetChildIndex(this.pnInfo, 0);
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnInfo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.TextBoxExt txtBarcodeCode;
        private atACCFramework.UserControls.atLabel lblBarcode;
        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.ComboBoxExt cmbUints;
        private atACCFramework.UserControls.atLabel lblUnit;
        private atACCFramework.UserControls.TextBoxExt txtSalesRate;
        private atACCFramework.UserControls.atLabel lblPurchaseRate;
        private atACCFramework.UserControls.TextBoxExt txtQty;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atButton btnPrint;
        private atACCFramework.UserControls.atButton btnNew;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atLabel lblCode;
        private atACCFramework.UserControls.atLabel lblProductName;
        private System.Windows.Forms.GroupBox gbInfo;
        private System.Windows.Forms.Panel pnInfo;
    }
}