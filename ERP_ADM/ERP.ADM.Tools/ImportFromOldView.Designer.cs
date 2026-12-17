namespace atACC.ADM.Tools
{
    partial class ImportFromOldView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImportFromOldView));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnList = new atACCFramework.UserControls.atButton();
            this.cmbdatabase = new atACCFramework.UserControls.ComboBoxExt();
            this.lblTransaction = new atACCFramework.UserControls.atLabel();
            this.txtserver = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnClear = new atACCFramework.UserControls.atButton();
            this.btnImport = new atACCFramework.UserControls.atButton();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.atGroupBox1 = new atACCFramework.UserControls.atGroupBox();
            this.chkBatch = new atACCFramework.UserControls.CheckBoxTouch();
            this.chkAccounts = new atACCFramework.UserControls.CheckBoxTouch();
            this.chkAccountGroup = new atACCFramework.UserControls.CheckBoxTouch();
            this.chkBank = new atACCFramework.UserControls.CheckBoxTouch();
            this.chkSupplier = new atACCFramework.UserControls.CheckBoxTouch();
            this.chkParty = new atACCFramework.UserControls.CheckBoxTouch();
            this.chkAgent = new atACCFramework.UserControls.CheckBoxTouch();
            this.chkSlab = new atACCFramework.UserControls.CheckBoxTouch();
            this.chkproduct = new atACCFramework.UserControls.CheckBoxTouch();
            this.chkProductGroup = new atACCFramework.UserControls.CheckBoxTouch();
            this.pbar = new System.Windows.Forms.ProgressBar();
            this.lblPercentage = new atACCFramework.UserControls.atLabel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnDeleteAllBatchs = new atACCFramework.UserControls.atButton();
            this.btnDeleteAccounts = new atACCFramework.UserControls.atButton();
            this.btnDeleteAccountGroup = new atACCFramework.UserControls.atButton();
            this.btnDeleteAllBank = new atACCFramework.UserControls.atButton();
            this.btnDeleteAllSupplier = new atACCFramework.UserControls.atButton();
            this.btnDeleteAllParty = new atACCFramework.UserControls.atButton();
            this.btnDeleteAllAgents = new atACCFramework.UserControls.atButton();
            this.btnDeleteAllProduct = new atACCFramework.UserControls.atButton();
            this.btnDeleteAllSlab = new atACCFramework.UserControls.atButton();
            this.btnDeleteAllProductGroup = new atACCFramework.UserControls.atButton();
            this.btnDBCorrectorr = new atACCFramework.UserControls.atButton();
            this.groupBox1.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.atGroupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnList);
            this.groupBox1.Controls.Add(this.cmbdatabase);
            this.groupBox1.Controls.Add(this.lblTransaction);
            this.groupBox1.Controls.Add(this.txtserver);
            this.groupBox1.Controls.Add(this.atLabel1);
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // btnList
            // 
            this.btnList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnList.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnList, "btnList");
            this.btnList.ForeColor = System.Drawing.Color.White;
            this.btnList.Name = "btnList";
            this.btnList.UseVisualStyleBackColor = false;
            this.btnList.Click += new System.EventHandler(this.btnList_Click);
            // 
            // cmbdatabase
            // 
            this.cmbdatabase.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbdatabase.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbdatabase.DropDownHeight = 300;
            resources.ApplyResources(this.cmbdatabase, "cmbdatabase");
            this.cmbdatabase.FormattingEnabled = true;
            this.cmbdatabase.Name = "cmbdatabase";
            // 
            // lblTransaction
            // 
            resources.ApplyResources(this.lblTransaction, "lblTransaction");
            this.lblTransaction.Editable = false;
            this.lblTransaction.Edited = false;
            this.lblTransaction.Name = "lblTransaction";
            this.lblTransaction.RequiredField = false;
            // 
            // txtserver
            // 
            this.txtserver.BackColor = System.Drawing.SystemColors.Window;
            this.txtserver.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtserver, "txtserver");
            this.txtserver.Format = null;
            this.txtserver.isAllowNegative = false;
            this.txtserver.isAllowSpecialChar = false;
            this.txtserver.isNumbersOnly = false;
            this.txtserver.isNumeric = false;
            this.txtserver.isReverseSign = false;
            this.txtserver.isTouchable = false;
            this.txtserver.Name = "txtserver";
            this.txtserver.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtserver.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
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
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnClear, "btnClear");
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Name = "btnClear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnImport
            // 
            this.btnImport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnImport.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnImport, "btnImport");
            this.btnImport.ForeColor = System.Drawing.Color.White;
            this.btnImport.Name = "btnImport";
            this.btnImport.UseVisualStyleBackColor = false;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnDBCorrectorr);
            this.pnlFooter.Controls.Add(this.btnClear);
            this.pnlFooter.Controls.Add(this.btnImport);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // atGroupBox1
            // 
            this.atGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox1.Controls.Add(this.chkBatch);
            this.atGroupBox1.Controls.Add(this.chkAccounts);
            this.atGroupBox1.Controls.Add(this.chkAccountGroup);
            this.atGroupBox1.Controls.Add(this.chkBank);
            this.atGroupBox1.Controls.Add(this.chkSupplier);
            this.atGroupBox1.Controls.Add(this.chkParty);
            this.atGroupBox1.Controls.Add(this.chkAgent);
            this.atGroupBox1.Controls.Add(this.chkSlab);
            this.atGroupBox1.Controls.Add(this.chkproduct);
            this.atGroupBox1.Controls.Add(this.chkProductGroup);
            resources.ApplyResources(this.atGroupBox1, "atGroupBox1");
            this.atGroupBox1.Name = "atGroupBox1";
            this.atGroupBox1.TabStop = false;
            // 
            // chkBatch
            // 
            resources.ApplyResources(this.chkBatch, "chkBatch");
            this.chkBatch.Name = "chkBatch";
            this.chkBatch.UseVisualStyleBackColor = true;
            // 
            // chkAccounts
            // 
            resources.ApplyResources(this.chkAccounts, "chkAccounts");
            this.chkAccounts.Name = "chkAccounts";
            this.chkAccounts.UseVisualStyleBackColor = true;
            // 
            // chkAccountGroup
            // 
            resources.ApplyResources(this.chkAccountGroup, "chkAccountGroup");
            this.chkAccountGroup.Name = "chkAccountGroup";
            this.chkAccountGroup.UseVisualStyleBackColor = true;
            // 
            // chkBank
            // 
            resources.ApplyResources(this.chkBank, "chkBank");
            this.chkBank.Name = "chkBank";
            this.chkBank.UseVisualStyleBackColor = true;
            // 
            // chkSupplier
            // 
            resources.ApplyResources(this.chkSupplier, "chkSupplier");
            this.chkSupplier.Name = "chkSupplier";
            this.chkSupplier.UseVisualStyleBackColor = true;
            // 
            // chkParty
            // 
            resources.ApplyResources(this.chkParty, "chkParty");
            this.chkParty.Name = "chkParty";
            this.chkParty.UseVisualStyleBackColor = true;
            // 
            // chkAgent
            // 
            resources.ApplyResources(this.chkAgent, "chkAgent");
            this.chkAgent.Name = "chkAgent";
            this.chkAgent.UseVisualStyleBackColor = true;
            // 
            // chkSlab
            // 
            resources.ApplyResources(this.chkSlab, "chkSlab");
            this.chkSlab.Name = "chkSlab";
            this.chkSlab.UseVisualStyleBackColor = true;
            // 
            // chkproduct
            // 
            resources.ApplyResources(this.chkproduct, "chkproduct");
            this.chkproduct.Name = "chkproduct";
            this.chkproduct.UseVisualStyleBackColor = true;
            // 
            // chkProductGroup
            // 
            resources.ApplyResources(this.chkProductGroup, "chkProductGroup");
            this.chkProductGroup.Name = "chkProductGroup";
            this.chkProductGroup.UseVisualStyleBackColor = true;
            // 
            // pbar
            // 
            resources.ApplyResources(this.pbar, "pbar");
            this.pbar.Name = "pbar";
            // 
            // lblPercentage
            // 
            resources.ApplyResources(this.lblPercentage, "lblPercentage");
            this.lblPercentage.Editable = false;
            this.lblPercentage.Edited = false;
            this.lblPercentage.Name = "lblPercentage";
            this.lblPercentage.RequiredField = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnDeleteAllBatchs);
            this.groupBox2.Controls.Add(this.btnDeleteAccounts);
            this.groupBox2.Controls.Add(this.btnDeleteAccountGroup);
            this.groupBox2.Controls.Add(this.btnDeleteAllBank);
            this.groupBox2.Controls.Add(this.btnDeleteAllSupplier);
            this.groupBox2.Controls.Add(this.btnDeleteAllParty);
            this.groupBox2.Controls.Add(this.btnDeleteAllAgents);
            this.groupBox2.Controls.Add(this.btnDeleteAllProduct);
            this.groupBox2.Controls.Add(this.btnDeleteAllSlab);
            this.groupBox2.Controls.Add(this.btnDeleteAllProductGroup);
            resources.ApplyResources(this.groupBox2, "groupBox2");
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.TabStop = false;
            // 
            // btnDeleteAllBatchs
            // 
            this.btnDeleteAllBatchs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeleteAllBatchs.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDeleteAllBatchs, "btnDeleteAllBatchs");
            this.btnDeleteAllBatchs.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAllBatchs.Name = "btnDeleteAllBatchs";
            this.btnDeleteAllBatchs.UseVisualStyleBackColor = false;
            this.btnDeleteAllBatchs.Click += new System.EventHandler(this.btnDeleteAllBatchs_Click);
            // 
            // btnDeleteAccounts
            // 
            this.btnDeleteAccounts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeleteAccounts.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDeleteAccounts, "btnDeleteAccounts");
            this.btnDeleteAccounts.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAccounts.Name = "btnDeleteAccounts";
            this.btnDeleteAccounts.UseVisualStyleBackColor = false;
            this.btnDeleteAccounts.Click += new System.EventHandler(this.btnDeleteAccounts_Click);
            // 
            // btnDeleteAccountGroup
            // 
            this.btnDeleteAccountGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeleteAccountGroup.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDeleteAccountGroup, "btnDeleteAccountGroup");
            this.btnDeleteAccountGroup.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAccountGroup.Name = "btnDeleteAccountGroup";
            this.btnDeleteAccountGroup.UseVisualStyleBackColor = false;
            this.btnDeleteAccountGroup.Click += new System.EventHandler(this.btnDeleteAccountGroup_Click);
            // 
            // btnDeleteAllBank
            // 
            this.btnDeleteAllBank.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeleteAllBank.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDeleteAllBank, "btnDeleteAllBank");
            this.btnDeleteAllBank.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAllBank.Name = "btnDeleteAllBank";
            this.btnDeleteAllBank.UseVisualStyleBackColor = false;
            this.btnDeleteAllBank.Click += new System.EventHandler(this.btnDeleteAllBank_Click);
            // 
            // btnDeleteAllSupplier
            // 
            this.btnDeleteAllSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeleteAllSupplier.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDeleteAllSupplier, "btnDeleteAllSupplier");
            this.btnDeleteAllSupplier.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAllSupplier.Name = "btnDeleteAllSupplier";
            this.btnDeleteAllSupplier.UseVisualStyleBackColor = false;
            this.btnDeleteAllSupplier.Click += new System.EventHandler(this.btnDeleteAllSupplier_Click);
            // 
            // btnDeleteAllParty
            // 
            this.btnDeleteAllParty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeleteAllParty.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDeleteAllParty, "btnDeleteAllParty");
            this.btnDeleteAllParty.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAllParty.Name = "btnDeleteAllParty";
            this.btnDeleteAllParty.UseVisualStyleBackColor = false;
            this.btnDeleteAllParty.Click += new System.EventHandler(this.btnDeleteAllParty_Click);
            // 
            // btnDeleteAllAgents
            // 
            this.btnDeleteAllAgents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeleteAllAgents.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDeleteAllAgents, "btnDeleteAllAgents");
            this.btnDeleteAllAgents.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAllAgents.Name = "btnDeleteAllAgents";
            this.btnDeleteAllAgents.UseVisualStyleBackColor = false;
            this.btnDeleteAllAgents.Click += new System.EventHandler(this.btnDeleteAgents_Click);
            // 
            // btnDeleteAllProduct
            // 
            this.btnDeleteAllProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeleteAllProduct.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDeleteAllProduct, "btnDeleteAllProduct");
            this.btnDeleteAllProduct.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAllProduct.Name = "btnDeleteAllProduct";
            this.btnDeleteAllProduct.UseVisualStyleBackColor = false;
            this.btnDeleteAllProduct.Click += new System.EventHandler(this.btnDeleteAllProduct_Click);
            // 
            // btnDeleteAllSlab
            // 
            this.btnDeleteAllSlab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeleteAllSlab.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDeleteAllSlab, "btnDeleteAllSlab");
            this.btnDeleteAllSlab.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAllSlab.Name = "btnDeleteAllSlab";
            this.btnDeleteAllSlab.UseVisualStyleBackColor = false;
            this.btnDeleteAllSlab.Click += new System.EventHandler(this.btnDeleteAllSlab_Click);
            // 
            // btnDeleteAllProductGroup
            // 
            this.btnDeleteAllProductGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeleteAllProductGroup.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDeleteAllProductGroup, "btnDeleteAllProductGroup");
            this.btnDeleteAllProductGroup.ForeColor = System.Drawing.Color.White;
            this.btnDeleteAllProductGroup.Name = "btnDeleteAllProductGroup";
            this.btnDeleteAllProductGroup.UseVisualStyleBackColor = false;
            this.btnDeleteAllProductGroup.Click += new System.EventHandler(this.btnDeleteAllProductGroup_Click);
            // 
            // btnDBCorrectorr
            // 
            this.btnDBCorrectorr.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDBCorrectorr.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDBCorrectorr, "btnDBCorrectorr");
            this.btnDBCorrectorr.ForeColor = System.Drawing.Color.White;
            this.btnDBCorrectorr.Name = "btnDBCorrectorr";
            this.btnDBCorrectorr.UseVisualStyleBackColor = false;
            this.btnDBCorrectorr.Click += new System.EventHandler(this.btnDBCorrectorr_Click);
            // 
            // ImportFromOldView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.lblPercentage);
            this.Controls.Add(this.pbar);
            this.Controls.Add(this.atGroupBox1);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.groupBox1);
            this.Name = "ImportFromOldView";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ImportFromOldView_FormClosing);
            this.Load += new System.EventHandler(this.ImportFromOldView_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.atGroupBox1.ResumeLayout(false);
            this.atGroupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.TextBoxExt txtserver;
        private atACCFramework.UserControls.ComboBoxExt cmbdatabase;
        private atACCFramework.UserControls.atLabel lblTransaction;
        private atACCFramework.UserControls.atButton btnList;
        private atACCFramework.UserControls.atButton btnClear;
        private atACCFramework.UserControls.atButton btnImport;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atGroupBox atGroupBox1;
        private atACCFramework.UserControls.CheckBoxTouch chkproduct;
        private atACCFramework.UserControls.CheckBoxTouch chkProductGroup;
        private System.Windows.Forms.ProgressBar pbar;
        private atACCFramework.UserControls.atLabel lblPercentage;
        private atACCFramework.UserControls.CheckBoxTouch chkSlab;
        private System.Windows.Forms.GroupBox groupBox2;
        private atACCFramework.UserControls.atButton btnDeleteAllProduct;
        private atACCFramework.UserControls.atButton btnDeleteAllSlab;
        private atACCFramework.UserControls.atButton btnDeleteAllProductGroup;
        private atACCFramework.UserControls.CheckBoxTouch chkAgent;
        private atACCFramework.UserControls.atButton btnDeleteAllAgents;
        private atACCFramework.UserControls.CheckBoxTouch chkParty;
        private atACCFramework.UserControls.CheckBoxTouch chkSupplier;
        private atACCFramework.UserControls.atButton btnDeleteAllSupplier;
        private atACCFramework.UserControls.atButton btnDeleteAllParty;
        private atACCFramework.UserControls.CheckBoxTouch chkBank;
        private atACCFramework.UserControls.atButton btnDeleteAllBank;
        private atACCFramework.UserControls.CheckBoxTouch chkAccountGroup;
        private atACCFramework.UserControls.CheckBoxTouch chkAccounts;
        private atACCFramework.UserControls.atButton btnDeleteAccounts;
        private atACCFramework.UserControls.atButton btnDeleteAccountGroup;
        private atACCFramework.UserControls.CheckBoxTouch chkBatch;
        private atACCFramework.UserControls.atButton btnDeleteAllBatchs;
        private atACCFramework.UserControls.atButton btnDBCorrectorr;
    }
}