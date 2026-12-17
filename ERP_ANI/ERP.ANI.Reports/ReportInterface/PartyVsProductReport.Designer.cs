namespace atACC.ANI.Reports
{
    partial class PartyVsProductView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PartyVsProductView));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.radSummarised = new atACCFramework.UserControls.atRadioButton();
            this.radDetailed = new atACCFramework.UserControls.atRadioButton();
            this.atGroupBox2 = new atACCFramework.UserControls.atGroupBox();
            this.cmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.radProduct = new atACCFramework.UserControls.atRadioButton();
            this.radProductGroup = new atACCFramework.UserControls.atRadioButton();
            this.radAllProduct = new atACCFramework.UserControls.atRadioButton();
            this.cmbPartyGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.txtPartyName = new atACCFramework.UserControls.TextBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.atGroupBox1 = new atACCFramework.UserControls.atGroupBox();
            this.radPartyGroup = new atACCFramework.UserControls.atRadioButton();
            this.radAllParty = new atACCFramework.UserControls.atRadioButton();
            this.radParty = new atACCFramework.UserControls.atRadioButton();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlInvoiceOrOrder = new atACCFramework.UserControls.atPanel();
            this.lblReportof = new atACCFramework.UserControls.atLabel();
            this.btnSeperator10 = new System.Windows.Forms.Button();
            this.rbtSalesOrder = new atACCFramework.UserControls.atRadioButton();
            this.rbtSalesInvoice = new atACCFramework.UserControls.atRadioButton();
            this.button2 = new System.Windows.Forms.Button();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.radConsolidated = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.atGroupBox2.SuspendLayout();
            this.atGroupBox1.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlInvoiceOrOrder.SuspendLayout();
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
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Editable = false;
            this.lblSearchBy.Edited = false;
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // radSummarised
            // 
            resources.ApplyResources(this.radSummarised, "radSummarised");
            this.radSummarised.Checked = true;
            this.radSummarised.Name = "radSummarised";
            this.radSummarised.TabStop = true;
            this.radSummarised.UseVisualStyleBackColor = true;
            // 
            // radDetailed
            // 
            resources.ApplyResources(this.radDetailed, "radDetailed");
            this.radDetailed.Name = "radDetailed";
            this.radDetailed.UseVisualStyleBackColor = true;
            // 
            // atGroupBox2
            // 
            this.atGroupBox2.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox2.Controls.Add(this.cmbProductGroup);
            this.atGroupBox2.Controls.Add(this.txtProductName);
            this.atGroupBox2.Controls.Add(this.radProduct);
            this.atGroupBox2.Controls.Add(this.radProductGroup);
            this.atGroupBox2.Controls.Add(this.radAllProduct);
            resources.ApplyResources(this.atGroupBox2, "atGroupBox2");
            this.atGroupBox2.Name = "atGroupBox2";
            this.atGroupBox2.TabStop = false;
            // 
            // cmbProductGroup
            // 
            resources.ApplyResources(this.cmbProductGroup, "cmbProductGroup");
            this.cmbProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProductGroup.DropDownHeight = 300;
            this.cmbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProductGroup.FormattingEnabled = true;
            this.cmbProductGroup.Name = "cmbProductGroup";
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
            this.txtProductName.isReverseSign = false;
            this.txtProductName.isTouchable = false;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductName_KeyPress);
            // 
            // radProduct
            // 
            resources.ApplyResources(this.radProduct, "radProduct");
            this.radProduct.Checked = true;
            this.radProduct.Name = "radProduct";
            this.radProduct.TabStop = true;
            this.radProduct.UseVisualStyleBackColor = true;
            this.radProduct.CheckedChanged += new System.EventHandler(this.radProduct_CheckedChanged);
            // 
            // radProductGroup
            // 
            resources.ApplyResources(this.radProductGroup, "radProductGroup");
            this.radProductGroup.Name = "radProductGroup";
            this.radProductGroup.UseVisualStyleBackColor = true;
            this.radProductGroup.CheckedChanged += new System.EventHandler(this.radProductGroup_CheckedChanged);
            // 
            // radAllProduct
            // 
            resources.ApplyResources(this.radAllProduct, "radAllProduct");
            this.radAllProduct.Name = "radAllProduct";
            this.radAllProduct.UseVisualStyleBackColor = true;
            this.radAllProduct.CheckedChanged += new System.EventHandler(this.radAllProduct_CheckedChanged);
            // 
            // cmbPartyGroup
            // 
            resources.ApplyResources(this.cmbPartyGroup, "cmbPartyGroup");
            this.cmbPartyGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPartyGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPartyGroup.DropDownHeight = 300;
            this.cmbPartyGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPartyGroup.FormattingEnabled = true;
            this.cmbPartyGroup.Name = "cmbPartyGroup";
            // 
            // txtPartyName
            // 
            resources.ApplyResources(this.txtPartyName, "txtPartyName");
            this.txtPartyName.BackColor = System.Drawing.SystemColors.Window;
            this.txtPartyName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPartyName.Format = null;
            this.txtPartyName.isAllowNegative = false;
            this.txtPartyName.isAllowSpecialChar = false;
            this.txtPartyName.isNumbersOnly = false;
            this.txtPartyName.isNumeric = false;
            this.txtPartyName.isReverseSign = false;
            this.txtPartyName.isTouchable = false;
            this.txtPartyName.Name = "txtPartyName";
            this.txtPartyName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPartyName.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPartyName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPartyName_KeyPress);
            // 
            // ucrDatePicker
            // 
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 0);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 997);
            // 
            // atGroupBox1
            // 
            this.atGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox1.Controls.Add(this.txtPartyName);
            this.atGroupBox1.Controls.Add(this.cmbPartyGroup);
            this.atGroupBox1.Controls.Add(this.radPartyGroup);
            this.atGroupBox1.Controls.Add(this.radAllParty);
            this.atGroupBox1.Controls.Add(this.radParty);
            resources.ApplyResources(this.atGroupBox1, "atGroupBox1");
            this.atGroupBox1.Name = "atGroupBox1";
            this.atGroupBox1.TabStop = false;
            // 
            // radPartyGroup
            // 
            resources.ApplyResources(this.radPartyGroup, "radPartyGroup");
            this.radPartyGroup.Name = "radPartyGroup";
            this.radPartyGroup.UseVisualStyleBackColor = true;
            this.radPartyGroup.CheckedChanged += new System.EventHandler(this.radPartyGroup_CheckedChanged);
            // 
            // radAllParty
            // 
            resources.ApplyResources(this.radAllParty, "radAllParty");
            this.radAllParty.Name = "radAllParty";
            this.radAllParty.UseVisualStyleBackColor = true;
            this.radAllParty.CheckedChanged += new System.EventHandler(this.radAllParty_CheckedChanged);
            // 
            // radParty
            // 
            resources.ApplyResources(this.radParty, "radParty");
            this.radParty.Checked = true;
            this.radParty.Name = "radParty";
            this.radParty.TabStop = true;
            this.radParty.UseVisualStyleBackColor = true;
            this.radParty.CheckedChanged += new System.EventHandler(this.radParty_CheckedChanged);
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.button1);
            this.pnlMain.Controls.Add(this.atGroupBox2);
            this.pnlMain.Controls.Add(this.atGroupBox1);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Name = "pnlMain";
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlInvoiceOrOrder);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlInvoiceOrOrder
            // 
            this.pnlInvoiceOrOrder.BackColor = System.Drawing.SystemColors.Window;
            this.pnlInvoiceOrOrder.Controls.Add(this.lblReportof);
            this.pnlInvoiceOrOrder.Controls.Add(this.btnSeperator10);
            this.pnlInvoiceOrOrder.Controls.Add(this.rbtSalesOrder);
            this.pnlInvoiceOrOrder.Controls.Add(this.rbtSalesInvoice);
            this.pnlInvoiceOrOrder.Controls.Add(this.button2);
            resources.ApplyResources(this.pnlInvoiceOrOrder, "pnlInvoiceOrOrder");
            this.pnlInvoiceOrOrder.Name = "pnlInvoiceOrOrder";
            // 
            // lblReportof
            // 
            resources.ApplyResources(this.lblReportof, "lblReportof");
            this.lblReportof.Editable = false;
            this.lblReportof.Edited = false;
            this.errProvider.SetIconAlignment(this.lblReportof, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblReportof.IconAlignment"))));
            this.lblReportof.Name = "lblReportof";
            this.lblReportof.RequiredField = false;
            // 
            // btnSeperator10
            // 
            this.btnSeperator10.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator10.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnSeperator10.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator10, "btnSeperator10");
            this.errProvider.SetIconAlignment(this.btnSeperator10, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator10.IconAlignment"))));
            this.btnSeperator10.Name = "btnSeperator10";
            this.btnSeperator10.UseVisualStyleBackColor = false;
            // 
            // rbtSalesOrder
            // 
            resources.ApplyResources(this.rbtSalesOrder, "rbtSalesOrder");
            this.rbtSalesOrder.Name = "rbtSalesOrder";
            this.rbtSalesOrder.UseVisualStyleBackColor = true;
            // 
            // rbtSalesInvoice
            // 
            resources.ApplyResources(this.rbtSalesInvoice, "rbtSalesInvoice");
            this.rbtSalesInvoice.Checked = true;
            this.rbtSalesInvoice.Name = "rbtSalesInvoice";
            this.rbtSalesInvoice.TabStop = true;
            this.rbtSalesInvoice.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.LightGray;
            this.button2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button2, "button2");
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // pnlSearchBylist
            // 
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.radConsolidated);
            this.pnlSearchBylist.Controls.Add(this.radDetailed);
            this.pnlSearchBylist.Controls.Add(this.radSummarised);
            this.pnlSearchBylist.Controls.Add(this.lblSearchBy);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // radConsolidated
            // 
            resources.ApplyResources(this.radConsolidated, "radConsolidated");
            this.radConsolidated.Name = "radConsolidated";
            this.radConsolidated.UseVisualStyleBackColor = true;
            this.radConsolidated.CheckedChanged += new System.EventHandler(this.radConsolidated_CheckedChanged);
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
            // PartyVsProductView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "PartyVsProductView";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.PartyVsProductView_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.PartyVsProductView_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.PartyVsProductView_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.PartyVsProductView_atHyperLinkClick);
            this.Load += new System.EventHandler(this.PartyVsProductView_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.atGroupBox2.ResumeLayout(false);
            this.atGroupBox2.PerformLayout();
            this.atGroupBox1.ResumeLayout(false);
            this.atGroupBox1.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlInvoiceOrOrder.ResumeLayout(false);
            this.pnlInvoiceOrOrder.PerformLayout();
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atRadioButton radDetailed;
        private atACCFramework.UserControls.atRadioButton radSummarised;
        private atACCFramework.UserControls.atGroupBox atGroupBox2;
        private atACCFramework.UserControls.TextBoxExt txtPartyName;
        private atACCFramework.UserControls.atRadioButton radProduct;
        private atACCFramework.UserControls.atRadioButton radProductGroup;
        private atACCFramework.UserControls.atRadioButton radAllProduct;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atGroupBox atGroupBox1;
        private atACCFramework.UserControls.atRadioButton radPartyGroup;
        private atACCFramework.UserControls.atRadioButton radAllParty;
        private atACCFramework.UserControls.atRadioButton radParty;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.ComboBoxExt cmbPartyGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbProductGroup;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atPanel pnlInvoiceOrOrder;
        private atACCFramework.UserControls.atRadioButton rbtSalesOrder;
        private atACCFramework.UserControls.atRadioButton rbtSalesInvoice;
        private System.Windows.Forms.Button button2;
        private atACCFramework.UserControls.atLabel lblReportof;
        private System.Windows.Forms.Button btnSeperator10;
        private atACCFramework.UserControls.atRadioButton radConsolidated;
    }
}