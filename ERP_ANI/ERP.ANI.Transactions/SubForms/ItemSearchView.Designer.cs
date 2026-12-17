namespace atACC.ANI.Transactions.SubForms
{
    partial class ItemSearchView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ItemSearchView));
            this.lstItemSearch = new atACCFramework.UserControls.atListView();
            this.hdrid = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrStock = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrPrate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrSrate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrDescription = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrPriceCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrInterBarcode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrUserField1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrUserField2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrUserField3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrUserField4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrUserField5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrUserField6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrUserField7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrUserField8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrUserField9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrUserField10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrwaccost = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.picProduct = new System.Windows.Forms.PictureBox();
            this.lblProductName = new System.Windows.Forms.Label();
            this.lblStockLimit = new System.Windows.Forms.Label();
            this.txtItem = new atACCFramework.UserControls.TextBoxItemSearch();
            this.btnClose = new System.Windows.Forms.Button();
            this.pcSearch = new System.Windows.Forms.PictureBox();
            this.grppurchase = new atACCFramework.UserControls.atGroupBox();
            this.lstpurchase = new atACCFramework.UserControls.atListView();
            this.hdrpiunit = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrpirate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grpsales = new atACCFramework.UserControls.atGroupBox();
            this.lstsalesrates = new atACCFramework.UserControls.atListView();
            this.hdrsiunit = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrsisrate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblLastSalesRate = new atACCFramework.UserControls.atLabel();
            this.lblLastSalesRateCap = new atACCFramework.UserControls.atLabel();
            this.lblLastPurchaseRate = new atACCFramework.UserControls.atLabel();
            this.lbllastpratecap = new atACCFramework.UserControls.atLabel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnSelectedItem = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcSearch)).BeginInit();
            this.grppurchase.SuspendLayout();
            this.grpsales.SuspendLayout();
            this.SuspendLayout();
            // 
            // lstItemSearch
            // 
            this.lstItemSearch.Activation = System.Windows.Forms.ItemActivation.OneClick;
            resources.ApplyResources(this.lstItemSearch, "lstItemSearch");
            this.lstItemSearch.BackColor = System.Drawing.Color.White;
            this.lstItemSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstItemSearch.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.hdrid,
            this.hdrName,
            this.hdrCode,
            this.hdrStock,
            this.hdrPrate,
            this.hdrwaccost,
            this.hdrSrate,
            this.hdrDescription,
            this.hdrPriceCode,
            this.hdrInterBarcode,
            this.hdrUserField1,
            this.hdrUserField2,
            this.hdrUserField3,
            this.hdrUserField4,
            this.hdrUserField5,
            this.hdrUserField6,
            this.hdrUserField7,
            this.hdrUserField8,
            this.hdrUserField9,
            this.hdrUserField10});
            this.lstItemSearch.FullRowSelect = true;
            this.lstItemSearch.GridLines = true;
            this.lstItemSearch.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lstItemSearch.HoverSelection = true;
            this.lstItemSearch.Name = "lstItemSearch";
            this.lstItemSearch.ShowItemToolTips = true;
            this.lstItemSearch.UseCompatibleStateImageBehavior = false;
            this.lstItemSearch.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.lstItemSearch_ItemSelectionChanged);
            this.lstItemSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lstItemSearch_KeyDown);
            this.lstItemSearch.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lstItemSearch_MouseClick);
            this.lstItemSearch.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstItemSearch_MouseDoubleClick);
            // 
            // hdrid
            // 
            resources.ApplyResources(this.hdrid, "hdrid");
            // 
            // hdrName
            // 
            resources.ApplyResources(this.hdrName, "hdrName");
            // 
            // hdrCode
            // 
            resources.ApplyResources(this.hdrCode, "hdrCode");
            // 
            // hdrStock
            // 
            resources.ApplyResources(this.hdrStock, "hdrStock");
            // 
            // hdrPrate
            // 
            resources.ApplyResources(this.hdrPrate, "hdrPrate");
            // 
            // hdrSrate
            // 
            resources.ApplyResources(this.hdrSrate, "hdrSrate");
            // 
            // hdrDescription
            // 
            resources.ApplyResources(this.hdrDescription, "hdrDescription");
            // 
            // hdrPriceCode
            // 
            resources.ApplyResources(this.hdrPriceCode, "hdrPriceCode");
            // 
            // hdrInterBarcode
            // 
            resources.ApplyResources(this.hdrInterBarcode, "hdrInterBarcode");
            // 
            // hdrUserField1
            // 
            resources.ApplyResources(this.hdrUserField1, "hdrUserField1");
            // 
            // hdrUserField2
            // 
            resources.ApplyResources(this.hdrUserField2, "hdrUserField2");
            // 
            // hdrUserField3
            // 
            resources.ApplyResources(this.hdrUserField3, "hdrUserField3");
            // 
            // hdrUserField4
            // 
            resources.ApplyResources(this.hdrUserField4, "hdrUserField4");
            // 
            // hdrUserField5
            // 
            resources.ApplyResources(this.hdrUserField5, "hdrUserField5");
            // 
            // hdrUserField6
            // 
            resources.ApplyResources(this.hdrUserField6, "hdrUserField6");
            // 
            // hdrUserField7
            // 
            resources.ApplyResources(this.hdrUserField7, "hdrUserField7");
            // 
            // hdrUserField8
            // 
            resources.ApplyResources(this.hdrUserField8, "hdrUserField8");
            // 
            // hdrUserField9
            // 
            resources.ApplyResources(this.hdrUserField9, "hdrUserField9");
            // 
            // hdrUserField10
            // 
            resources.ApplyResources(this.hdrUserField10, "hdrUserField10");
            // 
            // hdrwaccost
            // 
            resources.ApplyResources(this.hdrwaccost, "hdrwaccost");
            // 
            // picProduct
            // 
            resources.ApplyResources(this.picProduct, "picProduct");
            this.picProduct.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.picProduct.Name = "picProduct";
            this.picProduct.TabStop = false;
            // 
            // lblProductName
            // 
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.lblProductName.Name = "lblProductName";
            // 
            // lblStockLimit
            // 
            resources.ApplyResources(this.lblStockLimit, "lblStockLimit");
            this.lblStockLimit.BackColor = System.Drawing.Color.Transparent;
            this.lblStockLimit.Name = "lblStockLimit";
            // 
            // txtItem
            // 
            this.txtItem.BackColor = System.Drawing.SystemColors.Window;
            this.txtItem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtItem, "txtItem");
            this.txtItem.Name = "txtItem";
            this.txtItem.TextChanged += new System.EventHandler(this.txtItem_TextChanged);
            this.txtItem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtItem_KeyDown);
            this.txtItem.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtItem_KeyPress);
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
            // pcSearch
            // 
            resources.ApplyResources(this.pcSearch, "pcSearch");
            this.pcSearch.Name = "pcSearch";
            this.pcSearch.TabStop = false;
            // 
            // grppurchase
            // 
            this.grppurchase.BackColor = System.Drawing.Color.Transparent;
            this.grppurchase.Controls.Add(this.lstpurchase);
            resources.ApplyResources(this.grppurchase, "grppurchase");
            this.grppurchase.Name = "grppurchase";
            this.grppurchase.TabStop = false;
            // 
            // lstpurchase
            // 
            this.lstpurchase.Activation = System.Windows.Forms.ItemActivation.OneClick;
            resources.ApplyResources(this.lstpurchase, "lstpurchase");
            this.lstpurchase.BackColor = System.Drawing.Color.White;
            this.lstpurchase.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstpurchase.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.hdrpiunit,
            this.hdrpirate});
            this.lstpurchase.FullRowSelect = true;
            this.lstpurchase.GridLines = true;
            this.lstpurchase.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lstpurchase.HoverSelection = true;
            this.lstpurchase.Name = "lstpurchase";
            this.lstpurchase.ShowItemToolTips = true;
            this.lstpurchase.UseCompatibleStateImageBehavior = false;
            // 
            // hdrpiunit
            // 
            resources.ApplyResources(this.hdrpiunit, "hdrpiunit");
            // 
            // hdrpirate
            // 
            resources.ApplyResources(this.hdrpirate, "hdrpirate");
            // 
            // grpsales
            // 
            this.grpsales.BackColor = System.Drawing.Color.Transparent;
            this.grpsales.Controls.Add(this.lstsalesrates);
            resources.ApplyResources(this.grpsales, "grpsales");
            this.grpsales.Name = "grpsales";
            this.grpsales.TabStop = false;
            // 
            // lstsalesrates
            // 
            this.lstsalesrates.Activation = System.Windows.Forms.ItemActivation.OneClick;
            resources.ApplyResources(this.lstsalesrates, "lstsalesrates");
            this.lstsalesrates.BackColor = System.Drawing.Color.White;
            this.lstsalesrates.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstsalesrates.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.hdrsiunit,
            this.hdrsisrate});
            this.lstsalesrates.FullRowSelect = true;
            this.lstsalesrates.GridLines = true;
            this.lstsalesrates.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lstsalesrates.HoverSelection = true;
            this.lstsalesrates.Name = "lstsalesrates";
            this.lstsalesrates.ShowItemToolTips = true;
            this.lstsalesrates.UseCompatibleStateImageBehavior = false;
            // 
            // hdrsiunit
            // 
            resources.ApplyResources(this.hdrsiunit, "hdrsiunit");
            // 
            // hdrsisrate
            // 
            resources.ApplyResources(this.hdrsisrate, "hdrsisrate");
            // 
            // lblLastSalesRate
            // 
            this.lblLastSalesRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLastSalesRate.Editable = false;
            this.lblLastSalesRate.Edited = false;
            resources.ApplyResources(this.lblLastSalesRate, "lblLastSalesRate");
            this.lblLastSalesRate.Name = "lblLastSalesRate";
            this.lblLastSalesRate.RequiredField = false;
            // 
            // lblLastSalesRateCap
            // 
            resources.ApplyResources(this.lblLastSalesRateCap, "lblLastSalesRateCap");
            this.lblLastSalesRateCap.Editable = false;
            this.lblLastSalesRateCap.Edited = false;
            this.lblLastSalesRateCap.Name = "lblLastSalesRateCap";
            this.lblLastSalesRateCap.RequiredField = false;
            // 
            // lblLastPurchaseRate
            // 
            this.lblLastPurchaseRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLastPurchaseRate.Editable = false;
            this.lblLastPurchaseRate.Edited = false;
            resources.ApplyResources(this.lblLastPurchaseRate, "lblLastPurchaseRate");
            this.lblLastPurchaseRate.Name = "lblLastPurchaseRate";
            this.lblLastPurchaseRate.RequiredField = false;
            // 
            // lbllastpratecap
            // 
            resources.ApplyResources(this.lbllastpratecap, "lbllastpratecap");
            this.lbllastpratecap.Editable = false;
            this.lbllastpratecap.Edited = false;
            this.lbllastpratecap.Name = "lbllastpratecap";
            this.lbllastpratecap.RequiredField = false;
            // 
            // btnSeperator0
            // 
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // btnSelectedItem
            // 
            resources.ApplyResources(this.btnSelectedItem, "btnSelectedItem");
            this.btnSelectedItem.BackColor = System.Drawing.Color.Transparent;
            this.btnSelectedItem.Editable = false;
            this.btnSelectedItem.Edited = false;
            this.btnSelectedItem.ForeColor = System.Drawing.Color.DimGray;
            this.btnSelectedItem.Name = "btnSelectedItem";
            this.btnSelectedItem.RequiredField = false;
            this.btnSelectedItem.Click += new System.EventHandler(this.btnSelectedItem_Click);
            // 
            // ItemSearchView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnSeperator0);
            this.Controls.Add(this.lblLastSalesRate);
            this.Controls.Add(this.lblLastSalesRateCap);
            this.Controls.Add(this.lblLastPurchaseRate);
            this.Controls.Add(this.lbllastpratecap);
            this.Controls.Add(this.grpsales);
            this.Controls.Add(this.grppurchase);
            this.Controls.Add(this.picProduct);
            this.Controls.Add(this.pcSearch);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtItem);
            this.Controls.Add(this.lblStockLimit);
            this.Controls.Add(this.lblProductName);
            this.Controls.Add(this.btnSelectedItem);
            this.Controls.Add(this.lstItemSearch);
            this.KeyPreview = true;
            this.Name = "ItemSearchView";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ItemSearchView_FormClosing);
            this.Load += new System.EventHandler(this.ItemSearchView_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ItemSearchView_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcSearch)).EndInit();
            this.grppurchase.ResumeLayout(false);
            this.grpsales.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atListView lstItemSearch;
        private System.Windows.Forms.ColumnHeader hdrid;
        private System.Windows.Forms.ColumnHeader hdrName;
        private System.Windows.Forms.ColumnHeader hdrCode;
        private System.Windows.Forms.ColumnHeader hdrStock;
        private System.Windows.Forms.ColumnHeader hdrPrate;
        private System.Windows.Forms.ColumnHeader hdrSrate;
        private System.Windows.Forms.ColumnHeader hdrDescription;
        private System.Windows.Forms.ColumnHeader hdrPriceCode;
        private System.Windows.Forms.PictureBox picProduct;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.Label lblStockLimit;
        private atACCFramework.UserControls.TextBoxItemSearch txtItem;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.PictureBox pcSearch;
        private System.Windows.Forms.ColumnHeader hdrInterBarcode;
        private System.Windows.Forms.ColumnHeader hdrUserField1;
        private System.Windows.Forms.ColumnHeader hdrUserField2;
        private System.Windows.Forms.ColumnHeader hdrUserField3;
        private System.Windows.Forms.ColumnHeader hdrUserField4;
        private System.Windows.Forms.ColumnHeader hdrUserField5;
        private System.Windows.Forms.ColumnHeader hdrUserField6;
        private System.Windows.Forms.ColumnHeader hdrUserField7;
        private System.Windows.Forms.ColumnHeader hdrUserField8;
        private System.Windows.Forms.ColumnHeader hdrUserField9;
        private System.Windows.Forms.ColumnHeader hdrUserField10;
        private atACCFramework.UserControls.atGroupBox grppurchase;
        private atACCFramework.UserControls.atListView lstpurchase;
        private atACCFramework.UserControls.atGroupBox grpsales;
        private System.Windows.Forms.ColumnHeader hdrpiunit;
        private System.Windows.Forms.ColumnHeader hdrpirate;
        private atACCFramework.UserControls.atListView lstsalesrates;
        private System.Windows.Forms.ColumnHeader hdrsiunit;
        private System.Windows.Forms.ColumnHeader hdrsisrate;
        private atACCFramework.UserControls.atLabel lblLastSalesRate;
        private atACCFramework.UserControls.atLabel lblLastSalesRateCap;
        private atACCFramework.UserControls.atLabel lblLastPurchaseRate;
        private atACCFramework.UserControls.atLabel lbllastpratecap;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel btnSelectedItem;
        private System.Windows.Forms.ColumnHeader hdrwaccost;
    }
}