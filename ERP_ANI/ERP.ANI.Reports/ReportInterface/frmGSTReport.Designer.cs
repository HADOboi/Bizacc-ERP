namespace atACC.ANI.Reports
{
    partial class frmGSTReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGSTReport));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.rbtSummarised = new atACCFramework.UserControls.atRadioButton();
            this.rbtDetailed = new atACCFramework.UserControls.atRadioButton();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.rbtPaid = new atACCFramework.UserControls.atRadioButton();
            this.rbtCollected = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.chkServicePurchase = new atACCFramework.UserControls.atCheckBox();
            this.chkPurchase = new atACCFramework.UserControls.atCheckBox();
            this.chkSales = new atACCFramework.UserControls.atCheckBox();
            this.lblSalesType = new atACCFramework.UserControls.atLabel();
            this.lblPurchaseType = new atACCFramework.UserControls.atLabel();
            this.lblSlabs = new atACCFramework.UserControls.atLabel();
            this.cmbSalesType = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbPurchaseType = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbSlabs = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSortBy = new atACCFramework.UserControls.atLabel();
            this.chkCreditNote = new atACCFramework.UserControls.atCheckBox();
            this.chkDebitNote = new atACCFramework.UserControls.atCheckBox();
            this.chkReceipt = new atACCFramework.UserControls.atCheckBox();
            this.chkPayment = new atACCFramework.UserControls.atCheckBox();
            this.chkServiceSales = new atACCFramework.UserControls.atCheckBox();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpFilterBy = new atACCFramework.UserControls.atGroupBox();
            this.chkHotel = new atACCFramework.UserControls.atCheckBox();
            this.chkRestaurent = new atACCFramework.UserControls.atCheckBox();
            this.grpCommon = new atACCFramework.UserControls.atGroupBox();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.grpReturn = new atACCFramework.UserControls.atGroupBox();
            this.btnGenerateExcel = new atACCFramework.UserControls.atButton();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.rbtR3B = new atACCFramework.UserControls.atRadioButton();
            this.rbtR1 = new atACCFramework.UserControls.atRadioButton();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.chkIgnoreZero = new atACCFramework.UserControls.atCheckBox();
            this.pnlFormats = new atACCFramework.UserControls.atPanel();
            this.btnSeperator5 = new System.Windows.Forms.Button();
            this.radFormat2 = new atACCFramework.UserControls.atRadioButton();
            this.radFormat1 = new atACCFramework.UserControls.atRadioButton();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.rbtReturn = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpFilterBy.SuspendLayout();
            this.grpCommon.SuspendLayout();
            this.grpReturn.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlFormats.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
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
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errProvider.SetError(this.lblHeading, resources.GetString("lblHeading.Error"));
            this.errProvider.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHeading, ((int)(resources.GetObject("lblHeading.IconPadding"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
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
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.errProvider.SetError(this.atLabel2, resources.GetString("atLabel2.Error"));
            this.errProvider.SetIconAlignment(this.atLabel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel2, ((int)(resources.GetObject("atLabel2.IconPadding"))));
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errProvider.SetError(this.atLabel1, resources.GetString("atLabel1.Error"));
            this.errProvider.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel1, ((int)(resources.GetObject("atLabel1.IconPadding"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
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
            // lblSortBy
            // 
            resources.ApplyResources(this.lblSortBy, "lblSortBy");
            this.errProvider.SetError(this.lblSortBy, resources.GetString("lblSortBy.Error"));
            this.errProvider.SetIconAlignment(this.lblSortBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSortBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSortBy, ((int)(resources.GetObject("lblSortBy.IconPadding"))));
            this.lblSortBy.Name = "lblSortBy";
            this.lblSortBy.RequiredField = false;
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpFilterBy);
            this.pnlMain.Controls.Add(this.grpCommon);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Controls.Add(this.grpReturn);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpFilterBy
            // 
            resources.ApplyResources(this.grpFilterBy, "grpFilterBy");
            this.grpFilterBy.BackColor = System.Drawing.Color.Transparent;
            this.grpFilterBy.Controls.Add(this.chkHotel);
            this.grpFilterBy.Controls.Add(this.chkRestaurent);
            this.grpFilterBy.Controls.Add(this.chkCreditNote);
            this.grpFilterBy.Controls.Add(this.chkDebitNote);
            this.grpFilterBy.Controls.Add(this.chkReceipt);
            this.grpFilterBy.Controls.Add(this.lblSortBy);
            this.grpFilterBy.Controls.Add(this.chkPayment);
            this.grpFilterBy.Controls.Add(this.chkServicePurchase);
            this.grpFilterBy.Controls.Add(this.chkSales);
            this.grpFilterBy.Controls.Add(this.chkServiceSales);
            this.grpFilterBy.Controls.Add(this.chkPurchase);
            this.errProvider.SetError(this.grpFilterBy, resources.GetString("grpFilterBy.Error"));
            this.errProvider.SetIconAlignment(this.grpFilterBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpFilterBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpFilterBy, ((int)(resources.GetObject("grpFilterBy.IconPadding"))));
            this.grpFilterBy.Name = "grpFilterBy";
            this.grpFilterBy.TabStop = false;
            // 
            // chkHotel
            // 
            resources.ApplyResources(this.chkHotel, "chkHotel");
            this.errProvider.SetError(this.chkHotel, resources.GetString("chkHotel.Error"));
            this.errProvider.SetIconAlignment(this.chkHotel, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkHotel.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkHotel, ((int)(resources.GetObject("chkHotel.IconPadding"))));
            this.chkHotel.Name = "chkHotel";
            this.chkHotel.UseVisualStyleBackColor = true;
            // 
            // chkRestaurent
            // 
            resources.ApplyResources(this.chkRestaurent, "chkRestaurent");
            this.errProvider.SetError(this.chkRestaurent, resources.GetString("chkRestaurent.Error"));
            this.errProvider.SetIconAlignment(this.chkRestaurent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkRestaurent.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkRestaurent, ((int)(resources.GetObject("chkRestaurent.IconPadding"))));
            this.chkRestaurent.Name = "chkRestaurent";
            this.chkRestaurent.UseVisualStyleBackColor = true;
            // 
            // grpCommon
            // 
            resources.ApplyResources(this.grpCommon, "grpCommon");
            this.grpCommon.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon.Controls.Add(this.lblPurchaseType);
            this.grpCommon.Controls.Add(this.cmbSlabs);
            this.grpCommon.Controls.Add(this.cmbSalesType);
            this.grpCommon.Controls.Add(this.lblSalesType);
            this.grpCommon.Controls.Add(this.lblSlabs);
            this.grpCommon.Controls.Add(this.cmbPurchaseType);
            this.errProvider.SetError(this.grpCommon, resources.GetString("grpCommon.Error"));
            this.errProvider.SetIconAlignment(this.grpCommon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpCommon.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpCommon, ((int)(resources.GetObject("grpCommon.IconPadding"))));
            this.grpCommon.Name = "grpCommon";
            this.grpCommon.TabStop = false;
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
            // grpReturn
            // 
            resources.ApplyResources(this.grpReturn, "grpReturn");
            this.grpReturn.BackColor = System.Drawing.Color.Transparent;
            this.grpReturn.Controls.Add(this.btnGenerateExcel);
            this.grpReturn.Controls.Add(this.atLabel3);
            this.grpReturn.Controls.Add(this.rbtR3B);
            this.grpReturn.Controls.Add(this.rbtR1);
            this.errProvider.SetError(this.grpReturn, resources.GetString("grpReturn.Error"));
            this.errProvider.SetIconAlignment(this.grpReturn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpReturn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpReturn, ((int)(resources.GetObject("grpReturn.IconPadding"))));
            this.grpReturn.Name = "grpReturn";
            this.grpReturn.TabStop = false;
            // 
            // btnGenerateExcel
            // 
            resources.ApplyResources(this.btnGenerateExcel, "btnGenerateExcel");
            this.btnGenerateExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnGenerateExcel, resources.GetString("btnGenerateExcel.Error"));
            this.btnGenerateExcel.FlatAppearance.BorderSize = 0;
            this.btnGenerateExcel.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnGenerateExcel, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnGenerateExcel.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnGenerateExcel, ((int)(resources.GetObject("btnGenerateExcel.IconPadding"))));
            this.btnGenerateExcel.Name = "btnGenerateExcel";
            this.btnGenerateExcel.TabStop = false;
            this.btnGenerateExcel.UseVisualStyleBackColor = false;
            this.btnGenerateExcel.Click += new System.EventHandler(this.btnGenerateExcel_Click);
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
            // rbtR3B
            // 
            resources.ApplyResources(this.rbtR3B, "rbtR3B");
            this.errProvider.SetError(this.rbtR3B, resources.GetString("rbtR3B.Error"));
            this.errProvider.SetIconAlignment(this.rbtR3B, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtR3B.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtR3B, ((int)(resources.GetObject("rbtR3B.IconPadding"))));
            this.rbtR3B.Name = "rbtR3B";
            this.rbtR3B.UseVisualStyleBackColor = true;
            // 
            // rbtR1
            // 
            resources.ApplyResources(this.rbtR1, "rbtR1");
            this.rbtR1.Checked = true;
            this.errProvider.SetError(this.rbtR1, resources.GetString("rbtR1.Error"));
            this.errProvider.SetIconAlignment(this.rbtR1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtR1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtR1, ((int)(resources.GetObject("rbtR1.IconPadding"))));
            this.rbtR1.Name = "rbtR1";
            this.rbtR1.TabStop = true;
            this.rbtR1.UseVisualStyleBackColor = true;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.chkIgnoreZero);
            this.pnlOptionalBar.Controls.Add(this.pnlFormats);
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.atLabel1);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator2);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator1);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // chkIgnoreZero
            // 
            resources.ApplyResources(this.chkIgnoreZero, "chkIgnoreZero");
            this.errProvider.SetError(this.chkIgnoreZero, resources.GetString("chkIgnoreZero.Error"));
            this.errProvider.SetIconAlignment(this.chkIgnoreZero, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkIgnoreZero.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkIgnoreZero, ((int)(resources.GetObject("chkIgnoreZero.IconPadding"))));
            this.chkIgnoreZero.Name = "chkIgnoreZero";
            this.chkIgnoreZero.UseVisualStyleBackColor = true;
            // 
            // pnlFormats
            // 
            resources.ApplyResources(this.pnlFormats, "pnlFormats");
            this.pnlFormats.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormats.Controls.Add(this.btnSeperator5);
            this.pnlFormats.Controls.Add(this.radFormat2);
            this.pnlFormats.Controls.Add(this.radFormat1);
            this.errProvider.SetError(this.pnlFormats, resources.GetString("pnlFormats.Error"));
            this.errProvider.SetIconAlignment(this.pnlFormats, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlFormats.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlFormats, ((int)(resources.GetObject("pnlFormats.IconPadding"))));
            this.pnlFormats.Name = "pnlFormats";
            // 
            // btnSeperator5
            // 
            resources.ApplyResources(this.btnSeperator5, "btnSeperator5");
            this.btnSeperator5.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator5, resources.GetString("btnSeperator5.Error"));
            this.btnSeperator5.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator5.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator5, ((int)(resources.GetObject("btnSeperator5.IconPadding"))));
            this.btnSeperator5.Name = "btnSeperator5";
            this.btnSeperator5.UseVisualStyleBackColor = false;
            // 
            // radFormat2
            // 
            resources.ApplyResources(this.radFormat2, "radFormat2");
            this.errProvider.SetError(this.radFormat2, resources.GetString("radFormat2.Error"));
            this.errProvider.SetIconAlignment(this.radFormat2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radFormat2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radFormat2, ((int)(resources.GetObject("radFormat2.IconPadding"))));
            this.radFormat2.Name = "radFormat2";
            this.radFormat2.UseVisualStyleBackColor = true;
            // 
            // radFormat1
            // 
            resources.ApplyResources(this.radFormat1, "radFormat1");
            this.radFormat1.Checked = true;
            this.errProvider.SetError(this.radFormat1, resources.GetString("radFormat1.Error"));
            this.errProvider.SetIconAlignment(this.radFormat1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radFormat1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radFormat1, ((int)(resources.GetObject("radFormat1.IconPadding"))));
            this.radFormat1.Name = "radFormat1";
            this.radFormat1.TabStop = true;
            this.radFormat1.UseVisualStyleBackColor = true;
            // 
            // pnlFormatslist
            // 
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.rbtReturn);
            this.pnlFormatslist.Controls.Add(this.rbtSummarised);
            this.pnlFormatslist.Controls.Add(this.btnSeperator3);
            this.pnlFormatslist.Controls.Add(this.rbtDetailed);
            this.errProvider.SetError(this.pnlFormatslist, resources.GetString("pnlFormatslist.Error"));
            this.errProvider.SetIconAlignment(this.pnlFormatslist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlFormatslist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlFormatslist, ((int)(resources.GetObject("pnlFormatslist.IconPadding"))));
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // rbtReturn
            // 
            resources.ApplyResources(this.rbtReturn, "rbtReturn");
            this.errProvider.SetError(this.rbtReturn, resources.GetString("rbtReturn.Error"));
            this.errProvider.SetIconAlignment(this.rbtReturn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtReturn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtReturn, ((int)(resources.GetObject("rbtReturn.IconPadding"))));
            this.rbtReturn.Name = "rbtReturn";
            this.rbtReturn.UseVisualStyleBackColor = true;
            this.rbtReturn.CheckedChanged += new System.EventHandler(this.rbtReturn_CheckedChanged);
            // 
            // btnSeperator3
            // 
            resources.ApplyResources(this.btnSeperator3, "btnSeperator3");
            this.btnSeperator3.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator3, resources.GetString("btnSeperator3.Error"));
            this.btnSeperator3.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator3, ((int)(resources.GetObject("btnSeperator3.IconPadding"))));
            this.btnSeperator3.Name = "btnSeperator3";
            this.btnSeperator3.UseVisualStyleBackColor = false;
            // 
            // pnlSearchBylist
            // 
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.button1);
            this.pnlSearchBylist.Controls.Add(this.rbtPaid);
            this.pnlSearchBylist.Controls.Add(this.atLabel2);
            this.pnlSearchBylist.Controls.Add(this.rbtCollected);
            this.pnlSearchBylist.Controls.Add(this.rbtAll);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            this.errProvider.SetError(this.pnlSearchBylist, resources.GetString("pnlSearchBylist.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBylist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBylist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBylist, ((int)(resources.GetObject("pnlSearchBylist.IconPadding"))));
            this.pnlSearchBylist.Name = "pnlSearchBylist";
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
            // frmGSTReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmGSTReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmGSTReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmGSTReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmGSTReport_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmGSTReport_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmGSTReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmGSTReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpFilterBy.ResumeLayout(false);
            this.grpFilterBy.PerformLayout();
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.grpReturn.ResumeLayout(false);
            this.grpReturn.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlFormats.ResumeLayout(false);
            this.pnlFormats.PerformLayout();
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atRadioButton rbtSummarised;
        private atACCFramework.UserControls.atRadioButton rbtDetailed;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton rbtPaid;
        private atACCFramework.UserControls.atRadioButton rbtCollected;
        private atACCFramework.UserControls.atCheckBox chkServicePurchase;
        private atACCFramework.UserControls.atCheckBox chkPurchase;
        private atACCFramework.UserControls.atCheckBox chkSales;
        private atACCFramework.UserControls.atLabel lblSalesType;
        private atACCFramework.UserControls.atLabel lblPurchaseType;
        private atACCFramework.UserControls.atLabel lblSlabs;
        private atACCFramework.UserControls.ComboBoxExt cmbSalesType;
        private atACCFramework.UserControls.ComboBoxExt cmbPurchaseType;
        private atACCFramework.UserControls.ComboBoxExt cmbSlabs;
        private atACCFramework.UserControls.atLabel lblSortBy;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atCheckBox chkServiceSales;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atCheckBox chkCreditNote;
        private atACCFramework.UserControls.atCheckBox chkDebitNote;
        private atACCFramework.UserControls.atCheckBox chkReceipt;
        private atACCFramework.UserControls.atCheckBox chkPayment;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private System.Windows.Forms.Button btnSeperator3;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
		private atACCFramework.UserControls.atRadioButton rbtR3B;
		private atACCFramework.UserControls.atRadioButton rbtR1;
        private atACCFramework.UserControls.atRadioButton rbtReturn;
		private atACCFramework.UserControls.atLabel atLabel3;
		private atACCFramework.UserControls.atButton btnGenerateExcel;
        private atACCFramework.UserControls.atPanel pnlFormats;
        private atACCFramework.UserControls.atRadioButton radFormat2;
        private atACCFramework.UserControls.atRadioButton radFormat1;
        private System.Windows.Forms.Button btnSeperator5;
        private atACCFramework.UserControls.atGroupBox grpFilterBy;
        private atACCFramework.UserControls.atGroupBox grpCommon;
        private atACCFramework.UserControls.atGroupBox grpReturn;
        private atACCFramework.UserControls.atCheckBox chkHotel;
        private atACCFramework.UserControls.atCheckBox chkRestaurent;
        private atACCFramework.UserControls.atCheckBox chkIgnoreZero;
        private System.Windows.Forms.Button button1;
    }
}