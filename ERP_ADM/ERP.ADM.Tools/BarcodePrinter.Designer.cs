namespace atACC.ADM.Tools
{
    partial class BarcodePrinter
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BarcodePrinter));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
			this.pnlHeading = new atACCFramework.UserControls.atPanel();
			this.atLabel1 = new atACCFramework.UserControls.atLabel();
			this.atPanel1 = new atACCFramework.UserControls.atPanel();
			this.dgMain = new atACCFramework.UserControls.atGridView();
			this.col_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Col_Slno = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.col_ProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Col_ProductCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Col_ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Col_Batch = new System.Windows.Forms.DataGridViewComboBoxColumn();
			this.Col_Unit = new System.Windows.Forms.DataGridViewComboBoxColumn();
			this.Col_MultiRate = new System.Windows.Forms.DataGridViewComboBoxColumn();
			this.Col_UserType1 = new System.Windows.Forms.DataGridViewComboBoxColumn();
			this.Col_UserType2 = new System.Windows.Forms.DataGridViewComboBoxColumn();
			this.Col_UserType3 = new System.Windows.Forms.DataGridViewComboBoxColumn();
			this.Col_UserType4 = new System.Windows.Forms.DataGridViewComboBoxColumn();
			this.Col_PurchaseRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Col_NewPurchaseRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Col_SalesRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Col_NewSalesRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Col_MRPRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Col_NewMRPRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Col_MinimumSalesRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Col_NewMinimumSalesRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.bndSearch = new System.Windows.Forms.BindingSource(this.components);
			this.bindRates = new System.Windows.Forms.BindingSource(this.components);
			this.bindBatches = new System.Windows.Forms.BindingSource(this.components);
			this.bindUnits = new System.Windows.Forms.BindingSource(this.components);
			this.bindApplyRate = new System.Windows.Forms.BindingSource(this.components);
			((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
			this.pnlHeading.SuspendLayout();
			this.atPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgMain)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.bndSearch)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.bindRates)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.bindBatches)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.bindUnits)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.bindApplyRate)).BeginInit();
			this.SuspendLayout();
			// 
			// pnlHeading
			// 
			resources.ApplyResources(this.pnlHeading, "pnlHeading");
			this.pnlHeading.BackColor = System.Drawing.Color.Transparent;
			this.pnlHeading.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.pnlHeading.Controls.Add(this.atLabel1);
			this.pnlHeading.Name = "pnlHeading";
			// 
			// atLabel1
			// 
			resources.ApplyResources(this.atLabel1, "atLabel1");
			this.atLabel1.Name = "atLabel1";
			this.atLabel1.RequiredField = false;
			// 
			// atPanel1
			// 
			resources.ApplyResources(this.atPanel1, "atPanel1");
			this.atPanel1.BackColor = System.Drawing.Color.Transparent;
			this.atPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.atPanel1.Controls.Add(this.dgMain);
			this.atPanel1.Name = "atPanel1";
			// 
			// dgMain
			// 
			resources.ApplyResources(this.dgMain, "dgMain");
			dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(217)))), ((int)(((byte)(160)))));
			dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgMain.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
			this.dgMain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgMain.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Id,
            this.Col_Slno,
            this.col_ProductID,
            this.Col_ProductCode,
            this.Col_ProductName,
            this.Col_Batch,
            this.Col_Unit,
            this.Col_MultiRate,
            this.Col_UserType1,
            this.Col_UserType2,
            this.Col_UserType3,
            this.Col_UserType4,
            this.Col_PurchaseRate,
            this.Col_NewPurchaseRate,
            this.Col_SalesRate,
            this.Col_NewSalesRate,
            this.Col_MRPRate,
            this.Col_NewMRPRate,
            this.Col_MinimumSalesRate,
            this.Col_NewMinimumSalesRate});
			this.dgMain.EnableHeadersVisualStyles = false;
			this.dgMain.EnterKeyNavigation = false;
			this.dgMain.LastKey = System.Windows.Forms.Keys.None;
			this.dgMain.Name = "dgMain";
			this.dgMain.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgMain_DataError);
			this.dgMain.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgMain_EditingControlShowing);
			// 
			// col_Id
			// 
			this.col_Id.DataPropertyName = "id";
			this.col_Id.Frozen = true;
			resources.ApplyResources(this.col_Id, "col_Id");
			this.col_Id.Name = "col_Id";
			// 
			// Col_Slno
			// 
			this.Col_Slno.Frozen = true;
			resources.ApplyResources(this.Col_Slno, "Col_Slno");
			this.Col_Slno.Name = "Col_Slno";
			this.Col_Slno.ReadOnly = true;
			// 
			// col_ProductID
			// 
			this.col_ProductID.DataPropertyName = "FK_ProductID";
			this.col_ProductID.Frozen = true;
			resources.ApplyResources(this.col_ProductID, "col_ProductID");
			this.col_ProductID.Name = "col_ProductID";
			this.col_ProductID.ReadOnly = true;
			// 
			// Col_ProductCode
			// 
			this.Col_ProductCode.DataPropertyName = "ProductCode";
			this.Col_ProductCode.Frozen = true;
			resources.ApplyResources(this.Col_ProductCode, "Col_ProductCode");
			this.Col_ProductCode.Name = "Col_ProductCode";
			this.Col_ProductCode.ReadOnly = true;
			// 
			// Col_ProductName
			// 
			this.Col_ProductName.DataPropertyName = "ProductName";
			this.Col_ProductName.Frozen = true;
			resources.ApplyResources(this.Col_ProductName, "Col_ProductName");
			this.Col_ProductName.Name = "Col_ProductName";
			// 
			// Col_Batch
			// 
			this.Col_Batch.DataPropertyName = "FK_BatchID";
			this.Col_Batch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.Col_Batch.Frozen = true;
			resources.ApplyResources(this.Col_Batch, "Col_Batch");
			this.Col_Batch.Name = "Col_Batch";
			this.Col_Batch.Resizable = System.Windows.Forms.DataGridViewTriState.True;
			this.Col_Batch.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
			// 
			// Col_Unit
			// 
			this.Col_Unit.DataPropertyName = "FK_UnitID";
			this.Col_Unit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.Col_Unit.Frozen = true;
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
			this.Col_MultiRate.Frozen = true;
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
			this.Col_UserType1.Frozen = true;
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
			this.Col_UserType2.Frozen = true;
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
			this.Col_UserType3.Frozen = true;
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
			this.Col_UserType4.Frozen = true;
			resources.ApplyResources(this.Col_UserType4, "Col_UserType4");
			this.Col_UserType4.Name = "Col_UserType4";
			this.Col_UserType4.Resizable = System.Windows.Forms.DataGridViewTriState.True;
			this.Col_UserType4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
			// 
			// Col_PurchaseRate
			// 
			this.Col_PurchaseRate.DataPropertyName = "PurchaseRate";
			resources.ApplyResources(this.Col_PurchaseRate, "Col_PurchaseRate");
			this.Col_PurchaseRate.Name = "Col_PurchaseRate";
			this.Col_PurchaseRate.ReadOnly = true;
			// 
			// Col_NewPurchaseRate
			// 
			this.Col_NewPurchaseRate.DataPropertyName = "NewPurchaseRate";
			resources.ApplyResources(this.Col_NewPurchaseRate, "Col_NewPurchaseRate");
			this.Col_NewPurchaseRate.Name = "Col_NewPurchaseRate";
			// 
			// Col_SalesRate
			// 
			this.Col_SalesRate.DataPropertyName = "SalesRate";
			resources.ApplyResources(this.Col_SalesRate, "Col_SalesRate");
			this.Col_SalesRate.Name = "Col_SalesRate";
			this.Col_SalesRate.ReadOnly = true;
			// 
			// Col_NewSalesRate
			// 
			this.Col_NewSalesRate.DataPropertyName = "NewSalesRate";
			resources.ApplyResources(this.Col_NewSalesRate, "Col_NewSalesRate");
			this.Col_NewSalesRate.Name = "Col_NewSalesRate";
			// 
			// Col_MRPRate
			// 
			this.Col_MRPRate.DataPropertyName = "MRPRate";
			resources.ApplyResources(this.Col_MRPRate, "Col_MRPRate");
			this.Col_MRPRate.Name = "Col_MRPRate";
			this.Col_MRPRate.ReadOnly = true;
			// 
			// Col_NewMRPRate
			// 
			this.Col_NewMRPRate.DataPropertyName = "NewMRPRate";
			resources.ApplyResources(this.Col_NewMRPRate, "Col_NewMRPRate");
			this.Col_NewMRPRate.Name = "Col_NewMRPRate";
			// 
			// Col_MinimumSalesRate
			// 
			this.Col_MinimumSalesRate.DataPropertyName = "MinimumSalesRate";
			resources.ApplyResources(this.Col_MinimumSalesRate, "Col_MinimumSalesRate");
			this.Col_MinimumSalesRate.Name = "Col_MinimumSalesRate";
			this.Col_MinimumSalesRate.ReadOnly = true;
			// 
			// Col_NewMinimumSalesRate
			// 
			this.Col_NewMinimumSalesRate.DataPropertyName = "NewMinimumSalesRate";
			resources.ApplyResources(this.Col_NewMinimumSalesRate, "Col_NewMinimumSalesRate");
			this.Col_NewMinimumSalesRate.Name = "Col_NewMinimumSalesRate";
			// 
			// BarcodePrinter
			// 
			resources.ApplyResources(this, "$this");
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.Window;
			this.Controls.Add(this.atPanel1);
			this.Controls.Add(this.pnlHeading);
			this.Name = "BarcodePrinter";
			this.NewRecord = true;
			this.atOkClick += new atACCFramework.BaseClasses.OKClickEventHandler(this.ApplyRates_atOkClick);
			this.atValidate += new atACCFramework.BaseClasses.ValidateOKClickHandler(this.ApplyRates_atValidate);
			this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.ApplyRates_atInitialise);
			this.Controls.SetChildIndex(this.pnlHeading, 0);
			this.Controls.SetChildIndex(this.atPanel1, 0);
			((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
			this.pnlHeading.ResumeLayout(false);
			this.pnlHeading.PerformLayout();
			this.atPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgMain)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.bndSearch)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.bindRates)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.bindBatches)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.bindUnits)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.bindApplyRate)).EndInit();
			this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlHeading;
        private atACCFramework.UserControls.atLabel atLabel1;
		private atACCFramework.UserControls.atPanel atPanel1;
		private atACCFramework.UserControls.atGridView dgMain;
        private System.Windows.Forms.BindingSource bndSearch;
        private System.Windows.Forms.BindingSource bindRates;
        private System.Windows.Forms.BindingSource bindBatches;
		private System.Windows.Forms.BindingSource bindUnits;
		private System.Windows.Forms.BindingSource bindApplyRate;
		private System.Windows.Forms.DataGridViewTextBoxColumn col_Id;
		private System.Windows.Forms.DataGridViewTextBoxColumn Col_Slno;
		private System.Windows.Forms.DataGridViewTextBoxColumn col_ProductID;
		private System.Windows.Forms.DataGridViewTextBoxColumn Col_ProductCode;
		private System.Windows.Forms.DataGridViewTextBoxColumn Col_ProductName;
		private System.Windows.Forms.DataGridViewComboBoxColumn Col_Batch;
		private System.Windows.Forms.DataGridViewComboBoxColumn Col_Unit;
		private System.Windows.Forms.DataGridViewComboBoxColumn Col_MultiRate;
		private System.Windows.Forms.DataGridViewComboBoxColumn Col_UserType1;
		private System.Windows.Forms.DataGridViewComboBoxColumn Col_UserType2;
		private System.Windows.Forms.DataGridViewComboBoxColumn Col_UserType3;
		private System.Windows.Forms.DataGridViewComboBoxColumn Col_UserType4;
		private System.Windows.Forms.DataGridViewTextBoxColumn Col_PurchaseRate;
		private System.Windows.Forms.DataGridViewTextBoxColumn Col_NewPurchaseRate;
		private System.Windows.Forms.DataGridViewTextBoxColumn Col_SalesRate;
		private System.Windows.Forms.DataGridViewTextBoxColumn Col_NewSalesRate;
		private System.Windows.Forms.DataGridViewTextBoxColumn Col_MRPRate;
		private System.Windows.Forms.DataGridViewTextBoxColumn Col_NewMRPRate;
		private System.Windows.Forms.DataGridViewTextBoxColumn Col_MinimumSalesRate;
		private System.Windows.Forms.DataGridViewTextBoxColumn Col_NewMinimumSalesRate;
    }
}