namespace atACC.CRM.Transactions
{
    partial class frmSalesInvoice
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSalesInvoice));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblFinalEstimation = new atACCFramework.UserControls.atLabel();
            this.txtFinalEstimation = new atACCFramework.UserControls.TextBoxExt();
            this.atDealInfo = new atACC.CRM.Transactions.User_Controls.atDealInfo();
            this.lblCancelStatus = new System.Windows.Forms.Label();
            this.lblAdvanceCap = new atACCFramework.UserControls.atLabel();
            this.lblAdvance = new atACCFramework.UserControls.atNumericLabel();
            this.lblTotalValueCap = new atACCFramework.UserControls.atLabel();
            this.lblPaymentCap = new atACCFramework.UserControls.atLabel();
            this.lblBalanceCap = new atACCFramework.UserControls.atLabel();
            this.lblBalanceValue = new atACCFramework.UserControls.atNumericLabel();
            this.lblTotalPaymentValue = new atACCFramework.UserControls.atNumericLabel();
            this.lblServiceInvoiceValue = new atACCFramework.UserControls.atNumericLabel();
            this.lblServiceSalesCap = new atACCFramework.UserControls.atLabel();
            this.lblSalesInvoiceValue = new atACCFramework.UserControls.atNumericLabel();
            this.lblSalesCap = new atACCFramework.UserControls.atLabel();
            this.lblTotalValue = new atACCFramework.UserControls.atNumericLabel();
            this.txtCountOfInvoice = new atACCFramework.UserControls.TextBoxNormal();
            this.btnCreateAssignedTo = new atACCFramework.UserControls.atButton();
            this.cmbEmployee = new atACCFramework.UserControls.ComboBoxExt();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.btnNewParty = new atACCFramework.UserControls.atButton();
            this.txtParty = new atACCFramework.UserControls.TextBoxExt();
            this.lblParty = new atACCFramework.UserControls.atLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblServiceSalesInvoiceVoucher = new atACCFramework.UserControls.atLabel();
            this.txtServiceSalesInvoice = new atACCFramework.UserControls.TextBoxExt();
            this.btnNewServiceSalesInvoice = new atACCFramework.UserControls.atButton();
            this.lblCountofEstimation = new atACCFramework.UserControls.atLabel();
            this.lblComments = new atACCFramework.UserControls.atLabel();
            this.lblSalesInvoiceVoucher = new atACCFramework.UserControls.atLabel();
            this.lblDiscount = new atACCFramework.UserControls.atLabel();
            this.lblQuotedAmount = new atACCFramework.UserControls.atLabel();
            this.txtCommments = new atACCFramework.UserControls.TextBoxExt();
            this.txtSalesInvoice = new atACCFramework.UserControls.TextBoxExt();
            this.txtDiscount = new atACCFramework.UserControls.TextBoxExt();
            this.txtQuotedAmount = new atACCFramework.UserControls.TextBoxExt();
            this.lblAgent = new atACCFramework.UserControls.atLabel();
            this.cmbAgent = new atACCFramework.UserControls.ComboBoxExt();
            this.btnNewSalesInvoice = new atACCFramework.UserControls.atButton();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.lblDealVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtDealVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblDealName = new atACCFramework.UserControls.atLabel();
            this.txtDealName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.dgWarrantyDeatils = new atACCFramework.UserControls.atGridView();
            this.Col_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_FK_SalesTransactionHDRID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_FK_SalesHDRID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_FK_SalesDTLID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_FK_ProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_FK_ServiceSalesHDRID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_FK_ServiceSalesDTLID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_FK_ServiceID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SerialNo1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SerialNo2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_WarrantyDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.dgProductDetails = new atACCFramework.UserControls.atGridView();
            this.Col_SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ProductOrService = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ItemNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnPayment = new atACCFramework.UserControls.atButton();
            this.lblGrandTotalValue = new atACCFramework.UserControls.atNumericLabel();
            this.atlblTot = new atACCFramework.UserControls.atLabel();
            this.bindProductDetails = new System.Windows.Forms.BindingSource(this.components);
            this.bindSalesTransactionDTL = new System.Windows.Forms.BindingSource(this.components);
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgWarrantyDeatils)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProductDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindProductDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindSalesTransactionDTL)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblGrandTotalValue);
            this.panel1.Controls.Add(this.atlblTot);
            this.panel1.Controls.Add(this.btnPayment);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.SetChildIndex(this.btnPayment, 0);
            this.panel1.Controls.SetChildIndex(this.atlblTot, 0);
            this.panel1.Controls.SetChildIndex(this.lblGrandTotalValue, 0);
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblFinalEstimation);
            this.pnlMain.Controls.Add(this.txtFinalEstimation);
            this.pnlMain.Controls.Add(this.atDealInfo);
            this.pnlMain.Controls.Add(this.lblCancelStatus);
            this.pnlMain.Controls.Add(this.lblAdvanceCap);
            this.pnlMain.Controls.Add(this.lblAdvance);
            this.pnlMain.Controls.Add(this.lblTotalValueCap);
            this.pnlMain.Controls.Add(this.lblPaymentCap);
            this.pnlMain.Controls.Add(this.lblBalanceCap);
            this.pnlMain.Controls.Add(this.lblBalanceValue);
            this.pnlMain.Controls.Add(this.lblTotalPaymentValue);
            this.pnlMain.Controls.Add(this.lblServiceInvoiceValue);
            this.pnlMain.Controls.Add(this.lblServiceSalesCap);
            this.pnlMain.Controls.Add(this.lblSalesInvoiceValue);
            this.pnlMain.Controls.Add(this.lblSalesCap);
            this.pnlMain.Controls.Add(this.lblTotalValue);
            this.pnlMain.Controls.Add(this.txtCountOfInvoice);
            this.pnlMain.Controls.Add(this.btnCreateAssignedTo);
            this.pnlMain.Controls.Add(this.cmbEmployee);
            this.pnlMain.Controls.Add(this.lblEmployee);
            this.pnlMain.Controls.Add(this.btnNewParty);
            this.pnlMain.Controls.Add(this.txtParty);
            this.pnlMain.Controls.Add(this.lblParty);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.lblServiceSalesInvoiceVoucher);
            this.pnlMain.Controls.Add(this.txtServiceSalesInvoice);
            this.pnlMain.Controls.Add(this.btnNewServiceSalesInvoice);
            this.pnlMain.Controls.Add(this.lblCountofEstimation);
            this.pnlMain.Controls.Add(this.lblComments);
            this.pnlMain.Controls.Add(this.lblSalesInvoiceVoucher);
            this.pnlMain.Controls.Add(this.lblDiscount);
            this.pnlMain.Controls.Add(this.lblQuotedAmount);
            this.pnlMain.Controls.Add(this.txtCommments);
            this.pnlMain.Controls.Add(this.txtSalesInvoice);
            this.pnlMain.Controls.Add(this.txtDiscount);
            this.pnlMain.Controls.Add(this.txtQuotedAmount);
            this.pnlMain.Controls.Add(this.lblAgent);
            this.pnlMain.Controls.Add(this.cmbAgent);
            this.pnlMain.Controls.Add(this.btnNewSalesInvoice);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.lblDealVoucherNo);
            this.pnlMain.Controls.Add(this.txtDealVoucherNo);
            this.pnlMain.Controls.Add(this.lblDealName);
            this.pnlMain.Controls.Add(this.txtDealName);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblMandatory4);
            this.pnlMain.Controls.Add(this.dgWarrantyDeatils);
            this.pnlMain.Controls.Add(this.dgProductDetails);
            this.pnlMain.Name = "pnlMain";
            // 
            // lblFinalEstimation
            // 
            resources.ApplyResources(this.lblFinalEstimation, "lblFinalEstimation");
            this.lblFinalEstimation.Name = "lblFinalEstimation";
            this.lblFinalEstimation.RequiredField = false;
            // 
            // txtFinalEstimation
            // 
            this.txtFinalEstimation.AcceptsReturn = true;
            this.txtFinalEstimation.BackColor = System.Drawing.SystemColors.Window;
            this.txtFinalEstimation.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFinalEstimation.Format = null;
            this.txtFinalEstimation.isAllowNegative = false;
            this.txtFinalEstimation.isAllowSpecialChar = false;
            this.txtFinalEstimation.isNumbersOnly = false;
            this.txtFinalEstimation.isNumeric = false;
            this.txtFinalEstimation.isTouchable = false;
            resources.ApplyResources(this.txtFinalEstimation, "txtFinalEstimation");
            this.txtFinalEstimation.Name = "txtFinalEstimation";
            this.txtFinalEstimation.ReadOnly = true;
            this.txtFinalEstimation.TabStop = false;
            this.txtFinalEstimation.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atDealInfo
            // 
            this.atDealInfo.DealMode = "..";
            this.atDealInfo.DealName = "Deal Name";
            this.atDealInfo.DealRating = 0;
            this.atDealInfo.DealSource = "..";
            this.atDealInfo.DealStage = "..";
            this.atDealInfo.DealStatus = "..";
            resources.ApplyResources(this.atDealInfo, "atDealInfo");
            this.atDealInfo.MobileNo = "..";
            this.atDealInfo.Name = "atDealInfo";
            // 
            // lblCancelStatus
            // 
            resources.ApplyResources(this.lblCancelStatus, "lblCancelStatus");
            this.lblCancelStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblCancelStatus.ForeColor = System.Drawing.Color.Crimson;
            this.lblCancelStatus.Name = "lblCancelStatus";
            // 
            // lblAdvanceCap
            // 
            resources.ApplyResources(this.lblAdvanceCap, "lblAdvanceCap");
            this.errProvider.SetIconAlignment(this.lblAdvanceCap, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAdvanceCap.IconAlignment"))));
            this.lblAdvanceCap.Name = "lblAdvanceCap";
            this.lblAdvanceCap.RequiredField = false;
            // 
            // lblAdvance
            // 
            resources.ApplyResources(this.lblAdvance, "lblAdvance");
            this.lblAdvance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAdvance.ForeColor = System.Drawing.Color.Black;
            this.lblAdvance.Format = "N2";
            this.lblAdvance.Name = "lblAdvance";
            this.lblAdvance.RequiredField = false;
            this.lblAdvance.UseCompatibleTextRendering = true;
            this.lblAdvance.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblTotalValueCap
            // 
            resources.ApplyResources(this.lblTotalValueCap, "lblTotalValueCap");
            this.errProvider.SetIconAlignment(this.lblTotalValueCap, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTotalValueCap.IconAlignment"))));
            this.lblTotalValueCap.Name = "lblTotalValueCap";
            this.lblTotalValueCap.RequiredField = false;
            // 
            // lblPaymentCap
            // 
            resources.ApplyResources(this.lblPaymentCap, "lblPaymentCap");
            this.errProvider.SetIconAlignment(this.lblPaymentCap, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPaymentCap.IconAlignment"))));
            this.lblPaymentCap.Name = "lblPaymentCap";
            this.lblPaymentCap.RequiredField = false;
            // 
            // lblBalanceCap
            // 
            resources.ApplyResources(this.lblBalanceCap, "lblBalanceCap");
            this.errProvider.SetIconAlignment(this.lblBalanceCap, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBalanceCap.IconAlignment"))));
            this.lblBalanceCap.Name = "lblBalanceCap";
            this.lblBalanceCap.RequiredField = false;
            // 
            // lblBalanceValue
            // 
            resources.ApplyResources(this.lblBalanceValue, "lblBalanceValue");
            this.lblBalanceValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBalanceValue.ForeColor = System.Drawing.Color.Black;
            this.lblBalanceValue.Format = "N2";
            this.lblBalanceValue.Name = "lblBalanceValue";
            this.lblBalanceValue.RequiredField = false;
            this.lblBalanceValue.UseCompatibleTextRendering = true;
            this.lblBalanceValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblTotalPaymentValue
            // 
            resources.ApplyResources(this.lblTotalPaymentValue, "lblTotalPaymentValue");
            this.lblTotalPaymentValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalPaymentValue.ForeColor = System.Drawing.Color.Black;
            this.lblTotalPaymentValue.Format = "N2";
            this.lblTotalPaymentValue.Name = "lblTotalPaymentValue";
            this.lblTotalPaymentValue.RequiredField = false;
            this.lblTotalPaymentValue.UseCompatibleTextRendering = true;
            this.lblTotalPaymentValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblServiceInvoiceValue
            // 
            resources.ApplyResources(this.lblServiceInvoiceValue, "lblServiceInvoiceValue");
            this.lblServiceInvoiceValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblServiceInvoiceValue.ForeColor = System.Drawing.Color.Black;
            this.lblServiceInvoiceValue.Format = "N2";
            this.lblServiceInvoiceValue.Name = "lblServiceInvoiceValue";
            this.lblServiceInvoiceValue.RequiredField = false;
            this.lblServiceInvoiceValue.UseCompatibleTextRendering = true;
            this.lblServiceInvoiceValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblServiceSalesCap
            // 
            resources.ApplyResources(this.lblServiceSalesCap, "lblServiceSalesCap");
            this.errProvider.SetIconAlignment(this.lblServiceSalesCap, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblServiceSalesCap.IconAlignment"))));
            this.lblServiceSalesCap.Name = "lblServiceSalesCap";
            this.lblServiceSalesCap.RequiredField = false;
            // 
            // lblSalesInvoiceValue
            // 
            resources.ApplyResources(this.lblSalesInvoiceValue, "lblSalesInvoiceValue");
            this.lblSalesInvoiceValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSalesInvoiceValue.ForeColor = System.Drawing.Color.Black;
            this.lblSalesInvoiceValue.Format = "N2";
            this.lblSalesInvoiceValue.Name = "lblSalesInvoiceValue";
            this.lblSalesInvoiceValue.RequiredField = false;
            this.lblSalesInvoiceValue.UseCompatibleTextRendering = true;
            this.lblSalesInvoiceValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblSalesCap
            // 
            resources.ApplyResources(this.lblSalesCap, "lblSalesCap");
            this.errProvider.SetIconAlignment(this.lblSalesCap, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSalesCap.IconAlignment"))));
            this.lblSalesCap.Name = "lblSalesCap";
            this.lblSalesCap.RequiredField = false;
            // 
            // lblTotalValue
            // 
            resources.ApplyResources(this.lblTotalValue, "lblTotalValue");
            this.lblTotalValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalValue.ForeColor = System.Drawing.Color.Black;
            this.lblTotalValue.Format = "N2";
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.RequiredField = false;
            this.lblTotalValue.UseCompatibleTextRendering = true;
            this.lblTotalValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtCountOfInvoice
            // 
            resources.ApplyResources(this.txtCountOfInvoice, "txtCountOfInvoice");
            this.txtCountOfInvoice.BackColor = System.Drawing.SystemColors.Window;
            this.txtCountOfInvoice.Format = null;
            this.txtCountOfInvoice.isAllowNegative = false;
            this.txtCountOfInvoice.isAllowSpecialChar = false;
            this.txtCountOfInvoice.isNumeric = true;
            this.txtCountOfInvoice.isTouchable = false;
            this.txtCountOfInvoice.Name = "txtCountOfInvoice";
            this.txtCountOfInvoice.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnCreateAssignedTo
            // 
            this.btnCreateAssignedTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCreateAssignedTo.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCreateAssignedTo, "btnCreateAssignedTo");
            this.btnCreateAssignedTo.ForeColor = System.Drawing.Color.White;
            this.btnCreateAssignedTo.Name = "btnCreateAssignedTo";
            this.btnCreateAssignedTo.TabStop = false;
            this.btnCreateAssignedTo.Tag = "";
            this.btnCreateAssignedTo.UseVisualStyleBackColor = false;
            this.btnCreateAssignedTo.Click += new System.EventHandler(this.btnCreateAssignedTo_Click);
            // 
            // cmbEmployee
            // 
            this.cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmployee.DropDownHeight = 300;
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbEmployee, "cmbEmployee");
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Name = "cmbEmployee";
            // 
            // lblEmployee
            // 
            resources.ApplyResources(this.lblEmployee, "lblEmployee");
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.RequiredField = false;
            // 
            // btnNewParty
            // 
            this.btnNewParty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewParty.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnNewParty, "btnNewParty");
            this.btnNewParty.ForeColor = System.Drawing.Color.White;
            this.btnNewParty.Name = "btnNewParty";
            this.btnNewParty.TabStop = false;
            this.btnNewParty.UseVisualStyleBackColor = false;
            this.btnNewParty.Click += new System.EventHandler(this.btnNewParty_Click);
            // 
            // txtParty
            // 
            this.txtParty.AcceptsReturn = true;
            this.txtParty.BackColor = System.Drawing.SystemColors.Window;
            this.txtParty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtParty.Format = null;
            this.txtParty.isAllowNegative = false;
            this.txtParty.isAllowSpecialChar = false;
            this.txtParty.isNumbersOnly = false;
            this.txtParty.isNumeric = false;
            this.txtParty.isTouchable = false;
            resources.ApplyResources(this.txtParty, "txtParty");
            this.txtParty.Name = "txtParty";
            this.txtParty.ReadOnly = true;
            this.txtParty.TabStop = false;
            this.txtParty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblParty
            // 
            resources.ApplyResources(this.lblParty, "lblParty");
            this.lblParty.Name = "lblParty";
            this.lblParty.RequiredField = false;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Crimson;
            this.label1.Name = "label1";
            // 
            // lblServiceSalesInvoiceVoucher
            // 
            resources.ApplyResources(this.lblServiceSalesInvoiceVoucher, "lblServiceSalesInvoiceVoucher");
            this.lblServiceSalesInvoiceVoucher.Name = "lblServiceSalesInvoiceVoucher";
            this.lblServiceSalesInvoiceVoucher.RequiredField = false;
            // 
            // txtServiceSalesInvoice
            // 
            this.txtServiceSalesInvoice.AcceptsReturn = true;
            this.txtServiceSalesInvoice.BackColor = System.Drawing.SystemColors.Window;
            this.txtServiceSalesInvoice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtServiceSalesInvoice.Format = null;
            this.txtServiceSalesInvoice.isAllowNegative = false;
            this.txtServiceSalesInvoice.isAllowSpecialChar = false;
            this.txtServiceSalesInvoice.isNumbersOnly = false;
            this.txtServiceSalesInvoice.isNumeric = false;
            this.txtServiceSalesInvoice.isTouchable = false;
            resources.ApplyResources(this.txtServiceSalesInvoice, "txtServiceSalesInvoice");
            this.txtServiceSalesInvoice.Name = "txtServiceSalesInvoice";
            this.txtServiceSalesInvoice.ReadOnly = true;
            this.txtServiceSalesInvoice.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnNewServiceSalesInvoice
            // 
            this.btnNewServiceSalesInvoice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewServiceSalesInvoice.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnNewServiceSalesInvoice, "btnNewServiceSalesInvoice");
            this.btnNewServiceSalesInvoice.ForeColor = System.Drawing.Color.White;
            this.btnNewServiceSalesInvoice.Name = "btnNewServiceSalesInvoice";
            this.btnNewServiceSalesInvoice.UseVisualStyleBackColor = false;
            this.btnNewServiceSalesInvoice.Click += new System.EventHandler(this.btnNewServiceSalesInvoice_Click);
            // 
            // lblCountofEstimation
            // 
            resources.ApplyResources(this.lblCountofEstimation, "lblCountofEstimation");
            this.lblCountofEstimation.BackColor = System.Drawing.Color.Transparent;
            this.lblCountofEstimation.Name = "lblCountofEstimation";
            this.lblCountofEstimation.RequiredField = false;
            // 
            // lblComments
            // 
            resources.ApplyResources(this.lblComments, "lblComments");
            this.lblComments.Name = "lblComments";
            this.lblComments.RequiredField = false;
            // 
            // lblSalesInvoiceVoucher
            // 
            resources.ApplyResources(this.lblSalesInvoiceVoucher, "lblSalesInvoiceVoucher");
            this.lblSalesInvoiceVoucher.Name = "lblSalesInvoiceVoucher";
            this.lblSalesInvoiceVoucher.RequiredField = false;
            // 
            // lblDiscount
            // 
            resources.ApplyResources(this.lblDiscount, "lblDiscount");
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.RequiredField = false;
            // 
            // lblQuotedAmount
            // 
            resources.ApplyResources(this.lblQuotedAmount, "lblQuotedAmount");
            this.lblQuotedAmount.Name = "lblQuotedAmount";
            this.lblQuotedAmount.RequiredField = false;
            // 
            // txtCommments
            // 
            this.txtCommments.BackColor = System.Drawing.SystemColors.Window;
            this.txtCommments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCommments.Format = null;
            this.txtCommments.isAllowNegative = false;
            this.txtCommments.isAllowSpecialChar = false;
            this.txtCommments.isNumbersOnly = false;
            this.txtCommments.isNumeric = false;
            this.txtCommments.isTouchable = false;
            resources.ApplyResources(this.txtCommments, "txtCommments");
            this.txtCommments.Name = "txtCommments";
            this.txtCommments.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCommments.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCommments_KeyDown);
            // 
            // txtSalesInvoice
            // 
            this.txtSalesInvoice.AcceptsReturn = true;
            this.txtSalesInvoice.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesInvoice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSalesInvoice.Format = null;
            this.txtSalesInvoice.isAllowNegative = false;
            this.txtSalesInvoice.isAllowSpecialChar = false;
            this.txtSalesInvoice.isNumbersOnly = false;
            this.txtSalesInvoice.isNumeric = false;
            this.txtSalesInvoice.isTouchable = false;
            resources.ApplyResources(this.txtSalesInvoice, "txtSalesInvoice");
            this.txtSalesInvoice.Name = "txtSalesInvoice";
            this.txtSalesInvoice.ReadOnly = true;
            this.txtSalesInvoice.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtDiscount
            // 
            this.txtDiscount.AcceptsReturn = true;
            this.txtDiscount.BackColor = System.Drawing.SystemColors.Window;
            this.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDiscount.Format = null;
            this.txtDiscount.isAllowNegative = false;
            this.txtDiscount.isAllowSpecialChar = false;
            this.txtDiscount.isNumbersOnly = false;
            this.txtDiscount.isNumeric = true;
            this.txtDiscount.isTouchable = false;
            resources.ApplyResources(this.txtDiscount, "txtDiscount");
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.ReadOnly = true;
            this.txtDiscount.TabStop = false;
            this.txtDiscount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtQuotedAmount
            // 
            this.txtQuotedAmount.AcceptsReturn = true;
            this.txtQuotedAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtQuotedAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtQuotedAmount.Format = null;
            this.txtQuotedAmount.isAllowNegative = false;
            this.txtQuotedAmount.isAllowSpecialChar = false;
            this.txtQuotedAmount.isNumbersOnly = false;
            this.txtQuotedAmount.isNumeric = true;
            this.txtQuotedAmount.isTouchable = false;
            resources.ApplyResources(this.txtQuotedAmount, "txtQuotedAmount");
            this.txtQuotedAmount.Name = "txtQuotedAmount";
            this.txtQuotedAmount.ReadOnly = true;
            this.txtQuotedAmount.TabStop = false;
            this.txtQuotedAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblAgent
            // 
            resources.ApplyResources(this.lblAgent, "lblAgent");
            this.lblAgent.Name = "lblAgent";
            this.lblAgent.RequiredField = false;
            // 
            // cmbAgent
            // 
            this.cmbAgent.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAgent.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAgent.DropDownHeight = 300;
            this.cmbAgent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbAgent, "cmbAgent");
            this.cmbAgent.FormattingEnabled = true;
            this.cmbAgent.Name = "cmbAgent";
            this.cmbAgent.TabStop = false;
            // 
            // btnNewSalesInvoice
            // 
            this.btnNewSalesInvoice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewSalesInvoice.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnNewSalesInvoice, "btnNewSalesInvoice");
            this.btnNewSalesInvoice.ForeColor = System.Drawing.Color.White;
            this.btnNewSalesInvoice.Name = "btnNewSalesInvoice";
            this.btnNewSalesInvoice.UseVisualStyleBackColor = false;
            this.btnNewSalesInvoice.Click += new System.EventHandler(this.btnNewSalesInvoice_Click);
            // 
            // lblCustomer
            // 
            resources.ApplyResources(this.lblCustomer, "lblCustomer");
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.RequiredField = false;
            // 
            // txtCustomer
            // 
            this.txtCustomer.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtCustomer, "txtCustomer");
            this.txtCustomer.Format = null;
            this.txtCustomer.isAllowNegative = false;
            this.txtCustomer.isAllowSpecialChar = false;
            this.txtCustomer.isNumbersOnly = false;
            this.txtCustomer.isNumeric = false;
            this.txtCustomer.isTouchable = false;
            this.txtCustomer.Name = "txtCustomer";
            this.txtCustomer.ReadOnly = true;
            this.txtCustomer.TabStop = false;
            this.txtCustomer.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblDealVoucherNo
            // 
            resources.ApplyResources(this.lblDealVoucherNo, "lblDealVoucherNo");
            this.lblDealVoucherNo.Name = "lblDealVoucherNo";
            this.lblDealVoucherNo.RequiredField = false;
            // 
            // txtDealVoucherNo
            // 
            this.txtDealVoucherNo.AcceptsReturn = true;
            this.txtDealVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtDealVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDealVoucherNo.Format = null;
            this.txtDealVoucherNo.isAllowNegative = false;
            this.txtDealVoucherNo.isAllowSpecialChar = false;
            this.txtDealVoucherNo.isNumbersOnly = false;
            this.txtDealVoucherNo.isNumeric = false;
            this.txtDealVoucherNo.isTouchable = false;
            resources.ApplyResources(this.txtDealVoucherNo, "txtDealVoucherNo");
            this.txtDealVoucherNo.Name = "txtDealVoucherNo";
            this.txtDealVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDealVoucherNo.Enter += new System.EventHandler(this.txtDealVoucherNo_Enter);
            this.txtDealVoucherNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDealVoucherNo_KeyDown);
            this.txtDealVoucherNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDealVoucherNo_KeyPress);
            this.txtDealVoucherNo.Leave += new System.EventHandler(this.txtDealVoucherNo_Leave);
            this.txtDealVoucherNo.MouseEnter += new System.EventHandler(this.txtDealVoucherNo_MouseEnter);
            this.txtDealVoucherNo.MouseLeave += new System.EventHandler(this.txtDealVoucherNo_MouseLeave);
            // 
            // lblDealName
            // 
            resources.ApplyResources(this.lblDealName, "lblDealName");
            this.lblDealName.Name = "lblDealName";
            this.lblDealName.RequiredField = false;
            // 
            // txtDealName
            // 
            this.txtDealName.BackColor = System.Drawing.SystemColors.Window;
            this.txtDealName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtDealName, "txtDealName");
            this.txtDealName.Format = null;
            this.txtDealName.isAllowNegative = false;
            this.txtDealName.isAllowSpecialChar = false;
            this.txtDealName.isNumbersOnly = false;
            this.txtDealName.isNumeric = false;
            this.txtDealName.isTouchable = false;
            this.txtDealName.Name = "txtDealName";
            this.txtDealName.ReadOnly = true;
            this.txtDealName.TabStop = false;
            this.txtDealName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // lblMandatory4
            // 
            resources.ApplyResources(this.lblMandatory4, "lblMandatory4");
            this.lblMandatory4.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory4.Name = "lblMandatory4";
            // 
            // dgWarrantyDeatils
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgWarrantyDeatils.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgWarrantyDeatils, "dgWarrantyDeatils");
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgWarrantyDeatils.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgWarrantyDeatils.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_id,
            this.dataGridViewTextBoxColumn1,
            this.Col_FK_SalesTransactionHDRID,
            this.dataGridViewTextBoxColumn2,
            this.Col_FK_SalesHDRID,
            this.Col_FK_SalesDTLID,
            this.Col_FK_ProductID,
            this.Col_FK_ServiceSalesHDRID,
            this.Col_FK_ServiceSalesDTLID,
            this.Col_FK_ServiceID,
            this.dataGridViewTextBoxColumn3,
            this.Col_SerialNo1,
            this.Col_SerialNo2,
            this.Col_WarrantyDate});
            this.dgWarrantyDeatils.EnableHeadersVisualStyles = false;
            this.dgWarrantyDeatils.EnterKeyNavigation = false;
            this.dgWarrantyDeatils.LastKey = System.Windows.Forms.Keys.None;
            this.dgWarrantyDeatils.Name = "dgWarrantyDeatils";
            this.dgWarrantyDeatils.sGridID = null;
            // 
            // Col_id
            // 
            this.Col_id.DataPropertyName = "id";
            resources.ApplyResources(this.Col_id, "Col_id");
            this.Col_id.Name = "Col_id";
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "SlNo";
            resources.ApplyResources(this.dataGridViewTextBoxColumn1, "dataGridViewTextBoxColumn1");
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // Col_FK_SalesTransactionHDRID
            // 
            this.Col_FK_SalesTransactionHDRID.DataPropertyName = "FK_SalesTransactionHDRID";
            resources.ApplyResources(this.Col_FK_SalesTransactionHDRID, "Col_FK_SalesTransactionHDRID");
            this.Col_FK_SalesTransactionHDRID.Name = "Col_FK_SalesTransactionHDRID";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "ProductOrService";
            resources.ApplyResources(this.dataGridViewTextBoxColumn2, "dataGridViewTextBoxColumn2");
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // Col_FK_SalesHDRID
            // 
            this.Col_FK_SalesHDRID.DataPropertyName = "FK_SalesHDRID";
            resources.ApplyResources(this.Col_FK_SalesHDRID, "Col_FK_SalesHDRID");
            this.Col_FK_SalesHDRID.Name = "Col_FK_SalesHDRID";
            // 
            // Col_FK_SalesDTLID
            // 
            this.Col_FK_SalesDTLID.DataPropertyName = "FK_SalesDTLID";
            resources.ApplyResources(this.Col_FK_SalesDTLID, "Col_FK_SalesDTLID");
            this.Col_FK_SalesDTLID.Name = "Col_FK_SalesDTLID";
            // 
            // Col_FK_ProductID
            // 
            this.Col_FK_ProductID.DataPropertyName = "FK_ProductID";
            resources.ApplyResources(this.Col_FK_ProductID, "Col_FK_ProductID");
            this.Col_FK_ProductID.Name = "Col_FK_ProductID";
            // 
            // Col_FK_ServiceSalesHDRID
            // 
            this.Col_FK_ServiceSalesHDRID.DataPropertyName = "FK_ServiceSalesHDRID";
            resources.ApplyResources(this.Col_FK_ServiceSalesHDRID, "Col_FK_ServiceSalesHDRID");
            this.Col_FK_ServiceSalesHDRID.Name = "Col_FK_ServiceSalesHDRID";
            // 
            // Col_FK_ServiceSalesDTLID
            // 
            this.Col_FK_ServiceSalesDTLID.DataPropertyName = "FK_ServiceSalesDTLID";
            resources.ApplyResources(this.Col_FK_ServiceSalesDTLID, "Col_FK_ServiceSalesDTLID");
            this.Col_FK_ServiceSalesDTLID.Name = "Col_FK_ServiceSalesDTLID";
            // 
            // Col_FK_ServiceID
            // 
            this.Col_FK_ServiceID.DataPropertyName = "FK_ServiceID";
            resources.ApplyResources(this.Col_FK_ServiceID, "Col_FK_ServiceID");
            this.Col_FK_ServiceID.Name = "Col_FK_ServiceID";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Name";
            resources.ApplyResources(this.dataGridViewTextBoxColumn3, "dataGridViewTextBoxColumn3");
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // Col_SerialNo1
            // 
            this.Col_SerialNo1.DataPropertyName = "SerialNo1";
            resources.ApplyResources(this.Col_SerialNo1, "Col_SerialNo1");
            this.Col_SerialNo1.Name = "Col_SerialNo1";
            this.Col_SerialNo1.ReadOnly = true;
            // 
            // Col_SerialNo2
            // 
            this.Col_SerialNo2.DataPropertyName = "SerialNo2";
            resources.ApplyResources(this.Col_SerialNo2, "Col_SerialNo2");
            this.Col_SerialNo2.Name = "Col_SerialNo2";
            this.Col_SerialNo2.ReadOnly = true;
            // 
            // Col_WarrantyDate
            // 
            this.Col_WarrantyDate.DataPropertyName = "WarrantyDate";
            resources.ApplyResources(this.Col_WarrantyDate, "Col_WarrantyDate");
            this.Col_WarrantyDate.Name = "Col_WarrantyDate";
            // 
            // dgProductDetails
            // 
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgProductDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.dgProductDetails, "dgProductDetails");
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProductDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgProductDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_SlNo,
            this.Col_ProductOrService,
            this.Col_Name,
            this.Col_Qty,
            this.Col_ItemNote});
            this.dgProductDetails.EnableHeadersVisualStyles = false;
            this.dgProductDetails.EnterKeyNavigation = false;
            this.dgProductDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgProductDetails.Name = "dgProductDetails";
            this.dgProductDetails.sGridID = null;
            this.dgProductDetails.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgProductDetails_DataError);
            // 
            // Col_SlNo
            // 
            this.Col_SlNo.DataPropertyName = "SlNo";
            resources.ApplyResources(this.Col_SlNo, "Col_SlNo");
            this.Col_SlNo.Name = "Col_SlNo";
            this.Col_SlNo.ReadOnly = true;
            this.Col_SlNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Col_ProductOrService
            // 
            this.Col_ProductOrService.DataPropertyName = "ProductOrService";
            this.Col_ProductOrService.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.Col_ProductOrService.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.Col_ProductOrService, "Col_ProductOrService");
            this.Col_ProductOrService.Name = "Col_ProductOrService";
            this.Col_ProductOrService.ReadOnly = true;
            this.Col_ProductOrService.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // Col_Name
            // 
            this.Col_Name.DataPropertyName = "Name";
            resources.ApplyResources(this.Col_Name, "Col_Name");
            this.Col_Name.Name = "Col_Name";
            this.Col_Name.ReadOnly = true;
            this.Col_Name.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Col_Qty
            // 
            this.Col_Qty.DataPropertyName = "Qty";
            resources.ApplyResources(this.Col_Qty, "Col_Qty");
            this.Col_Qty.Name = "Col_Qty";
            this.Col_Qty.ReadOnly = true;
            this.Col_Qty.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Col_ItemNote
            // 
            this.Col_ItemNote.DataPropertyName = "ItemNote";
            resources.ApplyResources(this.Col_ItemNote, "Col_ItemNote");
            this.Col_ItemNote.Name = "Col_ItemNote";
            this.Col_ItemNote.ReadOnly = true;
            this.Col_ItemNote.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btnPayment
            // 
            resources.ApplyResources(this.btnPayment, "btnPayment");
            this.btnPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnPayment.FlatAppearance.BorderSize = 0;
            this.btnPayment.ForeColor = System.Drawing.Color.White;
            this.btnPayment.Name = "btnPayment";
            this.btnPayment.TabStop = false;
            this.btnPayment.UseVisualStyleBackColor = false;
            this.btnPayment.Click += new System.EventHandler(this.btnPayment_Click);
            // 
            // lblGrandTotalValue
            // 
            resources.ApplyResources(this.lblGrandTotalValue, "lblGrandTotalValue");
            this.lblGrandTotalValue.BackColor = System.Drawing.SystemColors.Window;
            this.lblGrandTotalValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrandTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.lblGrandTotalValue.Format = "N2";
            this.lblGrandTotalValue.Name = "lblGrandTotalValue";
            this.lblGrandTotalValue.RequiredField = false;
            this.lblGrandTotalValue.UseCompatibleTextRendering = true;
            this.lblGrandTotalValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atlblTot
            // 
            resources.ApplyResources(this.atlblTot, "atlblTot");
            this.atlblTot.BackColor = System.Drawing.Color.Transparent;
            this.atlblTot.Name = "atlblTot";
            this.atlblTot.RequiredField = false;
            // 
            // dtVoucherDate
            // 
            this.dtVoucherDate.BackColor = System.Drawing.Color.Transparent;
            this.dtVoucherDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtVoucherDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtVoucherDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtVoucherDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtVoucherDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtVoucherDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtVoucherDate.Checked = true;
            resources.ApplyResources(this.dtVoucherDate, "dtVoucherDate");
            this.dtVoucherDate.DisableCheckingFinancialPeriod = false;
            this.dtVoucherDate.DisbaleDateTimeFormat = false;
            this.dtVoucherDate.DisbaleShortDateTimeFormat = false;
            this.dtVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtVoucherDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtVoucherDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtVoucherDate.Name = "dtVoucherDate";
            this.dtVoucherDate.TabStop = false;
            this.dtVoucherDate.Value = new System.DateTime(2019, 5, 21, 10, 14, 19, 592);
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // txtVoucherNo
            // 
            this.txtVoucherNo.BackColor = System.Drawing.Color.Transparent;
            this.txtVoucherNo.DataSource = null;
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.SelectedIndex = -1;
            this.txtVoucherNo.SelectedItem = null;
            this.txtVoucherNo.TabStop = false;
            // 
            // lblVoucherDate
            // 
            resources.ApplyResources(this.lblVoucherDate, "lblVoucherDate");
            this.lblVoucherDate.Name = "lblVoucherDate";
            this.lblVoucherDate.RequiredField = false;
            // 
            // frmSalesInvoice
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmSalesInvoice";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.frmSalesInvoice_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.frmSalesInvoice_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.frmSalesInvoice_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.frmSalesInvoice_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.frmSalesInvoice_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.frmSalesInvoice_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.frmSalesInvoice_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.frmSalesInvoice_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmSalesInvoice_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.frmSalesInvoice_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.frmSalesInvoice_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.frmSalesInvoice_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgWarrantyDeatils)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProductDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindProductDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindSalesTransactionDTL)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atButton btnNewServiceSalesInvoice;
        private atACCFramework.UserControls.atLabel lblCountofEstimation;
        private atACCFramework.UserControls.atLabel lblComments;
        private atACCFramework.UserControls.atLabel lblSalesInvoiceVoucher;
        private atACCFramework.UserControls.atLabel lblDiscount;
        private atACCFramework.UserControls.atLabel lblQuotedAmount;
        private atACCFramework.UserControls.TextBoxExt txtCommments;
        private atACCFramework.UserControls.TextBoxExt txtSalesInvoice;
        private atACCFramework.UserControls.TextBoxExt txtDiscount;
        private atACCFramework.UserControls.TextBoxExt txtQuotedAmount;
        private atACCFramework.UserControls.atLabel lblAgent;
        private atACCFramework.UserControls.ComboBoxExt cmbAgent;
        private User_Controls.atDealInfo atDealInfo;
        private atACCFramework.UserControls.atButton btnNewSalesInvoice;
        private atACCFramework.UserControls.atGridView dgProductDetails;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atLabel lblDealVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtDealVoucherNo;
        private atACCFramework.UserControls.atLabel lblDealName;
        private atACCFramework.UserControls.TextBoxExt txtDealName;
        private System.Windows.Forms.Label lblMandatory1;
        private atACCFramework.UserControls.atLabel lblServiceSalesInvoiceVoucher;
        private atACCFramework.UserControls.TextBoxExt txtServiceSalesInvoice;
        private atACCFramework.UserControls.atButton btnNewParty;
        private atACCFramework.UserControls.TextBoxExt txtParty;
        private atACCFramework.UserControls.atLabel lblParty;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atButton btnCreateAssignedTo;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployee;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private System.Windows.Forms.Label lblMandatory4;
        private atACCFramework.UserControls.atGridView dgWarrantyDeatils;
        private atACCFramework.UserControls.atButton btnPayment;
        private atACCFramework.UserControls.atNumericLabel lblGrandTotalValue;
        private atACCFramework.UserControls.atLabel atlblTot;
        private atACCFramework.UserControls.TextBoxNormal txtCountOfInvoice;
        private atACCFramework.UserControls.atLabel lblPaymentCap;
        private atACCFramework.UserControls.atLabel lblBalanceCap;
        private atACCFramework.UserControls.atNumericLabel lblBalanceValue;
        private atACCFramework.UserControls.atNumericLabel lblTotalPaymentValue;
        private atACCFramework.UserControls.atNumericLabel lblServiceInvoiceValue;
        private atACCFramework.UserControls.atLabel lblServiceSalesCap;
        private atACCFramework.UserControls.atNumericLabel lblSalesInvoiceValue;
        private atACCFramework.UserControls.atLabel lblSalesCap;
        private atACCFramework.UserControls.atNumericLabel lblTotalValue;
        private atACCFramework.UserControls.atLabel lblTotalValueCap;
        private atACCFramework.UserControls.atLabel lblAdvanceCap;
        private atACCFramework.UserControls.atNumericLabel lblAdvance;
        private System.Windows.Forms.Label lblCancelStatus;
        private System.Windows.Forms.BindingSource bindProductDetails;
        private System.Windows.Forms.BindingSource bindSalesTransactionDTL;
        private atACCFramework.UserControls.atLabel lblFinalEstimation;
        private atACCFramework.UserControls.TextBoxExt txtFinalEstimation;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_FK_SalesTransactionHDRID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_FK_SalesHDRID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_FK_SalesDTLID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_FK_ProductID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_FK_ServiceSalesHDRID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_FK_ServiceSalesDTLID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_FK_ServiceID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SerialNo1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SerialNo2;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn Col_WarrantyDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SlNo;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_ProductOrService;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ItemNote;
    }
}