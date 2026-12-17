namespace atACC.ANI.Transactions
{
    partial class EditPOSItemView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditPOSItemView));
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnSalesMan = new System.Windows.Forms.Button();
            this.lblProduct = new System.Windows.Forms.Label();
            this.pnlLeft = new atACCFramework.UserControls.atFlowLayoutPanel();
            this.numkeypad = new atACCFramework.UserControls.NumKeyBoardPOS();
            this.pnlMultiRates = new atACCFramework.UserControls.atFlowLayoutPanel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.txtSalesRate = new atACCFramework.UserControls.TextBoxExt();
            this.txtQty = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.txtFreeQty = new atACCFramework.UserControls.TextBoxExt();
            this.lblFreeCap = new atACCFramework.UserControls.atLabel();
            this.lblStock = new atACCFramework.UserControls.atNumericLabel();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            this.lblUnitCap = new atACCFramework.UserControls.atLabel();
            this.lblMultiRate = new atACCFramework.UserControls.atLabel();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.pnlUnits = new atACCFramework.UserControls.atFlowLayoutPanel();
            this.txtInclusiveRate = new atACCFramework.UserControls.TextBoxExt();
            this.lblInclusiveCap = new atACCFramework.UserControls.atLabel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.lblGross = new atACCFramework.UserControls.atNumericLabel();
            this.grosscap = new atACCFramework.UserControls.atLabel();
            this.lblIGST = new atACCFramework.UserControls.atNumericLabel();
            this.lblExciseDuty = new atACCFramework.UserControls.atNumericLabel();
            this.exiseDutyCap = new atACCFramework.UserControls.atLabel();
            this.igstcap = new atACCFramework.UserControls.atLabel();
            this.lblAddnlTax = new atACCFramework.UserControls.atNumericLabel();
            this.lblSGST = new atACCFramework.UserControls.atNumericLabel();
            this.addnlTaxCap = new atACCFramework.UserControls.atLabel();
            this.lblTax3 = new atACCFramework.UserControls.atNumericLabel();
            this.sgstcap = new atACCFramework.UserControls.atLabel();
            this.tax3Cap = new atACCFramework.UserControls.atLabel();
            this.lblTax2 = new atACCFramework.UserControls.atNumericLabel();
            this.lblCGST = new atACCFramework.UserControls.atNumericLabel();
            this.tax2Cap = new atACCFramework.UserControls.atLabel();
            this.cgstcap = new atACCFramework.UserControls.atLabel();
            this.lblTax1 = new atACCFramework.UserControls.atNumericLabel();
            this.tax1Cap = new atACCFramework.UserControls.atLabel();
            this.lblVAT = new atACCFramework.UserControls.atNumericLabel();
            this.lblTotDiscount = new atACCFramework.UserControls.atNumericLabel();
            this.totDiscCap = new atACCFramework.UserControls.atLabel();
            this.vatCap = new atACCFramework.UserControls.atLabel();
            this.lblNetAmount = new atACCFramework.UserControls.atNumericLabel();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.cmbPromotion = new atACCFramework.UserControls.ComboBoxExt();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.lblSpecDiscount = new atACCFramework.UserControls.atLabel();
            this.txtSpecDiscount = new atACCFramework.UserControls.TextBoxExt();
            this.txtSpecDiscountPercentage = new atACCFramework.UserControls.TextBoxExt();
            this.lblSpecDiscountPercentage = new atACCFramework.UserControls.atLabel();
            this.txtItemNote = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.atLabel7 = new atACCFramework.UserControls.atLabel();
            this.pnlHeader.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.atPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.pnlHeader.Controls.Add(this.btnSalesMan);
            this.pnlHeader.Controls.Add(this.lblProduct);
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.Name = "pnlHeader";
            // 
            // btnSalesMan
            // 
            this.btnSalesMan.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnSalesMan.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSalesMan.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSalesMan, "btnSalesMan");
            this.btnSalesMan.ForeColor = System.Drawing.Color.White;
            this.btnSalesMan.Name = "btnSalesMan";
            this.btnSalesMan.UseVisualStyleBackColor = false;
            this.btnSalesMan.Click += new System.EventHandler(this.btnSalesMan_Click);
            // 
            // lblProduct
            // 
            resources.ApplyResources(this.lblProduct, "lblProduct");
            this.lblProduct.ForeColor = System.Drawing.Color.Black;
            this.lblProduct.Name = "lblProduct";
            // 
            // pnlLeft
            // 
            this.pnlLeft.Controls.Add(this.numkeypad);
            resources.ApplyResources(this.pnlLeft, "pnlLeft");
            this.pnlLeft.Name = "pnlLeft";
            // 
            // numkeypad
            // 
            this.numkeypad.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.numkeypad, "numkeypad");
            this.numkeypad.Name = "numkeypad";
            this.numkeypad.atQtyClick += new atACCFramework.UserControls.QtyClickEventHandler(this.numkeypad_atQtyClick);
            this.numkeypad.atRateClick += new atACCFramework.UserControls.RateClickEventHandler(this.numkeypad_atRateClick);
            // 
            // pnlMultiRates
            // 
            resources.ApplyResources(this.pnlMultiRates, "pnlMultiRates");
            this.pnlMultiRates.Name = "pnlMultiRates";
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // txtSalesRate
            // 
            this.txtSalesRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtSalesRate, "txtSalesRate");
            this.txtSalesRate.Format = null;
            this.txtSalesRate.isAllowNegative = false;
            this.txtSalesRate.isAllowSpecialChar = false;
            this.txtSalesRate.isNumbersOnly = false;
            this.txtSalesRate.isNumeric = true;
            this.txtSalesRate.isReverseSign = false;
            this.txtSalesRate.isTouchable = false;
            this.txtSalesRate.Name = "txtSalesRate";
            this.txtSalesRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSalesRate.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSalesRate.TextChanged += new System.EventHandler(this.txtSalesRate_TextChanged);
            this.txtSalesRate.Enter += new System.EventHandler(this.txtSalesRate_Enter);
            this.txtSalesRate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSalesRate_KeyDown);
            this.txtSalesRate.Validating += new System.ComponentModel.CancelEventHandler(this.txtSalesRate_Validating);
            this.txtSalesRate.Validated += new System.EventHandler(this.txtSalesRate_Validated);
            // 
            // txtQty
            // 
            this.txtQty.BackColor = System.Drawing.SystemColors.Window;
            this.txtQty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtQty, "txtQty");
            this.txtQty.Format = null;
            this.txtQty.isAllowNegative = false;
            this.txtQty.isAllowSpecialChar = false;
            this.txtQty.isNumbersOnly = false;
            this.txtQty.isNumeric = true;
            this.txtQty.isReverseSign = false;
            this.txtQty.isTouchable = false;
            this.txtQty.Name = "txtQty";
            this.txtQty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtQty.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtQty.Validating += new System.ComponentModel.CancelEventHandler(this.txtQty_Validating);
            this.txtQty.Validated += new System.EventHandler(this.txtQty_Validated);
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // txtFreeQty
            // 
            this.txtFreeQty.BackColor = System.Drawing.SystemColors.Window;
            this.txtFreeQty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtFreeQty, "txtFreeQty");
            this.txtFreeQty.Format = null;
            this.txtFreeQty.isAllowNegative = false;
            this.txtFreeQty.isAllowSpecialChar = false;
            this.txtFreeQty.isNumbersOnly = false;
            this.txtFreeQty.isNumeric = true;
            this.txtFreeQty.isReverseSign = false;
            this.txtFreeQty.isTouchable = false;
            this.txtFreeQty.Name = "txtFreeQty";
            this.txtFreeQty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtFreeQty.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtFreeQty.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtFreeQty_KeyDown);
            this.txtFreeQty.Validating += new System.ComponentModel.CancelEventHandler(this.txtFreeQty_Validating);
            this.txtFreeQty.Validated += new System.EventHandler(this.txtFreeQty_Validated);
            // 
            // lblFreeCap
            // 
            resources.ApplyResources(this.lblFreeCap, "lblFreeCap");
            this.lblFreeCap.Editable = false;
            this.lblFreeCap.Edited = false;
            this.lblFreeCap.Name = "lblFreeCap";
            this.lblFreeCap.RequiredField = false;
            // 
            // lblStock
            // 
            this.lblStock.BackColor = System.Drawing.Color.White;
            this.lblStock.Editable = false;
            this.lblStock.Edited = false;
            resources.ApplyResources(this.lblStock, "lblStock");
            this.lblStock.Format = "N2";
            this.lblStock.Name = "lblStock";
            this.lblStock.RequiredField = false;
            this.lblStock.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // atLabel6
            // 
            resources.ApplyResources(this.atLabel6, "atLabel6");
            this.atLabel6.Editable = false;
            this.atLabel6.Edited = false;
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            // 
            // lblUnitCap
            // 
            resources.ApplyResources(this.lblUnitCap, "lblUnitCap");
            this.lblUnitCap.Editable = false;
            this.lblUnitCap.Edited = false;
            this.lblUnitCap.Name = "lblUnitCap";
            this.lblUnitCap.RequiredField = false;
            // 
            // lblMultiRate
            // 
            resources.ApplyResources(this.lblMultiRate, "lblMultiRate");
            this.lblMultiRate.Editable = false;
            this.lblMultiRate.Edited = false;
            this.lblMultiRate.Name = "lblMultiRate";
            this.lblMultiRate.RequiredField = false;
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Editable = false;
            this.atLabel3.Edited = false;
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // pnlUnits
            // 
            resources.ApplyResources(this.pnlUnits, "pnlUnits");
            this.pnlUnits.Name = "pnlUnits";
            // 
            // txtInclusiveRate
            // 
            this.txtInclusiveRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtInclusiveRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtInclusiveRate, "txtInclusiveRate");
            this.txtInclusiveRate.Format = null;
            this.txtInclusiveRate.isAllowNegative = false;
            this.txtInclusiveRate.isAllowSpecialChar = false;
            this.txtInclusiveRate.isNumbersOnly = false;
            this.txtInclusiveRate.isNumeric = true;
            this.txtInclusiveRate.isReverseSign = false;
            this.txtInclusiveRate.isTouchable = false;
            this.txtInclusiveRate.Name = "txtInclusiveRate";
            this.txtInclusiveRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtInclusiveRate.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtInclusiveRate.TextChanged += new System.EventHandler(this.txtInclusiveRate_TextChanged);
            this.txtInclusiveRate.Enter += new System.EventHandler(this.txtInclusiveRate_Enter);
            this.txtInclusiveRate.Validating += new System.ComponentModel.CancelEventHandler(this.txtInclusiveRate_Validating);
            this.txtInclusiveRate.Validated += new System.EventHandler(this.txtInclusiveRate_Validated);
            // 
            // lblInclusiveCap
            // 
            resources.ApplyResources(this.lblInclusiveCap, "lblInclusiveCap");
            this.lblInclusiveCap.Editable = false;
            this.lblInclusiveCap.Edited = false;
            this.lblInclusiveCap.Name = "lblInclusiveCap";
            this.lblInclusiveCap.RequiredField = false;
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.panel2);
            this.atPanel1.Controls.Add(this.lblGross);
            this.atPanel1.Controls.Add(this.grosscap);
            this.atPanel1.Controls.Add(this.lblIGST);
            this.atPanel1.Controls.Add(this.lblExciseDuty);
            this.atPanel1.Controls.Add(this.exiseDutyCap);
            this.atPanel1.Controls.Add(this.igstcap);
            this.atPanel1.Controls.Add(this.lblAddnlTax);
            this.atPanel1.Controls.Add(this.lblSGST);
            this.atPanel1.Controls.Add(this.addnlTaxCap);
            this.atPanel1.Controls.Add(this.lblTax3);
            this.atPanel1.Controls.Add(this.sgstcap);
            this.atPanel1.Controls.Add(this.tax3Cap);
            this.atPanel1.Controls.Add(this.lblTax2);
            this.atPanel1.Controls.Add(this.lblCGST);
            this.atPanel1.Controls.Add(this.tax2Cap);
            this.atPanel1.Controls.Add(this.cgstcap);
            this.atPanel1.Controls.Add(this.lblTax1);
            this.atPanel1.Controls.Add(this.tax1Cap);
            this.atPanel1.Controls.Add(this.lblVAT);
            this.atPanel1.Controls.Add(this.lblTotDiscount);
            this.atPanel1.Controls.Add(this.totDiscCap);
            this.atPanel1.Controls.Add(this.vatCap);
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.Name = "atPanel1";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel2.Controls.Add(this.label8);
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Name = "panel2";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Name = "label8";
            // 
            // lblGross
            // 
            this.lblGross.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGross.Editable = false;
            this.lblGross.Edited = false;
            resources.ApplyResources(this.lblGross, "lblGross");
            this.lblGross.ForeColor = System.Drawing.Color.Black;
            this.lblGross.Format = "N2";
            this.lblGross.Name = "lblGross";
            this.lblGross.RequiredField = false;
            this.lblGross.UseCompatibleTextRendering = true;
            this.lblGross.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // grosscap
            // 
            resources.ApplyResources(this.grosscap, "grosscap");
            this.grosscap.Editable = false;
            this.grosscap.Edited = false;
            this.grosscap.Name = "grosscap";
            this.grosscap.RequiredField = false;
            // 
            // lblIGST
            // 
            this.lblIGST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblIGST.Editable = false;
            this.lblIGST.Edited = false;
            resources.ApplyResources(this.lblIGST, "lblIGST");
            this.lblIGST.ForeColor = System.Drawing.Color.Black;
            this.lblIGST.Format = "N2";
            this.lblIGST.Name = "lblIGST";
            this.lblIGST.RequiredField = false;
            this.lblIGST.UseCompatibleTextRendering = true;
            this.lblIGST.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblExciseDuty
            // 
            this.lblExciseDuty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblExciseDuty.Editable = false;
            this.lblExciseDuty.Edited = false;
            resources.ApplyResources(this.lblExciseDuty, "lblExciseDuty");
            this.lblExciseDuty.ForeColor = System.Drawing.Color.Black;
            this.lblExciseDuty.Format = "N2";
            this.lblExciseDuty.Name = "lblExciseDuty";
            this.lblExciseDuty.RequiredField = false;
            this.lblExciseDuty.UseCompatibleTextRendering = true;
            this.lblExciseDuty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // exiseDutyCap
            // 
            resources.ApplyResources(this.exiseDutyCap, "exiseDutyCap");
            this.exiseDutyCap.Editable = false;
            this.exiseDutyCap.Edited = false;
            this.exiseDutyCap.Name = "exiseDutyCap";
            this.exiseDutyCap.RequiredField = false;
            // 
            // igstcap
            // 
            resources.ApplyResources(this.igstcap, "igstcap");
            this.igstcap.Editable = false;
            this.igstcap.Edited = false;
            this.igstcap.Name = "igstcap";
            this.igstcap.RequiredField = false;
            // 
            // lblAddnlTax
            // 
            this.lblAddnlTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAddnlTax.Editable = false;
            this.lblAddnlTax.Edited = false;
            resources.ApplyResources(this.lblAddnlTax, "lblAddnlTax");
            this.lblAddnlTax.ForeColor = System.Drawing.Color.Black;
            this.lblAddnlTax.Format = "N2";
            this.lblAddnlTax.Name = "lblAddnlTax";
            this.lblAddnlTax.RequiredField = false;
            this.lblAddnlTax.UseCompatibleTextRendering = true;
            this.lblAddnlTax.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblSGST
            // 
            this.lblSGST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSGST.Editable = false;
            this.lblSGST.Edited = false;
            resources.ApplyResources(this.lblSGST, "lblSGST");
            this.lblSGST.ForeColor = System.Drawing.Color.Black;
            this.lblSGST.Format = "N2";
            this.lblSGST.Name = "lblSGST";
            this.lblSGST.RequiredField = false;
            this.lblSGST.UseCompatibleTextRendering = true;
            this.lblSGST.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // addnlTaxCap
            // 
            resources.ApplyResources(this.addnlTaxCap, "addnlTaxCap");
            this.addnlTaxCap.Editable = false;
            this.addnlTaxCap.Edited = false;
            this.addnlTaxCap.Name = "addnlTaxCap";
            this.addnlTaxCap.RequiredField = false;
            // 
            // lblTax3
            // 
            this.lblTax3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTax3.Editable = false;
            this.lblTax3.Edited = false;
            resources.ApplyResources(this.lblTax3, "lblTax3");
            this.lblTax3.ForeColor = System.Drawing.Color.Black;
            this.lblTax3.Format = "N2";
            this.lblTax3.Name = "lblTax3";
            this.lblTax3.RequiredField = false;
            this.lblTax3.UseCompatibleTextRendering = true;
            this.lblTax3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // sgstcap
            // 
            resources.ApplyResources(this.sgstcap, "sgstcap");
            this.sgstcap.Editable = false;
            this.sgstcap.Edited = false;
            this.sgstcap.Name = "sgstcap";
            this.sgstcap.RequiredField = false;
            // 
            // tax3Cap
            // 
            resources.ApplyResources(this.tax3Cap, "tax3Cap");
            this.tax3Cap.Editable = false;
            this.tax3Cap.Edited = false;
            this.tax3Cap.Name = "tax3Cap";
            this.tax3Cap.RequiredField = false;
            // 
            // lblTax2
            // 
            this.lblTax2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTax2.Editable = false;
            this.lblTax2.Edited = false;
            resources.ApplyResources(this.lblTax2, "lblTax2");
            this.lblTax2.ForeColor = System.Drawing.Color.Black;
            this.lblTax2.Format = "N2";
            this.lblTax2.Name = "lblTax2";
            this.lblTax2.RequiredField = false;
            this.lblTax2.UseCompatibleTextRendering = true;
            this.lblTax2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblCGST
            // 
            this.lblCGST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCGST.Editable = false;
            this.lblCGST.Edited = false;
            resources.ApplyResources(this.lblCGST, "lblCGST");
            this.lblCGST.ForeColor = System.Drawing.Color.Black;
            this.lblCGST.Format = "N2";
            this.lblCGST.Name = "lblCGST";
            this.lblCGST.RequiredField = false;
            this.lblCGST.UseCompatibleTextRendering = true;
            this.lblCGST.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // tax2Cap
            // 
            resources.ApplyResources(this.tax2Cap, "tax2Cap");
            this.tax2Cap.Editable = false;
            this.tax2Cap.Edited = false;
            this.tax2Cap.Name = "tax2Cap";
            this.tax2Cap.RequiredField = false;
            // 
            // cgstcap
            // 
            resources.ApplyResources(this.cgstcap, "cgstcap");
            this.cgstcap.Editable = false;
            this.cgstcap.Edited = false;
            this.cgstcap.Name = "cgstcap";
            this.cgstcap.RequiredField = false;
            // 
            // lblTax1
            // 
            this.lblTax1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTax1.Editable = false;
            this.lblTax1.Edited = false;
            resources.ApplyResources(this.lblTax1, "lblTax1");
            this.lblTax1.ForeColor = System.Drawing.Color.Black;
            this.lblTax1.Format = "N2";
            this.lblTax1.Name = "lblTax1";
            this.lblTax1.RequiredField = false;
            this.lblTax1.UseCompatibleTextRendering = true;
            this.lblTax1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // tax1Cap
            // 
            resources.ApplyResources(this.tax1Cap, "tax1Cap");
            this.tax1Cap.Editable = false;
            this.tax1Cap.Edited = false;
            this.tax1Cap.Name = "tax1Cap";
            this.tax1Cap.RequiredField = false;
            // 
            // lblVAT
            // 
            this.lblVAT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblVAT.Editable = false;
            this.lblVAT.Edited = false;
            resources.ApplyResources(this.lblVAT, "lblVAT");
            this.lblVAT.ForeColor = System.Drawing.Color.Black;
            this.lblVAT.Format = "N2";
            this.lblVAT.Name = "lblVAT";
            this.lblVAT.RequiredField = false;
            this.lblVAT.UseCompatibleTextRendering = true;
            this.lblVAT.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblTotDiscount
            // 
            this.lblTotDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotDiscount.Editable = false;
            this.lblTotDiscount.Edited = false;
            resources.ApplyResources(this.lblTotDiscount, "lblTotDiscount");
            this.lblTotDiscount.ForeColor = System.Drawing.Color.Black;
            this.lblTotDiscount.Format = "N2";
            this.lblTotDiscount.Name = "lblTotDiscount";
            this.lblTotDiscount.RequiredField = false;
            this.lblTotDiscount.UseCompatibleTextRendering = true;
            this.lblTotDiscount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // totDiscCap
            // 
            resources.ApplyResources(this.totDiscCap, "totDiscCap");
            this.totDiscCap.Editable = false;
            this.totDiscCap.Edited = false;
            this.totDiscCap.Name = "totDiscCap";
            this.totDiscCap.RequiredField = false;
            // 
            // vatCap
            // 
            resources.ApplyResources(this.vatCap, "vatCap");
            this.vatCap.Editable = false;
            this.vatCap.Edited = false;
            this.vatCap.Name = "vatCap";
            this.vatCap.RequiredField = false;
            // 
            // lblNetAmount
            // 
            this.lblNetAmount.BackColor = System.Drawing.Color.White;
            this.lblNetAmount.Editable = false;
            this.lblNetAmount.Edited = false;
            resources.ApplyResources(this.lblNetAmount, "lblNetAmount");
            this.lblNetAmount.Format = "N2";
            this.lblNetAmount.Name = "lblNetAmount";
            this.lblNetAmount.RequiredField = false;
            this.lblNetAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.atLabel4.Editable = false;
            this.atLabel4.Edited = false;
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            // 
            // cmbPromotion
            // 
            resources.ApplyResources(this.cmbPromotion, "cmbPromotion");
            this.cmbPromotion.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPromotion.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPromotion.DropDownHeight = 300;
            this.cmbPromotion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPromotion.FormattingEnabled = true;
            this.errPrvdr.SetIconAlignment(this.cmbPromotion, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbPromotion.IconAlignment"))));
            this.cmbPromotion.Name = "cmbPromotion";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.DimGray;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblSpecDiscount
            // 
            resources.ApplyResources(this.lblSpecDiscount, "lblSpecDiscount");
            this.lblSpecDiscount.Editable = false;
            this.lblSpecDiscount.Edited = false;
            this.lblSpecDiscount.Name = "lblSpecDiscount";
            this.lblSpecDiscount.RequiredField = false;
            // 
            // txtSpecDiscount
            // 
            this.txtSpecDiscount.BackColor = System.Drawing.SystemColors.Window;
            this.txtSpecDiscount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtSpecDiscount, "txtSpecDiscount");
            this.txtSpecDiscount.Format = null;
            this.txtSpecDiscount.isAllowNegative = false;
            this.txtSpecDiscount.isAllowSpecialChar = false;
            this.txtSpecDiscount.isNumbersOnly = false;
            this.txtSpecDiscount.isNumeric = true;
            this.txtSpecDiscount.isReverseSign = false;
            this.txtSpecDiscount.isTouchable = false;
            this.txtSpecDiscount.Name = "txtSpecDiscount";
            this.txtSpecDiscount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSpecDiscount.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSpecDiscount.TextChanged += new System.EventHandler(this.txtSpecDiscount_TextChanged);
            this.txtSpecDiscount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSpecDiscount_KeyPress);
            this.txtSpecDiscount.Validated += new System.EventHandler(this.txtSpecDiscount_Validated);
            // 
            // txtSpecDiscountPercentage
            // 
            this.txtSpecDiscountPercentage.BackColor = System.Drawing.SystemColors.Window;
            this.txtSpecDiscountPercentage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtSpecDiscountPercentage, "txtSpecDiscountPercentage");
            this.txtSpecDiscountPercentage.Format = null;
            this.txtSpecDiscountPercentage.isAllowNegative = false;
            this.txtSpecDiscountPercentage.isAllowSpecialChar = false;
            this.txtSpecDiscountPercentage.isNumbersOnly = false;
            this.txtSpecDiscountPercentage.isNumeric = true;
            this.txtSpecDiscountPercentage.isReverseSign = false;
            this.txtSpecDiscountPercentage.isTouchable = false;
            this.txtSpecDiscountPercentage.Name = "txtSpecDiscountPercentage";
            this.txtSpecDiscountPercentage.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSpecDiscountPercentage.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSpecDiscountPercentage.TextChanged += new System.EventHandler(this.txtSpecDiscountPercentage_TextChanged);
            this.txtSpecDiscountPercentage.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSpecDiscountPercentage_KeyPress);
            this.txtSpecDiscountPercentage.Validated += new System.EventHandler(this.txtSpecDiscountPercentage_Validated);
            // 
            // lblSpecDiscountPercentage
            // 
            resources.ApplyResources(this.lblSpecDiscountPercentage, "lblSpecDiscountPercentage");
            this.lblSpecDiscountPercentage.Editable = false;
            this.lblSpecDiscountPercentage.Edited = false;
            this.lblSpecDiscountPercentage.Name = "lblSpecDiscountPercentage";
            this.lblSpecDiscountPercentage.RequiredField = false;
            // 
            // txtItemNote
            // 
            this.txtItemNote.BackColor = System.Drawing.SystemColors.Window;
            this.txtItemNote.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtItemNote, "txtItemNote");
            this.txtItemNote.Format = null;
            this.txtItemNote.isAllowNegative = false;
            this.txtItemNote.isAllowSpecialChar = true;
            this.txtItemNote.isNumbersOnly = false;
            this.txtItemNote.isNumeric = false;
            this.txtItemNote.isReverseSign = false;
            this.txtItemNote.isTouchable = false;
            this.txtItemNote.Name = "txtItemNote";
            this.txtItemNote.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtItemNote.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtItemNote.Validated += new System.EventHandler(this.txtItemNote_Validated);
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Editable = false;
            this.atLabel5.Edited = false;
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // atLabel7
            // 
            resources.ApplyResources(this.atLabel7, "atLabel7");
            this.atLabel7.Editable = false;
            this.atLabel7.Edited = false;
            this.atLabel7.Name = "atLabel7";
            this.atLabel7.RequiredField = false;
            // 
            // EditPOSItemView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.cmbPromotion);
            this.Controls.Add(this.atLabel7);
            this.Controls.Add(this.txtItemNote);
            this.Controls.Add(this.atLabel5);
            this.Controls.Add(this.lblNetAmount);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.atPanel1);
            this.Controls.Add(this.atLabel4);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.txtInclusiveRate);
            this.Controls.Add(this.lblInclusiveCap);
            this.Controls.Add(this.atLabel3);
            this.Controls.Add(this.lblMultiRate);
            this.Controls.Add(this.lblUnitCap);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.atLabel6);
            this.Controls.Add(this.txtFreeQty);
            this.Controls.Add(this.lblFreeCap);
            this.Controls.Add(this.txtSpecDiscountPercentage);
            this.Controls.Add(this.txtSpecDiscount);
            this.Controls.Add(this.lblSpecDiscountPercentage);
            this.Controls.Add(this.lblSpecDiscount);
            this.Controls.Add(this.txtQty);
            this.Controls.Add(this.atLabel2);
            this.Controls.Add(this.txtSalesRate);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.pnlUnits);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlMultiRates);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EditPOSItemView";
            this.Load += new System.EventHandler(this.EditPOSItemView_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.EditPOSItemView_KeyDown);
            this.pnlHeader.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private atACCFramework.UserControls.atFlowLayoutPanel pnlLeft;
        private System.Windows.Forms.Label lblProduct;
        private atACCFramework.UserControls.atFlowLayoutPanel pnlMultiRates;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtSalesRate;
        private atACCFramework.UserControls.TextBoxExt txtQty;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.TextBoxExt txtFreeQty;
        private atACCFramework.UserControls.atLabel lblFreeCap;
        private atACCFramework.UserControls.atNumericLabel lblStock;
        private atACCFramework.UserControls.atLabel atLabel6;
        private atACCFramework.UserControls.atLabel lblUnitCap;
        private atACCFramework.UserControls.atLabel lblMultiRate;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atFlowLayoutPanel pnlUnits;
        private atACCFramework.UserControls.TextBoxExt txtInclusiveRate;
        private atACCFramework.UserControls.atLabel lblInclusiveCap;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atNumericLabel lblGross;
        private atACCFramework.UserControls.atLabel grosscap;
        private atACCFramework.UserControls.atNumericLabel lblIGST;
        private atACCFramework.UserControls.atLabel igstcap;
        private atACCFramework.UserControls.atNumericLabel lblSGST;
        private atACCFramework.UserControls.atLabel sgstcap;
        private atACCFramework.UserControls.atNumericLabel lblCGST;
        private atACCFramework.UserControls.atLabel cgstcap;
        private atACCFramework.UserControls.atNumericLabel lblVAT;
        private atACCFramework.UserControls.atLabel vatCap;
        private atACCFramework.UserControls.atNumericLabel lblExciseDuty;
        private atACCFramework.UserControls.atLabel exiseDutyCap;
        private atACCFramework.UserControls.atNumericLabel lblAddnlTax;
        private atACCFramework.UserControls.atLabel addnlTaxCap;
        private atACCFramework.UserControls.atNumericLabel lblTax3;
        private atACCFramework.UserControls.atLabel tax3Cap;
        private atACCFramework.UserControls.atNumericLabel lblTax2;
        private atACCFramework.UserControls.atLabel tax2Cap;
        private atACCFramework.UserControls.atNumericLabel lblTax1;
        private atACCFramework.UserControls.atLabel tax1Cap;
        private atACCFramework.UserControls.atNumericLabel lblTotDiscount;
        private atACCFramework.UserControls.atLabel totDiscCap;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label8;
        private atACCFramework.UserControls.atNumericLabel lblNetAmount;
        private atACCFramework.UserControls.atLabel atLabel4;
        private System.Windows.Forms.ErrorProvider errPrvdr;
        private atACCFramework.UserControls.NumKeyBoardPOS numkeypad;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.Button btnCancel;
        private atACCFramework.UserControls.TextBoxExt txtSpecDiscountPercentage;
        private atACCFramework.UserControls.TextBoxExt txtSpecDiscount;
        private atACCFramework.UserControls.atLabel lblSpecDiscount;
        private atACCFramework.UserControls.atLabel lblSpecDiscountPercentage;
        private atACCFramework.UserControls.TextBoxExt txtItemNote;
        private atACCFramework.UserControls.atLabel atLabel5;
        private System.Windows.Forms.Button btnSalesMan;
        private atACCFramework.UserControls.atLabel atLabel7;
        private atACCFramework.UserControls.ComboBoxExt cmbPromotion;
    }
}