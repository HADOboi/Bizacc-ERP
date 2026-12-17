namespace atACC.ANI.Transactions
{
    partial class BarcodeSearchView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BarcodeSearchView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtSearch = new atACCFramework.UserControls.TextBoxExt();
            this.dgBarcodeSearch = new atACCFramework.UserControls.atGridView();
            this.col_Bcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Pname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Batch = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Unit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_MultiRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PurchaseRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SalesRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Stock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bindBarcodeSearch = new System.Windows.Forms.BindingSource(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgBarcodeSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindBarcodeSearch)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.SystemColors.Window;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtSearch, "txtSearch");
            this.txtSearch.Format = null;
            this.txtSearch.isAllowNegative = false;
            this.txtSearch.isAllowSpecialChar = false;
            this.txtSearch.isNumbersOnly = false;
            this.txtSearch.isNumeric = false;
            this.txtSearch.isTouchable = true;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSearch.TextChanged += new System.EventHandler(this.txtBarcode_TextChanged);
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // dgBarcodeSearch
            // 
            this.dgBarcodeSearch.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgBarcodeSearch.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgBarcodeSearch.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgBarcodeSearch.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.dgBarcodeSearch, "dgBarcodeSearch");
            this.dgBarcodeSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgBarcodeSearch.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Bcode,
            this.col_Code,
            this.col_Pname,
            this.col_Batch,
            this.col_Unit,
            this.col_MultiRate,
            this.col_PurchaseRate,
            this.col_SalesRate,
            this.col_Stock});
            this.dgBarcodeSearch.EnableHeadersVisualStyles = false;
            this.dgBarcodeSearch.EnterKeyNavigation = false;
            this.dgBarcodeSearch.LastKey = System.Windows.Forms.Keys.None;
            this.dgBarcodeSearch.Name = "dgBarcodeSearch";
            this.dgBarcodeSearch.sGridID = null;
            // 
            // col_Bcode
            // 
            this.col_Bcode.DataPropertyName = "Barcode";
            this.col_Bcode.FillWeight = 99.11065F;
            resources.ApplyResources(this.col_Bcode, "col_Bcode");
            this.col_Bcode.Name = "col_Bcode";
            this.col_Bcode.ReadOnly = true;
            // 
            // col_Code
            // 
            this.col_Code.DataPropertyName = "Code";
            this.col_Code.FillWeight = 67.74757F;
            resources.ApplyResources(this.col_Code, "col_Code");
            this.col_Code.Name = "col_Code";
            this.col_Code.ReadOnly = true;
            // 
            // col_Pname
            // 
            this.col_Pname.DataPropertyName = "ProductName";
            this.col_Pname.FillWeight = 217.702F;
            resources.ApplyResources(this.col_Pname, "col_Pname");
            this.col_Pname.Name = "col_Pname";
            this.col_Pname.ReadOnly = true;
            // 
            // col_Batch
            // 
            this.col_Batch.DataPropertyName = "BatchName";
            this.col_Batch.FillWeight = 86.68144F;
            resources.ApplyResources(this.col_Batch, "col_Batch");
            this.col_Batch.Name = "col_Batch";
            this.col_Batch.ReadOnly = true;
            // 
            // col_Unit
            // 
            this.col_Unit.DataPropertyName = "Unit";
            this.col_Unit.FillWeight = 74.00758F;
            resources.ApplyResources(this.col_Unit, "col_Unit");
            this.col_Unit.Name = "col_Unit";
            this.col_Unit.ReadOnly = true;
            // 
            // col_MultiRate
            // 
            this.col_MultiRate.DataPropertyName = "MultiRate";
            this.col_MultiRate.FillWeight = 94.76982F;
            resources.ApplyResources(this.col_MultiRate, "col_MultiRate");
            this.col_MultiRate.Name = "col_MultiRate";
            this.col_MultiRate.ReadOnly = true;
            // 
            // col_PurchaseRate
            // 
            this.col_PurchaseRate.DataPropertyName = "PurchaseRate";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_PurchaseRate.DefaultCellStyle = dataGridViewCellStyle3;
            this.col_PurchaseRate.FillWeight = 91.74813F;
            resources.ApplyResources(this.col_PurchaseRate, "col_PurchaseRate");
            this.col_PurchaseRate.Name = "col_PurchaseRate";
            this.col_PurchaseRate.ReadOnly = true;
            // 
            // col_SalesRate
            // 
            this.col_SalesRate.DataPropertyName = "SalesRate";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_SalesRate.DefaultCellStyle = dataGridViewCellStyle4;
            this.col_SalesRate.FillWeight = 91.74813F;
            resources.ApplyResources(this.col_SalesRate, "col_SalesRate");
            this.col_SalesRate.Name = "col_SalesRate";
            this.col_SalesRate.ReadOnly = true;
            // 
            // col_Stock
            // 
            this.col_Stock.DataPropertyName = "Stock";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_Stock.DefaultCellStyle = dataGridViewCellStyle5;
            this.col_Stock.FillWeight = 93.05257F;
            resources.ApplyResources(this.col_Stock, "col_Stock");
            this.col_Stock.Name = "col_Stock";
            this.col_Stock.ReadOnly = true;
            // 
            // bindBarcodeSearch
            // 
            this.bindBarcodeSearch.AllowNew = false;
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
            // BarcodeSearchView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dgBarcodeSearch);
            this.Controls.Add(this.txtSearch);
            this.Name = "BarcodeSearchView";
            this.Load += new System.EventHandler(this.BarcodeSearchView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgBarcodeSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindBarcodeSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.TextBoxExt txtSearch;
        private atACCFramework.UserControls.atGridView dgBarcodeSearch;
        private System.Windows.Forms.BindingSource bindBarcodeSearch;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Bcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Pname;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Batch;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Unit;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_MultiRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PurchaseRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SalesRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Stock;
        private System.Windows.Forms.Button btnClose;
    }
}