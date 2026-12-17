namespace atACC.ADM.Tools
{
    partial class InvoiceDesignerView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InvoiceDesignerView));
            this.btnCreateNew = new atACCFramework.UserControls.atButton();
            this.btnSetFormat = new atACCFramework.UserControls.atButton();
            this.btnOpen = new atACCFramework.UserControls.atButton();
            this.btnExit = new atACCFramework.UserControls.atButton();
            this.cmbSalesOrPurchaseType = new atACCFramework.UserControls.ComboBoxExt();
            this.CmbReportTypewise = new atACCFramework.UserControls.ComboBoxExt();
            this.lstTransactionType = new System.Windows.Forms.ListBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.cmbPrinter = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlTransList = new System.Windows.Forms.Panel();
            this.panleFooter = new System.Windows.Forms.Panel();
            this.btnRemove = new atACCFramework.UserControls.atButton();
            this.btnApply = new atACCFramework.UserControls.atButton();
            this.lblReportPath = new System.Windows.Forms.LinkLabel();
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblFormatCap = new atACCFramework.UserControls.atLabel();
            this.cmbFormat = new atACCFramework.UserControls.ComboBoxExt();
            this.lblReportType = new atACCFramework.UserControls.atLabel();
            this.lblTypeWise = new atACCFramework.UserControls.atLabel();
            this.lblPinter = new atACCFramework.UserControls.atLabel();
            this.button1 = new System.Windows.Forms.Button();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.lblPath = new atACCFramework.UserControls.atLabel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.cmbModules = new atACCFramework.UserControls.ComboBoxExt();
            this.lblTransaction = new atACCFramework.UserControls.atLabel();
            this.btnClearCache = new atACCFramework.UserControls.atButton();
            this.pnlTransList.SuspendLayout();
            this.panleFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.atPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCreateNew
            // 
            resources.ApplyResources(this.btnCreateNew, "btnCreateNew");
            this.btnCreateNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCreateNew.FlatAppearance.BorderSize = 0;
            this.btnCreateNew.ForeColor = System.Drawing.Color.White;
            this.btnCreateNew.Name = "btnCreateNew";
            this.btnCreateNew.UseVisualStyleBackColor = false;
            this.btnCreateNew.Click += new System.EventHandler(this.btnCreateNew_Click);
            // 
            // btnSetFormat
            // 
            resources.ApplyResources(this.btnSetFormat, "btnSetFormat");
            this.btnSetFormat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSetFormat.FlatAppearance.BorderSize = 0;
            this.btnSetFormat.ForeColor = System.Drawing.Color.White;
            this.btnSetFormat.Name = "btnSetFormat";
            this.btnSetFormat.UseVisualStyleBackColor = false;
            this.btnSetFormat.Click += new System.EventHandler(this.btnSetFormat_Click);
            // 
            // btnOpen
            // 
            this.btnOpen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOpen.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnOpen, "btnOpen");
            this.btnOpen.ForeColor = System.Drawing.Color.White;
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.UseVisualStyleBackColor = false;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnExit.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnExit, "btnExit");
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Name = "btnExit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // cmbSalesOrPurchaseType
            // 
            this.cmbSalesOrPurchaseType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalesOrPurchaseType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalesOrPurchaseType.DropDownHeight = 300;
            this.cmbSalesOrPurchaseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbSalesOrPurchaseType, "cmbSalesOrPurchaseType");
            this.cmbSalesOrPurchaseType.FormattingEnabled = true;
            this.cmbSalesOrPurchaseType.Name = "cmbSalesOrPurchaseType";
            this.cmbSalesOrPurchaseType.SelectedIndexChanged += new System.EventHandler(this.CmbTypewise_SelectedIndexChanged);
            // 
            // CmbReportTypewise
            // 
            this.CmbReportTypewise.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbReportTypewise.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbReportTypewise.DropDownHeight = 300;
            this.CmbReportTypewise.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.CmbReportTypewise, "CmbReportTypewise");
            this.CmbReportTypewise.FormattingEnabled = true;
            this.CmbReportTypewise.Name = "CmbReportTypewise";
            this.CmbReportTypewise.SelectedIndexChanged += new System.EventHandler(this.CmbReportTypewise_SelectedIndexChanged);
            // 
            // lstTransactionType
            // 
            this.lstTransactionType.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.lstTransactionType, "lstTransactionType");
            this.lstTransactionType.FormattingEnabled = true;
            this.lstTransactionType.Name = "lstTransactionType";
            this.lstTransactionType.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lstTransactionType_MouseClick);
            this.lstTransactionType.SelectedIndexChanged += new System.EventHandler(this.lstTransactionType_SelectedIndexChanged);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // cmbPrinter
            // 
            this.cmbPrinter.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPrinter.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPrinter.DropDownHeight = 300;
            this.cmbPrinter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbPrinter, "cmbPrinter");
            this.cmbPrinter.FormattingEnabled = true;
            this.cmbPrinter.Name = "cmbPrinter";
            // 
            // pnlTransList
            // 
            this.pnlTransList.Controls.Add(this.lstTransactionType);
            resources.ApplyResources(this.pnlTransList, "pnlTransList");
            this.pnlTransList.Name = "pnlTransList";
            // 
            // panleFooter
            // 
            resources.ApplyResources(this.panleFooter, "panleFooter");
            this.panleFooter.Controls.Add(this.btnClearCache);
            this.panleFooter.Controls.Add(this.btnRemove);
            this.panleFooter.Controls.Add(this.btnApply);
            this.panleFooter.Name = "panleFooter";
            // 
            // btnRemove
            // 
            resources.ApplyResources(this.btnRemove, "btnRemove");
            this.btnRemove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.ForeColor = System.Drawing.Color.White;
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // btnApply
            // 
            resources.ApplyResources(this.btnApply, "btnApply");
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnApply.FlatAppearance.BorderSize = 0;
            this.btnApply.ForeColor = System.Drawing.Color.White;
            this.btnApply.Name = "btnApply";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // lblReportPath
            // 
            resources.ApplyResources(this.lblReportPath, "lblReportPath");
            this.lblReportPath.Name = "lblReportPath";
            this.lblReportPath.TabStop = true;
            this.lblReportPath.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblReportPath_LinkClicked);
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblFormatCap);
            this.pnlMain.Controls.Add(this.cmbFormat);
            this.pnlMain.Controls.Add(this.lblReportType);
            this.pnlMain.Controls.Add(this.CmbReportTypewise);
            this.pnlMain.Controls.Add(this.cmbSalesOrPurchaseType);
            this.pnlMain.Controls.Add(this.lblTypeWise);
            this.pnlMain.Controls.Add(this.lblPinter);
            this.pnlMain.Controls.Add(this.cmbPrinter);
            this.pnlMain.Controls.Add(this.btnCreateNew);
            this.pnlMain.Controls.Add(this.btnSetFormat);
            this.pnlMain.Controls.Add(this.btnOpen);
            this.pnlMain.Controls.Add(this.btnExit);
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Name = "pnlMain";
            // 
            // lblFormatCap
            // 
            resources.ApplyResources(this.lblFormatCap, "lblFormatCap");
            this.lblFormatCap.Editable = false;
            this.lblFormatCap.Edited = false;
            this.lblFormatCap.Name = "lblFormatCap";
            this.lblFormatCap.RequiredField = false;
            // 
            // cmbFormat
            // 
            this.cmbFormat.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFormat.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFormat.DropDownHeight = 300;
            this.cmbFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbFormat, "cmbFormat");
            this.cmbFormat.FormattingEnabled = true;
            this.cmbFormat.Items.AddRange(new object[] {
            resources.GetString("cmbFormat.Items"),
            resources.GetString("cmbFormat.Items1"),
            resources.GetString("cmbFormat.Items2"),
            resources.GetString("cmbFormat.Items3"),
            resources.GetString("cmbFormat.Items4"),
            resources.GetString("cmbFormat.Items5"),
            resources.GetString("cmbFormat.Items6"),
            resources.GetString("cmbFormat.Items7"),
            resources.GetString("cmbFormat.Items8"),
            resources.GetString("cmbFormat.Items9")});
            this.cmbFormat.Name = "cmbFormat";
            this.cmbFormat.SelectedIndexChanged += new System.EventHandler(this.cmbFormat_SelectedIndexChanged);
            // 
            // lblReportType
            // 
            resources.ApplyResources(this.lblReportType, "lblReportType");
            this.lblReportType.Editable = false;
            this.lblReportType.Edited = false;
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.RequiredField = false;
            // 
            // lblTypeWise
            // 
            resources.ApplyResources(this.lblTypeWise, "lblTypeWise");
            this.lblTypeWise.Editable = false;
            this.lblTypeWise.Edited = false;
            this.lblTypeWise.Name = "lblTypeWise";
            this.lblTypeWise.RequiredField = false;
            // 
            // lblPinter
            // 
            resources.ApplyResources(this.lblPinter, "lblPinter");
            this.lblPinter.Editable = false;
            this.lblPinter.Edited = false;
            this.lblPinter.Name = "lblPinter";
            this.lblPinter.RequiredField = false;
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.button1.ForeColor = System.Drawing.Color.DarkGray;
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            this.button1.MouseEnter += new System.EventHandler(this.button1_MouseEnter);
            this.button1.MouseLeave += new System.EventHandler(this.button1_MouseLeave);
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Editable = false;
            this.atLabel5.Edited = false;
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // lblPath
            // 
            resources.ApplyResources(this.lblPath, "lblPath");
            this.lblPath.Editable = false;
            this.lblPath.Edited = false;
            this.lblPath.Name = "lblPath";
            this.lblPath.RequiredField = false;
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.lblPath);
            this.atPanel1.Controls.Add(this.lblReportPath);
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.Name = "atPanel1";
            // 
            // cmbModules
            // 
            this.cmbModules.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbModules.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbModules.DropDownHeight = 300;
            this.cmbModules.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbModules, "cmbModules");
            this.cmbModules.FormattingEnabled = true;
            this.cmbModules.Name = "cmbModules";
            this.cmbModules.SelectedIndexChanged += new System.EventHandler(this.cmbModules_SelectedIndexChanged);
            this.cmbModules.SelectedValueChanged += new System.EventHandler(this.cmbModules_SelectedValueChanged);
            // 
            // lblTransaction
            // 
            resources.ApplyResources(this.lblTransaction, "lblTransaction");
            this.lblTransaction.Editable = false;
            this.lblTransaction.Edited = false;
            this.lblTransaction.Name = "lblTransaction";
            this.lblTransaction.RequiredField = false;
            // 
            // btnClearCache
            // 
            resources.ApplyResources(this.btnClearCache, "btnClearCache");
            this.btnClearCache.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClearCache.FlatAppearance.BorderSize = 0;
            this.btnClearCache.ForeColor = System.Drawing.Color.White;
            this.btnClearCache.Name = "btnClearCache";
            this.btnClearCache.UseVisualStyleBackColor = false;
            this.btnClearCache.Click += new System.EventHandler(this.btnClearCache_Click);
            // 
            // InvoiceDesignerView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.cmbModules);
            this.Controls.Add(this.lblTransaction);
            this.Controls.Add(this.atPanel1);
            this.Controls.Add(this.atLabel5);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTransList);
            this.Controls.Add(this.panleFooter);
            this.Name = "InvoiceDesignerView";
            this.Load += new System.EventHandler(this.GraphicalDesignerView_Load);
            this.pnlTransList.ResumeLayout(false);
            this.panleFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atButton btnCreateNew;
        private atACCFramework.UserControls.atButton btnSetFormat;
        private atACCFramework.UserControls.atButton btnOpen;
        private atACCFramework.UserControls.atButton btnExit;
        private atACCFramework.UserControls.ComboBoxExt cmbSalesOrPurchaseType;
        private atACCFramework.UserControls.ComboBoxExt CmbReportTypewise;
        private System.Windows.Forms.ListBox lstTransactionType;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private atACCFramework.UserControls.ComboBoxExt cmbPrinter;
        private System.Windows.Forms.Panel pnlTransList;
        private System.Windows.Forms.Panel panleFooter;
        private atACCFramework.UserControls.atButton btnApply;
        private System.Windows.Forms.LinkLabel lblReportPath;
        private System.Windows.Forms.ErrorProvider errPrvdr;
        private atACCFramework.UserControls.atPanel pnlMain;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.atLabel lblReportType;
        private atACCFramework.UserControls.atLabel lblTypeWise;
        private atACCFramework.UserControls.atLabel lblPinter;
        private atACCFramework.UserControls.atLabel lblFormatCap;
        private atACCFramework.UserControls.ComboBoxExt cmbFormat;
        private atACCFramework.UserControls.atButton btnRemove;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atLabel lblPath;
        private atACCFramework.UserControls.ComboBoxExt cmbModules;
        private atACCFramework.UserControls.atLabel lblTransaction;
        private atACCFramework.UserControls.atButton btnClearCache;
    }
}