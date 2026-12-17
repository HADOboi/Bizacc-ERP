namespace atACC.ANI.Transactions
{
    partial class NewBatchView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewBatchView));
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.txtBatch = new atACCFramework.UserControls.TextBoxExt();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.txtProduct = new atACCFramework.UserControls.TextBoxExt();
            this.dtManfDate = new atACCFramework.UserControls.atDateTimePicker();
            this.dtExpDate = new atACCFramework.UserControls.atDateTimePicker();
            this.atPanel3 = new atACCFramework.UserControls.atPanel();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            this.txtBarcode = new atACCFramework.UserControls.TextBoxExt();
            this.lblMRP = new atACCFramework.UserControls.atLabel();
            this.lblMinimumSalesRate = new atACCFramework.UserControls.atLabel();
            this.lblSalesRate = new atACCFramework.UserControls.atLabel();
            this.lblPurchaseRate = new atACCFramework.UserControls.atLabel();
            this.txtMinimumSalesRate = new atACCFramework.UserControls.TextBoxExt();
            this.txtMRP = new atACCFramework.UserControls.TextBoxExt();
            this.txtSalesRate = new atACCFramework.UserControls.TextBoxExt();
            this.txtPurchaseRate = new atACCFramework.UserControls.TextBoxExt();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.atPanel1.SuspendLayout();
            this.atPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // txtBatch
            // 
            this.txtBatch.BackColor = System.Drawing.SystemColors.Window;
            this.txtBatch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtBatch, "txtBatch");
            this.txtBatch.Format = null;
            this.txtBatch.isAllowNegative = false;
            this.txtBatch.isAllowSpecialChar = false;
            this.txtBatch.isNumbersOnly = false;
            this.txtBatch.isNumeric = false;
            this.txtBatch.isTouchable = false;
            this.txtBatch.Name = "txtBatch";
            this.txtBatch.TabStop = false;
            this.txtBatch.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.btnOK);
            this.atPanel1.Controls.Add(this.btnCancel);
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.Name = "atPanel1";
            // 
            // txtProduct
            // 
            this.txtProduct.BackColor = System.Drawing.SystemColors.Window;
            this.txtProduct.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtProduct, "txtProduct");
            this.txtProduct.Format = null;
            this.txtProduct.isAllowNegative = false;
            this.txtProduct.isAllowSpecialChar = false;
            this.txtProduct.isNumbersOnly = false;
            this.txtProduct.isNumeric = false;
            this.txtProduct.isTouchable = false;
            this.txtProduct.Name = "txtProduct";
            this.txtProduct.ReadOnly = true;
            this.txtProduct.TabStop = false;
            this.txtProduct.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // dtManfDate
            // 
            this.dtManfDate.BackColor = System.Drawing.Color.Transparent;
            this.dtManfDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtManfDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtManfDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtManfDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtManfDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtManfDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtManfDate.Checked = true;
            resources.ApplyResources(this.dtManfDate, "dtManfDate");
            this.dtManfDate.DisableCheckingFinancialPeriod = false;
            this.dtManfDate.DisbaleDateTimeFormat = false;
            this.dtManfDate.DisbaleShortDateTimeFormat = false;
            this.dtManfDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtManfDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtManfDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtManfDate.Name = "dtManfDate";
            this.dtManfDate.ShowCheckBox = true;
            this.dtManfDate.Value = new System.DateTime(2019, 8, 5, 1, 15, 12, 256);
            // 
            // dtExpDate
            // 
            this.dtExpDate.BackColor = System.Drawing.Color.Transparent;
            this.dtExpDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtExpDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtExpDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtExpDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtExpDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtExpDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtExpDate.Checked = true;
            resources.ApplyResources(this.dtExpDate, "dtExpDate");
            this.dtExpDate.DisableCheckingFinancialPeriod = false;
            this.dtExpDate.DisbaleDateTimeFormat = false;
            this.dtExpDate.DisbaleShortDateTimeFormat = false;
            this.dtExpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtExpDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtExpDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtExpDate.Name = "dtExpDate";
            this.dtExpDate.ShowCheckBox = true;
            this.dtExpDate.Value = new System.DateTime(2019, 8, 5, 1, 15, 12, 253);
            // 
            // atPanel3
            // 
            this.atPanel3.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel3.Controls.Add(this.atLabel6);
            this.atPanel3.Controls.Add(this.txtBarcode);
            this.atPanel3.Controls.Add(this.lblMRP);
            this.atPanel3.Controls.Add(this.lblMinimumSalesRate);
            this.atPanel3.Controls.Add(this.lblSalesRate);
            this.atPanel3.Controls.Add(this.lblPurchaseRate);
            this.atPanel3.Controls.Add(this.txtMinimumSalesRate);
            this.atPanel3.Controls.Add(this.txtMRP);
            this.atPanel3.Controls.Add(this.txtSalesRate);
            this.atPanel3.Controls.Add(this.txtPurchaseRate);
            this.atPanel3.Controls.Add(this.txtBatch);
            this.atPanel3.Controls.Add(this.atLabel1);
            this.atPanel3.Controls.Add(this.dtExpDate);
            this.atPanel3.Controls.Add(this.atLabel2);
            this.atPanel3.Controls.Add(this.dtManfDate);
            this.atPanel3.Controls.Add(this.atLabel3);
            this.atPanel3.Controls.Add(this.txtProduct);
            this.atPanel3.Controls.Add(this.atLabel4);
            resources.ApplyResources(this.atPanel3, "atPanel3");
            this.atPanel3.Name = "atPanel3";
            // 
            // atLabel6
            // 
            resources.ApplyResources(this.atLabel6, "atLabel6");
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            // 
            // txtBarcode
            // 
            resources.ApplyResources(this.txtBarcode, "txtBarcode");
            this.txtBarcode.BackColor = System.Drawing.SystemColors.Window;
            this.txtBarcode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBarcode.Format = null;
            this.txtBarcode.isAllowNegative = false;
            this.txtBarcode.isAllowSpecialChar = false;
            this.txtBarcode.isNumbersOnly = false;
            this.txtBarcode.isNumeric = true;
            this.txtBarcode.isTouchable = false;
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);
            // 
            // lblMRP
            // 
            resources.ApplyResources(this.lblMRP, "lblMRP");
            this.lblMRP.Name = "lblMRP";
            this.lblMRP.RequiredField = false;
            // 
            // lblMinimumSalesRate
            // 
            resources.ApplyResources(this.lblMinimumSalesRate, "lblMinimumSalesRate");
            this.lblMinimumSalesRate.Name = "lblMinimumSalesRate";
            this.lblMinimumSalesRate.RequiredField = false;
            // 
            // lblSalesRate
            // 
            resources.ApplyResources(this.lblSalesRate, "lblSalesRate");
            this.lblSalesRate.Name = "lblSalesRate";
            this.lblSalesRate.RequiredField = false;
            // 
            // lblPurchaseRate
            // 
            resources.ApplyResources(this.lblPurchaseRate, "lblPurchaseRate");
            this.lblPurchaseRate.Name = "lblPurchaseRate";
            this.lblPurchaseRate.RequiredField = false;
            // 
            // txtMinimumSalesRate
            // 
            resources.ApplyResources(this.txtMinimumSalesRate, "txtMinimumSalesRate");
            this.txtMinimumSalesRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtMinimumSalesRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMinimumSalesRate.Format = null;
            this.txtMinimumSalesRate.isAllowNegative = false;
            this.txtMinimumSalesRate.isAllowSpecialChar = false;
            this.txtMinimumSalesRate.isNumbersOnly = false;
            this.txtMinimumSalesRate.isNumeric = true;
            this.txtMinimumSalesRate.isTouchable = false;
            this.txtMinimumSalesRate.Name = "txtMinimumSalesRate";
            this.txtMinimumSalesRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtMRP
            // 
            resources.ApplyResources(this.txtMRP, "txtMRP");
            this.txtMRP.BackColor = System.Drawing.SystemColors.Window;
            this.txtMRP.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMRP.Format = null;
            this.txtMRP.isAllowNegative = false;
            this.txtMRP.isAllowSpecialChar = false;
            this.txtMRP.isNumbersOnly = false;
            this.txtMRP.isNumeric = true;
            this.txtMRP.isTouchable = false;
            this.txtMRP.Name = "txtMRP";
            this.txtMRP.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtSalesRate
            // 
            resources.ApplyResources(this.txtSalesRate, "txtSalesRate");
            this.txtSalesRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSalesRate.Format = null;
            this.txtSalesRate.isAllowNegative = false;
            this.txtSalesRate.isAllowSpecialChar = false;
            this.txtSalesRate.isNumbersOnly = false;
            this.txtSalesRate.isNumeric = true;
            this.txtSalesRate.isTouchable = false;
            this.txtSalesRate.Name = "txtSalesRate";
            this.txtSalesRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtPurchaseRate
            // 
            resources.ApplyResources(this.txtPurchaseRate, "txtPurchaseRate");
            this.txtPurchaseRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtPurchaseRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPurchaseRate.Format = null;
            this.txtPurchaseRate.isAllowNegative = false;
            this.txtPurchaseRate.isAllowSpecialChar = false;
            this.txtPurchaseRate.isNumbersOnly = false;
            this.txtPurchaseRate.isNumeric = true;
            this.txtPurchaseRate.isTouchable = false;
            this.txtPurchaseRate.Name = "txtPurchaseRate";
            this.txtPurchaseRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // NewBatchView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSeperator2);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.atPanel3);
            this.Controls.Add(this.atPanel1);
            this.Name = "NewBatchView";
            this.Load += new System.EventHandler(this.NewBatchView_Load);
            this.atPanel1.ResumeLayout(false);
            this.atPanel3.ResumeLayout(false);
            this.atPanel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtBatch;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.TextBoxExt txtProduct;
        private atACCFramework.UserControls.atDateTimePicker dtManfDate;
        private atACCFramework.UserControls.atDateTimePicker dtExpDate;
        private atACCFramework.UserControls.atPanel atPanel3;
		private atACCFramework.UserControls.atLabel atLabel6;
		private atACCFramework.UserControls.TextBoxExt txtBarcode;
		private atACCFramework.UserControls.atLabel lblMRP;
		private atACCFramework.UserControls.atLabel lblMinimumSalesRate;
		private atACCFramework.UserControls.atLabel lblSalesRate;
		private atACCFramework.UserControls.atLabel lblPurchaseRate;
		private atACCFramework.UserControls.TextBoxExt txtMinimumSalesRate;
		private atACCFramework.UserControls.TextBoxExt txtMRP;
		private atACCFramework.UserControls.TextBoxExt txtSalesRate;
		private atACCFramework.UserControls.TextBoxExt txtPurchaseRate;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atLabel lblHeading;
    }
}