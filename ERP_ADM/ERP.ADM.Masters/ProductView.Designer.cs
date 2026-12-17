namespace atACC.ADM.Masters
{
    partial class ProductView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tbProduct = new atACCFramework.UserControls.atTabControl();
            this.tbpStcokLevel = new System.Windows.Forms.TabPage();
            this.GrpStockLevel = new atACCFramework.UserControls.atGroupBox();
            this.txtMaximumLimit = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel7 = new atACCFramework.UserControls.atLabel();
            this.txtReOrderLimit = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            this.txtMinLimit = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.tbpUnitsBatches = new System.Windows.Forms.TabPage();
            this.grpDefaultUnit = new atACCFramework.UserControls.atGroupBox();
            this.comboBoxExt2 = new atACCFramework.UserControls.ComboBoxExt();
            this.comboBoxExt1 = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel10 = new atACCFramework.UserControls.atLabel();
            this.atLabel9 = new atACCFramework.UserControls.atLabel();
            this.cmbSaleUnit = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel34 = new atACCFramework.UserControls.atLabel();
            this.atLabel33 = new atACCFramework.UserControls.atLabel();
            this.cmbPurUnit = new atACCFramework.UserControls.ComboBoxExt();
            this.grpBatches = new atACCFramework.UserControls.atGroupBox();
            this.dgBatches = new atACCFramework.UserControls.atGridView();
            this.col_BatchName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ManufDate = new atACCFramework.UserControls.CalendarColumn();
            this.col_ExpiryDate = new atACCFramework.UserControls.CalendarColumn();
            this.bindBatches = new System.Windows.Forms.BindingSource(this.components);
            this.grpUnits = new atACCFramework.UserControls.atGroupBox();
            this.dgUnits = new atACCFramework.UserControls.atGridView();
            this.col_UnitShortName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_isBaseUnit = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.col_CF = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_RevCF = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bindUnits = new System.Windows.Forms.BindingSource(this.components);
            this.tbpProductSlab = new System.Windows.Forms.TabPage();
            this.GrpProductSlab = new atACCFramework.UserControls.atGroupBox();
            this.dgProductSlab = new atACCFramework.UserControls.atGridView();
            this.col_MVTransactionType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_SlabType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Slab = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.bindSlabs = new System.Windows.Forms.BindingSource(this.components);
            this.tbpProductRates = new System.Windows.Forms.TabPage();
            this.GrpProductRates = new atACCFramework.UserControls.atGroupBox();
            this.dgProductRates = new atACCFramework.UserControls.atGridView();
            this.col_PratesBatchID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_PrateUnit = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_prateMultiRate = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_UserType1 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_UserType2 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_UserType3 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_UserType4 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_PurchaseRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SalesRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_MRPRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_MinimumSalesRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_BarCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_QrCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tbpUserFields = new System.Windows.Forms.TabPage();
            this.GrpUserFields = new atACCFramework.UserControls.atGroupBox();
            this.txtUserField4 = new atACCFramework.UserControls.TextBoxExt();
            this.lblUserField1 = new atACCFramework.UserControls.atLabel();
            this.txtUserField2 = new atACCFramework.UserControls.TextBoxExt();
            this.lblAddress3 = new atACCFramework.UserControls.atLabel();
            this.txtUserField3 = new atACCFramework.UserControls.TextBoxExt();
            this.lblUserField3 = new atACCFramework.UserControls.atLabel();
            this.txtUserField1 = new atACCFramework.UserControls.TextBoxExt();
            this.lblUserField2 = new atACCFramework.UserControls.atLabel();
            this.chkWeighingScale = new atACCFramework.UserControls.atCheckBox();
            this.chkNonStockItem = new atACCFramework.UserControls.atCheckBox();
            this.cbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.txtCode = new atACCFramework.UserControls.TextBoxExt();
            this.txtDescription = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.pnlOptionBar = new System.Windows.Forms.Panel();
            this.btnUserFileds = new System.Windows.Forms.Button();
            this.btnProductRates = new System.Windows.Forms.Button();
            this.btnProductSlab = new System.Windows.Forms.Button();
            this.btnUnitandBatches = new System.Windows.Forms.Button();
            this.btnStockLevel = new System.Windows.Forms.Button();
            this.btnUpload = new atACCFramework.UserControls.atButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.GrpProductDetails = new atACCFramework.UserControls.atGroupBox();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.bindRates = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.tbProduct.SuspendLayout();
            this.tbpStcokLevel.SuspendLayout();
            this.GrpStockLevel.SuspendLayout();
            this.tbpUnitsBatches.SuspendLayout();
            this.grpDefaultUnit.SuspendLayout();
            this.grpBatches.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgBatches)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindBatches)).BeginInit();
            this.grpUnits.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgUnits)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindUnits)).BeginInit();
            this.tbpProductSlab.SuspendLayout();
            this.GrpProductSlab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgProductSlab)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindSlabs)).BeginInit();
            this.tbpProductRates.SuspendLayout();
            this.GrpProductRates.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgProductRates)).BeginInit();
            this.tbpUserFields.SuspendLayout();
            this.GrpUserFields.SuspendLayout();
            this.pnlOptionBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.GrpProductDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindRates)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // tbProduct
            // 
            resources.ApplyResources(this.tbProduct, "tbProduct");
            this.tbProduct.Controls.Add(this.tbpStcokLevel);
            this.tbProduct.Controls.Add(this.tbpUnitsBatches);
            this.tbProduct.Controls.Add(this.tbpProductSlab);
            this.tbProduct.Controls.Add(this.tbpProductRates);
            this.tbProduct.Controls.Add(this.tbpUserFields);
            this.tbProduct.Name = "tbProduct";
            this.tbProduct.SelectedIndex = 0;
            // 
            // tbpStcokLevel
            // 
            this.tbpStcokLevel.BackColor = System.Drawing.SystemColors.Window;
            this.tbpStcokLevel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbpStcokLevel.Controls.Add(this.GrpStockLevel);
            resources.ApplyResources(this.tbpStcokLevel, "tbpStcokLevel");
            this.tbpStcokLevel.Name = "tbpStcokLevel";
            // 
            // GrpStockLevel
            // 
            resources.ApplyResources(this.GrpStockLevel, "GrpStockLevel");
            this.GrpStockLevel.BackColor = System.Drawing.Color.Transparent;
            this.GrpStockLevel.Controls.Add(this.txtMaximumLimit);
            this.GrpStockLevel.Controls.Add(this.atLabel7);
            this.GrpStockLevel.Controls.Add(this.txtReOrderLimit);
            this.GrpStockLevel.Controls.Add(this.atLabel6);
            this.GrpStockLevel.Controls.Add(this.txtMinLimit);
            this.GrpStockLevel.Controls.Add(this.atLabel5);
            this.GrpStockLevel.Name = "GrpStockLevel";
            this.GrpStockLevel.TabStop = false;
            // 
            // txtMaximumLimit
            // 
            this.txtMaximumLimit.BackColor = System.Drawing.SystemColors.Window;
            this.txtMaximumLimit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMaximumLimit.Format = null;
            this.txtMaximumLimit.isAllowNegative = false;
            this.txtMaximumLimit.isAllowSpecialChar = false;
            this.txtMaximumLimit.isNumeric = true;
            this.txtMaximumLimit.isTouchable = false;
            resources.ApplyResources(this.txtMaximumLimit, "txtMaximumLimit");
            this.txtMaximumLimit.Name = "txtMaximumLimit";
            this.txtMaximumLimit.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtMaximumLimit.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMaximumLimit_KeyDown);
            // 
            // atLabel7
            // 
            resources.ApplyResources(this.atLabel7, "atLabel7");
            this.atLabel7.Name = "atLabel7";
            this.atLabel7.RequiredField = false;
            // 
            // txtReOrderLimit
            // 
            this.txtReOrderLimit.BackColor = System.Drawing.SystemColors.Window;
            this.txtReOrderLimit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReOrderLimit.Format = null;
            this.txtReOrderLimit.isAllowNegative = false;
            this.txtReOrderLimit.isAllowSpecialChar = false;
            this.txtReOrderLimit.isNumeric = true;
            this.txtReOrderLimit.isTouchable = false;
            resources.ApplyResources(this.txtReOrderLimit, "txtReOrderLimit");
            this.txtReOrderLimit.Name = "txtReOrderLimit";
            this.txtReOrderLimit.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel6
            // 
            resources.ApplyResources(this.atLabel6, "atLabel6");
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            // 
            // txtMinLimit
            // 
            this.txtMinLimit.BackColor = System.Drawing.SystemColors.Window;
            this.txtMinLimit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMinLimit.Format = null;
            this.txtMinLimit.isAllowNegative = false;
            this.txtMinLimit.isAllowSpecialChar = false;
            this.txtMinLimit.isNumeric = true;
            this.txtMinLimit.isTouchable = false;
            resources.ApplyResources(this.txtMinLimit, "txtMinLimit");
            this.txtMinLimit.Name = "txtMinLimit";
            this.txtMinLimit.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // tbpUnitsBatches
            // 
            this.tbpUnitsBatches.BackColor = System.Drawing.SystemColors.Window;
            this.tbpUnitsBatches.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbpUnitsBatches.Controls.Add(this.grpDefaultUnit);
            this.tbpUnitsBatches.Controls.Add(this.grpBatches);
            this.tbpUnitsBatches.Controls.Add(this.grpUnits);
            resources.ApplyResources(this.tbpUnitsBatches, "tbpUnitsBatches");
            this.tbpUnitsBatches.Name = "tbpUnitsBatches";
            // 
            // grpDefaultUnit
            // 
            resources.ApplyResources(this.grpDefaultUnit, "grpDefaultUnit");
            this.grpDefaultUnit.BackColor = System.Drawing.Color.Transparent;
            this.grpDefaultUnit.Controls.Add(this.comboBoxExt2);
            this.grpDefaultUnit.Controls.Add(this.comboBoxExt1);
            this.grpDefaultUnit.Controls.Add(this.atLabel10);
            this.grpDefaultUnit.Controls.Add(this.atLabel9);
            this.grpDefaultUnit.Controls.Add(this.cmbSaleUnit);
            this.grpDefaultUnit.Controls.Add(this.atLabel34);
            this.grpDefaultUnit.Controls.Add(this.atLabel33);
            this.grpDefaultUnit.Controls.Add(this.cmbPurUnit);
            this.grpDefaultUnit.Name = "grpDefaultUnit";
            this.grpDefaultUnit.TabStop = false;
            // 
            // comboBoxExt2
            // 
            this.comboBoxExt2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxExt2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxExt2.DropDownHeight = 300;
            resources.ApplyResources(this.comboBoxExt2, "comboBoxExt2");
            this.comboBoxExt2.FormattingEnabled = true;
            this.comboBoxExt2.Name = "comboBoxExt2";
            // 
            // comboBoxExt1
            // 
            this.comboBoxExt1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxExt1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxExt1.DropDownHeight = 300;
            resources.ApplyResources(this.comboBoxExt1, "comboBoxExt1");
            this.comboBoxExt1.FormattingEnabled = true;
            this.comboBoxExt1.Name = "comboBoxExt1";
            // 
            // atLabel10
            // 
            resources.ApplyResources(this.atLabel10, "atLabel10");
            this.atLabel10.Name = "atLabel10";
            this.atLabel10.RequiredField = false;
            // 
            // atLabel9
            // 
            resources.ApplyResources(this.atLabel9, "atLabel9");
            this.atLabel9.Name = "atLabel9";
            this.atLabel9.RequiredField = false;
            // 
            // cmbSaleUnit
            // 
            this.cmbSaleUnit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSaleUnit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSaleUnit.DropDownHeight = 300;
            resources.ApplyResources(this.cmbSaleUnit, "cmbSaleUnit");
            this.cmbSaleUnit.FormattingEnabled = true;
            this.cmbSaleUnit.Name = "cmbSaleUnit";
            // 
            // atLabel34
            // 
            resources.ApplyResources(this.atLabel34, "atLabel34");
            this.atLabel34.Name = "atLabel34";
            this.atLabel34.RequiredField = false;
            // 
            // atLabel33
            // 
            resources.ApplyResources(this.atLabel33, "atLabel33");
            this.atLabel33.Name = "atLabel33";
            this.atLabel33.RequiredField = false;
            // 
            // cmbPurUnit
            // 
            this.cmbPurUnit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPurUnit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPurUnit.DropDownHeight = 300;
            resources.ApplyResources(this.cmbPurUnit, "cmbPurUnit");
            this.cmbPurUnit.FormattingEnabled = true;
            this.cmbPurUnit.Name = "cmbPurUnit";
            // 
            // grpBatches
            // 
            resources.ApplyResources(this.grpBatches, "grpBatches");
            this.grpBatches.BackColor = System.Drawing.Color.Transparent;
            this.grpBatches.Controls.Add(this.dgBatches);
            this.grpBatches.Name = "grpBatches";
            this.grpBatches.TabStop = false;
            // 
            // dgBatches
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgBatches.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgBatches, "dgBatches");
            this.dgBatches.AutoGenerateColumns = false;
            this.dgBatches.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgBatches.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgBatches.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgBatches.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_BatchName,
            this.col_Description,
            this.col_ManufDate,
            this.col_ExpiryDate});
            this.dgBatches.DataSource = this.bindBatches;
            this.dgBatches.EnableHeadersVisualStyles = false;
            this.dgBatches.EnterKeyNavigation = false;
            this.dgBatches.LastKey = System.Windows.Forms.Keys.None;
            this.dgBatches.Name = "dgBatches";
            this.dgBatches.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgBatches_CellEndEdit);
            this.dgBatches.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgBatches_KeyDown);
            // 
            // col_BatchName
            // 
            this.col_BatchName.DataPropertyName = "BatchName";
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.col_BatchName.DefaultCellStyle = dataGridViewCellStyle3;
            this.col_BatchName.FillWeight = 99.04631F;
            resources.ApplyResources(this.col_BatchName, "col_BatchName");
            this.col_BatchName.Name = "col_BatchName";
            // 
            // col_Description
            // 
            this.col_Description.DataPropertyName = "Description";
            this.col_Description.FillWeight = 99.04631F;
            resources.ApplyResources(this.col_Description, "col_Description");
            this.col_Description.Name = "col_Description";
            this.col_Description.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_ManufDate
            // 
            this.col_ManufDate.DataPropertyName = "ManufDate";
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.col_ManufDate.DefaultCellStyle = dataGridViewCellStyle4;
            this.col_ManufDate.FillWeight = 116.2944F;
            resources.ApplyResources(this.col_ManufDate, "col_ManufDate");
            this.col_ManufDate.Name = "col_ManufDate";
            this.col_ManufDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_ManufDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_ExpiryDate
            // 
            this.col_ExpiryDate.DataPropertyName = "ExpiryDate";
            this.col_ExpiryDate.FillWeight = 122.1611F;
            resources.ApplyResources(this.col_ExpiryDate, "col_ExpiryDate");
            this.col_ExpiryDate.Name = "col_ExpiryDate";
            this.col_ExpiryDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_ExpiryDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // grpUnits
            // 
            resources.ApplyResources(this.grpUnits, "grpUnits");
            this.grpUnits.BackColor = System.Drawing.Color.Transparent;
            this.grpUnits.Controls.Add(this.dgUnits);
            this.grpUnits.Name = "grpUnits";
            this.grpUnits.TabStop = false;
            // 
            // dgUnits
            // 
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgUnits.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.dgUnits, "dgUnits");
            this.dgUnits.AutoGenerateColumns = false;
            this.dgUnits.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Open Sans", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgUnits.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgUnits.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgUnits.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_UnitShortName,
            this.col_isBaseUnit,
            this.col_CF,
            this.col_RevCF});
            this.dgUnits.DataSource = this.bindUnits;
            this.dgUnits.EnableHeadersVisualStyles = false;
            this.dgUnits.EnterKeyNavigation = false;
            this.dgUnits.LastKey = System.Windows.Forms.Keys.None;
            this.dgUnits.Name = "dgUnits";
            this.dgUnits.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgUnits_CellBeginEdit);
            this.dgUnits.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgUnits_CellEndEdit);
            this.dgUnits.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgUnits_CellEnter);
            this.dgUnits.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgUnits_KeyDown);
            // 
            // col_UnitShortName
            // 
            this.col_UnitShortName.DataPropertyName = "Name";
            this.col_UnitShortName.FillWeight = 105.9645F;
            resources.ApplyResources(this.col_UnitShortName, "col_UnitShortName");
            this.col_UnitShortName.Name = "col_UnitShortName";
            // 
            // col_isBaseUnit
            // 
            this.col_isBaseUnit.DataPropertyName = "isBaseUnit";
            this.col_isBaseUnit.FillWeight = 76.14214F;
            resources.ApplyResources(this.col_isBaseUnit, "col_isBaseUnit");
            this.col_isBaseUnit.Name = "col_isBaseUnit";
            // 
            // col_CF
            // 
            this.col_CF.DataPropertyName = "CF";
            this.col_CF.FillWeight = 105.9645F;
            resources.ApplyResources(this.col_CF, "col_CF");
            this.col_CF.Name = "col_CF";
            // 
            // col_RevCF
            // 
            this.col_RevCF.DataPropertyName = "RevCF";
            this.col_RevCF.FillWeight = 105.9645F;
            resources.ApplyResources(this.col_RevCF, "col_RevCF");
            this.col_RevCF.Name = "col_RevCF";
            // 
            // bindUnits
            // 
            this.bindUnits.AddingNew += new System.ComponentModel.AddingNewEventHandler(this.bindUnits_AddingNew);
            // 
            // tbpProductSlab
            // 
            this.tbpProductSlab.BackColor = System.Drawing.SystemColors.Window;
            this.tbpProductSlab.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbpProductSlab.Controls.Add(this.GrpProductSlab);
            resources.ApplyResources(this.tbpProductSlab, "tbpProductSlab");
            this.tbpProductSlab.Name = "tbpProductSlab";
            // 
            // GrpProductSlab
            // 
            resources.ApplyResources(this.GrpProductSlab, "GrpProductSlab");
            this.GrpProductSlab.BackColor = System.Drawing.Color.Transparent;
            this.GrpProductSlab.Controls.Add(this.dgProductSlab);
            this.GrpProductSlab.Name = "GrpProductSlab";
            this.GrpProductSlab.TabStop = false;
            // 
            // dgProductSlab
            // 
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgProductSlab.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            resources.ApplyResources(this.dgProductSlab, "dgProductSlab");
            this.dgProductSlab.AutoGenerateColumns = false;
            this.dgProductSlab.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Open Sans", 9F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProductSlab.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgProductSlab.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgProductSlab.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_MVTransactionType,
            this.col_SlabType,
            this.col_Slab});
            this.dgProductSlab.DataSource = this.bindSlabs;
            this.dgProductSlab.EnableHeadersVisualStyles = false;
            this.dgProductSlab.EnterKeyNavigation = false;
            this.dgProductSlab.LastKey = System.Windows.Forms.Keys.None;
            this.dgProductSlab.Name = "dgProductSlab";
            this.dgProductSlab.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgProductSlab_KeyDown);
            // 
            // col_MVTransactionType
            // 
            this.col_MVTransactionType.DataPropertyName = "FK_MasterValueTransactionType";
            this.col_MVTransactionType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_MVTransactionType, "col_MVTransactionType");
            this.col_MVTransactionType.Name = "col_MVTransactionType";
            // 
            // col_SlabType
            // 
            this.col_SlabType.DataPropertyName = "FK_MasterValueSlabTypeID";
            this.col_SlabType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_SlabType, "col_SlabType");
            this.col_SlabType.Name = "col_SlabType";
            // 
            // col_Slab
            // 
            this.col_Slab.DataPropertyName = "FK_SlabID";
            this.col_Slab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_Slab, "col_Slab");
            this.col_Slab.Name = "col_Slab";
            // 
            // tbpProductRates
            // 
            this.tbpProductRates.BackColor = System.Drawing.SystemColors.Window;
            this.tbpProductRates.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbpProductRates.Controls.Add(this.GrpProductRates);
            resources.ApplyResources(this.tbpProductRates, "tbpProductRates");
            this.tbpProductRates.Name = "tbpProductRates";
            // 
            // GrpProductRates
            // 
            resources.ApplyResources(this.GrpProductRates, "GrpProductRates");
            this.GrpProductRates.BackColor = System.Drawing.Color.Transparent;
            this.GrpProductRates.Controls.Add(this.dgProductRates);
            this.GrpProductRates.Name = "GrpProductRates";
            this.GrpProductRates.TabStop = false;
            // 
            // dgProductRates
            // 
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgProductRates.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            resources.ApplyResources(this.dgProductRates, "dgProductRates");
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Open Sans", 9F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProductRates.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgProductRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgProductRates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_PratesBatchID,
            this.col_PrateUnit,
            this.col_prateMultiRate,
            this.col_UserType1,
            this.col_UserType2,
            this.col_UserType3,
            this.col_UserType4,
            this.col_PurchaseRate,
            this.col_SalesRate,
            this.col_MRPRate,
            this.col_MinimumSalesRate,
            this.col_BarCode,
            this.col_QrCode});
            this.dgProductRates.EnableHeadersVisualStyles = false;
            this.dgProductRates.EnterKeyNavigation = false;
            this.dgProductRates.LastKey = System.Windows.Forms.Keys.None;
            this.dgProductRates.Name = "dgProductRates";
            this.dgProductRates.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgProductRates_EditingControlShowing);
            this.dgProductRates.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgProductRates_KeyDown);
            // 
            // col_PratesBatchID
            // 
            this.col_PratesBatchID.DataPropertyName = "FK_BatchID";
            this.col_PratesBatchID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_PratesBatchID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_PratesBatchID, "col_PratesBatchID");
            this.col_PratesBatchID.Name = "col_PratesBatchID";
            // 
            // col_PrateUnit
            // 
            this.col_PrateUnit.DataPropertyName = "FK_UnitID";
            this.col_PrateUnit.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_PrateUnit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_PrateUnit, "col_PrateUnit");
            this.col_PrateUnit.Name = "col_PrateUnit";
            // 
            // col_prateMultiRate
            // 
            this.col_prateMultiRate.DataPropertyName = "FK_RateID";
            this.col_prateMultiRate.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_prateMultiRate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_prateMultiRate, "col_prateMultiRate");
            this.col_prateMultiRate.Name = "col_prateMultiRate";
            // 
            // col_UserType1
            // 
            this.col_UserType1.DataPropertyName = "UserType1";
            this.col_UserType1.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_UserType1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_UserType1, "col_UserType1");
            this.col_UserType1.Name = "col_UserType1";
            // 
            // col_UserType2
            // 
            this.col_UserType2.DataPropertyName = "UserType2";
            this.col_UserType2.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_UserType2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_UserType2, "col_UserType2");
            this.col_UserType2.Name = "col_UserType2";
            // 
            // col_UserType3
            // 
            this.col_UserType3.DataPropertyName = "UserType3";
            this.col_UserType3.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_UserType3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_UserType3, "col_UserType3");
            this.col_UserType3.Name = "col_UserType3";
            // 
            // col_UserType4
            // 
            this.col_UserType4.DataPropertyName = "UserType4";
            this.col_UserType4.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_UserType4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_UserType4, "col_UserType4");
            this.col_UserType4.Name = "col_UserType4";
            // 
            // col_PurchaseRate
            // 
            this.col_PurchaseRate.DataPropertyName = "PurchaseRate";
            resources.ApplyResources(this.col_PurchaseRate, "col_PurchaseRate");
            this.col_PurchaseRate.Name = "col_PurchaseRate";
            // 
            // col_SalesRate
            // 
            this.col_SalesRate.DataPropertyName = "SalesRate";
            resources.ApplyResources(this.col_SalesRate, "col_SalesRate");
            this.col_SalesRate.Name = "col_SalesRate";
            // 
            // col_MRPRate
            // 
            this.col_MRPRate.DataPropertyName = "MRPRate";
            resources.ApplyResources(this.col_MRPRate, "col_MRPRate");
            this.col_MRPRate.Name = "col_MRPRate";
            // 
            // col_MinimumSalesRate
            // 
            this.col_MinimumSalesRate.DataPropertyName = "MinimumSalesRate";
            resources.ApplyResources(this.col_MinimumSalesRate, "col_MinimumSalesRate");
            this.col_MinimumSalesRate.Name = "col_MinimumSalesRate";
            // 
            // col_BarCode
            // 
            this.col_BarCode.DataPropertyName = "barcode";
            resources.ApplyResources(this.col_BarCode, "col_BarCode");
            this.col_BarCode.Name = "col_BarCode";
            // 
            // col_QrCode
            // 
            this.col_QrCode.DataPropertyName = "qrcode";
            resources.ApplyResources(this.col_QrCode, "col_QrCode");
            this.col_QrCode.Name = "col_QrCode";
            // 
            // tbpUserFields
            // 
            this.tbpUserFields.BackColor = System.Drawing.SystemColors.Window;
            this.tbpUserFields.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbpUserFields.Controls.Add(this.GrpUserFields);
            resources.ApplyResources(this.tbpUserFields, "tbpUserFields");
            this.tbpUserFields.Name = "tbpUserFields";
            // 
            // GrpUserFields
            // 
            resources.ApplyResources(this.GrpUserFields, "GrpUserFields");
            this.GrpUserFields.BackColor = System.Drawing.Color.Transparent;
            this.GrpUserFields.Controls.Add(this.txtUserField4);
            this.GrpUserFields.Controls.Add(this.lblUserField1);
            this.GrpUserFields.Controls.Add(this.txtUserField2);
            this.GrpUserFields.Controls.Add(this.lblAddress3);
            this.GrpUserFields.Controls.Add(this.txtUserField3);
            this.GrpUserFields.Controls.Add(this.lblUserField3);
            this.GrpUserFields.Controls.Add(this.txtUserField1);
            this.GrpUserFields.Controls.Add(this.lblUserField2);
            this.GrpUserFields.Name = "GrpUserFields";
            this.GrpUserFields.TabStop = false;
            // 
            // txtUserField4
            // 
            resources.ApplyResources(this.txtUserField4, "txtUserField4");
            this.txtUserField4.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserField4.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUserField4.Format = null;
            this.txtUserField4.isAllowNegative = false;
            this.txtUserField4.isAllowSpecialChar = false;
            this.txtUserField4.isNumeric = false;
            this.txtUserField4.isTouchable = false;
            this.txtUserField4.Name = "txtUserField4";
            this.txtUserField4.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtUserField4.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUserField4_KeyDown);
            // 
            // lblUserField1
            // 
            resources.ApplyResources(this.lblUserField1, "lblUserField1");
            this.lblUserField1.Name = "lblUserField1";
            this.lblUserField1.RequiredField = false;
            // 
            // txtUserField2
            // 
            resources.ApplyResources(this.txtUserField2, "txtUserField2");
            this.txtUserField2.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserField2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUserField2.Format = null;
            this.txtUserField2.isAllowNegative = false;
            this.txtUserField2.isAllowSpecialChar = false;
            this.txtUserField2.isNumeric = false;
            this.txtUserField2.isTouchable = false;
            this.txtUserField2.Name = "txtUserField2";
            this.txtUserField2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblAddress3
            // 
            resources.ApplyResources(this.lblAddress3, "lblAddress3");
            this.lblAddress3.Name = "lblAddress3";
            this.lblAddress3.RequiredField = false;
            // 
            // txtUserField3
            // 
            resources.ApplyResources(this.txtUserField3, "txtUserField3");
            this.txtUserField3.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserField3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUserField3.Format = null;
            this.txtUserField3.isAllowNegative = false;
            this.txtUserField3.isAllowSpecialChar = false;
            this.txtUserField3.isNumeric = false;
            this.txtUserField3.isTouchable = false;
            this.txtUserField3.Name = "txtUserField3";
            this.txtUserField3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblUserField3
            // 
            resources.ApplyResources(this.lblUserField3, "lblUserField3");
            this.lblUserField3.Name = "lblUserField3";
            this.lblUserField3.RequiredField = false;
            // 
            // txtUserField1
            // 
            resources.ApplyResources(this.txtUserField1, "txtUserField1");
            this.txtUserField1.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserField1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUserField1.Format = null;
            this.txtUserField1.isAllowNegative = false;
            this.txtUserField1.isAllowSpecialChar = false;
            this.txtUserField1.isNumeric = false;
            this.txtUserField1.isTouchable = false;
            this.txtUserField1.Name = "txtUserField1";
            this.txtUserField1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblUserField2
            // 
            resources.ApplyResources(this.lblUserField2, "lblUserField2");
            this.lblUserField2.Name = "lblUserField2";
            this.lblUserField2.RequiredField = false;
            // 
            // chkWeighingScale
            // 
            resources.ApplyResources(this.chkWeighingScale, "chkWeighingScale");
            this.chkWeighingScale.Name = "chkWeighingScale";
            this.chkWeighingScale.UseVisualStyleBackColor = true;
            this.chkWeighingScale.Leave += new System.EventHandler(this.chkWeighingScale_Leave);
            // 
            // chkNonStockItem
            // 
            resources.ApplyResources(this.chkNonStockItem, "chkNonStockItem");
            this.chkNonStockItem.Name = "chkNonStockItem";
            this.chkNonStockItem.UseVisualStyleBackColor = true;
            // 
            // cbProductGroup
            // 
            resources.ApplyResources(this.cbProductGroup, "cbProductGroup");
            this.cbProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbProductGroup.DropDownHeight = 300;
            this.cbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProductGroup.FormattingEnabled = true;
            this.cbProductGroup.Name = "cbProductGroup";
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // txtCode
            // 
            resources.ApplyResources(this.txtCode, "txtCode");
            this.txtCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCode.Format = null;
            this.txtCode.isAllowNegative = false;
            this.txtCode.isAllowSpecialChar = false;
            this.txtCode.isNumeric = false;
            this.txtCode.isTouchable = false;
            this.txtCode.Name = "txtCode";
            this.txtCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtDescription
            // 
            resources.ApplyResources(this.txtDescription, "txtDescription");
            this.txtDescription.BackColor = System.Drawing.SystemColors.Window;
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDescription.Format = null;
            this.txtDescription.isAllowNegative = false;
            this.txtDescription.isAllowSpecialChar = false;
            this.txtDescription.isNumeric = false;
            this.txtDescription.isTouchable = false;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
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
            // txtProductName
            // 
            resources.ApplyResources(this.txtProductName, "txtProductName");
            this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProductName.Format = null;
            this.txtProductName.isAllowNegative = false;
            this.txtProductName.isAllowSpecialChar = false;
            this.txtProductName.isNumeric = false;
            this.txtProductName.isTouchable = false;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // pnlOptionBar
            // 
            resources.ApplyResources(this.pnlOptionBar, "pnlOptionBar");
            this.pnlOptionBar.BackColor = System.Drawing.Color.DarkGray;
            this.pnlOptionBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOptionBar.Controls.Add(this.btnUserFileds);
            this.pnlOptionBar.Controls.Add(this.btnProductRates);
            this.pnlOptionBar.Controls.Add(this.btnProductSlab);
            this.pnlOptionBar.Controls.Add(this.btnUnitandBatches);
            this.pnlOptionBar.Controls.Add(this.btnStockLevel);
            this.pnlOptionBar.Controls.Add(this.btnUpload);
            this.pnlOptionBar.Controls.Add(this.pictureBox1);
            this.pnlOptionBar.Name = "pnlOptionBar";
            // 
            // btnUserFileds
            // 
            this.btnUserFileds.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.btnUserFileds, "btnUserFileds");
            this.btnUserFileds.ForeColor = System.Drawing.SystemColors.Window;
            this.btnUserFileds.Name = "btnUserFileds";
            this.btnUserFileds.UseVisualStyleBackColor = false;
            this.btnUserFileds.Click += new System.EventHandler(this.rbtUserFileds_Click);
            // 
            // btnProductRates
            // 
            this.btnProductRates.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.btnProductRates, "btnProductRates");
            this.btnProductRates.ForeColor = System.Drawing.SystemColors.Window;
            this.btnProductRates.Name = "btnProductRates";
            this.btnProductRates.UseVisualStyleBackColor = false;
            this.btnProductRates.Click += new System.EventHandler(this.rbtProductRates_Click);
            // 
            // btnProductSlab
            // 
            this.btnProductSlab.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.btnProductSlab, "btnProductSlab");
            this.btnProductSlab.ForeColor = System.Drawing.SystemColors.Window;
            this.btnProductSlab.Name = "btnProductSlab";
            this.btnProductSlab.UseVisualStyleBackColor = false;
            this.btnProductSlab.Click += new System.EventHandler(this.rbtProductSlab_Click);
            // 
            // btnUnitandBatches
            // 
            this.btnUnitandBatches.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.btnUnitandBatches, "btnUnitandBatches");
            this.btnUnitandBatches.ForeColor = System.Drawing.SystemColors.Window;
            this.btnUnitandBatches.Name = "btnUnitandBatches";
            this.btnUnitandBatches.UseVisualStyleBackColor = false;
            this.btnUnitandBatches.Click += new System.EventHandler(this.rbtUnitandBatches_Click);
            // 
            // btnStockLevel
            // 
            this.btnStockLevel.BackColor = System.Drawing.Color.DimGray;
            resources.ApplyResources(this.btnStockLevel, "btnStockLevel");
            this.btnStockLevel.ForeColor = System.Drawing.SystemColors.Window;
            this.btnStockLevel.Name = "btnStockLevel";
            this.btnStockLevel.UseVisualStyleBackColor = false;
            this.btnStockLevel.Click += new System.EventHandler(this.rbtStockLevel_Click);
            // 
            // btnUpload
            // 
            this.btnUpload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnUpload.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnUpload, "btnUpload");
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.Window;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMain.Controls.Add(this.GrpProductDetails);
            this.pnlMain.Name = "pnlMain";
            // 
            // GrpProductDetails
            // 
            resources.ApplyResources(this.GrpProductDetails, "GrpProductDetails");
            this.GrpProductDetails.BackColor = System.Drawing.Color.Transparent;
            this.GrpProductDetails.Controls.Add(this.txtDescription);
            this.GrpProductDetails.Controls.Add(this.chkWeighingScale);
            this.GrpProductDetails.Controls.Add(this.txtProductName);
            this.GrpProductDetails.Controls.Add(this.chkNonStockItem);
            this.GrpProductDetails.Controls.Add(this.atLabel2);
            this.GrpProductDetails.Controls.Add(this.atLabel3);
            this.GrpProductDetails.Controls.Add(this.cbProductGroup);
            this.GrpProductDetails.Controls.Add(this.atLabel1);
            this.GrpProductDetails.Controls.Add(this.atLabel4);
            this.GrpProductDetails.Controls.Add(this.txtCode);
            this.GrpProductDetails.Controls.Add(this.lblMandatory1);
            this.GrpProductDetails.Controls.Add(this.lblMandatory2);
            this.GrpProductDetails.Controls.Add(this.lblMandatory3);
            this.GrpProductDetails.Name = "GrpProductDetails";
            this.GrpProductDetails.TabStop = false;
            // 
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.lblMandatory3.Name = "lblMandatory3";
            // 
            // ProductView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionBar);
            this.Controls.Add(this.tbProduct);
            this.Name = "ProductView";
            this.NewRecord = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.ProductView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.ProductView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.ProductView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.ProductView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.ProductView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.ProductView_atDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.ProductView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.ProductView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.ProductView_atBeforeSearch);
            this.Load += new System.EventHandler(this.ProductView_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ProductView_KeyDown);
            this.Controls.SetChildIndex(this.tbProduct, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlOptionBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.tbProduct.ResumeLayout(false);
            this.tbpStcokLevel.ResumeLayout(false);
            this.GrpStockLevel.ResumeLayout(false);
            this.GrpStockLevel.PerformLayout();
            this.tbpUnitsBatches.ResumeLayout(false);
            this.grpDefaultUnit.ResumeLayout(false);
            this.grpDefaultUnit.PerformLayout();
            this.grpBatches.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgBatches)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindBatches)).EndInit();
            this.grpUnits.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgUnits)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindUnits)).EndInit();
            this.tbpProductSlab.ResumeLayout(false);
            this.GrpProductSlab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgProductSlab)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindSlabs)).EndInit();
            this.tbpProductRates.ResumeLayout(false);
            this.GrpProductRates.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgProductRates)).EndInit();
            this.tbpUserFields.ResumeLayout(false);
            this.GrpUserFields.ResumeLayout(false);
            this.GrpUserFields.PerformLayout();
            this.pnlOptionBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.GrpProductDetails.ResumeLayout(false);
            this.GrpProductDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindRates)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtCode;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.TextBoxExt txtDescription;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atTabControl tbProduct;
        private System.Windows.Forms.TabPage tbpStcokLevel;
        private System.Windows.Forms.TabPage tbpUnitsBatches;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.ComboBoxExt cbProductGroup;
        private atACCFramework.UserControls.atGroupBox grpBatches;
        private atACCFramework.UserControls.atGridView dgBatches;
        private atACCFramework.UserControls.atGroupBox grpUnits;
        private atACCFramework.UserControls.atGridView dgUnits;
        private atACCFramework.UserControls.atGroupBox GrpStockLevel;
        private atACCFramework.UserControls.TextBoxExt txtMaximumLimit;
        private atACCFramework.UserControls.atLabel atLabel7;
        private atACCFramework.UserControls.TextBoxExt txtReOrderLimit;
        private atACCFramework.UserControls.atLabel atLabel6;
        private atACCFramework.UserControls.TextBoxExt txtMinLimit;
        private atACCFramework.UserControls.atLabel atLabel5;
        private System.Windows.Forms.TabPage tbpProductSlab;
        private atACCFramework.UserControls.atGroupBox GrpProductSlab;
        private atACCFramework.UserControls.atGridView dgProductSlab;
        private System.Windows.Forms.TabPage tbpProductRates;
        private atACCFramework.UserControls.atGroupBox GrpProductRates;
        private atACCFramework.UserControls.atGridView dgProductRates;
        private System.Windows.Forms.BindingSource bindUnits;
        private System.Windows.Forms.BindingSource bindBatches;
        private System.Windows.Forms.BindingSource bindSlabs;
        private System.Windows.Forms.BindingSource bindRates;
        private System.Windows.Forms.TabPage tbpUserFields;
        private atACCFramework.UserControls.atLabel lblUserField1;
        private atACCFramework.UserControls.atLabel lblAddress3;
        private atACCFramework.UserControls.atLabel lblUserField3;
        private atACCFramework.UserControls.atLabel lblUserField2;
        private atACCFramework.UserControls.TextBoxExt txtUserField1;
        private atACCFramework.UserControls.TextBoxExt txtUserField4;
        private atACCFramework.UserControls.TextBoxExt txtUserField3;
        private atACCFramework.UserControls.TextBoxExt txtUserField2;
        private atACCFramework.UserControls.atCheckBox chkWeighingScale;
        private atACCFramework.UserControls.atCheckBox chkNonStockItem;
        private System.Windows.Forms.Panel pnlOptionBar;
        private System.Windows.Forms.Button btnProductSlab;
        private System.Windows.Forms.Button btnUnitandBatches;
        private System.Windows.Forms.Button btnStockLevel;
        private atACCFramework.UserControls.atButton btnUpload;
        private System.Windows.Forms.PictureBox pictureBox1;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox GrpProductDetails;
        private System.Windows.Forms.Button btnUserFileds;
        private System.Windows.Forms.Button btnProductRates;
        private atACCFramework.UserControls.atGroupBox GrpUserFields;
        private atACCFramework.UserControls.atGroupBox grpDefaultUnit;
        private atACCFramework.UserControls.ComboBoxExt comboBoxExt2;
        private atACCFramework.UserControls.atLabel atLabel10;
        private atACCFramework.UserControls.ComboBoxExt comboBoxExt1;
        private atACCFramework.UserControls.atLabel atLabel9;
        private atACCFramework.UserControls.ComboBoxExt cmbSaleUnit;
        private atACCFramework.UserControls.atLabel atLabel34;
        private atACCFramework.UserControls.atLabel atLabel33;
        private atACCFramework.UserControls.ComboBoxExt cmbPurUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_UnitShortName;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_isBaseUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CF;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_RevCF;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_BatchName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Description;
        private atACCFramework.UserControls.CalendarColumn col_ManufDate;
        private atACCFramework.UserControls.CalendarColumn col_ExpiryDate;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_MVTransactionType;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_SlabType;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Slab;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_PratesBatchID;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_PrateUnit;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_prateMultiRate;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_UserType1;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_UserType2;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_UserType3;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_UserType4;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PurchaseRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SalesRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_MRPRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_MinimumSalesRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_BarCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_QrCode;
    }
}