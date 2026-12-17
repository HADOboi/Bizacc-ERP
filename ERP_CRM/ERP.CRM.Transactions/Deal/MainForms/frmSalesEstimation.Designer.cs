namespace atACC.CRM.Transactions
{
    partial class frmSalesEstimation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSalesEstimation));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblCountofEstimationValue = new atACCFramework.UserControls.atNumericLabel();
            this.lblCountofEstimation = new atACCFramework.UserControls.atLabel();
            this.lblGrandTotalValue = new atACCFramework.UserControls.atNumericLabel();
            this.lblGrandTotal = new atACCFramework.UserControls.atLabel();
            this.lblComments = new atACCFramework.UserControls.atLabel();
            this.lblEstimationVoucher = new atACCFramework.UserControls.atLabel();
            this.lblDiscount = new atACCFramework.UserControls.atLabel();
            this.lblQuotedAmount = new atACCFramework.UserControls.atLabel();
            this.txtCommments = new atACCFramework.UserControls.TextBoxExt();
            this.txtSalesEstimation = new atACCFramework.UserControls.TextBoxExt();
            this.txtDiscount = new atACCFramework.UserControls.TextBoxExt();
            this.txtQuotedAmount = new atACCFramework.UserControls.TextBoxExt();
            this.lblAgent = new atACCFramework.UserControls.atLabel();
            this.cmbAgent = new atACCFramework.UserControls.ComboBoxExt();
            this.atDealInfo = new atACC.CRM.Transactions.User_Controls.atDealInfo();
            this.btnNewSalesEstimation = new atACCFramework.UserControls.atButton();
            this.dgProductDetails = new atACCFramework.UserControls.atGridView();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.lblDealVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtDealVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblDealName = new atACCFramework.UserControls.atLabel();
            this.txtDealName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblCancelStatus = new System.Windows.Forms.Label();
            this.bindProductDetails = new System.Windows.Forms.BindingSource(this.components);
            this.Col_SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ItemNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgProductDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindProductDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.Add(this.lblCancelStatus);
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            this.panel1.Controls.SetChildIndex(this.lblCancelStatus, 0);
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // dtVoucherDate
            // 
            resources.ApplyResources(this.dtVoucherDate, "dtVoucherDate");
            this.dtVoucherDate.BackColor = System.Drawing.Color.Transparent;
            this.dtVoucherDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtVoucherDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtVoucherDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtVoucherDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtVoucherDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtVoucherDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtVoucherDate.Checked = true;
            this.dtVoucherDate.DisableCheckingFinancialPeriod = false;
            this.dtVoucherDate.DisbaleDateTimeFormat = false;
            this.dtVoucherDate.DisbaleShortDateTimeFormat = false;
            this.errProvider.SetError(this.dtVoucherDate, resources.GetString("dtVoucherDate.Error"));
            this.dtVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtVoucherDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtVoucherDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtVoucherDate, ((int)(resources.GetObject("dtVoucherDate.IconPadding"))));
            this.dtVoucherDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtVoucherDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtVoucherDate.Name = "dtVoucherDate";
            this.dtVoucherDate.TabStop = false;
            this.dtVoucherDate.Value = new System.DateTime(2019, 5, 21, 10, 14, 19, 592);
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.errProvider.SetError(this.lblVoucherNo, resources.GetString("lblVoucherNo.Error"));
            this.errProvider.SetIconAlignment(this.lblVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblVoucherNo, ((int)(resources.GetObject("lblVoucherNo.IconPadding"))));
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.BackColor = System.Drawing.Color.Transparent;
            this.txtVoucherNo.DataSource = null;
            this.errProvider.SetError(this.txtVoucherNo, resources.GetString("txtVoucherNo.Error"));
            this.errProvider.SetIconAlignment(this.txtVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtVoucherNo, ((int)(resources.GetObject("txtVoucherNo.IconPadding"))));
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.SelectedIndex = -1;
            this.txtVoucherNo.SelectedItem = null;
            this.txtVoucherNo.TabStop = false;
            // 
            // lblVoucherDate
            // 
            resources.ApplyResources(this.lblVoucherDate, "lblVoucherDate");
            this.errProvider.SetError(this.lblVoucherDate, resources.GetString("lblVoucherDate.Error"));
            this.errProvider.SetIconAlignment(this.lblVoucherDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblVoucherDate, ((int)(resources.GetObject("lblVoucherDate.IconPadding"))));
            this.lblVoucherDate.Name = "lblVoucherDate";
            this.lblVoucherDate.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblCountofEstimationValue);
            this.pnlMain.Controls.Add(this.lblCountofEstimation);
            this.pnlMain.Controls.Add(this.atDealInfo);
            this.pnlMain.Controls.Add(this.lblGrandTotalValue);
            this.pnlMain.Controls.Add(this.lblGrandTotal);
            this.pnlMain.Controls.Add(this.lblComments);
            this.pnlMain.Controls.Add(this.lblEstimationVoucher);
            this.pnlMain.Controls.Add(this.lblDiscount);
            this.pnlMain.Controls.Add(this.lblQuotedAmount);
            this.pnlMain.Controls.Add(this.txtCommments);
            this.pnlMain.Controls.Add(this.txtSalesEstimation);
            this.pnlMain.Controls.Add(this.txtDiscount);
            this.pnlMain.Controls.Add(this.txtQuotedAmount);
            this.pnlMain.Controls.Add(this.lblAgent);
            this.pnlMain.Controls.Add(this.cmbAgent);
            this.pnlMain.Controls.Add(this.btnNewSalesEstimation);
            this.pnlMain.Controls.Add(this.dgProductDetails);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.lblDealVoucherNo);
            this.pnlMain.Controls.Add(this.txtDealVoucherNo);
            this.pnlMain.Controls.Add(this.lblDealName);
            this.pnlMain.Controls.Add(this.txtDealName);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // lblCountofEstimationValue
            // 
            resources.ApplyResources(this.lblCountofEstimationValue, "lblCountofEstimationValue");
            this.lblCountofEstimationValue.BackColor = System.Drawing.SystemColors.Window;
            this.lblCountofEstimationValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.lblCountofEstimationValue, resources.GetString("lblCountofEstimationValue.Error"));
            this.lblCountofEstimationValue.ForeColor = System.Drawing.Color.Black;
            this.lblCountofEstimationValue.Format = "N2";
            this.errProvider.SetIconAlignment(this.lblCountofEstimationValue, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCountofEstimationValue.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCountofEstimationValue, ((int)(resources.GetObject("lblCountofEstimationValue.IconPadding"))));
            this.lblCountofEstimationValue.Name = "lblCountofEstimationValue";
            this.lblCountofEstimationValue.RequiredField = false;
            this.lblCountofEstimationValue.UseCompatibleTextRendering = true;
            this.lblCountofEstimationValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblCountofEstimation
            // 
            resources.ApplyResources(this.lblCountofEstimation, "lblCountofEstimation");
            this.lblCountofEstimation.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.lblCountofEstimation, resources.GetString("lblCountofEstimation.Error"));
            this.errProvider.SetIconAlignment(this.lblCountofEstimation, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCountofEstimation.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCountofEstimation, ((int)(resources.GetObject("lblCountofEstimation.IconPadding"))));
            this.lblCountofEstimation.Name = "lblCountofEstimation";
            this.lblCountofEstimation.RequiredField = false;
            // 
            // lblGrandTotalValue
            // 
            resources.ApplyResources(this.lblGrandTotalValue, "lblGrandTotalValue");
            this.lblGrandTotalValue.BackColor = System.Drawing.SystemColors.Window;
            this.lblGrandTotalValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.lblGrandTotalValue, resources.GetString("lblGrandTotalValue.Error"));
            this.lblGrandTotalValue.ForeColor = System.Drawing.Color.Black;
            this.lblGrandTotalValue.Format = "N2";
            this.errProvider.SetIconAlignment(this.lblGrandTotalValue, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGrandTotalValue.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblGrandTotalValue, ((int)(resources.GetObject("lblGrandTotalValue.IconPadding"))));
            this.lblGrandTotalValue.Name = "lblGrandTotalValue";
            this.lblGrandTotalValue.RequiredField = false;
            this.lblGrandTotalValue.UseCompatibleTextRendering = true;
            this.lblGrandTotalValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblGrandTotal
            // 
            resources.ApplyResources(this.lblGrandTotal, "lblGrandTotal");
            this.lblGrandTotal.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.lblGrandTotal, resources.GetString("lblGrandTotal.Error"));
            this.errProvider.SetIconAlignment(this.lblGrandTotal, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGrandTotal.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblGrandTotal, ((int)(resources.GetObject("lblGrandTotal.IconPadding"))));
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.RequiredField = false;
            // 
            // lblComments
            // 
            resources.ApplyResources(this.lblComments, "lblComments");
            this.errProvider.SetError(this.lblComments, resources.GetString("lblComments.Error"));
            this.errProvider.SetIconAlignment(this.lblComments, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblComments.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblComments, ((int)(resources.GetObject("lblComments.IconPadding"))));
            this.lblComments.Name = "lblComments";
            this.lblComments.RequiredField = false;
            // 
            // lblEstimationVoucher
            // 
            resources.ApplyResources(this.lblEstimationVoucher, "lblEstimationVoucher");
            this.errProvider.SetError(this.lblEstimationVoucher, resources.GetString("lblEstimationVoucher.Error"));
            this.errProvider.SetIconAlignment(this.lblEstimationVoucher, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEstimationVoucher.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEstimationVoucher, ((int)(resources.GetObject("lblEstimationVoucher.IconPadding"))));
            this.lblEstimationVoucher.Name = "lblEstimationVoucher";
            this.lblEstimationVoucher.RequiredField = false;
            // 
            // lblDiscount
            // 
            resources.ApplyResources(this.lblDiscount, "lblDiscount");
            this.errProvider.SetError(this.lblDiscount, resources.GetString("lblDiscount.Error"));
            this.errProvider.SetIconAlignment(this.lblDiscount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDiscount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDiscount, ((int)(resources.GetObject("lblDiscount.IconPadding"))));
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.RequiredField = false;
            // 
            // lblQuotedAmount
            // 
            resources.ApplyResources(this.lblQuotedAmount, "lblQuotedAmount");
            this.errProvider.SetError(this.lblQuotedAmount, resources.GetString("lblQuotedAmount.Error"));
            this.errProvider.SetIconAlignment(this.lblQuotedAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblQuotedAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblQuotedAmount, ((int)(resources.GetObject("lblQuotedAmount.IconPadding"))));
            this.lblQuotedAmount.Name = "lblQuotedAmount";
            this.lblQuotedAmount.RequiredField = false;
            // 
            // txtCommments
            // 
            resources.ApplyResources(this.txtCommments, "txtCommments");
            this.txtCommments.BackColor = System.Drawing.SystemColors.Window;
            this.txtCommments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtCommments, resources.GetString("txtCommments.Error"));
            this.txtCommments.Format = null;
            this.errProvider.SetIconAlignment(this.txtCommments, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCommments.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCommments, ((int)(resources.GetObject("txtCommments.IconPadding"))));
            this.txtCommments.isAllowNegative = false;
            this.txtCommments.isAllowSpecialChar = false;
            this.txtCommments.isNumbersOnly = false;
            this.txtCommments.isNumeric = false;
            this.txtCommments.isTouchable = false;
            this.txtCommments.Name = "txtCommments";
            this.txtCommments.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtSalesEstimation
            // 
            this.txtSalesEstimation.AcceptsReturn = true;
            resources.ApplyResources(this.txtSalesEstimation, "txtSalesEstimation");
            this.txtSalesEstimation.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesEstimation.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtSalesEstimation, resources.GetString("txtSalesEstimation.Error"));
            this.txtSalesEstimation.Format = null;
            this.errProvider.SetIconAlignment(this.txtSalesEstimation, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSalesEstimation.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtSalesEstimation, ((int)(resources.GetObject("txtSalesEstimation.IconPadding"))));
            this.txtSalesEstimation.isAllowNegative = false;
            this.txtSalesEstimation.isAllowSpecialChar = false;
            this.txtSalesEstimation.isNumbersOnly = false;
            this.txtSalesEstimation.isNumeric = false;
            this.txtSalesEstimation.isTouchable = false;
            this.txtSalesEstimation.Name = "txtSalesEstimation";
            this.txtSalesEstimation.ReadOnly = true;
            this.txtSalesEstimation.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtDiscount
            // 
            this.txtDiscount.AcceptsReturn = true;
            resources.ApplyResources(this.txtDiscount, "txtDiscount");
            this.txtDiscount.BackColor = System.Drawing.SystemColors.Window;
            this.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtDiscount, resources.GetString("txtDiscount.Error"));
            this.txtDiscount.Format = null;
            this.errProvider.SetIconAlignment(this.txtDiscount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDiscount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtDiscount, ((int)(resources.GetObject("txtDiscount.IconPadding"))));
            this.txtDiscount.isAllowNegative = false;
            this.txtDiscount.isAllowSpecialChar = false;
            this.txtDiscount.isNumbersOnly = false;
            this.txtDiscount.isNumeric = true;
            this.txtDiscount.isTouchable = false;
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.ReadOnly = true;
            this.txtDiscount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtQuotedAmount
            // 
            this.txtQuotedAmount.AcceptsReturn = true;
            resources.ApplyResources(this.txtQuotedAmount, "txtQuotedAmount");
            this.txtQuotedAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtQuotedAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtQuotedAmount, resources.GetString("txtQuotedAmount.Error"));
            this.txtQuotedAmount.Format = null;
            this.errProvider.SetIconAlignment(this.txtQuotedAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtQuotedAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtQuotedAmount, ((int)(resources.GetObject("txtQuotedAmount.IconPadding"))));
            this.txtQuotedAmount.isAllowNegative = false;
            this.txtQuotedAmount.isAllowSpecialChar = false;
            this.txtQuotedAmount.isNumbersOnly = false;
            this.txtQuotedAmount.isNumeric = true;
            this.txtQuotedAmount.isTouchable = false;
            this.txtQuotedAmount.Name = "txtQuotedAmount";
            this.txtQuotedAmount.ReadOnly = true;
            this.txtQuotedAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblAgent
            // 
            resources.ApplyResources(this.lblAgent, "lblAgent");
            this.errProvider.SetError(this.lblAgent, resources.GetString("lblAgent.Error"));
            this.errProvider.SetIconAlignment(this.lblAgent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAgent.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAgent, ((int)(resources.GetObject("lblAgent.IconPadding"))));
            this.lblAgent.Name = "lblAgent";
            this.lblAgent.RequiredField = false;
            // 
            // cmbAgent
            // 
            resources.ApplyResources(this.cmbAgent, "cmbAgent");
            this.cmbAgent.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAgent.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAgent.DropDownHeight = 300;
            this.cmbAgent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbAgent, resources.GetString("cmbAgent.Error"));
            this.cmbAgent.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAgent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAgent.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAgent, ((int)(resources.GetObject("cmbAgent.IconPadding"))));
            this.cmbAgent.Name = "cmbAgent";
            // 
            // atDealInfo
            // 
            resources.ApplyResources(this.atDealInfo, "atDealInfo");
            this.atDealInfo.DealMode = "..";
            this.atDealInfo.DealName = "Deal Name";
            this.atDealInfo.DealRating = 0;
            this.atDealInfo.DealSource = "..";
            this.atDealInfo.DealStage = "..";
            this.atDealInfo.DealStatus = "..";
            this.errProvider.SetError(this.atDealInfo, resources.GetString("atDealInfo.Error"));
            this.errProvider.SetIconAlignment(this.atDealInfo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atDealInfo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atDealInfo, ((int)(resources.GetObject("atDealInfo.IconPadding"))));
            this.atDealInfo.MobileNo = "..";
            this.atDealInfo.Name = "atDealInfo";
            // 
            // btnNewSalesEstimation
            // 
            resources.ApplyResources(this.btnNewSalesEstimation, "btnNewSalesEstimation");
            this.btnNewSalesEstimation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnNewSalesEstimation, resources.GetString("btnNewSalesEstimation.Error"));
            this.btnNewSalesEstimation.FlatAppearance.BorderSize = 0;
            this.btnNewSalesEstimation.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnNewSalesEstimation, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnNewSalesEstimation.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnNewSalesEstimation, ((int)(resources.GetObject("btnNewSalesEstimation.IconPadding"))));
            this.btnNewSalesEstimation.Name = "btnNewSalesEstimation";
            this.btnNewSalesEstimation.UseVisualStyleBackColor = false;
            this.btnNewSalesEstimation.Click += new System.EventHandler(this.btnNewSalesEstimation_Click);
            // 
            // dgProductDetails
            // 
            resources.ApplyResources(this.dgProductDetails, "dgProductDetails");
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgProductDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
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
            this.Col_Name,
            this.Col_Qty,
            this.Col_ItemNote});
            this.dgProductDetails.EnableHeadersVisualStyles = false;
            this.dgProductDetails.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgProductDetails, resources.GetString("dgProductDetails.Error"));
            this.errProvider.SetIconAlignment(this.dgProductDetails, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgProductDetails.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgProductDetails, ((int)(resources.GetObject("dgProductDetails.IconPadding"))));
            this.dgProductDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgProductDetails.Name = "dgProductDetails";
            this.dgProductDetails.sGridID = null;
            // 
            // lblCustomer
            // 
            resources.ApplyResources(this.lblCustomer, "lblCustomer");
            this.errProvider.SetError(this.lblCustomer, resources.GetString("lblCustomer.Error"));
            this.errProvider.SetIconAlignment(this.lblCustomer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCustomer.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCustomer, ((int)(resources.GetObject("lblCustomer.IconPadding"))));
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.RequiredField = false;
            // 
            // txtCustomer
            // 
            resources.ApplyResources(this.txtCustomer, "txtCustomer");
            this.txtCustomer.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtCustomer, resources.GetString("txtCustomer.Error"));
            this.txtCustomer.Format = null;
            this.errProvider.SetIconAlignment(this.txtCustomer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCustomer.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCustomer, ((int)(resources.GetObject("txtCustomer.IconPadding"))));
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
            this.errProvider.SetError(this.lblDealVoucherNo, resources.GetString("lblDealVoucherNo.Error"));
            this.errProvider.SetIconAlignment(this.lblDealVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDealVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDealVoucherNo, ((int)(resources.GetObject("lblDealVoucherNo.IconPadding"))));
            this.lblDealVoucherNo.Name = "lblDealVoucherNo";
            this.lblDealVoucherNo.RequiredField = false;
            // 
            // txtDealVoucherNo
            // 
            this.txtDealVoucherNo.AcceptsReturn = true;
            resources.ApplyResources(this.txtDealVoucherNo, "txtDealVoucherNo");
            this.txtDealVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtDealVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtDealVoucherNo, resources.GetString("txtDealVoucherNo.Error"));
            this.txtDealVoucherNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtDealVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDealVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtDealVoucherNo, ((int)(resources.GetObject("txtDealVoucherNo.IconPadding"))));
            this.txtDealVoucherNo.isAllowNegative = false;
            this.txtDealVoucherNo.isAllowSpecialChar = false;
            this.txtDealVoucherNo.isNumbersOnly = false;
            this.txtDealVoucherNo.isNumeric = false;
            this.txtDealVoucherNo.isTouchable = false;
            this.txtDealVoucherNo.Name = "txtDealVoucherNo";
            this.txtDealVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDealVoucherNo.Enter += new System.EventHandler(this.txtDealVoucherNo_Enter);
            this.txtDealVoucherNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDealVoucherNo_KeyPress);
            this.txtDealVoucherNo.Leave += new System.EventHandler(this.txtDealVoucherNo_Leave);
            this.txtDealVoucherNo.MouseEnter += new System.EventHandler(this.txtDealVoucherNo_MouseEnter);
            this.txtDealVoucherNo.MouseLeave += new System.EventHandler(this.txtDealVoucherNo_MouseLeave);
            // 
            // lblDealName
            // 
            resources.ApplyResources(this.lblDealName, "lblDealName");
            this.errProvider.SetError(this.lblDealName, resources.GetString("lblDealName.Error"));
            this.errProvider.SetIconAlignment(this.lblDealName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDealName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDealName, ((int)(resources.GetObject("lblDealName.IconPadding"))));
            this.lblDealName.Name = "lblDealName";
            this.lblDealName.RequiredField = false;
            // 
            // txtDealName
            // 
            resources.ApplyResources(this.txtDealName, "txtDealName");
            this.txtDealName.BackColor = System.Drawing.SystemColors.Window;
            this.txtDealName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtDealName, resources.GetString("txtDealName.Error"));
            this.txtDealName.Format = null;
            this.errProvider.SetIconAlignment(this.txtDealName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDealName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtDealName, ((int)(resources.GetObject("txtDealName.IconPadding"))));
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
            this.errProvider.SetError(this.lblMandatory1, resources.GetString("lblMandatory1.Error"));
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory1, ((int)(resources.GetObject("lblMandatory1.IconPadding"))));
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // lblCancelStatus
            // 
            resources.ApplyResources(this.lblCancelStatus, "lblCancelStatus");
            this.lblCancelStatus.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.lblCancelStatus, resources.GetString("lblCancelStatus.Error"));
            this.lblCancelStatus.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblCancelStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCancelStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCancelStatus, ((int)(resources.GetObject("lblCancelStatus.IconPadding"))));
            this.lblCancelStatus.Name = "lblCancelStatus";
            // 
            // Col_SlNo
            // 
            this.Col_SlNo.DataPropertyName = "SlNo";
            resources.ApplyResources(this.Col_SlNo, "Col_SlNo");
            this.Col_SlNo.Name = "Col_SlNo";
            this.Col_SlNo.ReadOnly = true;
            // 
            // Col_Name
            // 
            this.Col_Name.DataPropertyName = "Name";
            resources.ApplyResources(this.Col_Name, "Col_Name");
            this.Col_Name.Name = "Col_Name";
            this.Col_Name.ReadOnly = true;
            // 
            // Col_Qty
            // 
            this.Col_Qty.DataPropertyName = "Qty";
            resources.ApplyResources(this.Col_Qty, "Col_Qty");
            this.Col_Qty.Name = "Col_Qty";
            this.Col_Qty.ReadOnly = true;
            // 
            // Col_ItemNote
            // 
            this.Col_ItemNote.DataPropertyName = "ItemNote";
            resources.ApplyResources(this.Col_ItemNote, "Col_ItemNote");
            this.Col_ItemNote.Name = "Col_ItemNote";
            this.Col_ItemNote.ReadOnly = true;
            // 
            // frmSalesEstimation
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmSalesEstimation";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.frmSalesEstimation_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.frmSalesEstimation_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.frmSalesEstimation_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.frmSalesEstimation_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.frmSalesEstimation_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.frmSalesEstimation_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.frmSalesEstimation_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.frmSalesEstimation_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.frmSalesEstimation_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmSalesEstimation_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.frmSalesEstimation_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.frmSalesEstimation_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.frmSalesEstimation_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgProductDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindProductDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGridView dgProductDetails;
        private User_Controls.atDealInfo atDealInfo;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atLabel lblDealVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtDealVoucherNo;
        private System.Windows.Forms.Label lblCancelStatus;
        private atACCFramework.UserControls.atLabel lblDealName;
        private atACCFramework.UserControls.TextBoxExt txtDealName;
        private System.Windows.Forms.Label lblMandatory1;
        private atACCFramework.UserControls.atButton btnNewSalesEstimation;
        private System.Windows.Forms.BindingSource bindProductDetails;
        private atACCFramework.UserControls.atLabel lblAgent;
        private atACCFramework.UserControls.ComboBoxExt cmbAgent;
        private atACCFramework.UserControls.TextBoxExt txtQuotedAmount;
        private atACCFramework.UserControls.TextBoxExt txtDiscount;
        private atACCFramework.UserControls.TextBoxExt txtSalesEstimation;
        private atACCFramework.UserControls.TextBoxExt txtCommments;
        private atACCFramework.UserControls.atLabel lblComments;
        private atACCFramework.UserControls.atLabel lblEstimationVoucher;
        private atACCFramework.UserControls.atLabel lblDiscount;
        private atACCFramework.UserControls.atLabel lblQuotedAmount;
        private atACCFramework.UserControls.atNumericLabel lblCountofEstimationValue;
        private atACCFramework.UserControls.atLabel lblCountofEstimation;
        private atACCFramework.UserControls.atNumericLabel lblGrandTotalValue;
        private atACCFramework.UserControls.atLabel lblGrandTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ItemNote;
    }
}