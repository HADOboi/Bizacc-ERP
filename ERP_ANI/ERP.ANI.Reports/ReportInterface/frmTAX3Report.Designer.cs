namespace atACC.ANI.Reports
{
    partial class frmTAX3Report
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTAX3Report));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.cmbPurchaseType = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlSortBy = new atACCFramework.UserControls.atPanel();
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
            this.rbtSummarised = new atACCFramework.UserControls.atRadioButton();
            this.rbtDetailed = new atACCFramework.UserControls.atRadioButton();
            this.rbtPaid = new atACCFramework.UserControls.atRadioButton();
            this.rbtCollected = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.atPanel2 = new atACCFramework.UserControls.atPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlSortBy.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.atPanel2.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.errProvider.SetError(this.pnlBottom, resources.GetString("pnlBottom.Error"));
            this.errProvider.SetIconAlignment(this.pnlBottom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlBottom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlBottom, ((int)(resources.GetObject("pnlBottom.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.lblHeading);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Controls.Add(this.cmbPurchaseType);
            this.pnlMain.Controls.Add(this.pnlSortBy);
            this.pnlMain.Controls.Add(this.lblSalesType);
            this.pnlMain.Controls.Add(this.lblPurchaseType);
            this.pnlMain.Controls.Add(this.cmbSlabs);
            this.pnlMain.Controls.Add(this.lblSlabs);
            this.pnlMain.Controls.Add(this.cmbSalesType);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.ucrDatePicker, resources.GetString("ucrDatePicker.Error"));
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            this.errProvider.SetIconAlignment(this.ucrDatePicker, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ucrDatePicker.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ucrDatePicker, ((int)(resources.GetObject("ucrDatePicker.IconPadding"))));
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            // 
            // cmbPurchaseType
            // 
            resources.ApplyResources(this.cmbPurchaseType, "cmbPurchaseType");
            this.cmbPurchaseType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPurchaseType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPurchaseType.DropDownHeight = 300;
            this.cmbPurchaseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbPurchaseType, resources.GetString("cmbPurchaseType.Error"));
            this.cmbPurchaseType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbPurchaseType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbPurchaseType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbPurchaseType, ((int)(resources.GetObject("cmbPurchaseType.IconPadding"))));
            this.cmbPurchaseType.Name = "cmbPurchaseType";
            // 
            // pnlSortBy
            // 
            resources.ApplyResources(this.pnlSortBy, "pnlSortBy");
            this.pnlSortBy.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSortBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSortBy.Controls.Add(this.chkCreditNote);
            this.pnlSortBy.Controls.Add(this.chkDebitNote);
            this.pnlSortBy.Controls.Add(this.chkReceipt);
            this.pnlSortBy.Controls.Add(this.chkPayment);
            this.pnlSortBy.Controls.Add(this.chkServiceSales);
            this.pnlSortBy.Controls.Add(this.chkServicePurchase);
            this.pnlSortBy.Controls.Add(this.lblSortBy);
            this.pnlSortBy.Controls.Add(this.chkPurchase);
            this.pnlSortBy.Controls.Add(this.chkSales);
            this.errProvider.SetError(this.pnlSortBy, resources.GetString("pnlSortBy.Error"));
            this.errProvider.SetIconAlignment(this.pnlSortBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSortBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSortBy, ((int)(resources.GetObject("pnlSortBy.IconPadding"))));
            this.pnlSortBy.Name = "pnlSortBy";
            // 
            // chkCreditNote
            // 
            resources.ApplyResources(this.chkCreditNote, "chkCreditNote");
            this.errProvider.SetError(this.chkCreditNote, resources.GetString("chkCreditNote.Error"));
            this.errProvider.SetIconAlignment(this.chkCreditNote, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkCreditNote.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkCreditNote, ((int)(resources.GetObject("chkCreditNote.IconPadding"))));
            this.chkCreditNote.Name = "chkCreditNote";
            this.chkCreditNote.UseVisualStyleBackColor = true;
            // 
            // chkDebitNote
            // 
            resources.ApplyResources(this.chkDebitNote, "chkDebitNote");
            this.errProvider.SetError(this.chkDebitNote, resources.GetString("chkDebitNote.Error"));
            this.errProvider.SetIconAlignment(this.chkDebitNote, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkDebitNote.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkDebitNote, ((int)(resources.GetObject("chkDebitNote.IconPadding"))));
            this.chkDebitNote.Name = "chkDebitNote";
            this.chkDebitNote.UseVisualStyleBackColor = true;
            // 
            // chkReceipt
            // 
            resources.ApplyResources(this.chkReceipt, "chkReceipt");
            this.errProvider.SetError(this.chkReceipt, resources.GetString("chkReceipt.Error"));
            this.errProvider.SetIconAlignment(this.chkReceipt, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkReceipt.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkReceipt, ((int)(resources.GetObject("chkReceipt.IconPadding"))));
            this.chkReceipt.Name = "chkReceipt";
            this.chkReceipt.UseVisualStyleBackColor = true;
            // 
            // chkPayment
            // 
            resources.ApplyResources(this.chkPayment, "chkPayment");
            this.errProvider.SetError(this.chkPayment, resources.GetString("chkPayment.Error"));
            this.errProvider.SetIconAlignment(this.chkPayment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkPayment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkPayment, ((int)(resources.GetObject("chkPayment.IconPadding"))));
            this.chkPayment.Name = "chkPayment";
            this.chkPayment.UseVisualStyleBackColor = true;
            // 
            // chkServiceSales
            // 
            resources.ApplyResources(this.chkServiceSales, "chkServiceSales");
            this.errProvider.SetError(this.chkServiceSales, resources.GetString("chkServiceSales.Error"));
            this.errProvider.SetIconAlignment(this.chkServiceSales, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkServiceSales.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkServiceSales, ((int)(resources.GetObject("chkServiceSales.IconPadding"))));
            this.chkServiceSales.Name = "chkServiceSales";
            this.chkServiceSales.UseVisualStyleBackColor = true;
            this.chkServiceSales.CheckedChanged += new System.EventHandler(this.chkServiceSales_CheckedChanged);
            // 
            // chkServicePurchase
            // 
            resources.ApplyResources(this.chkServicePurchase, "chkServicePurchase");
            this.errProvider.SetError(this.chkServicePurchase, resources.GetString("chkServicePurchase.Error"));
            this.errProvider.SetIconAlignment(this.chkServicePurchase, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkServicePurchase.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkServicePurchase, ((int)(resources.GetObject("chkServicePurchase.IconPadding"))));
            this.chkServicePurchase.Name = "chkServicePurchase";
            this.chkServicePurchase.UseVisualStyleBackColor = true;
            this.chkServicePurchase.CheckedChanged += new System.EventHandler(this.chkServicePurchase_CheckedChanged);
            // 
            // lblSortBy
            // 
            resources.ApplyResources(this.lblSortBy, "lblSortBy");
            this.errProvider.SetError(this.lblSortBy, resources.GetString("lblSortBy.Error"));
            this.errProvider.SetIconAlignment(this.lblSortBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSortBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSortBy, ((int)(resources.GetObject("lblSortBy.IconPadding"))));
            this.lblSortBy.Name = "lblSortBy";
            this.lblSortBy.RequiredField = false;
            // 
            // chkPurchase
            // 
            resources.ApplyResources(this.chkPurchase, "chkPurchase");
            this.errProvider.SetError(this.chkPurchase, resources.GetString("chkPurchase.Error"));
            this.errProvider.SetIconAlignment(this.chkPurchase, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkPurchase.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkPurchase, ((int)(resources.GetObject("chkPurchase.IconPadding"))));
            this.chkPurchase.Name = "chkPurchase";
            this.chkPurchase.UseVisualStyleBackColor = true;
            this.chkPurchase.CheckedChanged += new System.EventHandler(this.chkPurchase_CheckedChanged);
            // 
            // chkSales
            // 
            resources.ApplyResources(this.chkSales, "chkSales");
            this.errProvider.SetError(this.chkSales, resources.GetString("chkSales.Error"));
            this.errProvider.SetIconAlignment(this.chkSales, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkSales.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkSales, ((int)(resources.GetObject("chkSales.IconPadding"))));
            this.chkSales.Name = "chkSales";
            this.chkSales.UseVisualStyleBackColor = true;
            this.chkSales.CheckedChanged += new System.EventHandler(this.chkSales_CheckedChanged);
            // 
            // lblSalesType
            // 
            resources.ApplyResources(this.lblSalesType, "lblSalesType");
            this.errProvider.SetError(this.lblSalesType, resources.GetString("lblSalesType.Error"));
            this.errProvider.SetIconAlignment(this.lblSalesType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSalesType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSalesType, ((int)(resources.GetObject("lblSalesType.IconPadding"))));
            this.lblSalesType.Name = "lblSalesType";
            this.lblSalesType.RequiredField = false;
            // 
            // lblPurchaseType
            // 
            resources.ApplyResources(this.lblPurchaseType, "lblPurchaseType");
            this.errProvider.SetError(this.lblPurchaseType, resources.GetString("lblPurchaseType.Error"));
            this.errProvider.SetIconAlignment(this.lblPurchaseType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPurchaseType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblPurchaseType, ((int)(resources.GetObject("lblPurchaseType.IconPadding"))));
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
            this.errProvider.SetError(this.cmbSlabs, resources.GetString("cmbSlabs.Error"));
            this.cmbSlabs.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbSlabs, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbSlabs.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbSlabs, ((int)(resources.GetObject("cmbSlabs.IconPadding"))));
            this.cmbSlabs.Name = "cmbSlabs";
            // 
            // lblSlabs
            // 
            resources.ApplyResources(this.lblSlabs, "lblSlabs");
            this.errProvider.SetError(this.lblSlabs, resources.GetString("lblSlabs.Error"));
            this.errProvider.SetIconAlignment(this.lblSlabs, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSlabs.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSlabs, ((int)(resources.GetObject("lblSlabs.IconPadding"))));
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
            this.errProvider.SetError(this.cmbSalesType, resources.GetString("cmbSalesType.Error"));
            this.cmbSalesType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbSalesType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbSalesType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbSalesType, ((int)(resources.GetObject("cmbSalesType.IconPadding"))));
            this.cmbSalesType.Name = "cmbSalesType";
            // 
            // rbtSummarised
            // 
            resources.ApplyResources(this.rbtSummarised, "rbtSummarised");
            this.rbtSummarised.Checked = true;
            this.errProvider.SetError(this.rbtSummarised, resources.GetString("rbtSummarised.Error"));
            this.errProvider.SetIconAlignment(this.rbtSummarised, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtSummarised.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtSummarised, ((int)(resources.GetObject("rbtSummarised.IconPadding"))));
            this.rbtSummarised.Name = "rbtSummarised";
            this.rbtSummarised.TabStop = true;
            this.rbtSummarised.UseVisualStyleBackColor = true;
            this.rbtSummarised.CheckedChanged += new System.EventHandler(this.rbtSummarised_CheckedChanged);
            // 
            // rbtDetailed
            // 
            resources.ApplyResources(this.rbtDetailed, "rbtDetailed");
            this.errProvider.SetError(this.rbtDetailed, resources.GetString("rbtDetailed.Error"));
            this.errProvider.SetIconAlignment(this.rbtDetailed, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtDetailed.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtDetailed, ((int)(resources.GetObject("rbtDetailed.IconPadding"))));
            this.rbtDetailed.Name = "rbtDetailed";
            this.rbtDetailed.UseVisualStyleBackColor = true;
            this.rbtDetailed.CheckedChanged += new System.EventHandler(this.rbtDetailed_CheckedChanged);
            // 
            // rbtPaid
            // 
            resources.ApplyResources(this.rbtPaid, "rbtPaid");
            this.errProvider.SetError(this.rbtPaid, resources.GetString("rbtPaid.Error"));
            this.errProvider.SetIconAlignment(this.rbtPaid, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtPaid.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtPaid, ((int)(resources.GetObject("rbtPaid.IconPadding"))));
            this.rbtPaid.Name = "rbtPaid";
            this.rbtPaid.UseVisualStyleBackColor = true;
            this.rbtPaid.CheckedChanged += new System.EventHandler(this.rbtPaid_CheckedChanged);
            // 
            // rbtCollected
            // 
            resources.ApplyResources(this.rbtCollected, "rbtCollected");
            this.errProvider.SetError(this.rbtCollected, resources.GetString("rbtCollected.Error"));
            this.errProvider.SetIconAlignment(this.rbtCollected, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtCollected.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtCollected, ((int)(resources.GetObject("rbtCollected.IconPadding"))));
            this.rbtCollected.Name = "rbtCollected";
            this.rbtCollected.UseVisualStyleBackColor = true;
            this.rbtCollected.CheckedChanged += new System.EventHandler(this.rbtCollected_CheckedChanged);
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.errProvider.SetError(this.rbtAll, resources.GetString("rbtAll.Error"));
            this.errProvider.SetIconAlignment(this.rbtAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAll, ((int)(resources.GetObject("rbtAll.IconPadding"))));
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errProvider.SetError(this.lblHeading, resources.GetString("lblHeading.Error"));
            this.errProvider.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHeading, ((int)(resources.GetObject("lblHeading.IconPadding"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.atPanel2);
            this.pnlOptionalBar.Controls.Add(this.atLabel3);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator2);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator1);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // atPanel2
            // 
            resources.ApplyResources(this.atPanel2, "atPanel2");
            this.atPanel2.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel2.Controls.Add(this.rbtSummarised);
            this.atPanel2.Controls.Add(this.rbtDetailed);
            this.atPanel2.Controls.Add(this.button1);
            this.errProvider.SetError(this.atPanel2, resources.GetString("atPanel2.Error"));
            this.errProvider.SetIconAlignment(this.atPanel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel2, ((int)(resources.GetObject("atPanel2.IconPadding"))));
            this.atPanel2.Name = "atPanel2";
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.button1, resources.GetString("button1.Error"));
            this.button1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.button1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("button1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.button1, ((int)(resources.GetObject("button1.IconPadding"))));
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.errProvider.SetError(this.atLabel3, resources.GetString("atLabel3.Error"));
            this.errProvider.SetIconAlignment(this.atLabel3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel3, ((int)(resources.GetObject("atLabel3.IconPadding"))));
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // pnlSearchBylist
            // 
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.rbtPaid);
            this.pnlSearchBylist.Controls.Add(this.atLabel4);
            this.pnlSearchBylist.Controls.Add(this.rbtCollected);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            this.pnlSearchBylist.Controls.Add(this.rbtAll);
            this.errProvider.SetError(this.pnlSearchBylist, resources.GetString("pnlSearchBylist.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBylist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBylist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBylist, ((int)(resources.GetObject("pnlSearchBylist.IconPadding"))));
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.errProvider.SetError(this.atLabel4, resources.GetString("atLabel4.Error"));
            this.errProvider.SetIconAlignment(this.atLabel4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel4, ((int)(resources.GetObject("atLabel4.IconPadding"))));
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // btnSeperator4
            // 
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator4, resources.GetString("btnSeperator4.Error"));
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator4, ((int)(resources.GetObject("btnSeperator4.IconPadding"))));
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator0, resources.GetString("btnSeperator0.Error"));
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator0, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator0.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator0, ((int)(resources.GetObject("btnSeperator0.IconPadding"))));
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // btnSeperator2
            // 
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator2, resources.GetString("btnSeperator2.Error"));
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator2, ((int)(resources.GetObject("btnSeperator2.IconPadding"))));
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // btnSeperator1
            // 
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator1, resources.GetString("btnSeperator1.Error"));
            this.btnSeperator1.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator1, ((int)(resources.GetObject("btnSeperator1.IconPadding"))));
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // frmTAX3Report
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmTAX3Report";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmTAX3Report_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmTAX3Report_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmTAX3Report_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmTAX3Report_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmTAX3Report_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmTAX3Report_Load);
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
            this.atPanel2.ResumeLayout(false);
            this.atPanel2.PerformLayout();
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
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
        private atACCFramework.UserControls.atRadioButton rbtSummarised;
        private atACCFramework.UserControls.atRadioButton rbtDetailed;
        private atACCFramework.UserControls.atRadioButton rbtPaid;
        private atACCFramework.UserControls.atRadioButton rbtCollected;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atCheckBox chkCreditNote;
        private atACCFramework.UserControls.atCheckBox chkDebitNote;
        private atACCFramework.UserControls.atCheckBox chkReceipt;
        private atACCFramework.UserControls.atCheckBox chkPayment;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel atPanel2;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atLabel atLabel4;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
    }
}