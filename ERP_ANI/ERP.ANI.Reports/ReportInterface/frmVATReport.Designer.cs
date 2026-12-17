namespace atACC.ANI.Reports
{
    partial class frmVATReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmVATReport));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.cmbPurchaseType = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlSortBy = new atACCFramework.UserControls.atPanel();
            this.chkHotel = new atACCFramework.UserControls.atCheckBox();
            this.chkRestaurent = new atACCFramework.UserControls.atCheckBox();
            this.chkJournalEntry = new atACCFramework.UserControls.atCheckBox();
            this.chkCreditNote = new atACCFramework.UserControls.atCheckBox();
            this.chkDebitNote = new atACCFramework.UserControls.atCheckBox();
            this.chkReceipt = new atACCFramework.UserControls.atCheckBox();
            this.chkPayment = new atACCFramework.UserControls.atCheckBox();
            this.chkServiceSales = new atACCFramework.UserControls.atCheckBox();
            this.chkServicePurchase = new atACCFramework.UserControls.atCheckBox();
            this.lblSortBy = new atACCFramework.UserControls.atLabel();
            this.chkPurchase = new atACCFramework.UserControls.atCheckBox();
            this.chkSales = new atACCFramework.UserControls.atCheckBox();
            this.lblSalesType = new atACCFramework.UserControls.atLabel();
            this.lblPurchaseType = new atACCFramework.UserControls.atLabel();
            this.cmbSlabs = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSlabs = new atACCFramework.UserControls.atLabel();
            this.cmbSalesType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.rbtSummarised = new atACCFramework.UserControls.atRadioButton();
            this.rbtDetailed = new atACCFramework.UserControls.atRadioButton();
            this.rbtPaid = new atACCFramework.UserControls.atRadioButton();
            this.rbtCollected = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.chkCreditSales = new atACCFramework.UserControls.atCheckBox();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.rbtReturn = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.lblSalesman = new atACCFramework.UserControls.atLabel();
            this.cmbSalesman = new atACCFramework.UserControls.ComboBoxExt();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlSortBy.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHeading);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblSalesman);
            this.pnlMain.Controls.Add(this.cmbSalesman);
            this.pnlMain.Controls.Add(this.lblBranch);
            this.pnlMain.Controls.Add(this.cmbBranch);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Controls.Add(this.cmbPurchaseType);
            this.pnlMain.Controls.Add(this.pnlSortBy);
            this.pnlMain.Controls.Add(this.lblSalesType);
            this.pnlMain.Controls.Add(this.lblPurchaseType);
            this.pnlMain.Controls.Add(this.cmbSlabs);
            this.pnlMain.Controls.Add(this.lblSlabs);
            this.pnlMain.Controls.Add(this.cmbSalesType);
            this.pnlMain.Name = "pnlMain";
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.lblBranch.Editable = false;
            this.lblBranch.Edited = false;
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
            // 
            // cmbBranch
            // 
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Name = "cmbBranch";
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 0);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 997);
            // 
            // cmbPurchaseType
            // 
            resources.ApplyResources(this.cmbPurchaseType, "cmbPurchaseType");
            this.cmbPurchaseType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPurchaseType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPurchaseType.DropDownHeight = 300;
            this.cmbPurchaseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPurchaseType.FormattingEnabled = true;
            this.cmbPurchaseType.Name = "cmbPurchaseType";
            // 
            // pnlSortBy
            // 
            resources.ApplyResources(this.pnlSortBy, "pnlSortBy");
            this.pnlSortBy.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSortBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSortBy.Controls.Add(this.chkHotel);
            this.pnlSortBy.Controls.Add(this.chkRestaurent);
            this.pnlSortBy.Controls.Add(this.chkJournalEntry);
            this.pnlSortBy.Controls.Add(this.chkCreditNote);
            this.pnlSortBy.Controls.Add(this.chkDebitNote);
            this.pnlSortBy.Controls.Add(this.chkReceipt);
            this.pnlSortBy.Controls.Add(this.chkPayment);
            this.pnlSortBy.Controls.Add(this.chkServiceSales);
            this.pnlSortBy.Controls.Add(this.chkServicePurchase);
            this.pnlSortBy.Controls.Add(this.lblSortBy);
            this.pnlSortBy.Controls.Add(this.chkPurchase);
            this.pnlSortBy.Controls.Add(this.chkSales);
            this.pnlSortBy.Name = "pnlSortBy";
            // 
            // chkHotel
            // 
            resources.ApplyResources(this.chkHotel, "chkHotel");
            this.chkHotel.Name = "chkHotel";
            this.chkHotel.UseVisualStyleBackColor = true;
            // 
            // chkRestaurent
            // 
            resources.ApplyResources(this.chkRestaurent, "chkRestaurent");
            this.chkRestaurent.Name = "chkRestaurent";
            this.chkRestaurent.UseVisualStyleBackColor = true;
            // 
            // chkJournalEntry
            // 
            resources.ApplyResources(this.chkJournalEntry, "chkJournalEntry");
            this.chkJournalEntry.Name = "chkJournalEntry";
            this.chkJournalEntry.UseVisualStyleBackColor = true;
            // 
            // chkCreditNote
            // 
            resources.ApplyResources(this.chkCreditNote, "chkCreditNote");
            this.chkCreditNote.Name = "chkCreditNote";
            this.chkCreditNote.UseVisualStyleBackColor = true;
            // 
            // chkDebitNote
            // 
            resources.ApplyResources(this.chkDebitNote, "chkDebitNote");
            this.chkDebitNote.Name = "chkDebitNote";
            this.chkDebitNote.UseVisualStyleBackColor = true;
            // 
            // chkReceipt
            // 
            resources.ApplyResources(this.chkReceipt, "chkReceipt");
            this.chkReceipt.Name = "chkReceipt";
            this.chkReceipt.UseVisualStyleBackColor = true;
            // 
            // chkPayment
            // 
            resources.ApplyResources(this.chkPayment, "chkPayment");
            this.chkPayment.Name = "chkPayment";
            this.chkPayment.UseVisualStyleBackColor = true;
            // 
            // chkServiceSales
            // 
            resources.ApplyResources(this.chkServiceSales, "chkServiceSales");
            this.chkServiceSales.Name = "chkServiceSales";
            this.chkServiceSales.UseVisualStyleBackColor = true;
            this.chkServiceSales.CheckedChanged += new System.EventHandler(this.chkServiceSales_CheckedChanged);
            // 
            // chkServicePurchase
            // 
            resources.ApplyResources(this.chkServicePurchase, "chkServicePurchase");
            this.chkServicePurchase.Name = "chkServicePurchase";
            this.chkServicePurchase.UseVisualStyleBackColor = true;
            this.chkServicePurchase.CheckedChanged += new System.EventHandler(this.chkServicePurchase_CheckedChanged);
            // 
            // lblSortBy
            // 
            resources.ApplyResources(this.lblSortBy, "lblSortBy");
            this.lblSortBy.Editable = false;
            this.lblSortBy.Edited = false;
            this.lblSortBy.Name = "lblSortBy";
            this.lblSortBy.RequiredField = false;
            // 
            // chkPurchase
            // 
            resources.ApplyResources(this.chkPurchase, "chkPurchase");
            this.chkPurchase.Name = "chkPurchase";
            this.chkPurchase.UseVisualStyleBackColor = true;
            this.chkPurchase.CheckedChanged += new System.EventHandler(this.chkPurchase_CheckedChanged);
            // 
            // chkSales
            // 
            resources.ApplyResources(this.chkSales, "chkSales");
            this.chkSales.Name = "chkSales";
            this.chkSales.UseVisualStyleBackColor = true;
            this.chkSales.CheckedChanged += new System.EventHandler(this.chkSales_CheckedChanged);
            // 
            // lblSalesType
            // 
            resources.ApplyResources(this.lblSalesType, "lblSalesType");
            this.lblSalesType.Editable = false;
            this.lblSalesType.Edited = false;
            this.lblSalesType.Name = "lblSalesType";
            this.lblSalesType.RequiredField = false;
            // 
            // lblPurchaseType
            // 
            resources.ApplyResources(this.lblPurchaseType, "lblPurchaseType");
            this.lblPurchaseType.Editable = false;
            this.lblPurchaseType.Edited = false;
            this.lblPurchaseType.Name = "lblPurchaseType";
            this.lblPurchaseType.RequiredField = false;
            // 
            // cmbSlabs
            // 
            resources.ApplyResources(this.cmbSlabs, "cmbSlabs");
            this.cmbSlabs.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSlabs.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSlabs.DropDownHeight = 300;
            this.cmbSlabs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSlabs.FormattingEnabled = true;
            this.cmbSlabs.Name = "cmbSlabs";
            // 
            // lblSlabs
            // 
            resources.ApplyResources(this.lblSlabs, "lblSlabs");
            this.lblSlabs.Editable = false;
            this.lblSlabs.Edited = false;
            this.lblSlabs.Name = "lblSlabs";
            this.lblSlabs.RequiredField = false;
            // 
            // cmbSalesType
            // 
            resources.ApplyResources(this.cmbSalesType, "cmbSalesType");
            this.cmbSalesType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalesType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalesType.DropDownHeight = 300;
            this.cmbSalesType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSalesType.FormattingEnabled = true;
            this.cmbSalesType.Name = "cmbSalesType";
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // rbtSummarised
            // 
            resources.ApplyResources(this.rbtSummarised, "rbtSummarised");
            this.rbtSummarised.Checked = true;
            this.rbtSummarised.Name = "rbtSummarised";
            this.rbtSummarised.TabStop = true;
            this.rbtSummarised.UseVisualStyleBackColor = true;
            this.rbtSummarised.CheckedChanged += new System.EventHandler(this.rbtSummarised_CheckedChanged);
            // 
            // rbtDetailed
            // 
            resources.ApplyResources(this.rbtDetailed, "rbtDetailed");
            this.rbtDetailed.Name = "rbtDetailed";
            this.rbtDetailed.UseVisualStyleBackColor = true;
            this.rbtDetailed.CheckedChanged += new System.EventHandler(this.rbtDetailed_CheckedChanged);
            // 
            // rbtPaid
            // 
            resources.ApplyResources(this.rbtPaid, "rbtPaid");
            this.rbtPaid.Name = "rbtPaid";
            this.rbtPaid.UseVisualStyleBackColor = true;
            this.rbtPaid.CheckedChanged += new System.EventHandler(this.rbtPaid_CheckedChanged);
            // 
            // rbtCollected
            // 
            resources.ApplyResources(this.rbtCollected, "rbtCollected");
            this.rbtCollected.Name = "rbtCollected";
            this.rbtCollected.UseVisualStyleBackColor = true;
            this.rbtCollected.CheckedChanged += new System.EventHandler(this.rbtCollected_CheckedChanged);
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.chkCreditSales);
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.atLabel3);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator2);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator1);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // chkCreditSales
            // 
            resources.ApplyResources(this.chkCreditSales, "chkCreditSales");
            this.chkCreditSales.Name = "chkCreditSales";
            this.chkCreditSales.UseVisualStyleBackColor = true;
            // 
            // pnlFormatslist
            // 
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.rbtReturn);
            this.pnlFormatslist.Controls.Add(this.rbtDetailed);
            this.pnlFormatslist.Controls.Add(this.rbtSummarised);
            this.pnlFormatslist.Controls.Add(this.button1);
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // rbtReturn
            // 
            resources.ApplyResources(this.rbtReturn, "rbtReturn");
            this.rbtReturn.Name = "rbtReturn";
            this.rbtReturn.UseVisualStyleBackColor = true;
            this.rbtReturn.CheckedChanged += new System.EventHandler(this.rbtReturn_CheckedChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Editable = false;
            this.atLabel3.Edited = false;
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // pnlSearchBylist
            // 
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.rbtPaid);
            this.pnlSearchBylist.Controls.Add(this.rbtCollected);
            this.pnlSearchBylist.Controls.Add(this.atLabel4);
            this.pnlSearchBylist.Controls.Add(this.rbtAll);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.atLabel4.Editable = false;
            this.atLabel4.Edited = false;
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // btnSeperator4
            // 
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // btnSeperator1
            // 
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // lblSalesman
            // 
            resources.ApplyResources(this.lblSalesman, "lblSalesman");
            this.lblSalesman.Editable = false;
            this.lblSalesman.Edited = false;
            this.lblSalesman.Name = "lblSalesman";
            this.lblSalesman.RequiredField = false;
            // 
            // cmbSalesman
            // 
            resources.ApplyResources(this.cmbSalesman, "cmbSalesman");
            this.cmbSalesman.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalesman.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalesman.DropDownHeight = 300;
            this.cmbSalesman.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSalesman.FormattingEnabled = true;
            this.cmbSalesman.Name = "cmbSalesman";
            // 
            // frmVATReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmVATReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmVATReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmVATReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmVATReport_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmVATReport_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmVATReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmVATReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlSortBy.ResumeLayout(false);
            this.pnlSortBy.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.ComboBoxExt cmbPurchaseType;
        private atACCFramework.UserControls.atPanel pnlSortBy;
        private atACCFramework.UserControls.atCheckBox chkServiceSales;
        private atACCFramework.UserControls.atCheckBox chkServicePurchase;
        private atACCFramework.UserControls.atLabel lblSortBy;
        private atACCFramework.UserControls.atCheckBox chkPurchase;
        private atACCFramework.UserControls.atCheckBox chkSales;
        private atACCFramework.UserControls.atLabel lblSalesType;
        private atACCFramework.UserControls.atLabel lblPurchaseType;
        private atACCFramework.UserControls.ComboBoxExt cmbSlabs;
        private atACCFramework.UserControls.atLabel lblSlabs;
        private atACCFramework.UserControls.ComboBoxExt cmbSalesType;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atRadioButton rbtSummarised;
        private atACCFramework.UserControls.atRadioButton rbtDetailed;
        private atACCFramework.UserControls.atRadioButton rbtPaid;
        private atACCFramework.UserControls.atRadioButton rbtCollected;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atCheckBox chkCreditNote;
        private atACCFramework.UserControls.atCheckBox chkDebitNote;
        private atACCFramework.UserControls.atCheckBox chkReceipt;
        private atACCFramework.UserControls.atCheckBox chkPayment;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atLabel atLabel4;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
		private atACCFramework.UserControls.atRadioButton rbtReturn;
        private atACCFramework.UserControls.atCheckBox chkJournalEntry;
        private System.Windows.Forms.ToolTip toolTip1;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atCheckBox chkHotel;
        private atACCFramework.UserControls.atCheckBox chkRestaurent;
        private atACCFramework.UserControls.atCheckBox chkCreditSales;
        private atACCFramework.UserControls.atLabel lblSalesman;
        private atACCFramework.UserControls.ComboBoxExt cmbSalesman;
    }
}