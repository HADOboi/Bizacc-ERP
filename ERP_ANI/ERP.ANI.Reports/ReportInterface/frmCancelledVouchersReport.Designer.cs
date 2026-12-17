namespace atACC.ANI.Reports
{
    partial class frmCancelledVouchersReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCancelledVouchersReport));
            this.pnlCommon = new atACCFramework.UserControls.atPanel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.grpBrannchAndLoginUser = new atACCFramework.UserControls.atGroupBox();
            this.lblLoginUser = new atACCFramework.UserControls.atLabel();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbLoginUser = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.cgrpSales = new atACCFramework.UserControls.atGroupCheckBox();
            this.chkCounterSales = new atACCFramework.UserControls.atCheckBox();
            this.chkFloorSales = new atACCFramework.UserControls.atCheckBox();
            this.chkSalesInvoice = new atACCFramework.UserControls.atCheckBox();
            this.chkPOS = new atACCFramework.UserControls.atCheckBox();
            this.chkSalesReturn = new atACCFramework.UserControls.atCheckBox();
            this.chkDeliveryNote = new atACCFramework.UserControls.atCheckBox();
            this.chkSalesEstimation = new atACCFramework.UserControls.atCheckBox();
            this.chkSalesOrder = new atACCFramework.UserControls.atCheckBox();
            this.cgrpPurchase = new atACCFramework.UserControls.atGroupCheckBox();
            this.chkPurchaseOrder = new atACCFramework.UserControls.atCheckBox();
            this.chkPurchaseInvoice = new atACCFramework.UserControls.atCheckBox();
            this.chkPurchaseReturn = new atACCFramework.UserControls.atCheckBox();
            this.chkPurchaseEstimation = new atACCFramework.UserControls.atCheckBox();
            this.chkMaterialReceipt = new atACCFramework.UserControls.atCheckBox();
            this.cgrpService = new atACCFramework.UserControls.atGroupCheckBox();
            this.chkServicePurchaseOrder = new atACCFramework.UserControls.atCheckBox();
            this.chkServicePurchase = new atACCFramework.UserControls.atCheckBox();
            this.chkServiceSales = new atACCFramework.UserControls.atCheckBox();
            this.chkServiceSalesOrder = new atACCFramework.UserControls.atCheckBox();
            this.cgrpInventory = new atACCFramework.UserControls.atGroupCheckBox();
            this.chkDamage = new atACCFramework.UserControls.atCheckBox();
            this.chkShortage = new atACCFramework.UserControls.atCheckBox();
            this.chkOpeningStock = new atACCFramework.UserControls.atCheckBox();
            this.chkExcess = new atACCFramework.UserControls.atCheckBox();
            this.cgrpJournalEntry = new atACCFramework.UserControls.atGroupCheckBox();
            this.chkCreditNote = new atACCFramework.UserControls.atCheckBox();
            this.chkJournalEntry = new atACCFramework.UserControls.atCheckBox();
            this.chkDebitNote = new atACCFramework.UserControls.atCheckBox();
            this.chkOpeningBalance = new atACCFramework.UserControls.atCheckBox();
            this.cgrpVouchers = new atACCFramework.UserControls.atGroupCheckBox();
            this.chkBankPayment = new atACCFramework.UserControls.atCheckBox();
            this.chkCashReceipt = new atACCFramework.UserControls.atCheckBox();
            this.chkCashPayment = new atACCFramework.UserControls.atCheckBox();
            this.chkBankReceipt = new atACCFramework.UserControls.atCheckBox();
            this.radAll = new atACCFramework.UserControls.atRadioButton();
            this.radTransactionwise = new atACCFramework.UserControls.atRadioButton();
            this.lblHead = new atACCFramework.UserControls.atLabel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.pnlActionTypes = new atACCFramework.UserControls.atPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlCommon.SuspendLayout();
            this.grpBrannchAndLoginUser.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.cgrpSales.SuspendLayout();
            this.cgrpPurchase.SuspendLayout();
            this.cgrpService.SuspendLayout();
            this.cgrpInventory.SuspendLayout();
            this.cgrpJournalEntry.SuspendLayout();
            this.cgrpVouchers.SuspendLayout();
            this.atPanel1.SuspendLayout();
            this.pnlActionTypes.SuspendLayout();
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
            this.pnlHeader2.Controls.Add(this.lblHead);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // pnlCommon
            // 
            resources.ApplyResources(this.pnlCommon, "pnlCommon");
            this.pnlCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCommon.Controls.Add(this.ucrDatePicker);
            this.pnlCommon.Controls.Add(this.grpBrannchAndLoginUser);
            this.errProvider.SetError(this.pnlCommon, resources.GetString("pnlCommon.Error"));
            this.errProvider.SetIconAlignment(this.pnlCommon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlCommon.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlCommon, ((int)(resources.GetObject("pnlCommon.IconPadding"))));
            this.pnlCommon.Name = "pnlCommon";
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.ucrDatePicker, resources.GetString("ucrDatePicker.Error"));
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 2, 26, 16, 40, 12, 236);
            this.errProvider.SetIconAlignment(this.ucrDatePicker, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ucrDatePicker.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ucrDatePicker, ((int)(resources.GetObject("ucrDatePicker.IconPadding"))));
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 2, 26, 16, 40, 12, 252);
            // 
            // grpBrannchAndLoginUser
            // 
            resources.ApplyResources(this.grpBrannchAndLoginUser, "grpBrannchAndLoginUser");
            this.grpBrannchAndLoginUser.BackColor = System.Drawing.Color.Transparent;
            this.grpBrannchAndLoginUser.Controls.Add(this.lblLoginUser);
            this.grpBrannchAndLoginUser.Controls.Add(this.lblBranch);
            this.grpBrannchAndLoginUser.Controls.Add(this.cmbLoginUser);
            this.grpBrannchAndLoginUser.Controls.Add(this.cmbBranch);
            this.errProvider.SetError(this.grpBrannchAndLoginUser, resources.GetString("grpBrannchAndLoginUser.Error"));
            this.errProvider.SetIconAlignment(this.grpBrannchAndLoginUser, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpBrannchAndLoginUser.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpBrannchAndLoginUser, ((int)(resources.GetObject("grpBrannchAndLoginUser.IconPadding"))));
            this.grpBrannchAndLoginUser.Name = "grpBrannchAndLoginUser";
            this.grpBrannchAndLoginUser.TabStop = false;
            // 
            // lblLoginUser
            // 
            resources.ApplyResources(this.lblLoginUser, "lblLoginUser");
            this.errProvider.SetError(this.lblLoginUser, resources.GetString("lblLoginUser.Error"));
            this.errProvider.SetIconAlignment(this.lblLoginUser, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLoginUser.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblLoginUser, ((int)(resources.GetObject("lblLoginUser.IconPadding"))));
            this.lblLoginUser.Name = "lblLoginUser";
            this.lblLoginUser.RequiredField = false;
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.errProvider.SetError(this.lblBranch, resources.GetString("lblBranch.Error"));
            this.errProvider.SetIconAlignment(this.lblBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBranch, ((int)(resources.GetObject("lblBranch.IconPadding"))));
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
            // 
            // cmbLoginUser
            // 
            resources.ApplyResources(this.cmbLoginUser, "cmbLoginUser");
            this.cmbLoginUser.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLoginUser.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLoginUser.DropDownHeight = 300;
            this.cmbLoginUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbLoginUser, resources.GetString("cmbLoginUser.Error"));
            this.cmbLoginUser.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbLoginUser, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbLoginUser.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbLoginUser, ((int)(resources.GetObject("cmbLoginUser.IconPadding"))));
            this.cmbLoginUser.Name = "cmbLoginUser";
            // 
            // cmbBranch
            // 
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBranch, resources.GetString("cmbBranch.Error"));
            this.cmbBranch.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBranch, ((int)(resources.GetObject("cmbBranch.IconPadding"))));
            this.cmbBranch.Name = "cmbBranch";
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.cgrpSales);
            this.pnlMain.Controls.Add(this.cgrpPurchase);
            this.pnlMain.Controls.Add(this.cgrpService);
            this.pnlMain.Controls.Add(this.cgrpInventory);
            this.pnlMain.Controls.Add(this.cgrpJournalEntry);
            this.pnlMain.Controls.Add(this.cgrpVouchers);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // cgrpSales
            // 
            resources.ApplyResources(this.cgrpSales, "cgrpSales");
            this.cgrpSales.BackColor = System.Drawing.Color.Transparent;
            this.cgrpSales.CheckBoxText = "Sales";
            this.cgrpSales.Checked = true;
            this.cgrpSales.Controls.Add(this.chkCounterSales);
            this.cgrpSales.Controls.Add(this.chkFloorSales);
            this.cgrpSales.Controls.Add(this.chkSalesInvoice);
            this.cgrpSales.Controls.Add(this.chkPOS);
            this.cgrpSales.Controls.Add(this.chkSalesReturn);
            this.cgrpSales.Controls.Add(this.chkDeliveryNote);
            this.cgrpSales.Controls.Add(this.chkSalesEstimation);
            this.cgrpSales.Controls.Add(this.chkSalesOrder);
            this.cgrpSales.EnableCheckBox = true;
            this.errProvider.SetError(this.cgrpSales, resources.GetString("cgrpSales.Error"));
            this.errProvider.SetIconAlignment(this.cgrpSales, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cgrpSales.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cgrpSales, ((int)(resources.GetObject("cgrpSales.IconPadding"))));
            this.cgrpSales.Name = "cgrpSales";
            this.cgrpSales.ShowCheckBox = true;
            this.cgrpSales.TabStop = false;
            this.cgrpSales.CheckedChanged += new atACCFramework.UserControls.atGroupCheckBox.OnCheckedChangedEventHandler(this.cgrpSales_CheckedChanged);
            // 
            // chkCounterSales
            // 
            resources.ApplyResources(this.chkCounterSales, "chkCounterSales");
            this.errProvider.SetError(this.chkCounterSales, resources.GetString("chkCounterSales.Error"));
            this.errProvider.SetIconAlignment(this.chkCounterSales, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkCounterSales.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkCounterSales, ((int)(resources.GetObject("chkCounterSales.IconPadding"))));
            this.chkCounterSales.Name = "chkCounterSales";
            this.chkCounterSales.UseVisualStyleBackColor = true;
            // 
            // chkFloorSales
            // 
            resources.ApplyResources(this.chkFloorSales, "chkFloorSales");
            this.errProvider.SetError(this.chkFloorSales, resources.GetString("chkFloorSales.Error"));
            this.errProvider.SetIconAlignment(this.chkFloorSales, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkFloorSales.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkFloorSales, ((int)(resources.GetObject("chkFloorSales.IconPadding"))));
            this.chkFloorSales.Name = "chkFloorSales";
            this.chkFloorSales.UseVisualStyleBackColor = true;
            // 
            // chkSalesInvoice
            // 
            resources.ApplyResources(this.chkSalesInvoice, "chkSalesInvoice");
            this.errProvider.SetError(this.chkSalesInvoice, resources.GetString("chkSalesInvoice.Error"));
            this.errProvider.SetIconAlignment(this.chkSalesInvoice, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkSalesInvoice.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkSalesInvoice, ((int)(resources.GetObject("chkSalesInvoice.IconPadding"))));
            this.chkSalesInvoice.Name = "chkSalesInvoice";
            this.chkSalesInvoice.UseVisualStyleBackColor = true;
            // 
            // chkPOS
            // 
            resources.ApplyResources(this.chkPOS, "chkPOS");
            this.errProvider.SetError(this.chkPOS, resources.GetString("chkPOS.Error"));
            this.errProvider.SetIconAlignment(this.chkPOS, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkPOS.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkPOS, ((int)(resources.GetObject("chkPOS.IconPadding"))));
            this.chkPOS.Name = "chkPOS";
            this.chkPOS.UseVisualStyleBackColor = true;
            // 
            // chkSalesReturn
            // 
            resources.ApplyResources(this.chkSalesReturn, "chkSalesReturn");
            this.errProvider.SetError(this.chkSalesReturn, resources.GetString("chkSalesReturn.Error"));
            this.errProvider.SetIconAlignment(this.chkSalesReturn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkSalesReturn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkSalesReturn, ((int)(resources.GetObject("chkSalesReturn.IconPadding"))));
            this.chkSalesReturn.Name = "chkSalesReturn";
            this.chkSalesReturn.UseVisualStyleBackColor = true;
            // 
            // chkDeliveryNote
            // 
            resources.ApplyResources(this.chkDeliveryNote, "chkDeliveryNote");
            this.errProvider.SetError(this.chkDeliveryNote, resources.GetString("chkDeliveryNote.Error"));
            this.errProvider.SetIconAlignment(this.chkDeliveryNote, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkDeliveryNote.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkDeliveryNote, ((int)(resources.GetObject("chkDeliveryNote.IconPadding"))));
            this.chkDeliveryNote.Name = "chkDeliveryNote";
            this.chkDeliveryNote.UseVisualStyleBackColor = true;
            // 
            // chkSalesEstimation
            // 
            resources.ApplyResources(this.chkSalesEstimation, "chkSalesEstimation");
            this.errProvider.SetError(this.chkSalesEstimation, resources.GetString("chkSalesEstimation.Error"));
            this.errProvider.SetIconAlignment(this.chkSalesEstimation, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkSalesEstimation.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkSalesEstimation, ((int)(resources.GetObject("chkSalesEstimation.IconPadding"))));
            this.chkSalesEstimation.Name = "chkSalesEstimation";
            this.chkSalesEstimation.UseVisualStyleBackColor = true;
            // 
            // chkSalesOrder
            // 
            resources.ApplyResources(this.chkSalesOrder, "chkSalesOrder");
            this.errProvider.SetError(this.chkSalesOrder, resources.GetString("chkSalesOrder.Error"));
            this.errProvider.SetIconAlignment(this.chkSalesOrder, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkSalesOrder.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkSalesOrder, ((int)(resources.GetObject("chkSalesOrder.IconPadding"))));
            this.chkSalesOrder.Name = "chkSalesOrder";
            this.chkSalesOrder.UseVisualStyleBackColor = true;
            // 
            // cgrpPurchase
            // 
            resources.ApplyResources(this.cgrpPurchase, "cgrpPurchase");
            this.cgrpPurchase.BackColor = System.Drawing.Color.Transparent;
            this.cgrpPurchase.CheckBoxText = "Purchase";
            this.cgrpPurchase.Checked = true;
            this.cgrpPurchase.Controls.Add(this.chkPurchaseOrder);
            this.cgrpPurchase.Controls.Add(this.chkPurchaseInvoice);
            this.cgrpPurchase.Controls.Add(this.chkPurchaseReturn);
            this.cgrpPurchase.Controls.Add(this.chkPurchaseEstimation);
            this.cgrpPurchase.Controls.Add(this.chkMaterialReceipt);
            this.cgrpPurchase.EnableCheckBox = true;
            this.errProvider.SetError(this.cgrpPurchase, resources.GetString("cgrpPurchase.Error"));
            this.errProvider.SetIconAlignment(this.cgrpPurchase, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cgrpPurchase.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cgrpPurchase, ((int)(resources.GetObject("cgrpPurchase.IconPadding"))));
            this.cgrpPurchase.Name = "cgrpPurchase";
            this.cgrpPurchase.ShowCheckBox = true;
            this.cgrpPurchase.TabStop = false;
            this.cgrpPurchase.CheckedChanged += new atACCFramework.UserControls.atGroupCheckBox.OnCheckedChangedEventHandler(this.cgrpPurchase_CheckedChanged);
            // 
            // chkPurchaseOrder
            // 
            resources.ApplyResources(this.chkPurchaseOrder, "chkPurchaseOrder");
            this.errProvider.SetError(this.chkPurchaseOrder, resources.GetString("chkPurchaseOrder.Error"));
            this.errProvider.SetIconAlignment(this.chkPurchaseOrder, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkPurchaseOrder.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkPurchaseOrder, ((int)(resources.GetObject("chkPurchaseOrder.IconPadding"))));
            this.chkPurchaseOrder.Name = "chkPurchaseOrder";
            this.chkPurchaseOrder.UseVisualStyleBackColor = true;
            // 
            // chkPurchaseInvoice
            // 
            resources.ApplyResources(this.chkPurchaseInvoice, "chkPurchaseInvoice");
            this.errProvider.SetError(this.chkPurchaseInvoice, resources.GetString("chkPurchaseInvoice.Error"));
            this.errProvider.SetIconAlignment(this.chkPurchaseInvoice, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkPurchaseInvoice.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkPurchaseInvoice, ((int)(resources.GetObject("chkPurchaseInvoice.IconPadding"))));
            this.chkPurchaseInvoice.Name = "chkPurchaseInvoice";
            this.chkPurchaseInvoice.UseVisualStyleBackColor = true;
            // 
            // chkPurchaseReturn
            // 
            resources.ApplyResources(this.chkPurchaseReturn, "chkPurchaseReturn");
            this.errProvider.SetError(this.chkPurchaseReturn, resources.GetString("chkPurchaseReturn.Error"));
            this.errProvider.SetIconAlignment(this.chkPurchaseReturn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkPurchaseReturn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkPurchaseReturn, ((int)(resources.GetObject("chkPurchaseReturn.IconPadding"))));
            this.chkPurchaseReturn.Name = "chkPurchaseReturn";
            this.chkPurchaseReturn.UseVisualStyleBackColor = true;
            // 
            // chkPurchaseEstimation
            // 
            resources.ApplyResources(this.chkPurchaseEstimation, "chkPurchaseEstimation");
            this.errProvider.SetError(this.chkPurchaseEstimation, resources.GetString("chkPurchaseEstimation.Error"));
            this.errProvider.SetIconAlignment(this.chkPurchaseEstimation, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkPurchaseEstimation.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkPurchaseEstimation, ((int)(resources.GetObject("chkPurchaseEstimation.IconPadding"))));
            this.chkPurchaseEstimation.Name = "chkPurchaseEstimation";
            this.chkPurchaseEstimation.UseVisualStyleBackColor = true;
            // 
            // chkMaterialReceipt
            // 
            resources.ApplyResources(this.chkMaterialReceipt, "chkMaterialReceipt");
            this.errProvider.SetError(this.chkMaterialReceipt, resources.GetString("chkMaterialReceipt.Error"));
            this.errProvider.SetIconAlignment(this.chkMaterialReceipt, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkMaterialReceipt.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkMaterialReceipt, ((int)(resources.GetObject("chkMaterialReceipt.IconPadding"))));
            this.chkMaterialReceipt.Name = "chkMaterialReceipt";
            this.chkMaterialReceipt.UseVisualStyleBackColor = true;
            // 
            // cgrpService
            // 
            resources.ApplyResources(this.cgrpService, "cgrpService");
            this.cgrpService.BackColor = System.Drawing.Color.Transparent;
            this.cgrpService.CheckBoxText = "Service";
            this.cgrpService.Checked = true;
            this.cgrpService.Controls.Add(this.chkServicePurchaseOrder);
            this.cgrpService.Controls.Add(this.chkServicePurchase);
            this.cgrpService.Controls.Add(this.chkServiceSales);
            this.cgrpService.Controls.Add(this.chkServiceSalesOrder);
            this.cgrpService.EnableCheckBox = true;
            this.errProvider.SetError(this.cgrpService, resources.GetString("cgrpService.Error"));
            this.errProvider.SetIconAlignment(this.cgrpService, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cgrpService.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cgrpService, ((int)(resources.GetObject("cgrpService.IconPadding"))));
            this.cgrpService.Name = "cgrpService";
            this.cgrpService.ShowCheckBox = true;
            this.cgrpService.TabStop = false;
            this.cgrpService.CheckedChanged += new atACCFramework.UserControls.atGroupCheckBox.OnCheckedChangedEventHandler(this.cgrpService_CheckedChanged);
            // 
            // chkServicePurchaseOrder
            // 
            resources.ApplyResources(this.chkServicePurchaseOrder, "chkServicePurchaseOrder");
            this.errProvider.SetError(this.chkServicePurchaseOrder, resources.GetString("chkServicePurchaseOrder.Error"));
            this.errProvider.SetIconAlignment(this.chkServicePurchaseOrder, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkServicePurchaseOrder.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkServicePurchaseOrder, ((int)(resources.GetObject("chkServicePurchaseOrder.IconPadding"))));
            this.chkServicePurchaseOrder.Name = "chkServicePurchaseOrder";
            this.chkServicePurchaseOrder.UseVisualStyleBackColor = true;
            // 
            // chkServicePurchase
            // 
            resources.ApplyResources(this.chkServicePurchase, "chkServicePurchase");
            this.errProvider.SetError(this.chkServicePurchase, resources.GetString("chkServicePurchase.Error"));
            this.errProvider.SetIconAlignment(this.chkServicePurchase, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkServicePurchase.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkServicePurchase, ((int)(resources.GetObject("chkServicePurchase.IconPadding"))));
            this.chkServicePurchase.Name = "chkServicePurchase";
            this.chkServicePurchase.UseVisualStyleBackColor = true;
            // 
            // chkServiceSales
            // 
            resources.ApplyResources(this.chkServiceSales, "chkServiceSales");
            this.errProvider.SetError(this.chkServiceSales, resources.GetString("chkServiceSales.Error"));
            this.errProvider.SetIconAlignment(this.chkServiceSales, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkServiceSales.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkServiceSales, ((int)(resources.GetObject("chkServiceSales.IconPadding"))));
            this.chkServiceSales.Name = "chkServiceSales";
            this.chkServiceSales.UseVisualStyleBackColor = true;
            // 
            // chkServiceSalesOrder
            // 
            resources.ApplyResources(this.chkServiceSalesOrder, "chkServiceSalesOrder");
            this.errProvider.SetError(this.chkServiceSalesOrder, resources.GetString("chkServiceSalesOrder.Error"));
            this.errProvider.SetIconAlignment(this.chkServiceSalesOrder, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkServiceSalesOrder.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkServiceSalesOrder, ((int)(resources.GetObject("chkServiceSalesOrder.IconPadding"))));
            this.chkServiceSalesOrder.Name = "chkServiceSalesOrder";
            this.chkServiceSalesOrder.UseVisualStyleBackColor = true;
            // 
            // cgrpInventory
            // 
            resources.ApplyResources(this.cgrpInventory, "cgrpInventory");
            this.cgrpInventory.BackColor = System.Drawing.Color.Transparent;
            this.cgrpInventory.CheckBoxText = "Inventory";
            this.cgrpInventory.Checked = true;
            this.cgrpInventory.Controls.Add(this.chkDamage);
            this.cgrpInventory.Controls.Add(this.chkShortage);
            this.cgrpInventory.Controls.Add(this.chkOpeningStock);
            this.cgrpInventory.Controls.Add(this.chkExcess);
            this.cgrpInventory.EnableCheckBox = true;
            this.errProvider.SetError(this.cgrpInventory, resources.GetString("cgrpInventory.Error"));
            this.errProvider.SetIconAlignment(this.cgrpInventory, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cgrpInventory.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cgrpInventory, ((int)(resources.GetObject("cgrpInventory.IconPadding"))));
            this.cgrpInventory.Name = "cgrpInventory";
            this.cgrpInventory.ShowCheckBox = true;
            this.cgrpInventory.TabStop = false;
            this.cgrpInventory.CheckedChanged += new atACCFramework.UserControls.atGroupCheckBox.OnCheckedChangedEventHandler(this.cgrpInventory_CheckedChanged);
            // 
            // chkDamage
            // 
            resources.ApplyResources(this.chkDamage, "chkDamage");
            this.errProvider.SetError(this.chkDamage, resources.GetString("chkDamage.Error"));
            this.errProvider.SetIconAlignment(this.chkDamage, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkDamage.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkDamage, ((int)(resources.GetObject("chkDamage.IconPadding"))));
            this.chkDamage.Name = "chkDamage";
            this.chkDamage.UseVisualStyleBackColor = true;
            // 
            // chkShortage
            // 
            resources.ApplyResources(this.chkShortage, "chkShortage");
            this.errProvider.SetError(this.chkShortage, resources.GetString("chkShortage.Error"));
            this.errProvider.SetIconAlignment(this.chkShortage, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkShortage.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkShortage, ((int)(resources.GetObject("chkShortage.IconPadding"))));
            this.chkShortage.Name = "chkShortage";
            this.chkShortage.UseVisualStyleBackColor = true;
            // 
            // chkOpeningStock
            // 
            resources.ApplyResources(this.chkOpeningStock, "chkOpeningStock");
            this.errProvider.SetError(this.chkOpeningStock, resources.GetString("chkOpeningStock.Error"));
            this.errProvider.SetIconAlignment(this.chkOpeningStock, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkOpeningStock.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkOpeningStock, ((int)(resources.GetObject("chkOpeningStock.IconPadding"))));
            this.chkOpeningStock.Name = "chkOpeningStock";
            this.chkOpeningStock.UseVisualStyleBackColor = true;
            // 
            // chkExcess
            // 
            resources.ApplyResources(this.chkExcess, "chkExcess");
            this.errProvider.SetError(this.chkExcess, resources.GetString("chkExcess.Error"));
            this.errProvider.SetIconAlignment(this.chkExcess, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkExcess.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkExcess, ((int)(resources.GetObject("chkExcess.IconPadding"))));
            this.chkExcess.Name = "chkExcess";
            this.chkExcess.UseVisualStyleBackColor = true;
            // 
            // cgrpJournalEntry
            // 
            resources.ApplyResources(this.cgrpJournalEntry, "cgrpJournalEntry");
            this.cgrpJournalEntry.BackColor = System.Drawing.Color.Transparent;
            this.cgrpJournalEntry.CheckBoxText = "Journal Entry";
            this.cgrpJournalEntry.Checked = true;
            this.cgrpJournalEntry.Controls.Add(this.chkCreditNote);
            this.cgrpJournalEntry.Controls.Add(this.chkJournalEntry);
            this.cgrpJournalEntry.Controls.Add(this.chkDebitNote);
            this.cgrpJournalEntry.Controls.Add(this.chkOpeningBalance);
            this.cgrpJournalEntry.EnableCheckBox = true;
            this.errProvider.SetError(this.cgrpJournalEntry, resources.GetString("cgrpJournalEntry.Error"));
            this.errProvider.SetIconAlignment(this.cgrpJournalEntry, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cgrpJournalEntry.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cgrpJournalEntry, ((int)(resources.GetObject("cgrpJournalEntry.IconPadding"))));
            this.cgrpJournalEntry.Name = "cgrpJournalEntry";
            this.cgrpJournalEntry.ShowCheckBox = true;
            this.cgrpJournalEntry.TabStop = false;
            this.cgrpJournalEntry.CheckedChanged += new atACCFramework.UserControls.atGroupCheckBox.OnCheckedChangedEventHandler(this.cgrpJournalEntry_CheckedChanged);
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
            // chkJournalEntry
            // 
            resources.ApplyResources(this.chkJournalEntry, "chkJournalEntry");
            this.errProvider.SetError(this.chkJournalEntry, resources.GetString("chkJournalEntry.Error"));
            this.errProvider.SetIconAlignment(this.chkJournalEntry, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkJournalEntry.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkJournalEntry, ((int)(resources.GetObject("chkJournalEntry.IconPadding"))));
            this.chkJournalEntry.Name = "chkJournalEntry";
            this.chkJournalEntry.UseVisualStyleBackColor = true;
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
            // chkOpeningBalance
            // 
            resources.ApplyResources(this.chkOpeningBalance, "chkOpeningBalance");
            this.errProvider.SetError(this.chkOpeningBalance, resources.GetString("chkOpeningBalance.Error"));
            this.errProvider.SetIconAlignment(this.chkOpeningBalance, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkOpeningBalance.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkOpeningBalance, ((int)(resources.GetObject("chkOpeningBalance.IconPadding"))));
            this.chkOpeningBalance.Name = "chkOpeningBalance";
            this.chkOpeningBalance.UseVisualStyleBackColor = true;
            // 
            // cgrpVouchers
            // 
            resources.ApplyResources(this.cgrpVouchers, "cgrpVouchers");
            this.cgrpVouchers.BackColor = System.Drawing.Color.Transparent;
            this.cgrpVouchers.CheckBoxText = "Vouchers";
            this.cgrpVouchers.Checked = true;
            this.cgrpVouchers.Controls.Add(this.chkBankPayment);
            this.cgrpVouchers.Controls.Add(this.chkCashReceipt);
            this.cgrpVouchers.Controls.Add(this.chkCashPayment);
            this.cgrpVouchers.Controls.Add(this.chkBankReceipt);
            this.cgrpVouchers.EnableCheckBox = true;
            this.errProvider.SetError(this.cgrpVouchers, resources.GetString("cgrpVouchers.Error"));
            this.errProvider.SetIconAlignment(this.cgrpVouchers, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cgrpVouchers.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cgrpVouchers, ((int)(resources.GetObject("cgrpVouchers.IconPadding"))));
            this.cgrpVouchers.Name = "cgrpVouchers";
            this.cgrpVouchers.ShowCheckBox = true;
            this.cgrpVouchers.TabStop = false;
            this.cgrpVouchers.CheckedChanged += new atACCFramework.UserControls.atGroupCheckBox.OnCheckedChangedEventHandler(this.cgrpVouchers_CheckedChanged);
            // 
            // chkBankPayment
            // 
            resources.ApplyResources(this.chkBankPayment, "chkBankPayment");
            this.errProvider.SetError(this.chkBankPayment, resources.GetString("chkBankPayment.Error"));
            this.errProvider.SetIconAlignment(this.chkBankPayment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkBankPayment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkBankPayment, ((int)(resources.GetObject("chkBankPayment.IconPadding"))));
            this.chkBankPayment.Name = "chkBankPayment";
            this.chkBankPayment.UseVisualStyleBackColor = true;
            // 
            // chkCashReceipt
            // 
            resources.ApplyResources(this.chkCashReceipt, "chkCashReceipt");
            this.errProvider.SetError(this.chkCashReceipt, resources.GetString("chkCashReceipt.Error"));
            this.errProvider.SetIconAlignment(this.chkCashReceipt, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkCashReceipt.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkCashReceipt, ((int)(resources.GetObject("chkCashReceipt.IconPadding"))));
            this.chkCashReceipt.Name = "chkCashReceipt";
            this.chkCashReceipt.UseVisualStyleBackColor = true;
            // 
            // chkCashPayment
            // 
            resources.ApplyResources(this.chkCashPayment, "chkCashPayment");
            this.errProvider.SetError(this.chkCashPayment, resources.GetString("chkCashPayment.Error"));
            this.errProvider.SetIconAlignment(this.chkCashPayment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkCashPayment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkCashPayment, ((int)(resources.GetObject("chkCashPayment.IconPadding"))));
            this.chkCashPayment.Name = "chkCashPayment";
            this.chkCashPayment.UseVisualStyleBackColor = true;
            // 
            // chkBankReceipt
            // 
            resources.ApplyResources(this.chkBankReceipt, "chkBankReceipt");
            this.errProvider.SetError(this.chkBankReceipt, resources.GetString("chkBankReceipt.Error"));
            this.errProvider.SetIconAlignment(this.chkBankReceipt, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkBankReceipt.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkBankReceipt, ((int)(resources.GetObject("chkBankReceipt.IconPadding"))));
            this.chkBankReceipt.Name = "chkBankReceipt";
            this.chkBankReceipt.UseVisualStyleBackColor = true;
            // 
            // radAll
            // 
            resources.ApplyResources(this.radAll, "radAll");
            this.errProvider.SetError(this.radAll, resources.GetString("radAll.Error"));
            this.errProvider.SetIconAlignment(this.radAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radAll, ((int)(resources.GetObject("radAll.IconPadding"))));
            this.radAll.Name = "radAll";
            this.radAll.UseVisualStyleBackColor = true;
            this.radAll.CheckedChanged += new System.EventHandler(this.radAll_CheckedChanged);
            // 
            // radTransactionwise
            // 
            resources.ApplyResources(this.radTransactionwise, "radTransactionwise");
            this.radTransactionwise.Checked = true;
            this.errProvider.SetError(this.radTransactionwise, resources.GetString("radTransactionwise.Error"));
            this.errProvider.SetIconAlignment(this.radTransactionwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radTransactionwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radTransactionwise, ((int)(resources.GetObject("radTransactionwise.IconPadding"))));
            this.radTransactionwise.Name = "radTransactionwise";
            this.radTransactionwise.TabStop = true;
            this.radTransactionwise.UseVisualStyleBackColor = true;
            this.radTransactionwise.CheckedChanged += new System.EventHandler(this.radTransactionwise_CheckedChanged);
            // 
            // lblHead
            // 
            resources.ApplyResources(this.lblHead, "lblHead");
            this.errProvider.SetError(this.lblHead, resources.GetString("lblHead.Error"));
            this.errProvider.SetIconAlignment(this.lblHead, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHead.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHead, ((int)(resources.GetObject("lblHead.IconPadding"))));
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            // 
            // atPanel1
            // 
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.lblSearchBy);
            this.atPanel1.Controls.Add(this.pnlActionTypes);
            this.atPanel1.Controls.Add(this.btnSeperator0);
            this.atPanel1.Controls.Add(this.btnSeperator2);
            this.atPanel1.Controls.Add(this.btnSeperator1);
            this.errProvider.SetError(this.atPanel1, resources.GetString("atPanel1.Error"));
            this.errProvider.SetIconAlignment(this.atPanel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel1, ((int)(resources.GetObject("atPanel1.IconPadding"))));
            this.atPanel1.Name = "atPanel1";
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.errProvider.SetError(this.lblSearchBy, resources.GetString("lblSearchBy.Error"));
            this.errProvider.SetIconAlignment(this.lblSearchBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSearchBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSearchBy, ((int)(resources.GetObject("lblSearchBy.IconPadding"))));
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // pnlActionTypes
            // 
            resources.ApplyResources(this.pnlActionTypes, "pnlActionTypes");
            this.pnlActionTypes.BackColor = System.Drawing.SystemColors.Window;
            this.pnlActionTypes.Controls.Add(this.radAll);
            this.pnlActionTypes.Controls.Add(this.button1);
            this.pnlActionTypes.Controls.Add(this.radTransactionwise);
            this.errProvider.SetError(this.pnlActionTypes, resources.GetString("pnlActionTypes.Error"));
            this.errProvider.SetIconAlignment(this.pnlActionTypes, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlActionTypes.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlActionTypes, ((int)(resources.GetObject("pnlActionTypes.IconPadding"))));
            this.pnlActionTypes.Name = "pnlActionTypes";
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
            // frmCancelledVouchersReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.atPanel1);
            this.Controls.Add(this.pnlCommon);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmCancelledVouchersReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmCancelledVouchersReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmCancelledVouchersReport_atDesignClick);
            this.Load += new System.EventHandler(this.frmCancelledVouchersReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlCommon, 0);
            this.Controls.SetChildIndex(this.atPanel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlCommon.ResumeLayout(false);
            this.grpBrannchAndLoginUser.ResumeLayout(false);
            this.grpBrannchAndLoginUser.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.cgrpSales.ResumeLayout(false);
            this.cgrpSales.PerformLayout();
            this.cgrpPurchase.ResumeLayout(false);
            this.cgrpPurchase.PerformLayout();
            this.cgrpService.ResumeLayout(false);
            this.cgrpService.PerformLayout();
            this.cgrpInventory.ResumeLayout(false);
            this.cgrpInventory.PerformLayout();
            this.cgrpJournalEntry.ResumeLayout(false);
            this.cgrpJournalEntry.PerformLayout();
            this.cgrpVouchers.ResumeLayout(false);
            this.cgrpVouchers.PerformLayout();
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            this.pnlActionTypes.ResumeLayout(false);
            this.pnlActionTypes.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHead;
        private atACCFramework.UserControls.atRadioButton radAll;
        private atACCFramework.UserControls.atRadioButton radTransactionwise;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atCheckBox chkBankPayment;
        private atACCFramework.UserControls.atCheckBox chkBankReceipt;
        private atACCFramework.UserControls.atCheckBox chkCashPayment;
        private atACCFramework.UserControls.atCheckBox chkCashReceipt;
        private atACCFramework.UserControls.atCheckBox chkExcess;
        private atACCFramework.UserControls.atCheckBox chkOpeningStock;
        private atACCFramework.UserControls.atCheckBox chkDamage;
        private atACCFramework.UserControls.atCheckBox chkShortage;
        private atACCFramework.UserControls.atCheckBox chkOpeningBalance;
        private atACCFramework.UserControls.atCheckBox chkDebitNote;
        private atACCFramework.UserControls.atCheckBox chkCreditNote;
        private atACCFramework.UserControls.atCheckBox chkJournalEntry;
        private atACCFramework.UserControls.atCheckBox chkServiceSalesOrder;
        private atACCFramework.UserControls.atCheckBox chkServiceSales;
        private atACCFramework.UserControls.atCheckBox chkServicePurchaseOrder;
        private atACCFramework.UserControls.atCheckBox chkServicePurchase;
        private atACCFramework.UserControls.atPanel pnlCommon;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atCheckBox chkCounterSales;
        private atACCFramework.UserControls.atCheckBox chkFloorSales;
        private atACCFramework.UserControls.atCheckBox chkPOS;
        private atACCFramework.UserControls.atCheckBox chkDeliveryNote;
        private atACCFramework.UserControls.atCheckBox chkSalesOrder;
        private atACCFramework.UserControls.atCheckBox chkSalesEstimation;
        private atACCFramework.UserControls.atCheckBox chkSalesReturn;
        private atACCFramework.UserControls.atCheckBox chkSalesInvoice;
        private atACCFramework.UserControls.atGroupBox grpBrannchAndLoginUser;
        private atACCFramework.UserControls.atLabel lblLoginUser;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbLoginUser;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atGroupCheckBox cgrpJournalEntry;
        private atACCFramework.UserControls.atGroupCheckBox cgrpVouchers;
        private atACCFramework.UserControls.atGroupCheckBox cgrpSales;
        private atACCFramework.UserControls.atGroupCheckBox cgrpPurchase;
        private atACCFramework.UserControls.atCheckBox chkPurchaseOrder;
        private atACCFramework.UserControls.atCheckBox chkPurchaseInvoice;
        private atACCFramework.UserControls.atCheckBox chkPurchaseReturn;
        private atACCFramework.UserControls.atCheckBox chkPurchaseEstimation;
        private atACCFramework.UserControls.atCheckBox chkMaterialReceipt;
        private atACCFramework.UserControls.atGroupCheckBox cgrpService;
        private atACCFramework.UserControls.atGroupCheckBox cgrpInventory;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atPanel pnlActionTypes;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atLabel lblSearchBy;
    }
}