namespace atACC.ANI.Transactions
{
    partial class POSView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(POSView));
            this.tmrGrandTotal = new System.Windows.Forms.Timer(this.components);
            this.spPort = new System.IO.Ports.SerialPort(this.components);
            this.errPvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.tmrDateTime = new System.Windows.Forms.Timer(this.components);
            this.tmrHolded = new System.Windows.Forms.Timer(this.components);
            this.bindDTL = new System.Windows.Forms.BindingSource(this.components);
            this.pnlSearch = new atACCFramework.UserControls.atPanel2();
            this.chkDateLock = new atACCFramework.UserControls.atCheckBox();
            this.btnTable = new System.Windows.Forms.Button();
            this.chkPrintWhileSaving = new atACCFramework.UserControls.atCheckBox();
            this.txtExRate = new atACCFramework.UserControls.TextBoxExt();
            this.btnCurrency = new System.Windows.Forms.Button();
            this.btnSeperator10 = new System.Windows.Forms.Button();
            this.txtPartyName = new atACCFramework.UserControls.TextBoxExt();
            this.dtVoucherDate = new System.Windows.Forms.DateTimePicker();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.btnSalesType = new System.Windows.Forms.Button();
            this.btnDepo = new System.Windows.Forms.Button();
            this.btnSalesMan = new System.Windows.Forms.Button();
            this.btnLookup = new System.Windows.Forms.Button();
            this.txtMobileNo = new atACCFramework.UserControls.TextBoxExt();
            this.btnCustomer = new System.Windows.Forms.Button();
            this.txtBarcode = new atACCFramework.UserControls.TextBoxExt();
            this.btnPanelDown = new System.Windows.Forms.Button();
            this.btnPanelUp = new System.Windows.Forms.Button();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.pnlMain = new atACCFramework.UserControls.atPanel2();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.pnlFooeterDet = new atACCFramework.UserControls.atPanel2();
            this.pnlDiscountVoucher = new System.Windows.Forms.Panel();
            this.ctrlDiscountVoucher = new atACC.ANI.Transactions.DiscountVoucherControl();
            this.lblAuto = new System.Windows.Forms.Label();
            this.pnlProductDetails = new System.Windows.Forms.Panel();
            this.lblMinSalesRateProfit = new atACCFramework.UserControls.atNumericLabel();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.lblMinSalesRate = new atACCFramework.UserControls.atNumericLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.lblPurchaseRate = new atACCFramework.UserControls.atNumericLabel();
            this.lblPurchaseRateCap = new atACCFramework.UserControls.atLabel();
            this.btnProductDetClose = new atACCFramework.UserControls.atButton();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.lblGrossAmountCap = new System.Windows.Forms.Label();
            this.lblRoundoff = new atACCFramework.UserControls.atNumericLabel();
            this.lblTotalQty = new atACCFramework.UserControls.atNumericLabel();
            this.lblTotTax = new atACCFramework.UserControls.atNumericLabel();
            this.lblTotDiscount = new atACCFramework.UserControls.atNumericLabel();
            this.lblGross = new atACCFramework.UserControls.atNumericLabel();
            this.lblGrandAmount = new atACCFramework.UserControls.atNumericLabel();
            this.txtRedeemPoints = new atACCFramework.UserControls.TextBoxExt();
            this.txtAddnlRoundoff = new atACCFramework.UserControls.TextBoxExt();
            this.lblAddnlDiscountPercCap = new System.Windows.Forms.Label();
            this.txtAddDisc = new atACCFramework.UserControls.TextBoxExt();
            this.txtAddDiscPerc = new atACCFramework.UserControls.TextBoxExt();
            this.lblRedeedmPoints = new System.Windows.Forms.Label();
            this.lblRoundOffCap = new System.Windows.Forms.Label();
            this.lblTotalQtyCap = new System.Windows.Forms.Label();
            this.lblAddlRoundOff = new System.Windows.Forms.Label();
            this.lblAddDiscCap = new System.Windows.Forms.Label();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblTotalDiscountCap = new System.Windows.Forms.Label();
            this.lblTotalTaxCap = new System.Windows.Forms.Label();
            this.pnlGrid = new atACCFramework.UserControls.atPanel2();
            this.pnlLoyaltyDetails = new atACCFramework.UserControls.atPanel2();
            this.btnLoyaltyClose = new atACCFramework.UserControls.atButton();
            this.lblLoyaltyDiscountPercentage = new atACCFramework.UserControls.atNumericLabel();
            this.lblDiscountPerc = new atACCFramework.UserControls.atLabel();
            this.lblLoyaltyDiscount = new atACCFramework.UserControls.atNumericLabel();
            this.lblDiscount = new atACCFramework.UserControls.atLabel();
            this.lblPreviousBillPoints = new atACCFramework.UserControls.atNumericLabel();
            this.lblAvailablePoints = new atACCFramework.UserControls.atLabel();
            this.lblCurrentBillPoints = new atACCFramework.UserControls.atNumericLabel();
            this.lblPointsofCurrentBill = new atACCFramework.UserControls.atLabel();
            this.lblLoyaltyCap = new atACCFramework.UserControls.atLabel();
            this.dgItems = new System.Windows.Forms.DataGridView();
            this.colslno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colpcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colpname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Batch = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colUserType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFreeQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiscount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVAT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlPlusBar = new atACCFramework.UserControls.atPanel2();
            this.button2 = new System.Windows.Forms.Button();
            this.btnToggleQty = new System.Windows.Forms.Button();
            this.btnLanguage = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnReturnMode = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnItemSearch = new System.Windows.Forms.Button();
            this.button67 = new System.Windows.Forms.Button();
            this.btnTouchableProductList = new System.Windows.Forms.Button();
            this.button60 = new System.Windows.Forms.Button();
            this.button66 = new System.Windows.Forms.Button();
            this.button65 = new System.Windows.Forms.Button();
            this.button64 = new System.Windows.Forms.Button();
            this.btnRemoveRow = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnMinus = new System.Windows.Forms.Button();
            this.btnPlus = new System.Windows.Forms.Button();
            this.pnlKeysContain = new atACCFramework.UserControls.atPanel2();
            this.numkeypad = new atACCFramework.UserControls.NumKeyBoardPOS();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCardPay = new System.Windows.Forms.Button();
            this.btnCashPay = new System.Windows.Forms.Button();
            this.pnlOptions = new atACCFramework.UserControls.atPanel2();
            this.pnlMoreOptFavourite = new atACCFramework.UserControls.atPanel2();
            this.btnFavourite = new System.Windows.Forms.Button();
            this.pnlSelected2 = new atACCFramework.UserControls.atGradientPanel();
            this.button38 = new System.Windows.Forms.Button();
            this.btnMoreOptions = new System.Windows.Forms.Button();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabMoreOptions = new System.Windows.Forms.TabPage();
            this.paggedMoreOptions = new atACCFramework.UserControls.PaggedPannel();
            this.tabFavourite = new System.Windows.Forms.TabPage();
            this.flowfavouriteitems = new atACCFramework.UserControls.atFlowLayoutPanel();
            this.pnlFooter = new atACCFramework.UserControls.atPanel2();
            this.lblTable = new System.Windows.Forms.Label();
            this.lblTableCap = new System.Windows.Forms.Label();
            this.lblPartyBalance = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblsalestype = new System.Windows.Forms.Label();
            this.lblTypeCap = new System.Windows.Forms.Label();
            this.lblcurrentdatetime = new System.Windows.Forms.Label();
            this.lbluser = new System.Windows.Forms.Label();
            this.lblUserCaption = new System.Windows.Forms.Label();
            this.lbldepo = new System.Windows.Forms.Label();
            this.lblDepotName = new System.Windows.Forms.Label();
            this.pnlHeader = new atACCFramework.UserControls.atPanel2();
            this.lblHoldMsg = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblHoldStatus = new System.Windows.Forms.Label();
            this.lblReturnMode = new System.Windows.Forms.Label();
            this.button63 = new System.Windows.Forms.Button();
            this.pnlSelected1 = new atACCFramework.UserControls.atGradientPanel();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.button28 = new System.Windows.Forms.Button();
            this.btnPageAdd = new System.Windows.Forms.Button();
            this.btnPage2 = new System.Windows.Forms.Button();
            this.btnPage1 = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnDiscountClose = new atACCFramework.UserControls.atButton();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.errPvdr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDTL)).BeginInit();
            this.pnlSearch.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.pnlFooeterDet.SuspendLayout();
            this.pnlDiscountVoucher.SuspendLayout();
            this.pnlProductDetails.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            this.pnlLoyaltyDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).BeginInit();
            this.pnlPlusBar.SuspendLayout();
            this.pnlKeysContain.SuspendLayout();
            this.pnlOptions.SuspendLayout();
            this.pnlMoreOptFavourite.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabMoreOptions.SuspendLayout();
            this.tabFavourite.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // tmrGrandTotal
            // 
            this.tmrGrandTotal.Interval = 500;
            this.tmrGrandTotal.Tick += new System.EventHandler(this.tmrGrandTotal_Tick);
            // 
            // errPvdr
            // 
            this.errPvdr.ContainerControl = this;
            // 
            // tmrDateTime
            // 
            this.tmrDateTime.Enabled = true;
            this.tmrDateTime.Interval = 1000;
            this.tmrDateTime.Tick += new System.EventHandler(this.tmrDateTime_Tick);
            // 
            // tmrHolded
            // 
            this.tmrHolded.Interval = 500;
            this.tmrHolded.Tick += new System.EventHandler(this.tmrHolded_Tick);
            // 
            // bindDTL
            // 
            this.bindDTL.AllowNew = false;
            // 
            // pnlSearch
            // 
            resources.ApplyResources(this.pnlSearch, "pnlSearch");
            this.pnlSearch.BackColor = System.Drawing.Color.White;
            this.pnlSearch.Controls.Add(this.chkDateLock);
            this.pnlSearch.Controls.Add(this.btnTable);
            this.pnlSearch.Controls.Add(this.chkPrintWhileSaving);
            this.pnlSearch.Controls.Add(this.txtExRate);
            this.pnlSearch.Controls.Add(this.btnCurrency);
            this.pnlSearch.Controls.Add(this.btnSeperator10);
            this.pnlSearch.Controls.Add(this.txtPartyName);
            this.pnlSearch.Controls.Add(this.dtVoucherDate);
            this.pnlSearch.Controls.Add(this.txtVoucherNo);
            this.pnlSearch.Controls.Add(this.btnSalesType);
            this.pnlSearch.Controls.Add(this.btnDepo);
            this.pnlSearch.Controls.Add(this.btnSalesMan);
            this.pnlSearch.Controls.Add(this.btnLookup);
            this.pnlSearch.Controls.Add(this.txtMobileNo);
            this.pnlSearch.Controls.Add(this.btnCustomer);
            this.pnlSearch.Controls.Add(this.txtBarcode);
            this.pnlSearch.Controls.Add(this.btnPanelDown);
            this.pnlSearch.Controls.Add(this.btnPanelUp);
            this.pnlSearch.Controls.Add(this.txtRemarks);
            this.pnlSearch.Name = "pnlSearch";
            // 
            // chkDateLock
            // 
            resources.ApplyResources(this.chkDateLock, "chkDateLock");
            this.chkDateLock.Name = "chkDateLock";
            this.chkDateLock.UseVisualStyleBackColor = true;
            this.chkDateLock.CheckedChanged += new System.EventHandler(this.chkDateLock_CheckedChanged);
            // 
            // btnTable
            // 
            this.btnTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnTable.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnTable.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnTable, "btnTable");
            this.btnTable.ForeColor = System.Drawing.Color.White;
            this.btnTable.Name = "btnTable";
            this.btnTable.UseVisualStyleBackColor = false;
            this.btnTable.Click += new System.EventHandler(this.btnTable_Click);
            // 
            // chkPrintWhileSaving
            // 
            resources.ApplyResources(this.chkPrintWhileSaving, "chkPrintWhileSaving");
            this.chkPrintWhileSaving.Name = "chkPrintWhileSaving";
            this.chkPrintWhileSaving.UseVisualStyleBackColor = true;
            // 
            // txtExRate
            // 
            this.txtExRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtExRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtExRate, "txtExRate");
            this.txtExRate.Format = null;
            this.txtExRate.isAllowNegative = false;
            this.txtExRate.isAllowSpecialChar = false;
            this.txtExRate.isNumbersOnly = false;
            this.txtExRate.isNumeric = true;
            this.txtExRate.isReverseSign = false;
            this.txtExRate.isTouchable = true;
            this.txtExRate.Name = "txtExRate";
            this.txtExRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtExRate.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtExRate.Enter += new System.EventHandler(this.txtExRate_Enter);
            this.txtExRate.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtExRate_KeyUp);
            // 
            // btnCurrency
            // 
            this.btnCurrency.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnCurrency.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnCurrency.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCurrency, "btnCurrency");
            this.btnCurrency.ForeColor = System.Drawing.Color.White;
            this.btnCurrency.Name = "btnCurrency";
            this.btnCurrency.UseVisualStyleBackColor = false;
            this.btnCurrency.TextChanged += new System.EventHandler(this.btn_TextChanged);
            this.btnCurrency.Click += new System.EventHandler(this.btnCurrency_Click);
            // 
            // btnSeperator10
            // 
            this.btnSeperator10.BackColor = System.Drawing.Color.DarkGray;
            this.btnSeperator10.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator10.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator10, "btnSeperator10");
            this.btnSeperator10.Name = "btnSeperator10";
            this.btnSeperator10.UseVisualStyleBackColor = false;
            this.btnSeperator10.Click += new System.EventHandler(this.btnSeperator10_Click);
            // 
            // txtPartyName
            // 
            this.txtPartyName.BackColor = System.Drawing.SystemColors.Window;
            this.txtPartyName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtPartyName, "txtPartyName");
            this.txtPartyName.ForeColor = System.Drawing.Color.Gray;
            this.txtPartyName.Format = null;
            this.txtPartyName.isAllowNegative = false;
            this.txtPartyName.isAllowSpecialChar = false;
            this.txtPartyName.isNumbersOnly = false;
            this.txtPartyName.isNumeric = false;
            this.txtPartyName.isReverseSign = false;
            this.txtPartyName.isTouchable = true;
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
            // 
            // dtVoucherDate
            // 
            resources.ApplyResources(this.dtVoucherDate, "dtVoucherDate");
            this.dtVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtVoucherDate.Name = "dtVoucherDate";
            this.dtVoucherDate.ValueChanged += new System.EventHandler(this.dtVoucherDate_ValueChanged);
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
            // btnSalesType
            // 
            this.btnSalesType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnSalesType.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSalesType.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSalesType, "btnSalesType");
            this.btnSalesType.ForeColor = System.Drawing.Color.White;
            this.btnSalesType.Name = "btnSalesType";
            this.btnSalesType.UseVisualStyleBackColor = false;
            this.btnSalesType.TextChanged += new System.EventHandler(this.btn_TextChanged);
            this.btnSalesType.Click += new System.EventHandler(this.btnSalesType_Click);
            // 
            // btnDepo
            // 
            this.btnDepo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnDepo.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnDepo.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDepo, "btnDepo");
            this.btnDepo.ForeColor = System.Drawing.Color.White;
            this.btnDepo.Name = "btnDepo";
            this.btnDepo.UseVisualStyleBackColor = false;
            this.btnDepo.TextChanged += new System.EventHandler(this.btn_TextChanged);
            this.btnDepo.Click += new System.EventHandler(this.btnDepo_Click);
            // 
            // btnSalesMan
            // 
            this.btnSalesMan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnSalesMan.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSalesMan.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSalesMan, "btnSalesMan");
            this.btnSalesMan.ForeColor = System.Drawing.Color.White;
            this.btnSalesMan.Name = "btnSalesMan";
            this.btnSalesMan.UseVisualStyleBackColor = false;
            this.btnSalesMan.TextChanged += new System.EventHandler(this.btn_TextChanged);
            this.btnSalesMan.Click += new System.EventHandler(this.btnSalesMan_Click);
            // 
            // btnLookup
            // 
            this.btnLookup.BackColor = System.Drawing.Color.White;
            this.btnLookup.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            resources.ApplyResources(this.btnLookup, "btnLookup");
            this.btnLookup.ForeColor = System.Drawing.Color.DimGray;
            this.btnLookup.Name = "btnLookup";
            this.btnLookup.UseVisualStyleBackColor = false;
            this.btnLookup.Click += new System.EventHandler(this.btnLookup_Click);
            // 
            // txtMobileNo
            // 
            this.txtMobileNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtMobileNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtMobileNo, "txtMobileNo");
            this.txtMobileNo.ForeColor = System.Drawing.Color.Gray;
            this.txtMobileNo.Format = null;
            this.txtMobileNo.isAllowNegative = false;
            this.txtMobileNo.isAllowSpecialChar = false;
            this.txtMobileNo.isNumbersOnly = false;
            this.txtMobileNo.isNumeric = false;
            this.txtMobileNo.isReverseSign = false;
            this.txtMobileNo.isTouchable = false;
            this.txtMobileNo.Name = "txtMobileNo";
            this.txtMobileNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtMobileNo.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtMobileNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMobileNo_KeyPress);
            this.txtMobileNo.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtMobileNo_KeyUp);
            // 
            // btnCustomer
            // 
            this.btnCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnCustomer.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnCustomer.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCustomer, "btnCustomer");
            this.btnCustomer.ForeColor = System.Drawing.Color.White;
            this.btnCustomer.Name = "btnCustomer";
            this.btnCustomer.UseVisualStyleBackColor = false;
            this.btnCustomer.TextChanged += new System.EventHandler(this.btn_TextChanged);
            this.btnCustomer.Click += new System.EventHandler(this.btnCustomer_Click);
            // 
            // txtBarcode
            // 
            this.txtBarcode.BackColor = System.Drawing.SystemColors.Window;
            this.txtBarcode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtBarcode, "txtBarcode");
            this.txtBarcode.ForeColor = System.Drawing.Color.Gray;
            this.txtBarcode.Format = null;
            this.txtBarcode.isAllowNegative = false;
            this.txtBarcode.isAllowSpecialChar = false;
            this.txtBarcode.isNumbersOnly = false;
            this.txtBarcode.isNumeric = false;
            this.txtBarcode.isReverseSign = false;
            this.txtBarcode.isTouchable = true;
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtBarcode.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);
            this.txtBarcode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBarcode_KeyPress);
            this.txtBarcode.ImeModeChanged += new System.EventHandler(this.txtBarcode_ImeModeChanged);
            // 
            // btnPanelDown
            // 
            resources.ApplyResources(this.btnPanelDown, "btnPanelDown");
            this.btnPanelDown.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnPanelDown.FlatAppearance.BorderSize = 0;
            this.btnPanelDown.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnPanelDown.ForeColor = System.Drawing.Color.White;
            this.btnPanelDown.Name = "btnPanelDown";
            this.btnPanelDown.TabStop = false;
            this.btnPanelDown.UseVisualStyleBackColor = true;
            this.btnPanelDown.Click += new System.EventHandler(this.btnPanelDown_Click);
            // 
            // btnPanelUp
            // 
            resources.ApplyResources(this.btnPanelUp, "btnPanelUp");
            this.btnPanelUp.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnPanelUp.FlatAppearance.BorderSize = 0;
            this.btnPanelUp.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnPanelUp.ForeColor = System.Drawing.Color.White;
            this.btnPanelUp.Name = "btnPanelUp";
            this.btnPanelUp.TabStop = false;
            this.btnPanelUp.UseVisualStyleBackColor = true;
            this.btnPanelUp.Click += new System.EventHandler(this.btnPanelUp_Click);
            // 
            // txtRemarks
            // 
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.ForeColor = System.Drawing.Color.Gray;
            this.txtRemarks.Format = null;
            this.txtRemarks.isAllowNegative = false;
            this.txtRemarks.isAllowSpecialChar = false;
            this.txtRemarks.isNumbersOnly = false;
            this.txtRemarks.isNumeric = false;
            this.txtRemarks.isReverseSign = false;
            this.txtRemarks.isTouchable = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtRemarks.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Controls.Add(this.splitContainer1);
            this.pnlMain.Name = "pnlMain";
            // 
            // splitContainer1
            // 
            resources.ApplyResources(this.splitContainer1, "splitContainer1");
            this.splitContainer1.BackColor = System.Drawing.Color.White;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.BackColor = System.Drawing.Color.Transparent;
            this.splitContainer1.Panel1.Controls.Add(this.pnlFooeterDet);
            this.splitContainer1.Panel1.Controls.Add(this.pnlGrid);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.BackColor = System.Drawing.SystemColors.Control;
            this.splitContainer1.Panel2.Controls.Add(this.pnlKeysContain);
            this.splitContainer1.Panel2.Controls.Add(this.pnlOptions);
            // 
            // pnlFooeterDet
            // 
            resources.ApplyResources(this.pnlFooeterDet, "pnlFooeterDet");
            this.pnlFooeterDet.BackColor = System.Drawing.Color.White;
            this.pnlFooeterDet.Controls.Add(this.pnlDiscountVoucher);
            this.pnlFooeterDet.Controls.Add(this.lblAuto);
            this.pnlFooeterDet.Controls.Add(this.pnlProductDetails);
            this.pnlFooeterDet.Controls.Add(this.lblGrossAmountCap);
            this.pnlFooeterDet.Controls.Add(this.lblRoundoff);
            this.pnlFooeterDet.Controls.Add(this.lblTotalQty);
            this.pnlFooeterDet.Controls.Add(this.lblTotTax);
            this.pnlFooeterDet.Controls.Add(this.lblTotDiscount);
            this.pnlFooeterDet.Controls.Add(this.lblGross);
            this.pnlFooeterDet.Controls.Add(this.lblGrandAmount);
            this.pnlFooeterDet.Controls.Add(this.txtRedeemPoints);
            this.pnlFooeterDet.Controls.Add(this.txtAddnlRoundoff);
            this.pnlFooeterDet.Controls.Add(this.lblAddnlDiscountPercCap);
            this.pnlFooeterDet.Controls.Add(this.txtAddDisc);
            this.pnlFooeterDet.Controls.Add(this.txtAddDiscPerc);
            this.pnlFooeterDet.Controls.Add(this.lblRedeedmPoints);
            this.pnlFooeterDet.Controls.Add(this.lblRoundOffCap);
            this.pnlFooeterDet.Controls.Add(this.lblTotalQtyCap);
            this.pnlFooeterDet.Controls.Add(this.lblAddlRoundOff);
            this.pnlFooeterDet.Controls.Add(this.lblAddDiscCap);
            this.pnlFooeterDet.Controls.Add(this.btnSeperator2);
            this.pnlFooeterDet.Controls.Add(this.lblTotalDiscountCap);
            this.pnlFooeterDet.Controls.Add(this.lblTotalTaxCap);
            this.pnlFooeterDet.Name = "pnlFooeterDet";
            // 
            // pnlDiscountVoucher
            // 
            this.pnlDiscountVoucher.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDiscountVoucher.Controls.Add(this.ctrlDiscountVoucher);
            resources.ApplyResources(this.pnlDiscountVoucher, "pnlDiscountVoucher");
            this.pnlDiscountVoucher.Name = "pnlDiscountVoucher";
            // 
            // ctrlDiscountVoucher
            // 
            this.ctrlDiscountVoucher.BackColor = System.Drawing.SystemColors.Window;
            this.ctrlDiscountVoucher.Discount = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.ctrlDiscountVoucher.DiscountVoucherID = 0;
            resources.ApplyResources(this.ctrlDiscountVoucher, "ctrlDiscountVoucher");
            this.ctrlDiscountVoucher.Name = "ctrlDiscountVoucher";
            this.ctrlDiscountVoucher.DiscountChanged += new System.Windows.Forms.KeyEventHandler(this.ctrlDiscountVoucher_DiscountChanged);
            this.ctrlDiscountVoucher.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ctrlDiscountVoucher_MouseDown);
            this.ctrlDiscountVoucher.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ctrlDiscountVoucher_MouseMove);
            // 
            // lblAuto
            // 
            resources.ApplyResources(this.lblAuto, "lblAuto");
            this.lblAuto.BackColor = System.Drawing.Color.Gainsboro;
            this.lblAuto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.lblAuto.Name = "lblAuto";
            this.lblAuto.Click += new System.EventHandler(this.lblAuto_Click);
            // 
            // pnlProductDetails
            // 
            this.pnlProductDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlProductDetails.Controls.Add(this.lblMinSalesRateProfit);
            this.pnlProductDetails.Controls.Add(this.atLabel3);
            this.pnlProductDetails.Controls.Add(this.lblMinSalesRate);
            this.pnlProductDetails.Controls.Add(this.atLabel2);
            this.pnlProductDetails.Controls.Add(this.lblPurchaseRate);
            this.pnlProductDetails.Controls.Add(this.lblPurchaseRateCap);
            this.pnlProductDetails.Controls.Add(this.btnProductDetClose);
            this.pnlProductDetails.Controls.Add(this.atLabel1);
            resources.ApplyResources(this.pnlProductDetails, "pnlProductDetails");
            this.pnlProductDetails.Name = "pnlProductDetails";
            // 
            // lblMinSalesRateProfit
            // 
            this.lblMinSalesRateProfit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMinSalesRateProfit.Editable = false;
            this.lblMinSalesRateProfit.Edited = false;
            resources.ApplyResources(this.lblMinSalesRateProfit, "lblMinSalesRateProfit");
            this.lblMinSalesRateProfit.ForeColor = System.Drawing.Color.Black;
            this.lblMinSalesRateProfit.Format = "N2";
            this.lblMinSalesRateProfit.Name = "lblMinSalesRateProfit";
            this.lblMinSalesRateProfit.RequiredField = false;
            this.lblMinSalesRateProfit.UseCompatibleTextRendering = true;
            this.lblMinSalesRateProfit.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Editable = false;
            this.atLabel3.Edited = false;
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // lblMinSalesRate
            // 
            this.lblMinSalesRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMinSalesRate.Editable = false;
            this.lblMinSalesRate.Edited = false;
            resources.ApplyResources(this.lblMinSalesRate, "lblMinSalesRate");
            this.lblMinSalesRate.ForeColor = System.Drawing.Color.Black;
            this.lblMinSalesRate.Format = "N2";
            this.lblMinSalesRate.Name = "lblMinSalesRate";
            this.lblMinSalesRate.RequiredField = false;
            this.lblMinSalesRate.UseCompatibleTextRendering = true;
            this.lblMinSalesRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // lblPurchaseRate
            // 
            this.lblPurchaseRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPurchaseRate.Editable = false;
            this.lblPurchaseRate.Edited = false;
            resources.ApplyResources(this.lblPurchaseRate, "lblPurchaseRate");
            this.lblPurchaseRate.ForeColor = System.Drawing.Color.Black;
            this.lblPurchaseRate.Format = "N2";
            this.lblPurchaseRate.Name = "lblPurchaseRate";
            this.lblPurchaseRate.RequiredField = false;
            this.lblPurchaseRate.UseCompatibleTextRendering = true;
            this.lblPurchaseRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblPurchaseRateCap
            // 
            resources.ApplyResources(this.lblPurchaseRateCap, "lblPurchaseRateCap");
            this.lblPurchaseRateCap.Editable = false;
            this.lblPurchaseRateCap.Edited = false;
            this.lblPurchaseRateCap.Name = "lblPurchaseRateCap";
            this.lblPurchaseRateCap.RequiredField = false;
            // 
            // btnProductDetClose
            // 
            resources.ApplyResources(this.btnProductDetClose, "btnProductDetClose");
            this.btnProductDetClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnProductDetClose.FlatAppearance.BorderSize = 0;
            this.btnProductDetClose.ForeColor = System.Drawing.Color.White;
            this.btnProductDetClose.Name = "btnProductDetClose";
            this.btnProductDetClose.UseVisualStyleBackColor = false;
            this.btnProductDetClose.Click += new System.EventHandler(this.btnProductDetClose_Click);
            // 
            // atLabel1
            // 
            this.atLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.ForeColor = System.Drawing.Color.White;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // lblGrossAmountCap
            // 
            resources.ApplyResources(this.lblGrossAmountCap, "lblGrossAmountCap");
            this.lblGrossAmountCap.ForeColor = System.Drawing.Color.Black;
            this.lblGrossAmountCap.Name = "lblGrossAmountCap";
            // 
            // lblRoundoff
            // 
            resources.ApplyResources(this.lblRoundoff, "lblRoundoff");
            this.lblRoundoff.BackColor = System.Drawing.Color.White;
            this.lblRoundoff.Editable = false;
            this.lblRoundoff.Edited = false;
            this.lblRoundoff.Format = "N2";
            this.lblRoundoff.Name = "lblRoundoff";
            this.lblRoundoff.RequiredField = false;
            this.lblRoundoff.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            this.lblRoundoff.Click += new System.EventHandler(this.lblRoundoff_Click);
            // 
            // lblTotalQty
            // 
            resources.ApplyResources(this.lblTotalQty, "lblTotalQty");
            this.lblTotalQty.BackColor = System.Drawing.Color.White;
            this.lblTotalQty.Editable = false;
            this.lblTotalQty.Edited = false;
            this.lblTotalQty.Format = "N2";
            this.lblTotalQty.Name = "lblTotalQty";
            this.lblTotalQty.RequiredField = false;
            this.lblTotalQty.Value = new decimal(new int[] {
            0,
            0,
            0,
            65536});
            // 
            // lblTotTax
            // 
            resources.ApplyResources(this.lblTotTax, "lblTotTax");
            this.lblTotTax.BackColor = System.Drawing.Color.White;
            this.lblTotTax.Editable = false;
            this.lblTotTax.Edited = false;
            this.lblTotTax.Format = "N2";
            this.lblTotTax.Name = "lblTotTax";
            this.lblTotTax.RequiredField = false;
            this.lblTotTax.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // lblTotDiscount
            // 
            resources.ApplyResources(this.lblTotDiscount, "lblTotDiscount");
            this.lblTotDiscount.BackColor = System.Drawing.Color.White;
            this.lblTotDiscount.Editable = false;
            this.lblTotDiscount.Edited = false;
            this.lblTotDiscount.Format = "N2";
            this.lblTotDiscount.Name = "lblTotDiscount";
            this.lblTotDiscount.RequiredField = false;
            this.lblTotDiscount.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // lblGross
            // 
            resources.ApplyResources(this.lblGross, "lblGross");
            this.lblGross.BackColor = System.Drawing.Color.White;
            this.lblGross.Editable = false;
            this.lblGross.Edited = false;
            this.lblGross.Format = "N2";
            this.lblGross.Name = "lblGross";
            this.lblGross.RequiredField = false;
            this.lblGross.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // lblGrandAmount
            // 
            resources.ApplyResources(this.lblGrandAmount, "lblGrandAmount");
            this.lblGrandAmount.BackColor = System.Drawing.Color.LightGray;
            this.lblGrandAmount.Editable = false;
            this.lblGrandAmount.Edited = false;
            this.lblGrandAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.lblGrandAmount.Format = "N2";
            this.lblGrandAmount.Name = "lblGrandAmount";
            this.lblGrandAmount.RequiredField = false;
            this.lblGrandAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // txtRedeemPoints
            // 
            resources.ApplyResources(this.txtRedeemPoints, "txtRedeemPoints");
            this.txtRedeemPoints.BackColor = System.Drawing.SystemColors.Window;
            this.txtRedeemPoints.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRedeemPoints.Format = null;
            this.txtRedeemPoints.isAllowNegative = false;
            this.txtRedeemPoints.isAllowSpecialChar = false;
            this.txtRedeemPoints.isNumbersOnly = false;
            this.txtRedeemPoints.isNumeric = true;
            this.txtRedeemPoints.isReverseSign = false;
            this.txtRedeemPoints.isTouchable = false;
            this.txtRedeemPoints.Name = "txtRedeemPoints";
            this.txtRedeemPoints.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtRedeemPoints.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtRedeemPoints.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRedeemPoints_KeyDown);
            this.txtRedeemPoints.Validating += new System.ComponentModel.CancelEventHandler(this.txtRedeemPoints_Validating);
            // 
            // txtAddnlRoundoff
            // 
            resources.ApplyResources(this.txtAddnlRoundoff, "txtAddnlRoundoff");
            this.txtAddnlRoundoff.BackColor = System.Drawing.SystemColors.Window;
            this.txtAddnlRoundoff.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAddnlRoundoff.Format = null;
            this.txtAddnlRoundoff.isAllowNegative = true;
            this.txtAddnlRoundoff.isAllowSpecialChar = false;
            this.txtAddnlRoundoff.isNumbersOnly = false;
            this.txtAddnlRoundoff.isNumeric = true;
            this.txtAddnlRoundoff.isReverseSign = false;
            this.txtAddnlRoundoff.isTouchable = false;
            this.txtAddnlRoundoff.Name = "txtAddnlRoundoff";
            this.txtAddnlRoundoff.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAddnlRoundoff.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAddnlRoundoff.Enter += new System.EventHandler(this.txtAddnlRoundoff_Enter);
            this.txtAddnlRoundoff.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAddnlRoundoff_KeyUp);
            this.txtAddnlRoundoff.Leave += new System.EventHandler(this.txtAddnlRoundoff_Leave);
            // 
            // lblAddnlDiscountPercCap
            // 
            resources.ApplyResources(this.lblAddnlDiscountPercCap, "lblAddnlDiscountPercCap");
            this.lblAddnlDiscountPercCap.ForeColor = System.Drawing.Color.Black;
            this.lblAddnlDiscountPercCap.Name = "lblAddnlDiscountPercCap";
            // 
            // txtAddDisc
            // 
            resources.ApplyResources(this.txtAddDisc, "txtAddDisc");
            this.txtAddDisc.BackColor = System.Drawing.SystemColors.Window;
            this.txtAddDisc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAddDisc.Format = null;
            this.txtAddDisc.isAllowNegative = false;
            this.txtAddDisc.isAllowSpecialChar = false;
            this.txtAddDisc.isNumbersOnly = false;
            this.txtAddDisc.isNumeric = true;
            this.txtAddDisc.isReverseSign = false;
            this.txtAddDisc.isTouchable = false;
            this.txtAddDisc.Name = "txtAddDisc";
            this.txtAddDisc.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAddDisc.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAddDisc.Enter += new System.EventHandler(this.txtAddDisc_Enter);
            this.txtAddDisc.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAddDisc_KeyUp);
            this.txtAddDisc.Leave += new System.EventHandler(this.txtAddDisc_Leave);
            // 
            // txtAddDiscPerc
            // 
            resources.ApplyResources(this.txtAddDiscPerc, "txtAddDiscPerc");
            this.txtAddDiscPerc.BackColor = System.Drawing.SystemColors.Window;
            this.txtAddDiscPerc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAddDiscPerc.Format = null;
            this.txtAddDiscPerc.isAllowNegative = false;
            this.txtAddDiscPerc.isAllowSpecialChar = false;
            this.txtAddDiscPerc.isNumbersOnly = false;
            this.txtAddDiscPerc.isNumeric = true;
            this.txtAddDiscPerc.isReverseSign = false;
            this.txtAddDiscPerc.isTouchable = false;
            this.txtAddDiscPerc.Name = "txtAddDiscPerc";
            this.txtAddDiscPerc.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAddDiscPerc.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAddDiscPerc.Enter += new System.EventHandler(this.txtAddDiscPerc_Enter);
            this.txtAddDiscPerc.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAddDiscPerc_KeyUp);
            this.txtAddDiscPerc.Leave += new System.EventHandler(this.txtAddDiscPerc_Leave);
            this.txtAddDiscPerc.Validating += new System.ComponentModel.CancelEventHandler(this.txtAddDiscPerc_Validating);
            // 
            // lblRedeedmPoints
            // 
            resources.ApplyResources(this.lblRedeedmPoints, "lblRedeedmPoints");
            this.lblRedeedmPoints.ForeColor = System.Drawing.Color.Black;
            this.lblRedeedmPoints.Name = "lblRedeedmPoints";
            // 
            // lblRoundOffCap
            // 
            resources.ApplyResources(this.lblRoundOffCap, "lblRoundOffCap");
            this.lblRoundOffCap.ForeColor = System.Drawing.Color.Black;
            this.lblRoundOffCap.Name = "lblRoundOffCap";
            // 
            // lblTotalQtyCap
            // 
            resources.ApplyResources(this.lblTotalQtyCap, "lblTotalQtyCap");
            this.lblTotalQtyCap.ForeColor = System.Drawing.Color.Black;
            this.lblTotalQtyCap.Name = "lblTotalQtyCap";
            // 
            // lblAddlRoundOff
            // 
            resources.ApplyResources(this.lblAddlRoundOff, "lblAddlRoundOff");
            this.lblAddlRoundOff.ForeColor = System.Drawing.Color.Black;
            this.lblAddlRoundOff.Name = "lblAddlRoundOff";
            // 
            // lblAddDiscCap
            // 
            resources.ApplyResources(this.lblAddDiscCap, "lblAddDiscCap");
            this.lblAddDiscCap.ForeColor = System.Drawing.Color.Black;
            this.lblAddDiscCap.Name = "lblAddDiscCap";
            // 
            // btnSeperator2
            // 
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = true;
            // 
            // lblTotalDiscountCap
            // 
            resources.ApplyResources(this.lblTotalDiscountCap, "lblTotalDiscountCap");
            this.lblTotalDiscountCap.ForeColor = System.Drawing.Color.Black;
            this.lblTotalDiscountCap.Name = "lblTotalDiscountCap";
            // 
            // lblTotalTaxCap
            // 
            resources.ApplyResources(this.lblTotalTaxCap, "lblTotalTaxCap");
            this.lblTotalTaxCap.ForeColor = System.Drawing.Color.Black;
            this.lblTotalTaxCap.Name = "lblTotalTaxCap";
            // 
            // pnlGrid
            // 
            resources.ApplyResources(this.pnlGrid, "pnlGrid");
            this.pnlGrid.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlGrid.Controls.Add(this.pnlLoyaltyDetails);
            this.pnlGrid.Controls.Add(this.dgItems);
            this.pnlGrid.Controls.Add(this.pnlPlusBar);
            this.pnlGrid.Name = "pnlGrid";
            // 
            // pnlLoyaltyDetails
            // 
            this.pnlLoyaltyDetails.BackColor = System.Drawing.Color.White;
            this.pnlLoyaltyDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLoyaltyDetails.Controls.Add(this.btnLoyaltyClose);
            this.pnlLoyaltyDetails.Controls.Add(this.lblLoyaltyDiscountPercentage);
            this.pnlLoyaltyDetails.Controls.Add(this.lblDiscountPerc);
            this.pnlLoyaltyDetails.Controls.Add(this.lblLoyaltyDiscount);
            this.pnlLoyaltyDetails.Controls.Add(this.lblDiscount);
            this.pnlLoyaltyDetails.Controls.Add(this.lblPreviousBillPoints);
            this.pnlLoyaltyDetails.Controls.Add(this.lblAvailablePoints);
            this.pnlLoyaltyDetails.Controls.Add(this.lblCurrentBillPoints);
            this.pnlLoyaltyDetails.Controls.Add(this.lblPointsofCurrentBill);
            this.pnlLoyaltyDetails.Controls.Add(this.lblLoyaltyCap);
            resources.ApplyResources(this.pnlLoyaltyDetails, "pnlLoyaltyDetails");
            this.pnlLoyaltyDetails.Name = "pnlLoyaltyDetails";
            // 
            // btnLoyaltyClose
            // 
            resources.ApplyResources(this.btnLoyaltyClose, "btnLoyaltyClose");
            this.btnLoyaltyClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnLoyaltyClose.FlatAppearance.BorderSize = 0;
            this.btnLoyaltyClose.ForeColor = System.Drawing.Color.White;
            this.btnLoyaltyClose.Name = "btnLoyaltyClose";
            this.btnLoyaltyClose.UseVisualStyleBackColor = false;
            this.btnLoyaltyClose.Click += new System.EventHandler(this.btnLoyaltyClose_Click);
            // 
            // lblLoyaltyDiscountPercentage
            // 
            this.lblLoyaltyDiscountPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLoyaltyDiscountPercentage.Editable = false;
            this.lblLoyaltyDiscountPercentage.Edited = false;
            resources.ApplyResources(this.lblLoyaltyDiscountPercentage, "lblLoyaltyDiscountPercentage");
            this.lblLoyaltyDiscountPercentage.ForeColor = System.Drawing.Color.Black;
            this.lblLoyaltyDiscountPercentage.Format = "N2";
            this.lblLoyaltyDiscountPercentage.Name = "lblLoyaltyDiscountPercentage";
            this.lblLoyaltyDiscountPercentage.RequiredField = false;
            this.lblLoyaltyDiscountPercentage.UseCompatibleTextRendering = true;
            this.lblLoyaltyDiscountPercentage.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.lblLoyaltyDiscountPercentage.Click += new System.EventHandler(this.lblLoyaltyDiscountPercentage_Click);
            // 
            // lblDiscountPerc
            // 
            resources.ApplyResources(this.lblDiscountPerc, "lblDiscountPerc");
            this.lblDiscountPerc.Editable = false;
            this.lblDiscountPerc.Edited = false;
            this.lblDiscountPerc.Name = "lblDiscountPerc";
            this.lblDiscountPerc.RequiredField = false;
            // 
            // lblLoyaltyDiscount
            // 
            this.lblLoyaltyDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLoyaltyDiscount.Editable = false;
            this.lblLoyaltyDiscount.Edited = false;
            resources.ApplyResources(this.lblLoyaltyDiscount, "lblLoyaltyDiscount");
            this.lblLoyaltyDiscount.ForeColor = System.Drawing.Color.Black;
            this.lblLoyaltyDiscount.Format = "N2";
            this.lblLoyaltyDiscount.Name = "lblLoyaltyDiscount";
            this.lblLoyaltyDiscount.RequiredField = false;
            this.lblLoyaltyDiscount.UseCompatibleTextRendering = true;
            this.lblLoyaltyDiscount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.lblLoyaltyDiscount.Click += new System.EventHandler(this.lblLoyaltyDiscount_Click);
            // 
            // lblDiscount
            // 
            resources.ApplyResources(this.lblDiscount, "lblDiscount");
            this.lblDiscount.Editable = false;
            this.lblDiscount.Edited = false;
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.RequiredField = false;
            // 
            // lblPreviousBillPoints
            // 
            this.lblPreviousBillPoints.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPreviousBillPoints.Editable = false;
            this.lblPreviousBillPoints.Edited = false;
            resources.ApplyResources(this.lblPreviousBillPoints, "lblPreviousBillPoints");
            this.lblPreviousBillPoints.ForeColor = System.Drawing.Color.Black;
            this.lblPreviousBillPoints.Format = "N2";
            this.lblPreviousBillPoints.Name = "lblPreviousBillPoints";
            this.lblPreviousBillPoints.RequiredField = false;
            this.lblPreviousBillPoints.UseCompatibleTextRendering = true;
            this.lblPreviousBillPoints.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblAvailablePoints
            // 
            resources.ApplyResources(this.lblAvailablePoints, "lblAvailablePoints");
            this.lblAvailablePoints.Editable = false;
            this.lblAvailablePoints.Edited = false;
            this.lblAvailablePoints.Name = "lblAvailablePoints";
            this.lblAvailablePoints.RequiredField = false;
            // 
            // lblCurrentBillPoints
            // 
            this.lblCurrentBillPoints.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCurrentBillPoints.Editable = false;
            this.lblCurrentBillPoints.Edited = false;
            resources.ApplyResources(this.lblCurrentBillPoints, "lblCurrentBillPoints");
            this.lblCurrentBillPoints.ForeColor = System.Drawing.Color.Black;
            this.lblCurrentBillPoints.Format = "N2";
            this.lblCurrentBillPoints.Name = "lblCurrentBillPoints";
            this.lblCurrentBillPoints.RequiredField = false;
            this.lblCurrentBillPoints.UseCompatibleTextRendering = true;
            this.lblCurrentBillPoints.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblPointsofCurrentBill
            // 
            resources.ApplyResources(this.lblPointsofCurrentBill, "lblPointsofCurrentBill");
            this.lblPointsofCurrentBill.Editable = false;
            this.lblPointsofCurrentBill.Edited = false;
            this.lblPointsofCurrentBill.Name = "lblPointsofCurrentBill";
            this.lblPointsofCurrentBill.RequiredField = false;
            // 
            // lblLoyaltyCap
            // 
            this.lblLoyaltyCap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            resources.ApplyResources(this.lblLoyaltyCap, "lblLoyaltyCap");
            this.lblLoyaltyCap.Editable = false;
            this.lblLoyaltyCap.Edited = false;
            this.lblLoyaltyCap.ForeColor = System.Drawing.Color.White;
            this.lblLoyaltyCap.Name = "lblLoyaltyCap";
            this.lblLoyaltyCap.RequiredField = false;
            // 
            // dgItems
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgItems.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgItems.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgItems.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgItems.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.dgItems, "dgItems");
            this.dgItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colslno,
            this.colpcode,
            this.colpname,
            this.col_Batch,
            this.colUserType,
            this.colQty,
            this.colUnit,
            this.colFreeQty,
            this.colRate,
            this.colDiscount,
            this.colCGST,
            this.colSGST,
            this.colIGST,
            this.colVAT,
            this.colNetAmount});
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Open Sans", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgItems.DefaultCellStyle = dataGridViewCellStyle13;
            this.dgItems.GridColor = System.Drawing.SystemColors.Control;
            this.dgItems.Name = "dgItems";
            this.dgItems.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgItems.RowHeadersVisible = false;
            this.dgItems.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgItems.RowTemplate.Height = 35;
            this.dgItems.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgItems_CellEndEdit);
            this.dgItems.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgItems_CellMouseDoubleClick);
            this.dgItems.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgItems_CellValidating);
            this.dgItems.CurrentCellChanged += new System.EventHandler(this.dgItems_CurrentCellChanged);
            this.dgItems.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgItems_DataError);
            this.dgItems.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgItems_EditingControlShowing);
            this.dgItems.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgItems_KeyDown);
            this.dgItems.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgItems_MouseDoubleClick);
            // 
            // colslno
            // 
            this.colslno.DataPropertyName = "SlNo";
            this.colslno.FillWeight = 30.18542F;
            resources.ApplyResources(this.colslno, "colslno");
            this.colslno.Name = "colslno";
            this.colslno.ReadOnly = true;
            // 
            // colpcode
            // 
            this.colpcode.DataPropertyName = "ProductCode";
            this.colpcode.FillWeight = 80F;
            resources.ApplyResources(this.colpcode, "colpcode");
            this.colpcode.Name = "colpcode";
            this.colpcode.ReadOnly = true;
            // 
            // colpname
            // 
            this.colpname.DataPropertyName = "ProductName";
            this.colpname.FillWeight = 174.3004F;
            resources.ApplyResources(this.colpname, "colpname");
            this.colpname.Name = "colpname";
            this.colpname.ReadOnly = true;
            // 
            // col_Batch
            // 
            this.col_Batch.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.col_Batch.DataPropertyName = "FK_BatchID";
            this.col_Batch.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            resources.ApplyResources(this.col_Batch, "col_Batch");
            this.col_Batch.Name = "col_Batch";
            this.col_Batch.ReadOnly = true;
            // 
            // colUserType
            // 
            this.colUserType.DataPropertyName = "UserType1";
            resources.ApplyResources(this.colUserType, "colUserType");
            this.colUserType.Name = "colUserType";
            this.colUserType.ReadOnly = true;
            // 
            // colQty
            // 
            this.colQty.DataPropertyName = "Qty";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colQty.DefaultCellStyle = dataGridViewCellStyle3;
            this.colQty.FillWeight = 71.59125F;
            resources.ApplyResources(this.colQty, "colQty");
            this.colQty.Name = "colQty";
            // 
            // colUnit
            // 
            this.colUnit.DataPropertyName = "UnitName";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colUnit.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.colUnit, "colUnit");
            this.colUnit.Name = "colUnit";
            this.colUnit.ReadOnly = true;
            // 
            // colFreeQty
            // 
            this.colFreeQty.DataPropertyName = "FreeQty";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colFreeQty.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.colFreeQty, "colFreeQty");
            this.colFreeQty.Name = "colFreeQty";
            // 
            // colRate
            // 
            this.colRate.DataPropertyName = "Rate";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colRate.DefaultCellStyle = dataGridViewCellStyle6;
            this.colRate.FillWeight = 97.0194F;
            resources.ApplyResources(this.colRate, "colRate");
            this.colRate.Name = "colRate";
            // 
            // colDiscount
            // 
            this.colDiscount.DataPropertyName = "SpcialDiscount";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiscount.DefaultCellStyle = dataGridViewCellStyle7;
            this.colDiscount.FillWeight = 80F;
            resources.ApplyResources(this.colDiscount, "colDiscount");
            this.colDiscount.Name = "colDiscount";
            // 
            // colCGST
            // 
            this.colCGST.DataPropertyName = "CGSTAmount";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colCGST.DefaultCellStyle = dataGridViewCellStyle8;
            resources.ApplyResources(this.colCGST, "colCGST");
            this.colCGST.Name = "colCGST";
            this.colCGST.ReadOnly = true;
            // 
            // colSGST
            // 
            this.colSGST.DataPropertyName = "SGSTAmount";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colSGST.DefaultCellStyle = dataGridViewCellStyle9;
            resources.ApplyResources(this.colSGST, "colSGST");
            this.colSGST.Name = "colSGST";
            this.colSGST.ReadOnly = true;
            // 
            // colIGST
            // 
            this.colIGST.DataPropertyName = "IGSTAmount";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colIGST.DefaultCellStyle = dataGridViewCellStyle10;
            resources.ApplyResources(this.colIGST, "colIGST");
            this.colIGST.Name = "colIGST";
            this.colIGST.ReadOnly = true;
            // 
            // colVAT
            // 
            this.colVAT.DataPropertyName = "VATAmount";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colVAT.DefaultCellStyle = dataGridViewCellStyle11;
            resources.ApplyResources(this.colVAT, "colVAT");
            this.colVAT.Name = "colVAT";
            this.colVAT.ReadOnly = true;
            // 
            // colNetAmount
            // 
            this.colNetAmount.DataPropertyName = "NetAmount";
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colNetAmount.DefaultCellStyle = dataGridViewCellStyle12;
            this.colNetAmount.FillWeight = 126.9036F;
            resources.ApplyResources(this.colNetAmount, "colNetAmount");
            this.colNetAmount.Name = "colNetAmount";
            this.colNetAmount.ReadOnly = true;
            // 
            // pnlPlusBar
            // 
            this.pnlPlusBar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlPlusBar.Controls.Add(this.button2);
            this.pnlPlusBar.Controls.Add(this.btnToggleQty);
            this.pnlPlusBar.Controls.Add(this.btnLanguage);
            this.pnlPlusBar.Controls.Add(this.button3);
            this.pnlPlusBar.Controls.Add(this.btnReturnMode);
            this.pnlPlusBar.Controls.Add(this.button1);
            this.pnlPlusBar.Controls.Add(this.btnItemSearch);
            this.pnlPlusBar.Controls.Add(this.button67);
            this.pnlPlusBar.Controls.Add(this.btnTouchableProductList);
            this.pnlPlusBar.Controls.Add(this.button60);
            this.pnlPlusBar.Controls.Add(this.button66);
            this.pnlPlusBar.Controls.Add(this.button65);
            this.pnlPlusBar.Controls.Add(this.button64);
            this.pnlPlusBar.Controls.Add(this.btnRemoveRow);
            this.pnlPlusBar.Controls.Add(this.btnSeperator0);
            this.pnlPlusBar.Controls.Add(this.btnMinus);
            this.pnlPlusBar.Controls.Add(this.btnPlus);
            resources.ApplyResources(this.pnlPlusBar, "pnlPlusBar");
            this.pnlPlusBar.Name = "pnlPlusBar";
            // 
            // button2
            // 
            resources.ApplyResources(this.button2, "button2");
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // btnToggleQty
            // 
            this.btnToggleQty.BackColor = System.Drawing.Color.White;
            this.btnToggleQty.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnToggleQty.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnToggleQty, "btnToggleQty");
            this.btnToggleQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnToggleQty.Name = "btnToggleQty";
            this.btnToggleQty.UseVisualStyleBackColor = false;
            this.btnToggleQty.Click += new System.EventHandler(this.btnToggleQty_Click);
            // 
            // btnLanguage
            // 
            this.btnLanguage.BackColor = System.Drawing.Color.White;
            this.btnLanguage.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnLanguage.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnLanguage, "btnLanguage");
            this.btnLanguage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnLanguage.Name = "btnLanguage";
            this.btnLanguage.UseVisualStyleBackColor = false;
            this.btnLanguage.Click += new System.EventHandler(this.btnLanguage_Click);
            // 
            // button3
            // 
            resources.ApplyResources(this.button3, "button3");
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.button3.Name = "button3";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // btnReturnMode
            // 
            this.btnReturnMode.BackColor = System.Drawing.Color.White;
            this.btnReturnMode.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnReturnMode.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnReturnMode, "btnReturnMode");
            this.btnReturnMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnReturnMode.Name = "btnReturnMode";
            this.btnReturnMode.UseVisualStyleBackColor = false;
            this.btnReturnMode.Click += new System.EventHandler(this.btnReturnMode_Click);
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // btnItemSearch
            // 
            this.btnItemSearch.BackColor = System.Drawing.Color.White;
            this.btnItemSearch.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnItemSearch.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnItemSearch, "btnItemSearch");
            this.btnItemSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnItemSearch.Name = "btnItemSearch";
            this.btnItemSearch.UseVisualStyleBackColor = false;
            this.btnItemSearch.Click += new System.EventHandler(this.btnItemSearch_Click);
            // 
            // button67
            // 
            resources.ApplyResources(this.button67, "button67");
            this.button67.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.button67.Name = "button67";
            this.button67.UseVisualStyleBackColor = true;
            // 
            // btnTouchableProductList
            // 
            this.btnTouchableProductList.BackColor = System.Drawing.Color.White;
            this.btnTouchableProductList.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnTouchableProductList.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnTouchableProductList, "btnTouchableProductList");
            this.btnTouchableProductList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnTouchableProductList.Name = "btnTouchableProductList";
            this.btnTouchableProductList.UseVisualStyleBackColor = false;
            this.btnTouchableProductList.Click += new System.EventHandler(this.btnTouchableProductList_Click);
            // 
            // button60
            // 
            resources.ApplyResources(this.button60, "button60");
            this.button60.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.button60.Name = "button60";
            this.button60.UseVisualStyleBackColor = true;
            // 
            // button66
            // 
            resources.ApplyResources(this.button66, "button66");
            this.button66.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.button66.Name = "button66";
            this.button66.UseVisualStyleBackColor = true;
            // 
            // button65
            // 
            resources.ApplyResources(this.button65, "button65");
            this.button65.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.button65.Name = "button65";
            this.button65.UseVisualStyleBackColor = true;
            // 
            // button64
            // 
            resources.ApplyResources(this.button64, "button64");
            this.button64.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.button64.Name = "button64";
            this.button64.UseVisualStyleBackColor = true;
            // 
            // btnRemoveRow
            // 
            this.btnRemoveRow.BackColor = System.Drawing.Color.White;
            this.btnRemoveRow.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnRemoveRow.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnRemoveRow, "btnRemoveRow");
            this.btnRemoveRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnRemoveRow.Name = "btnRemoveRow";
            this.btnRemoveRow.UseVisualStyleBackColor = false;
            this.btnRemoveRow.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = true;
            // 
            // btnMinus
            // 
            this.btnMinus.BackColor = System.Drawing.Color.White;
            this.btnMinus.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnMinus.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnMinus, "btnMinus");
            this.btnMinus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnMinus.Name = "btnMinus";
            this.btnMinus.UseVisualStyleBackColor = false;
            this.btnMinus.Click += new System.EventHandler(this.btnMinus_Click);
            // 
            // btnPlus
            // 
            this.btnPlus.BackColor = System.Drawing.Color.White;
            this.btnPlus.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnPlus.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnPlus, "btnPlus");
            this.btnPlus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnPlus.Name = "btnPlus";
            this.btnPlus.UseVisualStyleBackColor = false;
            this.btnPlus.Click += new System.EventHandler(this.btnPlus_Click);
            // 
            // pnlKeysContain
            // 
            resources.ApplyResources(this.pnlKeysContain, "pnlKeysContain");
            this.pnlKeysContain.Controls.Add(this.numkeypad);
            this.pnlKeysContain.Controls.Add(this.btnDelete);
            this.pnlKeysContain.Controls.Add(this.btnNew);
            this.pnlKeysContain.Controls.Add(this.btnPrint);
            this.pnlKeysContain.Controls.Add(this.btnSave);
            this.pnlKeysContain.Controls.Add(this.btnCardPay);
            this.pnlKeysContain.Controls.Add(this.btnCashPay);
            this.pnlKeysContain.Name = "pnlKeysContain";
            // 
            // numkeypad
            // 
            this.numkeypad.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.numkeypad, "numkeypad");
            this.numkeypad.Name = "numkeypad";
            this.numkeypad.atQtyClick += new atACCFramework.UserControls.QtyClickEventHandler(this.numKeyBoardPOS1_atQtyClick);
            this.numkeypad.atRateClick += new atACCFramework.UserControls.RateClickEventHandler(this.numKeyBoardPOS1_atRateClick);
            this.numkeypad.atEnterClick += new atACCFramework.UserControls.NumberClickEventHandler(this.numkeypad_atEnterClick);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.DimGray;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDelete, "btnDelete");
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.DimGray;
            this.btnNew.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnNew.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnNew, "btnNew");
            this.btnNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnNew.Name = "btnNew";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.DimGray;
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnPrint.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSave.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCardPay
            // 
            this.btnCardPay.BackColor = System.Drawing.Color.DimGray;
            this.btnCardPay.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnCardPay.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCardPay, "btnCardPay");
            this.btnCardPay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCardPay.Name = "btnCardPay";
            this.btnCardPay.UseVisualStyleBackColor = false;
            this.btnCardPay.Click += new System.EventHandler(this.btnCardPay_Click);
            // 
            // btnCashPay
            // 
            this.btnCashPay.BackColor = System.Drawing.Color.DimGray;
            this.btnCashPay.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnCashPay.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCashPay, "btnCashPay");
            this.btnCashPay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCashPay.Name = "btnCashPay";
            this.btnCashPay.UseVisualStyleBackColor = false;
            this.btnCashPay.Click += new System.EventHandler(this.btnCashPay_Click);
            // 
            // pnlOptions
            // 
            resources.ApplyResources(this.pnlOptions, "pnlOptions");
            this.pnlOptions.BackColor = System.Drawing.Color.White;
            this.pnlOptions.Controls.Add(this.pnlMoreOptFavourite);
            this.pnlOptions.Controls.Add(this.tabControl);
            this.pnlOptions.Name = "pnlOptions";
            // 
            // pnlMoreOptFavourite
            // 
            this.pnlMoreOptFavourite.Controls.Add(this.btnFavourite);
            this.pnlMoreOptFavourite.Controls.Add(this.pnlSelected2);
            this.pnlMoreOptFavourite.Controls.Add(this.button38);
            this.pnlMoreOptFavourite.Controls.Add(this.btnMoreOptions);
            resources.ApplyResources(this.pnlMoreOptFavourite, "pnlMoreOptFavourite");
            this.pnlMoreOptFavourite.Name = "pnlMoreOptFavourite";
            // 
            // btnFavourite
            // 
            resources.ApplyResources(this.btnFavourite, "btnFavourite");
            this.btnFavourite.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnFavourite.FlatAppearance.BorderSize = 0;
            this.btnFavourite.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnFavourite.ForeColor = System.Drawing.Color.DarkGray;
            this.btnFavourite.Name = "btnFavourite";
            this.btnFavourite.TabStop = false;
            this.btnFavourite.UseVisualStyleBackColor = true;
            this.btnFavourite.Click += new System.EventHandler(this.btnFavourite_Click);
            // 
            // pnlSelected2
            // 
            this.pnlSelected2.AllowMultiSelect = false;
            this.pnlSelected2.Angle = 110F;
            this.pnlSelected2.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlSelected2.BottomColor = System.Drawing.Color.MediumSpringGreen;
            resources.ApplyResources(this.pnlSelected2, "pnlSelected2");
            this.pnlSelected2.Name = "pnlSelected2";
            this.pnlSelected2.Selected = false;
            this.pnlSelected2.TextAdjestmentHeight = 0;
            this.pnlSelected2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlSelected2.TopColor = System.Drawing.Color.DodgerBlue;
            // 
            // button38
            // 
            resources.ApplyResources(this.button38, "button38");
            this.button38.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.button38.Name = "button38";
            this.button38.UseVisualStyleBackColor = true;
            // 
            // btnMoreOptions
            // 
            resources.ApplyResources(this.btnMoreOptions, "btnMoreOptions");
            this.btnMoreOptions.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMoreOptions.FlatAppearance.BorderSize = 0;
            this.btnMoreOptions.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnMoreOptions.ForeColor = System.Drawing.Color.DarkGray;
            this.btnMoreOptions.Name = "btnMoreOptions";
            this.btnMoreOptions.TabStop = false;
            this.btnMoreOptions.UseVisualStyleBackColor = true;
            this.btnMoreOptions.Click += new System.EventHandler(this.btnMoreOptions_Click);
            // 
            // tabControl
            // 
            resources.ApplyResources(this.tabControl, "tabControl");
            this.tabControl.Controls.Add(this.tabMoreOptions);
            this.tabControl.Controls.Add(this.tabFavourite);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            // 
            // tabMoreOptions
            // 
            this.tabMoreOptions.BackColor = System.Drawing.Color.White;
            this.tabMoreOptions.Controls.Add(this.paggedMoreOptions);
            resources.ApplyResources(this.tabMoreOptions, "tabMoreOptions");
            this.tabMoreOptions.Name = "tabMoreOptions";
            // 
            // paggedMoreOptions
            // 
            resources.ApplyResources(this.paggedMoreOptions, "paggedMoreOptions");
            this.paggedMoreOptions.FlowDirection = atACCFramework.UserControls.PaggedPannel.flowDirection.LeftToRight;
            this.paggedMoreOptions.Name = "paggedMoreOptions";
            this.paggedMoreOptions.Load += new System.EventHandler(this.paggedMoreOptions_Load);
            // 
            // tabFavourite
            // 
            this.tabFavourite.BackColor = System.Drawing.Color.White;
            this.tabFavourite.Controls.Add(this.flowfavouriteitems);
            resources.ApplyResources(this.tabFavourite, "tabFavourite");
            this.tabFavourite.Name = "tabFavourite";
            // 
            // flowfavouriteitems
            // 
            resources.ApplyResources(this.flowfavouriteitems, "flowfavouriteitems");
            this.flowfavouriteitems.BackColor = System.Drawing.SystemColors.Control;
            this.flowfavouriteitems.Name = "flowfavouriteitems";
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlFooter.Controls.Add(this.lblTable);
            this.pnlFooter.Controls.Add(this.lblTableCap);
            this.pnlFooter.Controls.Add(this.lblPartyBalance);
            this.pnlFooter.Controls.Add(this.lblStatus);
            this.pnlFooter.Controls.Add(this.lblsalestype);
            this.pnlFooter.Controls.Add(this.lblTypeCap);
            this.pnlFooter.Controls.Add(this.lblcurrentdatetime);
            this.pnlFooter.Controls.Add(this.lbluser);
            this.pnlFooter.Controls.Add(this.lblUserCaption);
            this.pnlFooter.Controls.Add(this.lbldepo);
            this.pnlFooter.Controls.Add(this.lblDepotName);
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.Name = "pnlFooter";
            // 
            // lblTable
            // 
            resources.ApplyResources(this.lblTable, "lblTable");
            this.lblTable.Name = "lblTable";
            // 
            // lblTableCap
            // 
            resources.ApplyResources(this.lblTableCap, "lblTableCap");
            this.lblTableCap.Name = "lblTableCap";
            // 
            // lblPartyBalance
            // 
            resources.ApplyResources(this.lblPartyBalance, "lblPartyBalance");
            this.lblPartyBalance.Name = "lblPartyBalance";
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.ForeColor = System.Drawing.Color.Crimson;
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Click += new System.EventHandler(this.lblStatus_Click);
            // 
            // lblsalestype
            // 
            resources.ApplyResources(this.lblsalestype, "lblsalestype");
            this.lblsalestype.Name = "lblsalestype";
            // 
            // lblTypeCap
            // 
            resources.ApplyResources(this.lblTypeCap, "lblTypeCap");
            this.lblTypeCap.Name = "lblTypeCap";
            // 
            // lblcurrentdatetime
            // 
            resources.ApplyResources(this.lblcurrentdatetime, "lblcurrentdatetime");
            this.lblcurrentdatetime.Name = "lblcurrentdatetime";
            // 
            // lbluser
            // 
            resources.ApplyResources(this.lbluser, "lbluser");
            this.lbluser.Name = "lbluser";
            // 
            // lblUserCaption
            // 
            resources.ApplyResources(this.lblUserCaption, "lblUserCaption");
            this.lblUserCaption.Name = "lblUserCaption";
            // 
            // lbldepo
            // 
            resources.ApplyResources(this.lbldepo, "lbldepo");
            this.lbldepo.Name = "lbldepo";
            // 
            // lblDepotName
            // 
            resources.ApplyResources(this.lblDepotName, "lblDepotName");
            this.lblDepotName.Name = "lblDepotName";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlHeader.Controls.Add(this.lblHoldMsg);
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.Controls.Add(this.lblHoldStatus);
            this.pnlHeader.Controls.Add(this.lblReturnMode);
            this.pnlHeader.Controls.Add(this.button63);
            this.pnlHeader.Controls.Add(this.pnlSelected1);
            this.pnlHeader.Controls.Add(this.btnSettings);
            this.pnlHeader.Controls.Add(this.btnMinimize);
            this.pnlHeader.Controls.Add(this.button28);
            this.pnlHeader.Controls.Add(this.btnPageAdd);
            this.pnlHeader.Controls.Add(this.btnPage2);
            this.pnlHeader.Controls.Add(this.btnPage1);
            this.pnlHeader.Controls.Add(this.btnClose);
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.Name = "pnlHeader";
            // 
            // lblHoldMsg
            // 
            resources.ApplyResources(this.lblHoldMsg, "lblHoldMsg");
            this.lblHoldMsg.ForeColor = System.Drawing.Color.White;
            this.lblHoldMsg.Name = "lblHoldMsg";
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.picLogo, "picLogo");
            this.picLogo.Name = "picLogo";
            this.picLogo.TabStop = false;
            // 
            // lblHoldStatus
            // 
            resources.ApplyResources(this.lblHoldStatus, "lblHoldStatus");
            this.lblHoldStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblHoldStatus.Name = "lblHoldStatus";
            this.lblHoldStatus.VisibleChanged += new System.EventHandler(this.lblHoldStatus_VisibleChanged);
            // 
            // lblReturnMode
            // 
            resources.ApplyResources(this.lblReturnMode, "lblReturnMode");
            this.lblReturnMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblReturnMode.Name = "lblReturnMode";
            // 
            // button63
            // 
            this.button63.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.button63, "button63");
            this.button63.Name = "button63";
            this.button63.UseVisualStyleBackColor = true;
            // 
            // pnlSelected1
            // 
            this.pnlSelected1.AllowMultiSelect = false;
            this.pnlSelected1.Angle = 110F;
            this.pnlSelected1.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlSelected1.BottomColor = System.Drawing.Color.MediumSpringGreen;
            resources.ApplyResources(this.pnlSelected1, "pnlSelected1");
            this.pnlSelected1.Name = "pnlSelected1";
            this.pnlSelected1.Selected = false;
            this.pnlSelected1.TextAdjestmentHeight = 0;
            this.pnlSelected1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlSelected1.TopColor = System.Drawing.Color.DodgerBlue;
            // 
            // btnSettings
            // 
            resources.ApplyResources(this.btnSettings, "btnSettings");
            this.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSettings.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.TabStop = false;
            this.btnSettings.UseVisualStyleBackColor = true;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnMinimize
            // 
            resources.ApplyResources(this.btnMinimize, "btnMinimize");
            this.btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnMinimize.ForeColor = System.Drawing.Color.DarkGray;
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.TabStop = false;
            this.btnMinimize.UseVisualStyleBackColor = true;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // button28
            // 
            this.button28.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.button28, "button28");
            this.button28.Name = "button28";
            this.button28.UseVisualStyleBackColor = true;
            // 
            // btnPageAdd
            // 
            this.btnPageAdd.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.btnPageAdd, "btnPageAdd");
            this.btnPageAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPageAdd.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnPageAdd.FlatAppearance.BorderSize = 0;
            this.btnPageAdd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnPageAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnPageAdd.ForeColor = System.Drawing.Color.Silver;
            this.btnPageAdd.Name = "btnPageAdd";
            this.btnPageAdd.UseVisualStyleBackColor = false;
            // 
            // btnPage2
            // 
            this.btnPage2.BackColor = System.Drawing.Color.Transparent;
            this.btnPage2.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnPage2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnPage2, "btnPage2");
            this.btnPage2.ForeColor = System.Drawing.Color.Silver;
            this.btnPage2.Name = "btnPage2";
            this.btnPage2.UseVisualStyleBackColor = false;
            // 
            // btnPage1
            // 
            this.btnPage1.BackColor = System.Drawing.Color.Transparent;
            this.btnPage1.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnPage1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnPage1, "btnPage1");
            this.btnPage1.ForeColor = System.Drawing.Color.Transparent;
            this.btnPage1.Name = "btnPage1";
            this.btnPage1.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDiscountClose
            // 
            resources.ApplyResources(this.btnDiscountClose, "btnDiscountClose");
            this.btnDiscountClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDiscountClose.FlatAppearance.BorderSize = 0;
            this.btnDiscountClose.ForeColor = System.Drawing.Color.White;
            this.btnDiscountClose.Name = "btnDiscountClose";
            this.btnDiscountClose.UseVisualStyleBackColor = false;
            this.btnDiscountClose.Click += new System.EventHandler(this.btnDiscountClose_Click);
            // 
            // atLabel6
            // 
            this.atLabel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            resources.ApplyResources(this.atLabel6, "atLabel6");
            this.atLabel6.Editable = false;
            this.atLabel6.Edited = false;
            this.atLabel6.ForeColor = System.Drawing.Color.White;
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "SlNo";
            this.dataGridViewTextBoxColumn1.FillWeight = 30.18542F;
            resources.ApplyResources(this.dataGridViewTextBoxColumn1, "dataGridViewTextBoxColumn1");
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "ProductCode";
            resources.ApplyResources(this.dataGridViewTextBoxColumn2, "dataGridViewTextBoxColumn2");
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "ProductName";
            this.dataGridViewTextBoxColumn3.FillWeight = 174.3004F;
            resources.ApplyResources(this.dataGridViewTextBoxColumn3, "dataGridViewTextBoxColumn3");
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Qty";
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn4.DefaultCellStyle = dataGridViewCellStyle14;
            this.dataGridViewTextBoxColumn4.FillWeight = 71.59125F;
            resources.ApplyResources(this.dataGridViewTextBoxColumn4, "dataGridViewTextBoxColumn4");
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "UnitName";
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn5.DefaultCellStyle = dataGridViewCellStyle15;
            resources.ApplyResources(this.dataGridViewTextBoxColumn5, "dataGridViewTextBoxColumn5");
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "FreeQty";
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn6.DefaultCellStyle = dataGridViewCellStyle16;
            resources.ApplyResources(this.dataGridViewTextBoxColumn6, "dataGridViewTextBoxColumn6");
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Rate";
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.dataGridViewTextBoxColumn7.DefaultCellStyle = dataGridViewCellStyle17;
            this.dataGridViewTextBoxColumn7.FillWeight = 97.0194F;
            resources.ApplyResources(this.dataGridViewTextBoxColumn7, "dataGridViewTextBoxColumn7");
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "NetAmount";
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.dataGridViewTextBoxColumn8.DefaultCellStyle = dataGridViewCellStyle18;
            this.dataGridViewTextBoxColumn8.FillWeight = 126.9036F;
            resources.ApplyResources(this.dataGridViewTextBoxColumn8, "dataGridViewTextBoxColumn8");
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // POSView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.KeyPreview = true;
            this.Name = "POSView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.POSView_FormClosing);
            this.Load += new System.EventHandler(this.POSView_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.POSView_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.errPvdr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDTL)).EndInit();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.pnlFooeterDet.ResumeLayout(false);
            this.pnlFooeterDet.PerformLayout();
            this.pnlDiscountVoucher.ResumeLayout(false);
            this.pnlProductDetails.ResumeLayout(false);
            this.pnlProductDetails.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            this.pnlLoyaltyDetails.ResumeLayout(false);
            this.pnlLoyaltyDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).EndInit();
            this.pnlPlusBar.ResumeLayout(false);
            this.pnlKeysContain.ResumeLayout(false);
            this.pnlOptions.ResumeLayout(false);
            this.pnlMoreOptFavourite.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabMoreOptions.ResumeLayout(false);
            this.tabFavourite.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel2 pnlHeader;
        private System.Windows.Forms.Button button63;
        private atACCFramework.UserControls.atGradientPanel pnlSelected1;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button button28;
        private System.Windows.Forms.Button btnPageAdd;
        private System.Windows.Forms.Button btnPage2;
        private System.Windows.Forms.Button btnPage1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.PictureBox picLogo;
        private atACCFramework.UserControls.atPanel2 pnlFooter;
        private System.Windows.Forms.Label lblsalestype;
        private System.Windows.Forms.Label lblTypeCap;
        private System.Windows.Forms.Label lblcurrentdatetime;
        private System.Windows.Forms.Label lbluser;
        private System.Windows.Forms.Label lblUserCaption;
        private System.Windows.Forms.Label lbldepo;
        private System.Windows.Forms.Label lblDepotName;
        private atACCFramework.UserControls.atPanel2 pnlMain;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private atACCFramework.UserControls.atPanel2 pnlFooeterDet;
        private atACCFramework.UserControls.atNumericLabel lblGrandAmount;
        private atACCFramework.UserControls.TextBoxExt txtRedeemPoints;
        private atACCFramework.UserControls.TextBoxExt txtAddnlRoundoff;
        private System.Windows.Forms.Label lblAddnlDiscountPercCap;
        private atACCFramework.UserControls.TextBoxExt txtAddDisc;
        private atACCFramework.UserControls.TextBoxExt txtAddDiscPerc;
        private System.Windows.Forms.Label lblRedeedmPoints;
        private System.Windows.Forms.Label lblRoundOffCap;
        private System.Windows.Forms.Label lblTotalQtyCap;
        private System.Windows.Forms.Label lblAddlRoundOff;
        private System.Windows.Forms.Label lblAddDiscCap;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Label lblTotalDiscountCap;
        private System.Windows.Forms.Label lblTotalTaxCap;
        private atACCFramework.UserControls.atPanel2 pnlGrid;
        private System.Windows.Forms.DataGridView dgItems;
        private atACCFramework.UserControls.atPanel2 pnlPlusBar;
        private System.Windows.Forms.Button button60;
        private System.Windows.Forms.Button button66;
        private System.Windows.Forms.Button button65;
        private System.Windows.Forms.Button button64;
        private System.Windows.Forms.Button btnRemoveRow;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnMinus;
        private System.Windows.Forms.Button btnPlus;
        private atACCFramework.UserControls.atPanel2 pnlKeysContain;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCardPay;
        private System.Windows.Forms.Button btnCashPay;
        private atACCFramework.UserControls.atPanel2 pnlOptions;
        private atACCFramework.UserControls.atPanel2 pnlMoreOptFavourite;
        private System.Windows.Forms.Button btnFavourite;
        private atACCFramework.UserControls.atGradientPanel pnlSelected2;
        private System.Windows.Forms.Button button38;
        private System.Windows.Forms.Button btnMoreOptions;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabMoreOptions;
        private System.Windows.Forms.TabPage tabFavourite;
        private atACCFramework.UserControls.atPanel2 pnlSearch;
        private System.Windows.Forms.Button btnSalesType;
        private System.Windows.Forms.Button btnSalesMan;
        private System.Windows.Forms.Button btnLookup;
        private atACCFramework.UserControls.TextBoxExt txtMobileNo;
        private atACCFramework.UserControls.TextBoxExt txtBarcode;
        private System.Windows.Forms.Button btnPanelDown;
        private System.Windows.Forms.Button btnPanelUp;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private System.Windows.Forms.DateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atPanel2 pnlLoyaltyDetails;
        private atACCFramework.UserControls.atButton btnLoyaltyClose;
        private atACCFramework.UserControls.atNumericLabel lblLoyaltyDiscountPercentage;
        private atACCFramework.UserControls.atLabel lblDiscountPerc;
        private atACCFramework.UserControls.atNumericLabel lblLoyaltyDiscount;
        private atACCFramework.UserControls.atLabel lblDiscount;
        private atACCFramework.UserControls.atNumericLabel lblPreviousBillPoints;
        private atACCFramework.UserControls.atLabel lblAvailablePoints;
        private atACCFramework.UserControls.atNumericLabel lblCurrentBillPoints;
        private atACCFramework.UserControls.atLabel lblPointsofCurrentBill;
        private atACCFramework.UserControls.atLabel lblLoyaltyCap;
        private System.Windows.Forms.BindingSource bindDTL;
        private System.Windows.Forms.Timer tmrGrandTotal;
        private System.IO.Ports.SerialPort spPort;
        private System.Windows.Forms.ErrorProvider errPvdr;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.TextBoxExt txtPartyName;
        private atACCFramework.UserControls.atNumericLabel lblGross;
        private atACCFramework.UserControls.atNumericLabel lblTotDiscount;
        private atACCFramework.UserControls.atNumericLabel lblTotTax;
        private atACCFramework.UserControls.atNumericLabel lblTotalQty;
        private atACCFramework.UserControls.atNumericLabel lblRoundoff;
        private System.Windows.Forms.Label lblStatus;
        private atACCFramework.UserControls.PaggedPannel paggedMoreOptions;
        private atACCFramework.UserControls.NumKeyBoardPOS numkeypad;
        private System.Windows.Forms.Timer tmrDateTime;
        private System.Windows.Forms.Label lblGrossAmountCap;
        private System.Windows.Forms.Button btnSeperator10;
        private System.Windows.Forms.Button btnCurrency;
        private atACCFramework.UserControls.TextBoxExt txtExRate;
        private System.Windows.Forms.Button btnTouchableProductList;
        private System.Windows.Forms.Button button67;
        private System.Windows.Forms.Label lblReturnMode;
        private System.Windows.Forms.Label lblHoldStatus;
        private atACCFramework.UserControls.atCheckBox chkPrintWhileSaving;
        private System.Windows.Forms.Button btnItemSearch;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnReturnMode;
        private System.Windows.Forms.Button button1;
        public System.Windows.Forms.Button btnCustomer;
        private atACCFramework.UserControls.atFlowLayoutPanel flowfavouriteitems;
        private System.Windows.Forms.Panel pnlDiscountVoucher;
        private DiscountVoucherControl ctrlDiscountVoucher;
        private atACCFramework.UserControls.atButton btnDiscountClose;
        private atACCFramework.UserControls.atLabel atLabel6;
        private System.Windows.Forms.Label lblPartyBalance;
        private System.Windows.Forms.Panel pnlProductDetails;
        private atACCFramework.UserControls.atNumericLabel lblPurchaseRate;
        private atACCFramework.UserControls.atLabel lblPurchaseRateCap;
        private atACCFramework.UserControls.atButton btnProductDetClose;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atNumericLabel lblMinSalesRate;
        private atACCFramework.UserControls.atLabel atLabel2;
        private System.Windows.Forms.Timer tmrHolded;
        private System.Windows.Forms.Label lblHoldMsg;
        private System.Windows.Forms.Button btnTable;
        private System.Windows.Forms.Label lblTable;
        private System.Windows.Forms.Label lblTableCap;
        private System.Windows.Forms.Button btnLanguage;
        private atACCFramework.UserControls.atNumericLabel lblMinSalesRateProfit;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atCheckBox chkDateLock;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnToggleQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colslno;
        private System.Windows.Forms.DataGridViewTextBoxColumn colpcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colpname;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Batch;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFreeQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiscount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVAT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetAmount;
        public System.Windows.Forms.Button btnDepo;
        private System.Windows.Forms.Label lblAuto;
    }
}