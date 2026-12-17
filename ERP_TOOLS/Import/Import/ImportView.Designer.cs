namespace Import
{
    partial class ImportView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImportView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.grpImportOptions = new System.Windows.Forms.GroupBox();
            this.radEmployee = new System.Windows.Forms.RadioButton();
            this.radOpeningBalance = new System.Windows.Forms.RadioButton();
            this.radAgent = new System.Windows.Forms.RadioButton();
            this.radAccountLedger = new System.Windows.Forms.RadioButton();
            this.radAccountGroup = new System.Windows.Forms.RadioButton();
            this.radProductSlab = new System.Windows.Forms.RadioButton();
            this.radBillWiseOpening = new System.Windows.Forms.RadioButton();
            this.radProductBatch = new System.Windows.Forms.RadioButton();
            this.radOpeningStock = new System.Windows.Forms.RadioButton();
            this.radProduct = new System.Windows.Forms.RadioButton();
            this.radProductGroup = new System.Windows.Forms.RadioButton();
            this.radParty = new System.Windows.Forms.RadioButton();
            this.radSupplier = new System.Windows.Forms.RadioButton();
            this.lblPercentage = new System.Windows.Forms.Label();
            this.pbar = new System.Windows.Forms.ProgressBar();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lnkUpdateArabic = new System.Windows.Forms.LinkLabel();
            this.lblDeleteImportedDate = new System.Windows.Forms.LinkLabel();
            this.btnClose = new atACCFramework.UserControls.atButton();
            this.btnStart = new atACCFramework.UserControls.atButton();
            this.btnDeleteAllProductBatch = new atACCFramework.UserControls.atButton();
            this.btnDeleteAllProduct = new atACCFramework.UserControls.atButton();
            this.btnDeleteAllProductGroup = new atACCFramework.UserControls.atButton();
            this.grpMappings = new System.Windows.Forms.GroupBox();
            this.pnlDelete = new atACCFramework.UserControls.atPanel();
            this.btnEmployee = new atACCFramework.UserControls.atButton();
            this.btnAgent = new atACCFramework.UserControls.atButton();
            this.btnAccountLedger = new atACCFramework.UserControls.atButton();
            this.btnAccountGroup = new atACCFramework.UserControls.atButton();
            this.btnProductSlab = new atACCFramework.UserControls.atButton();
            this.btnDeleteBillWise = new atACCFramework.UserControls.atButton();
            this.lblClose = new atACCFramework.UserControls.atLabel();
            this.lblDeleteCaption = new atACCFramework.UserControls.atLabel();
            this.btnParty = new atACCFramework.UserControls.atButton();
            this.btnSupplier = new atACCFramework.UserControls.atButton();
            this.dgMapp = new System.Windows.Forms.DataGridView();
            this.colDestination = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSource = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.bindMapp = new System.Windows.Forms.BindingSource(this.components);
            this.txtSource = new atACCFramework.UserControls.TextBoxExt();
            this.lstTables = new System.Windows.Forms.CheckedListBox();
            this.errPvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.btClose = new System.Windows.Forms.Button();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.btnBrowse = new atACCFramework.UserControls.atButton();
            this.btnGetFields = new atACCFramework.UserControls.atButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.pnlProgress = new System.Windows.Forms.GroupBox();
            this.btnLinkName = new atACCFramework.UserControls.atButton();
            this.lblLedgerTypes = new System.Windows.Forms.Label();
            this.grpImportOptions.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.grpMappings.SuspendLayout();
            this.pnlDelete.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgMapp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindMapp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPvdr)).BeginInit();
            this.pnlProgress.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Source File :";
            // 
            // grpImportOptions
            // 
            this.grpImportOptions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpImportOptions.Controls.Add(this.lblLedgerTypes);
            this.grpImportOptions.Controls.Add(this.radEmployee);
            this.grpImportOptions.Controls.Add(this.radOpeningBalance);
            this.grpImportOptions.Controls.Add(this.radAgent);
            this.grpImportOptions.Controls.Add(this.radAccountLedger);
            this.grpImportOptions.Controls.Add(this.radAccountGroup);
            this.grpImportOptions.Controls.Add(this.radProductSlab);
            this.grpImportOptions.Controls.Add(this.radBillWiseOpening);
            this.grpImportOptions.Controls.Add(this.radProductBatch);
            this.grpImportOptions.Controls.Add(this.radOpeningStock);
            this.grpImportOptions.Controls.Add(this.radProduct);
            this.grpImportOptions.Controls.Add(this.radProductGroup);
            this.grpImportOptions.Controls.Add(this.radParty);
            this.grpImportOptions.Controls.Add(this.radSupplier);
            this.grpImportOptions.Location = new System.Drawing.Point(12, 87);
            this.grpImportOptions.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpImportOptions.Name = "grpImportOptions";
            this.grpImportOptions.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpImportOptions.Size = new System.Drawing.Size(987, 107);
            this.grpImportOptions.TabIndex = 3;
            this.grpImportOptions.TabStop = false;
            this.grpImportOptions.Text = "Import Options";
            // 
            // radEmployee
            // 
            this.radEmployee.AutoSize = true;
            this.radEmployee.Location = new System.Drawing.Point(22, 64);
            this.radEmployee.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radEmployee.Name = "radEmployee";
            this.radEmployee.Size = new System.Drawing.Size(85, 22);
            this.radEmployee.TabIndex = 32;
            this.radEmployee.Text = "Employee";
            this.radEmployee.UseVisualStyleBackColor = true;
            // 
            // radOpeningBalance
            // 
            this.radOpeningBalance.AutoSize = true;
            this.radOpeningBalance.Location = new System.Drawing.Point(414, 64);
            this.radOpeningBalance.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radOpeningBalance.Name = "radOpeningBalance";
            this.radOpeningBalance.Size = new System.Drawing.Size(126, 22);
            this.radOpeningBalance.TabIndex = 31;
            this.radOpeningBalance.Text = "Opening Balance";
            this.toolTip1.SetToolTip(this.radOpeningBalance, resources.GetString("radOpeningBalance.ToolTip"));
            this.radOpeningBalance.UseVisualStyleBackColor = true;
            this.radOpeningBalance.CheckedChanged += new System.EventHandler(this.radOpeningBalance_CheckedChanged);
            // 
            // radAgent
            // 
            this.radAgent.AutoSize = true;
            this.radAgent.Location = new System.Drawing.Point(107, 64);
            this.radAgent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radAgent.Name = "radAgent";
            this.radAgent.Size = new System.Drawing.Size(61, 22);
            this.radAgent.TabIndex = 30;
            this.radAgent.Text = "Agent";
            this.radAgent.UseVisualStyleBackColor = true;
            // 
            // radAccountLedger
            // 
            this.radAccountLedger.AutoSize = true;
            this.radAccountLedger.Location = new System.Drawing.Point(296, 64);
            this.radAccountLedger.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radAccountLedger.Name = "radAccountLedger";
            this.radAccountLedger.Size = new System.Drawing.Size(119, 22);
            this.radAccountLedger.TabIndex = 29;
            this.radAccountLedger.Text = "Account Ledger";
            this.radAccountLedger.UseVisualStyleBackColor = true;
            // 
            // radAccountGroup
            // 
            this.radAccountGroup.AutoSize = true;
            this.radAccountGroup.Location = new System.Drawing.Point(174, 64);
            this.radAccountGroup.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radAccountGroup.Name = "radAccountGroup";
            this.radAccountGroup.Size = new System.Drawing.Size(116, 22);
            this.radAccountGroup.TabIndex = 28;
            this.radAccountGroup.Text = "Account Group";
            this.radAccountGroup.UseVisualStyleBackColor = true;
            // 
            // radProductSlab
            // 
            this.radProductSlab.AutoSize = true;
            this.radProductSlab.Location = new System.Drawing.Point(531, 34);
            this.radProductSlab.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radProductSlab.Name = "radProductSlab";
            this.radProductSlab.Size = new System.Drawing.Size(102, 22);
            this.radProductSlab.TabIndex = 27;
            this.radProductSlab.Text = "Product Slab";
            this.toolTip1.SetToolTip(this.radProductSlab, "Product slabs imported using with already created slabs name and product name");
            this.radProductSlab.UseVisualStyleBackColor = true;
            // 
            // radBillWiseOpening
            // 
            this.radBillWiseOpening.AutoSize = true;
            this.radBillWiseOpening.Location = new System.Drawing.Point(758, 34);
            this.radBillWiseOpening.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radBillWiseOpening.Name = "radBillWiseOpening";
            this.radBillWiseOpening.Size = new System.Drawing.Size(175, 22);
            this.radBillWiseOpening.TabIndex = 26;
            this.radBillWiseOpening.Text = "Bill wise Opening Balance";
            this.toolTip1.SetToolTip(this.radBillWiseOpening, resources.GetString("radBillWiseOpening.ToolTip"));
            this.radBillWiseOpening.UseVisualStyleBackColor = true;
            // 
            // radProductBatch
            // 
            this.radProductBatch.AutoSize = true;
            this.radProductBatch.Location = new System.Drawing.Point(414, 34);
            this.radProductBatch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radProductBatch.Name = "radProductBatch";
            this.radProductBatch.Size = new System.Drawing.Size(111, 22);
            this.radProductBatch.TabIndex = 25;
            this.radProductBatch.Text = "Product Batch";
            this.radProductBatch.UseVisualStyleBackColor = true;
            // 
            // radOpeningStock
            // 
            this.radOpeningStock.AutoSize = true;
            this.radOpeningStock.Location = new System.Drawing.Point(639, 34);
            this.radOpeningStock.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radOpeningStock.Name = "radOpeningStock";
            this.radOpeningStock.Size = new System.Drawing.Size(113, 22);
            this.radOpeningStock.TabIndex = 24;
            this.radOpeningStock.Text = "Opening Stock";
            this.radOpeningStock.UseVisualStyleBackColor = true;
            // 
            // radProduct
            // 
            this.radProduct.AutoSize = true;
            this.radProduct.Location = new System.Drawing.Point(296, 34);
            this.radProduct.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radProduct.Name = "radProduct";
            this.radProduct.Size = new System.Drawing.Size(74, 22);
            this.radProduct.TabIndex = 3;
            this.radProduct.Text = "Product";
            this.radProduct.UseVisualStyleBackColor = true;
            // 
            // radProductGroup
            // 
            this.radProductGroup.AutoSize = true;
            this.radProductGroup.Location = new System.Drawing.Point(174, 34);
            this.radProductGroup.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radProductGroup.Name = "radProductGroup";
            this.radProductGroup.Size = new System.Drawing.Size(115, 22);
            this.radProductGroup.TabIndex = 2;
            this.radProductGroup.Text = "Product Group";
            this.radProductGroup.UseVisualStyleBackColor = true;
            // 
            // radParty
            // 
            this.radParty.AutoSize = true;
            this.radParty.Location = new System.Drawing.Point(107, 34);
            this.radParty.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radParty.Name = "radParty";
            this.radParty.Size = new System.Drawing.Size(58, 22);
            this.radParty.TabIndex = 1;
            this.radParty.Text = "Party";
            this.radParty.UseVisualStyleBackColor = true;
            // 
            // radSupplier
            // 
            this.radSupplier.AutoSize = true;
            this.radSupplier.Checked = true;
            this.radSupplier.Location = new System.Drawing.Point(22, 34);
            this.radSupplier.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.radSupplier.Name = "radSupplier";
            this.radSupplier.Size = new System.Drawing.Size(75, 22);
            this.radSupplier.TabIndex = 0;
            this.radSupplier.TabStop = true;
            this.radSupplier.Text = "Supplier";
            this.radSupplier.UseVisualStyleBackColor = true;
            // 
            // lblPercentage
            // 
            this.lblPercentage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPercentage.AutoSize = true;
            this.lblPercentage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPercentage.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblPercentage.Location = new System.Drawing.Point(952, 20);
            this.lblPercentage.Name = "lblPercentage";
            this.lblPercentage.Size = new System.Drawing.Size(25, 15);
            this.lblPercentage.TabIndex = 21;
            this.lblPercentage.Text = "0%";
            // 
            // pbar
            // 
            this.pbar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbar.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.pbar.Location = new System.Drawing.Point(13, 22);
            this.pbar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pbar.Name = "pbar";
            this.pbar.Size = new System.Drawing.Size(933, 15);
            this.pbar.TabIndex = 20;
            // 
            // pnlFooter
            // 
            this.pnlFooter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFooter.Controls.Add(this.lnkUpdateArabic);
            this.pnlFooter.Controls.Add(this.lblDeleteImportedDate);
            this.pnlFooter.Controls.Add(this.btnClose);
            this.pnlFooter.Controls.Add(this.btnStart);
            this.pnlFooter.Location = new System.Drawing.Point(3, 610);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1005, 47);
            this.pnlFooter.TabIndex = 4;
            // 
            // lnkUpdateArabic
            // 
            this.lnkUpdateArabic.AutoSize = true;
            this.lnkUpdateArabic.Location = new System.Drawing.Point(171, 14);
            this.lnkUpdateArabic.Name = "lnkUpdateArabic";
            this.lnkUpdateArabic.Size = new System.Drawing.Size(202, 18);
            this.lnkUpdateArabic.TabIndex = 33;
            this.lnkUpdateArabic.TabStop = true;
            this.lnkUpdateArabic.Text = "Update Arabic (ASCII to Unicode)";
            this.lnkUpdateArabic.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkUpdateArabic_LinkClicked);
            // 
            // lblDeleteImportedDate
            // 
            this.lblDeleteImportedDate.AutoSize = true;
            this.lblDeleteImportedDate.Location = new System.Drawing.Point(10, 14);
            this.lblDeleteImportedDate.Name = "lblDeleteImportedDate";
            this.lblDeleteImportedDate.Size = new System.Drawing.Size(137, 18);
            this.lblDeleteImportedDate.TabIndex = 32;
            this.lblDeleteImportedDate.TabStop = true;
            this.lblDeleteImportedDate.Text = "Delete Imported Data";
            this.lblDeleteImportedDate.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblDeleteImportedDate_LinkClicked);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(908, 6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(93, 35);
            this.btnClose.TabIndex = 29;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(810, 6);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(93, 35);
            this.btnStart.TabIndex = 28;
            this.btnStart.Text = "&Start";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnDeleteAllProductBatch
            // 
            this.btnDeleteAllProductBatch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeleteAllProductBatch.FlatAppearance.BorderSize = 0;
            this.btnDeleteAllProductBatch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteAllProductBatch.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAllProductBatch.Location = new System.Drawing.Point(11, 83);
            this.btnDeleteAllProductBatch.Name = "btnDeleteAllProductBatch";
            this.btnDeleteAllProductBatch.Size = new System.Drawing.Size(125, 37);
            this.btnDeleteAllProductBatch.TabIndex = 27;
            this.btnDeleteAllProductBatch.Text = "Product Batch";
            this.btnDeleteAllProductBatch.UseVisualStyleBackColor = false;
            this.btnDeleteAllProductBatch.Click += new System.EventHandler(this.btnDeleteAllProductBatch_Click);
            // 
            // btnDeleteAllProduct
            // 
            this.btnDeleteAllProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeleteAllProduct.FlatAppearance.BorderSize = 0;
            this.btnDeleteAllProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteAllProduct.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAllProduct.Location = new System.Drawing.Point(404, 40);
            this.btnDeleteAllProduct.Name = "btnDeleteAllProduct";
            this.btnDeleteAllProduct.Size = new System.Drawing.Size(125, 37);
            this.btnDeleteAllProduct.TabIndex = 26;
            this.btnDeleteAllProduct.Text = "Product";
            this.btnDeleteAllProduct.UseVisualStyleBackColor = false;
            this.btnDeleteAllProduct.Click += new System.EventHandler(this.btnDeleteAllProduct_Click);
            // 
            // btnDeleteAllProductGroup
            // 
            this.btnDeleteAllProductGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeleteAllProductGroup.FlatAppearance.BorderSize = 0;
            this.btnDeleteAllProductGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteAllProductGroup.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAllProductGroup.Location = new System.Drawing.Point(273, 40);
            this.btnDeleteAllProductGroup.Name = "btnDeleteAllProductGroup";
            this.btnDeleteAllProductGroup.Size = new System.Drawing.Size(125, 37);
            this.btnDeleteAllProductGroup.TabIndex = 25;
            this.btnDeleteAllProductGroup.Text = "Product Group";
            this.btnDeleteAllProductGroup.UseVisualStyleBackColor = false;
            this.btnDeleteAllProductGroup.Click += new System.EventHandler(this.btnDeleteAllProductGroup_Click);
            // 
            // grpMappings
            // 
            this.grpMappings.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpMappings.Controls.Add(this.pnlDelete);
            this.grpMappings.Controls.Add(this.dgMapp);
            this.grpMappings.Location = new System.Drawing.Point(5, 244);
            this.grpMappings.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpMappings.Name = "grpMappings";
            this.grpMappings.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpMappings.Size = new System.Drawing.Size(996, 309);
            this.grpMappings.TabIndex = 5;
            this.grpMappings.TabStop = false;
            this.grpMappings.Text = "Mappings";
            // 
            // pnlDelete
            // 
            this.pnlDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlDelete.BackColor = System.Drawing.SystemColors.Window;
            this.pnlDelete.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDelete.Controls.Add(this.btnEmployee);
            this.pnlDelete.Controls.Add(this.btnAgent);
            this.pnlDelete.Controls.Add(this.btnAccountLedger);
            this.pnlDelete.Controls.Add(this.btnAccountGroup);
            this.pnlDelete.Controls.Add(this.btnProductSlab);
            this.pnlDelete.Controls.Add(this.btnDeleteBillWise);
            this.pnlDelete.Controls.Add(this.lblClose);
            this.pnlDelete.Controls.Add(this.lblDeleteCaption);
            this.pnlDelete.Controls.Add(this.btnParty);
            this.pnlDelete.Controls.Add(this.btnSupplier);
            this.pnlDelete.Controls.Add(this.btnDeleteAllProduct);
            this.pnlDelete.Controls.Add(this.btnDeleteAllProductGroup);
            this.pnlDelete.Controls.Add(this.btnDeleteAllProductBatch);
            this.pnlDelete.Location = new System.Drawing.Point(10, 163);
            this.pnlDelete.Name = "pnlDelete";
            this.pnlDelete.Size = new System.Drawing.Size(801, 135);
            this.pnlDelete.TabIndex = 30;
            // 
            // btnEmployee
            // 
            this.btnEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnEmployee.FlatAppearance.BorderSize = 0;
            this.btnEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmployee.ForeColor = System.Drawing.Color.White;
            this.btnEmployee.Location = new System.Drawing.Point(535, 40);
            this.btnEmployee.Name = "btnEmployee";
            this.btnEmployee.Size = new System.Drawing.Size(125, 37);
            this.btnEmployee.TabIndex = 36;
            this.btnEmployee.Text = "Employee";
            this.btnEmployee.UseVisualStyleBackColor = false;
            this.btnEmployee.Click += new System.EventHandler(this.btnEmployee_Click);
            // 
            // btnAgent
            // 
            this.btnAgent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAgent.FlatAppearance.BorderSize = 0;
            this.btnAgent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgent.ForeColor = System.Drawing.Color.White;
            this.btnAgent.Location = new System.Drawing.Point(535, 83);
            this.btnAgent.Name = "btnAgent";
            this.btnAgent.Size = new System.Drawing.Size(125, 37);
            this.btnAgent.TabIndex = 35;
            this.btnAgent.Text = "Agent";
            this.btnAgent.UseVisualStyleBackColor = false;
            this.btnAgent.Click += new System.EventHandler(this.btnAgent_Click);
            // 
            // btnAccountLedger
            // 
            this.btnAccountLedger.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAccountLedger.FlatAppearance.BorderSize = 0;
            this.btnAccountLedger.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccountLedger.ForeColor = System.Drawing.Color.White;
            this.btnAccountLedger.Location = new System.Drawing.Point(666, 83);
            this.btnAccountLedger.Name = "btnAccountLedger";
            this.btnAccountLedger.Size = new System.Drawing.Size(125, 37);
            this.btnAccountLedger.TabIndex = 34;
            this.btnAccountLedger.Text = "Account Ledger";
            this.btnAccountLedger.UseVisualStyleBackColor = false;
            this.btnAccountLedger.Click += new System.EventHandler(this.btnAccountLedger_Click);
            // 
            // btnAccountGroup
            // 
            this.btnAccountGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAccountGroup.FlatAppearance.BorderSize = 0;
            this.btnAccountGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccountGroup.ForeColor = System.Drawing.Color.White;
            this.btnAccountGroup.Location = new System.Drawing.Point(666, 40);
            this.btnAccountGroup.Name = "btnAccountGroup";
            this.btnAccountGroup.Size = new System.Drawing.Size(125, 37);
            this.btnAccountGroup.TabIndex = 33;
            this.btnAccountGroup.Text = "Account Group";
            this.btnAccountGroup.UseVisualStyleBackColor = false;
            this.btnAccountGroup.Click += new System.EventHandler(this.btnAccountGroup_Click);
            // 
            // btnProductSlab
            // 
            this.btnProductSlab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnProductSlab.FlatAppearance.BorderSize = 0;
            this.btnProductSlab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProductSlab.ForeColor = System.Drawing.Color.White;
            this.btnProductSlab.Location = new System.Drawing.Point(143, 83);
            this.btnProductSlab.Name = "btnProductSlab";
            this.btnProductSlab.Size = new System.Drawing.Size(125, 37);
            this.btnProductSlab.TabIndex = 32;
            this.btnProductSlab.Text = "Product Slab";
            this.btnProductSlab.UseVisualStyleBackColor = false;
            this.btnProductSlab.Click += new System.EventHandler(this.atButton1_Click);
            // 
            // btnDeleteBillWise
            // 
            this.btnDeleteBillWise.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeleteBillWise.FlatAppearance.BorderSize = 0;
            this.btnDeleteBillWise.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteBillWise.ForeColor = System.Drawing.Color.White;
            this.btnDeleteBillWise.Location = new System.Drawing.Point(274, 83);
            this.btnDeleteBillWise.Name = "btnDeleteBillWise";
            this.btnDeleteBillWise.Size = new System.Drawing.Size(255, 37);
            this.btnDeleteBillWise.TabIndex = 31;
            this.btnDeleteBillWise.Text = "Delete Billwise Opening Balance\r\n";
            this.btnDeleteBillWise.UseVisualStyleBackColor = false;
            this.btnDeleteBillWise.Click += new System.EventHandler(this.btnDeleteBillWise_Click);
            // 
            // lblClose
            // 
            this.lblClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblClose.AutoSize = true;
            this.lblClose.Editable = false;
            this.lblClose.Edited = false;
            this.lblClose.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClose.Location = new System.Drawing.Point(775, 2);
            this.lblClose.Name = "lblClose";
            this.lblClose.RequiredField = false;
            this.lblClose.Size = new System.Drawing.Size(22, 26);
            this.lblClose.TabIndex = 30;
            this.lblClose.Text = "x";
            this.lblClose.Click += new System.EventHandler(this.lblClose_Click);
            // 
            // lblDeleteCaption
            // 
            this.lblDeleteCaption.AutoSize = true;
            this.lblDeleteCaption.Editable = false;
            this.lblDeleteCaption.Edited = false;
            this.lblDeleteCaption.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeleteCaption.Location = new System.Drawing.Point(7, 7);
            this.lblDeleteCaption.Name = "lblDeleteCaption";
            this.lblDeleteCaption.RequiredField = false;
            this.lblDeleteCaption.Size = new System.Drawing.Size(235, 22);
            this.lblDeleteCaption.TabIndex = 0;
            this.lblDeleteCaption.Text = "Delete Already imported Data";
            // 
            // btnParty
            // 
            this.btnParty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnParty.FlatAppearance.BorderSize = 0;
            this.btnParty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnParty.ForeColor = System.Drawing.Color.White;
            this.btnParty.Location = new System.Drawing.Point(142, 40);
            this.btnParty.Name = "btnParty";
            this.btnParty.Size = new System.Drawing.Size(125, 37);
            this.btnParty.TabIndex = 28;
            this.btnParty.Text = "Party";
            this.btnParty.UseVisualStyleBackColor = false;
            this.btnParty.Click += new System.EventHandler(this.btnParty_Click);
            // 
            // btnSupplier
            // 
            this.btnSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSupplier.FlatAppearance.BorderSize = 0;
            this.btnSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupplier.ForeColor = System.Drawing.Color.White;
            this.btnSupplier.Location = new System.Drawing.Point(11, 40);
            this.btnSupplier.Name = "btnSupplier";
            this.btnSupplier.Size = new System.Drawing.Size(125, 37);
            this.btnSupplier.TabIndex = 29;
            this.btnSupplier.Text = "Supplier";
            this.btnSupplier.UseVisualStyleBackColor = false;
            this.btnSupplier.Click += new System.EventHandler(this.btnSupplier_Click);
            // 
            // dgMapp
            // 
            this.dgMapp.AllowUserToAddRows = false;
            this.dgMapp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgMapp.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgMapp.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgMapp.ColumnHeadersHeight = 30;
            this.dgMapp.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgMapp.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDestination,
            this.colSource});
            this.dgMapp.EnableHeadersVisualStyles = false;
            this.dgMapp.Location = new System.Drawing.Point(8, 26);
            this.dgMapp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgMapp.Name = "dgMapp";
            this.dgMapp.Size = new System.Drawing.Size(978, 274);
            this.dgMapp.TabIndex = 0;
            // 
            // colDestination
            // 
            this.colDestination.DataPropertyName = "Destination";
            this.colDestination.HeaderText = "Destination";
            this.colDestination.Name = "colDestination";
            this.colDestination.ReadOnly = true;
            // 
            // colSource
            // 
            this.colSource.DataPropertyName = "Source";
            this.colSource.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colSource.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colSource.HeaderText = "Source";
            this.colSource.Name = "colSource";
            // 
            // bindMapp
            // 
            this.bindMapp.AllowNew = false;
            // 
            // txtSource
            // 
            this.txtSource.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSource.BackColor = System.Drawing.SystemColors.Window;
            this.txtSource.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSource.Format = null;
            this.txtSource.isAllowNegative = false;
            this.txtSource.isAllowSpecialChar = false;
            this.txtSource.isNumbersOnly = false;
            this.txtSource.isNumeric = false;
            this.txtSource.isReverseSign = false;
            this.txtSource.isTouchable = false;
            this.txtSource.Location = new System.Drawing.Point(92, 57);
            this.txtSource.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSource.Name = "txtSource";
            this.txtSource.Size = new System.Drawing.Size(869, 18);
            this.txtSource.TabIndex = 8;
            this.txtSource.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSource.WaterMark = null;
            // 
            // lstTables
            // 
            this.lstTables.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstTables.FormattingEnabled = true;
            this.lstTables.Location = new System.Drawing.Point(13, 209);
            this.lstTables.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lstTables.MultiColumn = true;
            this.lstTables.Name = "lstTables";
            this.lstTables.Size = new System.Drawing.Size(786, 24);
            this.lstTables.TabIndex = 9;
            // 
            // errPvdr
            // 
            this.errPvdr.ContainerControl = this;
            // 
            // btClose
            // 
            this.btClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btClose.FlatAppearance.BorderSize = 0;
            this.btClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btClose.Font = new System.Drawing.Font("Verdana", 14.25F);
            this.btClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btClose.Location = new System.Drawing.Point(979, 1);
            this.btClose.Name = "btClose";
            this.btClose.Size = new System.Drawing.Size(30, 35);
            this.btClose.TabIndex = 10;
            this.btClose.Text = "x";
            this.btClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btClose.UseVisualStyleBackColor = true;
            this.btClose.Click += new System.EventHandler(this.btClose_Click);
            this.btClose.MouseEnter += new System.EventHandler(this.btClose_MouseEnter);
            this.btClose.MouseLeave += new System.EventHandler(this.btClose_MouseLeave);
            // 
            // atLabel5
            // 
            this.atLabel5.AutoSize = true;
            this.atLabel5.Editable = false;
            this.atLabel5.Edited = false;
            this.atLabel5.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.atLabel5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel5.Location = new System.Drawing.Point(15, 11);
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            this.atLabel5.Size = new System.Drawing.Size(80, 28);
            this.atLabel5.TabIndex = 11;
            this.atLabel5.Text = "Import";
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnBrowse.FlatAppearance.BorderSize = 0;
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.ForeColor = System.Drawing.Color.White;
            this.btnBrowse.Location = new System.Drawing.Point(972, 50);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(25, 25);
            this.btnBrowse.TabIndex = 12;
            this.btnBrowse.Text = "...";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // btnGetFields
            // 
            this.btnGetFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnGetFields.FlatAppearance.BorderSize = 0;
            this.btnGetFields.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetFields.ForeColor = System.Drawing.Color.White;
            this.btnGetFields.Location = new System.Drawing.Point(805, 202);
            this.btnGetFields.Name = "btnGetFields";
            this.btnGetFields.Size = new System.Drawing.Size(93, 35);
            this.btnGetFields.TabIndex = 26;
            this.btnGetFields.Text = "&Get Fields";
            this.btnGetFields.UseVisualStyleBackColor = false;
            this.btnGetFields.Click += new System.EventHandler(this.btnGetFields_Click);
            // 
            // pnlProgress
            // 
            this.pnlProgress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlProgress.Controls.Add(this.pbar);
            this.pnlProgress.Controls.Add(this.lblPercentage);
            this.pnlProgress.Location = new System.Drawing.Point(6, 553);
            this.pnlProgress.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlProgress.Name = "pnlProgress";
            this.pnlProgress.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlProgress.Size = new System.Drawing.Size(992, 49);
            this.pnlProgress.TabIndex = 27;
            this.pnlProgress.TabStop = false;
            // 
            // btnLinkName
            // 
            this.btnLinkName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnLinkName.FlatAppearance.BorderSize = 0;
            this.btnLinkName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLinkName.ForeColor = System.Drawing.Color.White;
            this.btnLinkName.Location = new System.Drawing.Point(904, 202);
            this.btnLinkName.Name = "btnLinkName";
            this.btnLinkName.Size = new System.Drawing.Size(93, 35);
            this.btnLinkName.TabIndex = 28;
            this.btnLinkName.Text = "&Link Name";
            this.btnLinkName.UseVisualStyleBackColor = false;
            this.btnLinkName.Click += new System.EventHandler(this.btnLinkName_Click);
            // 
            // lblLedgerTypes
            // 
            this.lblLedgerTypes.AutoSize = true;
            this.lblLedgerTypes.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblLedgerTypes.Location = new System.Drawing.Point(555, 68);
            this.lblLedgerTypes.Name = "lblLedgerTypes";
            this.lblLedgerTypes.Size = new System.Drawing.Size(363, 18);
            this.lblLedgerTypes.TabIndex = 33;
            this.lblLedgerTypes.Text = "Ledger Types: Party, Supplier, Agent, Employee, Bank, Other";
            this.lblLedgerTypes.Visible = false;
            // 
            // ImportView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1010, 660);
            this.Controls.Add(this.btnLinkName);
            this.Controls.Add(this.pnlProgress);
            this.Controls.Add(this.btnGetFields);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.atLabel5);
            this.Controls.Add(this.btClose);
            this.Controls.Add(this.lstTables);
            this.Controls.Add(this.txtSource);
            this.Controls.Add(this.grpMappings);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.grpImportOptions);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ImportView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Import";
            this.Load += new System.EventHandler(this.ImportView_Load);
            this.grpImportOptions.ResumeLayout(false);
            this.grpImportOptions.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.grpMappings.ResumeLayout(false);
            this.pnlDelete.ResumeLayout(false);
            this.pnlDelete.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgMapp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindMapp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errPvdr)).EndInit();
            this.pnlProgress.ResumeLayout(false);
            this.pnlProgress.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpImportOptions;
        private System.Windows.Forms.RadioButton radProduct;
        private System.Windows.Forms.RadioButton radProductGroup;
        private System.Windows.Forms.RadioButton radParty;
        private System.Windows.Forms.RadioButton radSupplier;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblPercentage;
        private System.Windows.Forms.ProgressBar pbar;
        private System.Windows.Forms.GroupBox grpMappings;
        private System.Windows.Forms.DataGridView dgMapp;
        private System.Windows.Forms.BindingSource bindMapp;
        private atACCFramework.UserControls.TextBoxExt txtSource;
        private System.Windows.Forms.CheckedListBox lstTables;
        private System.Windows.Forms.ErrorProvider errPvdr;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDestination;
        private System.Windows.Forms.DataGridViewComboBoxColumn colSource;
        private System.Windows.Forms.RadioButton radOpeningStock;
        private System.Windows.Forms.RadioButton radProductBatch;
        private System.Windows.Forms.Button btClose;
        private atACCFramework.UserControls.atButton btnClose;
        private atACCFramework.UserControls.atButton btnStart;
        private atACCFramework.UserControls.atButton btnDeleteAllProductBatch;
        private atACCFramework.UserControls.atButton btnDeleteAllProduct;
        private atACCFramework.UserControls.atButton btnDeleteAllProductGroup;
        private atACCFramework.UserControls.atButton btnBrowse;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.atButton btnGetFields;
        private atACCFramework.UserControls.atButton btnParty;
        private atACCFramework.UserControls.atButton btnSupplier;
        private atACCFramework.UserControls.atPanel pnlDelete;
        private atACCFramework.UserControls.atLabel lblDeleteCaption;
        private atACCFramework.UserControls.atLabel lblClose;
        private System.Windows.Forms.LinkLabel lblDeleteImportedDate;
        private System.Windows.Forms.RadioButton radBillWiseOpening;
        private atACCFramework.UserControls.atButton btnDeleteBillWise;
        private System.Windows.Forms.ToolTip toolTip1;
        private atACCFramework.UserControls.atButton btnProductSlab;
        private System.Windows.Forms.RadioButton radAccountLedger;
        private System.Windows.Forms.RadioButton radAccountGroup;
        private System.Windows.Forms.RadioButton radProductSlab;
        private atACCFramework.UserControls.atButton btnAccountGroup;
        private atACCFramework.UserControls.atButton btnAccountLedger;
        private System.Windows.Forms.RadioButton radAgent;
        private atACCFramework.UserControls.atButton btnAgent;
        private System.Windows.Forms.RadioButton radOpeningBalance;
        private System.Windows.Forms.RadioButton radEmployee;
        private atACCFramework.UserControls.atButton btnEmployee;
        private System.Windows.Forms.GroupBox pnlProgress;
        private System.Windows.Forms.LinkLabel lnkUpdateArabic;
        private atACCFramework.UserControls.atButton btnLinkName;
        private System.Windows.Forms.Label lblLedgerTypes;
    }
}