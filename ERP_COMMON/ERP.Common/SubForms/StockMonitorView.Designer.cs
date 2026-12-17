namespace atACC.Common
{
    partial class StockMonitorView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StockMonitorView));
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.dgMonitor = new atACCFramework.UserControls.atGridView();
            this.colDepoName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalesRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.dgUnitRates = new atACCFramework.UserControls.atGridView();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPurchaseRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSrate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCF = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRevCF = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.lblLastPurchaseRate = new atACCFramework.UserControls.atLabel();
            this.lblLastSalesRate = new atACCFramework.UserControls.atLabel();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.lblBaseUnit = new atACCFramework.UserControls.atLabel();
            this.lblBaseUnitCap = new atACCFramework.UserControls.atLabel();
            this.pnlUnit = new System.Windows.Forms.Panel();
            this.dgMultirates = new atACCFramework.UserControls.atGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlCommon = new atACCFramework.UserControls.atPanel();
            this.pnlHeader2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgMonitor)).BeginInit();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgUnitRates)).BeginInit();
            this.pnlUnit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgMultirates)).BeginInit();
            this.pnlCommon.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHeading);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // dgMonitor
            // 
            this.dgMonitor.AllowUserToAddRows = false;
            this.dgMonitor.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgMonitor.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgMonitor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgMonitor.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgMonitor.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.dgMonitor, "dgMonitor");
            this.dgMonitor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgMonitor.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDepoName,
            this.colCode,
            this.colName,
            this.colSalesRate,
            this.colStock,
            this.colUnit1,
            this.colUnit2,
            this.colUnit3,
            this.colUnit4});
            this.dgMonitor.EnableHeadersVisualStyles = false;
            this.dgMonitor.EnterKeyNavigation = false;
            this.dgMonitor.LastKey = System.Windows.Forms.Keys.None;
            this.dgMonitor.Name = "dgMonitor";
            this.dgMonitor.RowHeadersVisible = false;
            this.dgMonitor.sGridID = null;
            // 
            // colDepoName
            // 
            this.colDepoName.DataPropertyName = "DepoName";
            this.colDepoName.FillWeight = 107.1784F;
            resources.ApplyResources(this.colDepoName, "colDepoName");
            this.colDepoName.Name = "colDepoName";
            this.colDepoName.ReadOnly = true;
            // 
            // colCode
            // 
            this.colCode.DataPropertyName = "code";
            this.colCode.FillWeight = 97.73255F;
            resources.ApplyResources(this.colCode, "colCode");
            this.colCode.Name = "colCode";
            this.colCode.ReadOnly = true;
            // 
            // colName
            // 
            this.colName.DataPropertyName = "name";
            this.colName.FillWeight = 209.7971F;
            resources.ApplyResources(this.colName, "colName");
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            // 
            // colSalesRate
            // 
            this.colSalesRate.DataPropertyName = "SalesRate";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N2";
            dataGridViewCellStyle3.NullValue = null;
            this.colSalesRate.DefaultCellStyle = dataGridViewCellStyle3;
            this.colSalesRate.FillWeight = 89.52492F;
            resources.ApplyResources(this.colSalesRate, "colSalesRate");
            this.colSalesRate.Name = "colSalesRate";
            this.colSalesRate.ReadOnly = true;
            // 
            // colStock
            // 
            this.colStock.DataPropertyName = "Stock";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "N2";
            dataGridViewCellStyle4.NullValue = null;
            this.colStock.DefaultCellStyle = dataGridViewCellStyle4;
            this.colStock.FillWeight = 99.02795F;
            resources.ApplyResources(this.colStock, "colStock");
            this.colStock.Name = "colStock";
            this.colStock.ReadOnly = true;
            // 
            // colUnit1
            // 
            this.colUnit1.DataPropertyName = "Unit1";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colUnit1.DefaultCellStyle = dataGridViewCellStyle5;
            this.colUnit1.FillWeight = 79.5509F;
            resources.ApplyResources(this.colUnit1, "colUnit1");
            this.colUnit1.Name = "colUnit1";
            this.colUnit1.ReadOnly = true;
            // 
            // colUnit2
            // 
            this.colUnit2.DataPropertyName = "Unit2";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colUnit2.DefaultCellStyle = dataGridViewCellStyle6;
            this.colUnit2.FillWeight = 76.16343F;
            resources.ApplyResources(this.colUnit2, "colUnit2");
            this.colUnit2.Name = "colUnit2";
            this.colUnit2.ReadOnly = true;
            // 
            // colUnit3
            // 
            this.colUnit3.DataPropertyName = "Unit3";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colUnit3.DefaultCellStyle = dataGridViewCellStyle7;
            this.colUnit3.FillWeight = 72.49677F;
            resources.ApplyResources(this.colUnit3, "colUnit3");
            this.colUnit3.Name = "colUnit3";
            this.colUnit3.ReadOnly = true;
            // 
            // colUnit4
            // 
            this.colUnit4.DataPropertyName = "Unit4";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colUnit4.DefaultCellStyle = dataGridViewCellStyle8;
            this.colUnit4.FillWeight = 68.52791F;
            resources.ApplyResources(this.colUnit4, "colUnit4");
            this.colUnit4.Name = "colUnit4";
            this.colUnit4.ReadOnly = true;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.dgMonitor);
            this.pnlMain.Controls.Add(this.lblProductName);
            this.pnlMain.Controls.Add(this.txtProductName);
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Name = "pnlMain";
            // 
            // lblProductName
            // 
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
            // 
            // txtProductName
            // 
            resources.ApplyResources(this.txtProductName, "txtProductName");
            this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProductName.Format = null;
            this.txtProductName.isAllowNegative = false;
            this.txtProductName.isAllowSpecialChar = false;
            this.txtProductName.isNumbersOnly = false;
            this.txtProductName.isNumeric = false;
            this.txtProductName.isTouchable = false;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.TextChanged += new System.EventHandler(this.txtProductName_TextChanged);
            this.txtProductName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductName_KeyPress);
            // 
            // dgUnitRates
            // 
            this.dgUnitRates.AllowUserToAddRows = false;
            this.dgUnitRates.AllowUserToOrderColumns = true;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgUnitRates.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dgUnitRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgUnitRates.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgUnitRates.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            resources.ApplyResources(this.dgUnitRates, "dgUnitRates");
            this.dgUnitRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgUnitRates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colUnit,
            this.colPurchaseRate,
            this.colSrate,
            this.colCF,
            this.colRevCF});
            this.dgUnitRates.EnableHeadersVisualStyles = false;
            this.dgUnitRates.EnterKeyNavigation = false;
            this.dgUnitRates.LastKey = System.Windows.Forms.Keys.None;
            this.dgUnitRates.Name = "dgUnitRates";
            this.dgUnitRates.RowHeadersVisible = false;
            this.dgUnitRates.sGridID = null;
            // 
            // colUnit
            // 
            this.colUnit.DataPropertyName = "Unit";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colUnit.DefaultCellStyle = dataGridViewCellStyle11;
            this.colUnit.FillWeight = 76.14212F;
            resources.ApplyResources(this.colUnit, "colUnit");
            this.colUnit.Name = "colUnit";
            this.colUnit.ReadOnly = true;
            // 
            // colPurchaseRate
            // 
            this.colPurchaseRate.DataPropertyName = "PurchaseRate";
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle12.Format = "N2";
            dataGridViewCellStyle12.NullValue = null;
            this.colPurchaseRate.DefaultCellStyle = dataGridViewCellStyle12;
            this.colPurchaseRate.FillWeight = 127.3146F;
            resources.ApplyResources(this.colPurchaseRate, "colPurchaseRate");
            this.colPurchaseRate.Name = "colPurchaseRate";
            this.colPurchaseRate.ReadOnly = true;
            // 
            // colSrate
            // 
            this.colSrate.DataPropertyName = "SalesRate";
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle13.Format = "N2";
            dataGridViewCellStyle13.NullValue = null;
            this.colSrate.DefaultCellStyle = dataGridViewCellStyle13;
            this.colSrate.FillWeight = 127.3146F;
            resources.ApplyResources(this.colSrate, "colSrate");
            this.colSrate.Name = "colSrate";
            this.colSrate.ReadOnly = true;
            // 
            // colCF
            // 
            this.colCF.DataPropertyName = "CF";
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle14.Format = "N3";
            dataGridViewCellStyle14.NullValue = null;
            this.colCF.DefaultCellStyle = dataGridViewCellStyle14;
            this.colCF.FillWeight = 81.52908F;
            resources.ApplyResources(this.colCF, "colCF");
            this.colCF.Name = "colCF";
            this.colCF.ReadOnly = true;
            // 
            // colRevCF
            // 
            this.colRevCF.DataPropertyName = "RevCF";
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle15.Format = "N3";
            dataGridViewCellStyle15.NullValue = null;
            this.colRevCF.DefaultCellStyle = dataGridViewCellStyle15;
            this.colRevCF.FillWeight = 87.69955F;
            resources.ApplyResources(this.colRevCF, "colRevCF");
            this.colRevCF.Name = "colRevCF";
            this.colRevCF.ReadOnly = true;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // lblLastPurchaseRate
            // 
            this.lblLastPurchaseRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lblLastPurchaseRate, "lblLastPurchaseRate");
            this.lblLastPurchaseRate.Name = "lblLastPurchaseRate";
            this.lblLastPurchaseRate.RequiredField = false;
            // 
            // lblLastSalesRate
            // 
            this.lblLastSalesRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lblLastSalesRate, "lblLastSalesRate");
            this.lblLastSalesRate.Name = "lblLastSalesRate";
            this.lblLastSalesRate.RequiredField = false;
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // lblBaseUnit
            // 
            this.lblBaseUnit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lblBaseUnit, "lblBaseUnit");
            this.lblBaseUnit.Name = "lblBaseUnit";
            this.lblBaseUnit.RequiredField = false;
            // 
            // lblBaseUnitCap
            // 
            resources.ApplyResources(this.lblBaseUnitCap, "lblBaseUnitCap");
            this.lblBaseUnitCap.Name = "lblBaseUnitCap";
            this.lblBaseUnitCap.RequiredField = false;
            // 
            // pnlUnit
            // 
            this.pnlUnit.Controls.Add(this.dgMultirates);
            this.pnlUnit.Controls.Add(this.lblBaseUnit);
            this.pnlUnit.Controls.Add(this.dgUnitRates);
            this.pnlUnit.Controls.Add(this.atLabel1);
            this.pnlUnit.Controls.Add(this.lblBaseUnitCap);
            this.pnlUnit.Controls.Add(this.lblLastPurchaseRate);
            this.pnlUnit.Controls.Add(this.lblLastSalesRate);
            this.pnlUnit.Controls.Add(this.atLabel4);
            resources.ApplyResources(this.pnlUnit, "pnlUnit");
            this.pnlUnit.Name = "pnlUnit";
            // 
            // dgMultirates
            // 
            this.dgMultirates.AllowUserToAddRows = false;
            this.dgMultirates.AllowUserToOrderColumns = true;
            dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgMultirates.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
            this.dgMultirates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgMultirates.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle17.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgMultirates.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            resources.ApplyResources(this.dgMultirates, "dgMultirates");
            this.dgMultirates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgMultirates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3});
            this.dgMultirates.EnableHeadersVisualStyles = false;
            this.dgMultirates.EnterKeyNavigation = false;
            this.dgMultirates.LastKey = System.Windows.Forms.Keys.None;
            this.dgMultirates.Name = "dgMultirates";
            this.dgMultirates.RowHeadersVisible = false;
            this.dgMultirates.sGridID = null;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Multirate";
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle18;
            resources.ApplyResources(this.dataGridViewTextBoxColumn1, "dataGridViewTextBoxColumn1");
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "PurchaseRate";
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle19.Format = "N2";
            dataGridViewCellStyle19.NullValue = null;
            this.dataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle19;
            resources.ApplyResources(this.dataGridViewTextBoxColumn2, "dataGridViewTextBoxColumn2");
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "SalesRate";
            dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle20.Format = "N2";
            dataGridViewCellStyle20.NullValue = null;
            this.dataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle20;
            resources.ApplyResources(this.dataGridViewTextBoxColumn3, "dataGridViewTextBoxColumn3");
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // pnlCommon
            // 
            this.pnlCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCommon.Controls.Add(this.pnlMain);
            this.pnlCommon.Controls.Add(this.pnlUnit);
            resources.ApplyResources(this.pnlCommon, "pnlCommon");
            this.pnlCommon.Name = "pnlCommon";
            // 
            // StockMonitorView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCommon);
            this.KeyPreview = true;
            this.Name = "StockMonitorView";
            this.Load += new System.EventHandler(this.StockMonitorView_Load);
            this.Shown += new System.EventHandler(this.StockMonitorView_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.StockMonitorView_KeyDown);
            this.Controls.SetChildIndex(this.pnlCommon, 0);
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgMonitor)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgUnitRates)).EndInit();
            this.pnlUnit.ResumeLayout(false);
            this.pnlUnit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgMultirates)).EndInit();
            this.pnlCommon.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atGridView dgMonitor;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGridView dgUnitRates;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atLabel lblLastPurchaseRate;
        private atACCFramework.UserControls.atLabel lblLastSalesRate;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atLabel lblBaseUnit;
        private atACCFramework.UserControls.atLabel lblBaseUnitCap;
        private System.Windows.Forms.Panel pnlUnit;
        private atACCFramework.UserControls.atPanel pnlCommon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepoName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit4;
        private atACCFramework.UserControls.atLabel lblProductName;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atGridView dgMultirates;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchaseRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSrate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCF;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRevCF;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
    }
}