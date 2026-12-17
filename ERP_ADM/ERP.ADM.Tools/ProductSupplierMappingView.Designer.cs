namespace atACC.ADM.Tools
{
    partial class ProductSupplierMappingView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductSupplierMappingView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.atTab = new atACCFramework.UserControls.atTabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.chkallsup = new System.Windows.Forms.CheckBox();
            this.txtsuppliersearch = new atACCFramework.UserControls.TextBoxExt();
            this.cmbProduct = new atACCFramework.UserControls.ComboBoxExt();
            this.lblProduct = new atACCFramework.UserControls.atLabel();
            this.dgProductSupplier = new atACCFramework.UserControls.atGridView();
            this.colSuppliercode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSupplierName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.chkallproducts = new System.Windows.Forms.CheckBox();
            this.txtproductsearch = new atACCFramework.UserControls.TextBoxExt();
            this.cmbsupplier = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSupplier = new atACCFramework.UserControls.atLabel();
            this.dgSupplierProduct = new atACCFramework.UserControls.atGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.lblCaption = new atACCFramework.UserControls.atLabel();
            this.pnlBottom = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.atTab.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgProductSupplier)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgSupplierProduct)).BeginInit();
            this.pnlBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // atTab
            // 
            this.atTab.Controls.Add(this.tabPage1);
            this.atTab.Controls.Add(this.tabPage2);
            resources.ApplyResources(this.atTab, "atTab");
            this.atTab.Name = "atTab";
            this.atTab.SelectedIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.SystemColors.Window;
            this.tabPage1.Controls.Add(this.chkallsup);
            this.tabPage1.Controls.Add(this.txtsuppliersearch);
            this.tabPage1.Controls.Add(this.cmbProduct);
            this.tabPage1.Controls.Add(this.lblProduct);
            this.tabPage1.Controls.Add(this.dgProductSupplier);
            resources.ApplyResources(this.tabPage1, "tabPage1");
            this.tabPage1.Name = "tabPage1";
            // 
            // chkallsup
            // 
            resources.ApplyResources(this.chkallsup, "chkallsup");
            this.chkallsup.Name = "chkallsup";
            this.chkallsup.UseVisualStyleBackColor = true;
            this.chkallsup.CheckedChanged += new System.EventHandler(this.chkallsup_CheckedChanged);
            // 
            // txtsuppliersearch
            // 
            this.txtsuppliersearch.BackColor = System.Drawing.SystemColors.Window;
            this.txtsuppliersearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtsuppliersearch.Format = null;
            this.txtsuppliersearch.isAllowNegative = false;
            this.txtsuppliersearch.isAllowSpecialChar = false;
            this.txtsuppliersearch.isNumbersOnly = false;
            this.txtsuppliersearch.isNumeric = false;
            this.txtsuppliersearch.isTouchable = false;
            resources.ApplyResources(this.txtsuppliersearch, "txtsuppliersearch");
            this.txtsuppliersearch.Name = "txtsuppliersearch";
            this.txtsuppliersearch.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtsuppliersearch.TextChanged += new System.EventHandler(this.txtsuppliersearch_TextChanged);
            // 
            // cmbProduct
            // 
            this.cmbProduct.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProduct.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProduct.BackColor = System.Drawing.Color.White;
            this.cmbProduct.DropDownHeight = 300;
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbProduct, "cmbProduct");
            this.cmbProduct.FormattingEnabled = true;
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.SelectedIndexChanged += new System.EventHandler(this.cmbProduct_SelectedIndexChanged);
            this.cmbProduct.Validating += new System.ComponentModel.CancelEventHandler(this.cmbProduct_Validating);
            // 
            // lblProduct
            // 
            resources.ApplyResources(this.lblProduct, "lblProduct");
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.RequiredField = false;
            // 
            // dgProductSupplier
            // 
            this.dgProductSupplier.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgProductSupplier.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgProductSupplier, "dgProductSupplier");
            this.dgProductSupplier.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProductSupplier.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgProductSupplier.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgProductSupplier.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSuppliercode,
            this.colSupplierName,
            this.colSelect});
            this.dgProductSupplier.EnableHeadersVisualStyles = false;
            this.dgProductSupplier.EnterKeyNavigation = false;
            this.dgProductSupplier.LastKey = System.Windows.Forms.Keys.None;
            this.dgProductSupplier.Name = "dgProductSupplier";
            // 
            // colSuppliercode
            // 
            this.colSuppliercode.DataPropertyName = "Code";
            this.colSuppliercode.FillWeight = 65.75271F;
            resources.ApplyResources(this.colSuppliercode, "colSuppliercode");
            this.colSuppliercode.Name = "colSuppliercode";
            this.colSuppliercode.ReadOnly = true;
            // 
            // colSupplierName
            // 
            this.colSupplierName.DataPropertyName = "Name";
            this.colSupplierName.FillWeight = 188.562F;
            resources.ApplyResources(this.colSupplierName, "colSupplierName");
            this.colSupplierName.Name = "colSupplierName";
            this.colSupplierName.ReadOnly = true;
            // 
            // colSelect
            // 
            this.colSelect.DataPropertyName = "sel";
            this.colSelect.FillWeight = 45.68528F;
            resources.ApplyResources(this.colSelect, "colSelect");
            this.colSelect.Name = "colSelect";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.SystemColors.Window;
            this.tabPage2.Controls.Add(this.chkallproducts);
            this.tabPage2.Controls.Add(this.txtproductsearch);
            this.tabPage2.Controls.Add(this.cmbsupplier);
            this.tabPage2.Controls.Add(this.lblSupplier);
            this.tabPage2.Controls.Add(this.dgSupplierProduct);
            resources.ApplyResources(this.tabPage2, "tabPage2");
            this.tabPage2.Name = "tabPage2";
            // 
            // chkallproducts
            // 
            resources.ApplyResources(this.chkallproducts, "chkallproducts");
            this.chkallproducts.Name = "chkallproducts";
            this.chkallproducts.UseVisualStyleBackColor = true;
            this.chkallproducts.CheckedChanged += new System.EventHandler(this.chkallproducts_CheckedChanged);
            // 
            // txtproductsearch
            // 
            this.txtproductsearch.BackColor = System.Drawing.SystemColors.Window;
            this.txtproductsearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtproductsearch.Format = null;
            this.txtproductsearch.isAllowNegative = false;
            this.txtproductsearch.isAllowSpecialChar = false;
            this.txtproductsearch.isNumbersOnly = false;
            this.txtproductsearch.isNumeric = false;
            this.txtproductsearch.isTouchable = false;
            resources.ApplyResources(this.txtproductsearch, "txtproductsearch");
            this.txtproductsearch.Name = "txtproductsearch";
            this.txtproductsearch.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtproductsearch.TextChanged += new System.EventHandler(this.txtproductsearch_TextChanged);
            // 
            // cmbsupplier
            // 
            this.cmbsupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbsupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbsupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(205)))), ((int)(((byte)(249)))));
            this.cmbsupplier.DropDownHeight = 300;
            this.cmbsupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbsupplier, "cmbsupplier");
            this.cmbsupplier.FormattingEnabled = true;
            this.cmbsupplier.Name = "cmbsupplier";
            this.cmbsupplier.SelectedIndexChanged += new System.EventHandler(this.cmbsupplier_SelectedIndexChanged);
            // 
            // lblSupplier
            // 
            resources.ApplyResources(this.lblSupplier, "lblSupplier");
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.RequiredField = false;
            // 
            // dgSupplierProduct
            // 
            this.dgSupplierProduct.AllowUserToAddRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgSupplierProduct.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.dgSupplierProduct, "dgSupplierProduct");
            this.dgSupplierProduct.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgSupplierProduct.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgSupplierProduct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgSupplierProduct.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewCheckBoxColumn1});
            this.dgSupplierProduct.EnableHeadersVisualStyles = false;
            this.dgSupplierProduct.EnterKeyNavigation = false;
            this.dgSupplierProduct.LastKey = System.Windows.Forms.Keys.None;
            this.dgSupplierProduct.Name = "dgSupplierProduct";
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Code";
            this.dataGridViewTextBoxColumn1.FillWeight = 65.75271F;
            resources.ApplyResources(this.dataGridViewTextBoxColumn1, "dataGridViewTextBoxColumn1");
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Name";
            this.dataGridViewTextBoxColumn2.FillWeight = 188.562F;
            resources.ApplyResources(this.dataGridViewTextBoxColumn2, "dataGridViewTextBoxColumn2");
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.DataPropertyName = "sel";
            this.dataGridViewCheckBoxColumn1.FillWeight = 45.68528F;
            resources.ApplyResources(this.dataGridViewCheckBoxColumn1, "dataGridViewCheckBoxColumn1");
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // lblCaption
            // 
            resources.ApplyResources(this.lblCaption, "lblCaption");
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.RequiredField = false;
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.pnlBottom.BackColor = System.Drawing.SystemColors.Window;
            this.pnlBottom.Controls.Add(this.btnCancel);
            this.pnlBottom.Controls.Add(this.btnOK);
            this.pnlBottom.Name = "pnlBottom";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.atTab);
            this.pnlMain.Name = "pnlMain";
            // 
            // ProductSupplierMappingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblCaption);
            this.Controls.Add(this.pnlBottom);
            this.Name = "ProductSupplierMappingView";
            this.Load += new System.EventHandler(this.ProductSupplierMappingView_Load);
            this.atTab.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgProductSupplier)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgSupplierProduct)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atTabControl atTab;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private atACCFramework.UserControls.atGridView dgProductSupplier;
        private atACCFramework.UserControls.atLabel lblProduct;
        private atACCFramework.UserControls.TextBoxExt txtsuppliersearch;
        private atACCFramework.UserControls.ComboBoxExt cmbProduct;
        private atACCFramework.UserControls.atLabel lblCaption;
        private atACCFramework.UserControls.atPanel pnlBottom;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.ErrorProvider errPrvdr;
        private atACCFramework.UserControls.TextBoxExt txtproductsearch;
        private atACCFramework.UserControls.ComboBoxExt cmbsupplier;
        private atACCFramework.UserControls.atLabel lblSupplier;
        private atACCFramework.UserControls.atGridView dgSupplierProduct;
        private System.Windows.Forms.CheckBox chkallsup;
        private System.Windows.Forms.CheckBox chkallproducts;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atPanel pnlMain;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSuppliercode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupplierName;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
    }
}