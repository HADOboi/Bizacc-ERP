namespace atACC.ADM.Tools
{
    partial class BarcodePrinterView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BarcodePrinterView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlMiddle = new atACCFramework.UserControls.atPanel();
            this.txtVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.cmbTransaction = new atACCFramework.UserControls.ComboBoxExt();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.lblTransaction = new atACCFramework.UserControls.atLabel();
            this.dgMain = new atACCFramework.UserControls.atGridView();
            this.bndSearch = new System.Windows.Forms.BindingSource(this.components);
            this.bindRates = new System.Windows.Forms.BindingSource(this.components);
            this.bindBatches = new System.Windows.Forms.BindingSource(this.components);
            this.bindUnits = new System.Windows.Forms.BindingSource(this.components);
            this.bindBarcodePrinter = new System.Windows.Forms.BindingSource(this.components);
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnPrint = new atACCFramework.UserControls.atButton();
            this.btnNew = new atACCFramework.UserControls.atButton();
            this.col_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Slno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Batch = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_Unit = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_MultiRate = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_UserType1 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_UserType2 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_UserType3 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_UserType4 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_ManufDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.Col_ExpiryDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.Col_Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SalesQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SalesRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SalesAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlMiddle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bndSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindRates)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindBatches)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindUnits)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindBarcodePrinter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlMiddle
            // 
            resources.ApplyResources(this.pnlMiddle, "pnlMiddle");
            this.pnlMiddle.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMiddle.Controls.Add(this.txtVoucherNo);
            this.pnlMiddle.Controls.Add(this.cmbTransaction);
            this.pnlMiddle.Controls.Add(this.lblVoucherNo);
            this.pnlMiddle.Controls.Add(this.lblTransaction);
            this.pnlMiddle.Controls.Add(this.dgMain);
            this.pnlMiddle.Name = "pnlMiddle";
            // 
            // txtVoucherNo
            // 
            this.txtVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.Format = null;
            this.txtVoucherNo.isAllowNegative = false;
            this.txtVoucherNo.isAllowSpecialChar = false;
            this.txtVoucherNo.isNumbersOnly = false;
            this.txtVoucherNo.isNumeric = false;
            this.txtVoucherNo.isReverseSign = false;
            this.txtVoucherNo.isTouchable = false;
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtVoucherNo.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtVoucherNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVoucherNo_KeyDown);
            // 
            // cmbTransaction
            // 
            this.cmbTransaction.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTransaction.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTransaction.DropDownHeight = 300;
            this.cmbTransaction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbTransaction, "cmbTransaction");
            this.cmbTransaction.FormattingEnabled = true;
            this.cmbTransaction.Name = "cmbTransaction";
            this.cmbTransaction.SelectedValueChanged += new System.EventHandler(this.cmbTransaction_SelectedValueChanged);
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.lblVoucherNo.Editable = false;
            this.lblVoucherNo.Edited = false;
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // lblTransaction
            // 
            resources.ApplyResources(this.lblTransaction, "lblTransaction");
            this.lblTransaction.Editable = false;
            this.lblTransaction.Edited = false;
            this.lblTransaction.Name = "lblTransaction";
            this.lblTransaction.RequiredField = false;
            // 
            // dgMain
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgMain.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgMain, "dgMain");
            this.dgMain.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgMain.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgMain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgMain.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Id,
            this.Col_Slno,
            this.col_ProductID,
            this.col_Code,
            this.Col_ProductName,
            this.Col_Batch,
            this.Col_Unit,
            this.Col_MultiRate,
            this.Col_UserType1,
            this.Col_UserType2,
            this.Col_UserType3,
            this.Col_UserType4,
            this.Col_ManufDate,
            this.Col_ExpiryDate,
            this.Col_Qty,
            this.Col_SalesQty,
            this.Col_SalesRate,
            this.Col_SalesAmount});
            this.dgMain.EnableHeadersVisualStyles = false;
            this.dgMain.EnterKeyNavigation = false;
            this.dgMain.LastKey = System.Windows.Forms.Keys.None;
            this.dgMain.Name = "dgMain";
            this.dgMain.sGridID = null;
            this.dgMain.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgMain_CellEndEdit);
            this.dgMain.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgMain_CellEnter);
            this.dgMain.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgMain_DataError);
            this.dgMain.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgMain_EditingControlShowing);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnPrint);
            this.pnlFooter.Controls.Add(this.btnNew);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnPrint.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.tsBarcode_Click);
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNew.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnNew, "btnNew");
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Name = "btnNew";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.tsNew_Click);
            // 
            // col_Id
            // 
            this.col_Id.DataPropertyName = "id";
            resources.ApplyResources(this.col_Id, "col_Id");
            this.col_Id.Name = "col_Id";
            // 
            // Col_Slno
            // 
            this.Col_Slno.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Col_Slno.DataPropertyName = "SlNo";
            resources.ApplyResources(this.Col_Slno, "Col_Slno");
            this.Col_Slno.Name = "Col_Slno";
            this.Col_Slno.ReadOnly = true;
            // 
            // col_ProductID
            // 
            this.col_ProductID.DataPropertyName = "FK_ProductID";
            resources.ApplyResources(this.col_ProductID, "col_ProductID");
            this.col_ProductID.Name = "col_ProductID";
            // 
            // col_Code
            // 
            this.col_Code.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.col_Code.DataPropertyName = "ProductCode";
            resources.ApplyResources(this.col_Code, "col_Code");
            this.col_Code.Name = "col_Code";
            // 
            // Col_ProductName
            // 
            this.Col_ProductName.DataPropertyName = "ProductName";
            this.Col_ProductName.FillWeight = 300F;
            resources.ApplyResources(this.Col_ProductName, "Col_ProductName");
            this.Col_ProductName.Name = "Col_ProductName";
            // 
            // Col_Batch
            // 
            this.Col_Batch.DataPropertyName = "FK_BatchID";
            this.Col_Batch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.Col_Batch, "Col_Batch");
            this.Col_Batch.Name = "Col_Batch";
            this.Col_Batch.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_Batch.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Col_Unit
            // 
            this.Col_Unit.DataPropertyName = "FK_UnitID";
            this.Col_Unit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.Col_Unit, "Col_Unit");
            this.Col_Unit.Name = "Col_Unit";
            this.Col_Unit.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_Unit.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Col_MultiRate
            // 
            this.Col_MultiRate.DataPropertyName = "FK_RateID";
            this.Col_MultiRate.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.Col_MultiRate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.Col_MultiRate, "Col_MultiRate");
            this.Col_MultiRate.Name = "Col_MultiRate";
            this.Col_MultiRate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_MultiRate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Col_UserType1
            // 
            this.Col_UserType1.DataPropertyName = "UserType1";
            this.Col_UserType1.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.Col_UserType1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.Col_UserType1, "Col_UserType1");
            this.Col_UserType1.Name = "Col_UserType1";
            this.Col_UserType1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_UserType1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Col_UserType2
            // 
            this.Col_UserType2.DataPropertyName = "UserType2";
            this.Col_UserType2.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.Col_UserType2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.Col_UserType2, "Col_UserType2");
            this.Col_UserType2.Name = "Col_UserType2";
            this.Col_UserType2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_UserType2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Col_UserType3
            // 
            this.Col_UserType3.DataPropertyName = "UserType3";
            this.Col_UserType3.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.Col_UserType3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.Col_UserType3, "Col_UserType3");
            this.Col_UserType3.Name = "Col_UserType3";
            this.Col_UserType3.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_UserType3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Col_UserType4
            // 
            this.Col_UserType4.DataPropertyName = "UserType4";
            this.Col_UserType4.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.Col_UserType4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.Col_UserType4, "Col_UserType4");
            this.Col_UserType4.Name = "Col_UserType4";
            this.Col_UserType4.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_UserType4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Col_ManufDate
            // 
            this.Col_ManufDate.DataPropertyName = "ManufDate";
            resources.ApplyResources(this.Col_ManufDate, "Col_ManufDate");
            this.Col_ManufDate.Name = "Col_ManufDate";
            this.Col_ManufDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_ManufDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Col_ExpiryDate
            // 
            this.Col_ExpiryDate.DataPropertyName = "ExpiryDate";
            resources.ApplyResources(this.Col_ExpiryDate, "Col_ExpiryDate");
            this.Col_ExpiryDate.Name = "Col_ExpiryDate";
            this.Col_ExpiryDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_ExpiryDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Col_Qty
            // 
            this.Col_Qty.DataPropertyName = "Qty";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Col_Qty.DefaultCellStyle = dataGridViewCellStyle3;
            this.Col_Qty.FillWeight = 50F;
            resources.ApplyResources(this.Col_Qty, "Col_Qty");
            this.Col_Qty.Name = "Col_Qty";
            // 
            // Col_SalesQty
            // 
            this.Col_SalesQty.DataPropertyName = "SalesQty";
            resources.ApplyResources(this.Col_SalesQty, "Col_SalesQty");
            this.Col_SalesQty.Name = "Col_SalesQty";
            // 
            // Col_SalesRate
            // 
            this.Col_SalesRate.DataPropertyName = "SalesRate";
            resources.ApplyResources(this.Col_SalesRate, "Col_SalesRate");
            this.Col_SalesRate.Name = "Col_SalesRate";
            // 
            // Col_SalesAmount
            // 
            this.Col_SalesAmount.DataPropertyName = "SalesAmount";
            resources.ApplyResources(this.Col_SalesAmount, "Col_SalesAmount");
            this.Col_SalesAmount.Name = "Col_SalesAmount";
            // 
            // BarcodePrinterView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pnlMiddle);
            this.KeyPreview = true;
            this.Name = "BarcodePrinterView";
            this.Load += new System.EventHandler(this.BarcodePrinter_Load);
            this.Shown += new System.EventHandler(this.BarcodePrinterView_Shown);
            this.pnlMiddle.ResumeLayout(false);
            this.pnlMiddle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bndSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindRates)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindBatches)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindUnits)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindBarcodePrinter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
		private atACCFramework.UserControls.atPanel pnlMiddle;
		private atACCFramework.UserControls.atGridView dgMain;
        private System.Windows.Forms.BindingSource bndSearch;
        private System.Windows.Forms.BindingSource bindRates;
        private System.Windows.Forms.BindingSource bindBatches;
		private System.Windows.Forms.BindingSource bindUnits;
        private System.Windows.Forms.BindingSource bindBarcodePrinter;
        private atACCFramework.UserControls.atLabel lblTransaction;
		private atACCFramework.UserControls.TextBoxExt txtVoucherNo;
		private atACCFramework.UserControls.atLabel lblVoucherNo;
		private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.ComboBoxExt cmbTransaction;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnPrint;
        private atACCFramework.UserControls.atButton btnNew;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Slno;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ProductID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ProductName;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_Batch;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_Unit;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_MultiRate;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_UserType1;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_UserType2;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_UserType3;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_UserType4;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn Col_ManufDate;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn Col_ExpiryDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SalesQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SalesRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SalesAmount;
    }
}