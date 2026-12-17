namespace atACC.ANI.Reports
{
    partial class frmTAX1Report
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTAX1Report));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.cmbPurchaseType = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlSortBy = new atACCFramework.UserControls.atPanel();
            this.chkCreditNote = new atACCFramework.UserControls.atCheckBox();
            this.chkdebitnote = new atACCFramework.UserControls.atCheckBox();
            this.chkpayment = new atACCFramework.UserControls.atCheckBox();
            this.chkreceipt = new atACCFramework.UserControls.atCheckBox();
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
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.rbtPaid = new atACCFramework.UserControls.atRadioButton();
            this.rbtCollected = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.button1 = new System.Windows.Forms.Button();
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
            this.pnlMain.Name = "pnlMain";
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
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
            this.cmbPurchaseType.FormattingEnabled = true;
            this.cmbPurchaseType.Name = "cmbPurchaseType";
            // 
            // pnlSortBy
            // 
            resources.ApplyResources(this.pnlSortBy, "pnlSortBy");
            this.pnlSortBy.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSortBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSortBy.Controls.Add(this.chkCreditNote);
            this.pnlSortBy.Controls.Add(this.chkdebitnote);
            this.pnlSortBy.Controls.Add(this.chkpayment);
            this.pnlSortBy.Controls.Add(this.chkreceipt);
            this.pnlSortBy.Controls.Add(this.chkServiceSales);
            this.pnlSortBy.Controls.Add(this.chkServicePurchase);
            this.pnlSortBy.Controls.Add(this.lblSortBy);
            this.pnlSortBy.Controls.Add(this.chkPurchase);
            this.pnlSortBy.Controls.Add(this.chkSales);
            this.pnlSortBy.Name = "pnlSortBy";
            // 
            // chkCreditNote
            // 
            resources.ApplyResources(this.chkCreditNote, "chkCreditNote");
            this.chkCreditNote.Name = "chkCreditNote";
            this.chkCreditNote.UseVisualStyleBackColor = true;
            // 
            // chkdebitnote
            // 
            resources.ApplyResources(this.chkdebitnote, "chkdebitnote");
            this.chkdebitnote.Name = "chkdebitnote";
            this.chkdebitnote.UseVisualStyleBackColor = true;
            // 
            // chkpayment
            // 
            resources.ApplyResources(this.chkpayment, "chkpayment");
            this.chkpayment.Name = "chkpayment";
            this.chkpayment.UseVisualStyleBackColor = true;
            // 
            // chkreceipt
            // 
            resources.ApplyResources(this.chkreceipt, "chkreceipt");
            this.chkreceipt.Name = "chkreceipt";
            this.chkreceipt.UseVisualStyleBackColor = true;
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
            this.lblSalesType.Name = "lblSalesType";
            this.lblSalesType.RequiredField = false;
            // 
            // lblPurchaseType
            // 
            resources.ApplyResources(this.lblPurchaseType, "lblPurchaseType");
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
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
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
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.atLabel1);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator2);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator1);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlFormatslist
            // 
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.rbtSummarised);
            this.pnlFormatslist.Controls.Add(this.rbtDetailed);
            this.pnlFormatslist.Controls.Add(this.button1);
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // pnlSearchBylist
            // 
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.rbtPaid);
            this.pnlSearchBylist.Controls.Add(this.atLabel4);
            this.pnlSearchBylist.Controls.Add(this.rbtCollected);
            this.pnlSearchBylist.Controls.Add(this.rbtAll);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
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
            // frmTAX1Report
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmTAX1Report";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmTAX1Report_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmTAX1Report_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmTAX1Report_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmTAX1Report_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmTAX1Report_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmTAX1Report_Load);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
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
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atRadioButton rbtSummarised;
        private atACCFramework.UserControls.atRadioButton rbtDetailed;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atRadioButton rbtPaid;
        private atACCFramework.UserControls.atRadioButton rbtCollected;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atCheckBox chkCreditNote;
        private atACCFramework.UserControls.atCheckBox chkdebitnote;
        private atACCFramework.UserControls.atCheckBox chkpayment;
        private atACCFramework.UserControls.atCheckBox chkreceipt;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atLabel atLabel4;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
    }
}