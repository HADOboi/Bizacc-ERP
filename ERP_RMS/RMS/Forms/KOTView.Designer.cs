using RMS.Controls;

namespace RMS.Forms
{
    partial class KOTView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KOTView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.flowlayoutproducts = new RMS.Controls.TouchableFlowLayoutPanel(this.components);
            this.flowlayoutgroups = new RMS.Controls.TouchableFlowLayoutPanel(this.components);
            this.touchableFlowLayoutPanel1 = new RMS.Controls.TouchableFlowLayoutPanel(this.components);
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.btncustomerbill = new System.Windows.Forms.Button();
            this.flowpages = new RMS.Controls.TouchableFlowLayoutPanel(this.components);
            this.btnMoreOptions = new System.Windows.Forms.Button();
            this.btnPayments = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSearchBill = new System.Windows.Forms.Button();
            this.lblcomplimentary = new System.Windows.Forms.Label();
            this.chkcomplimentary = new RMS.Controls.CheckBoxTouch();
            this.btnDirectBill = new System.Windows.Forms.Button();
            this.btnMakeBill = new System.Windows.Forms.Button();
            this.lblGrandAmount = new atACCFramework.UserControls.atNumericLabel();
            this.lblTotalQty = new atACCFramework.UserControls.atNumericLabel();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblGrossAmountCap = new System.Windows.Forms.Label();
            this.lblTotalQtyCap = new System.Windows.Forms.Label();
            this.pnlPlusBar = new atACCFramework.UserControls.atPanel2();
            this.btntotals = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.btnAddnlDisc = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btnNumPad = new System.Windows.Forms.Button();
            this.btnKeyboard = new System.Windows.Forms.Button();
            this.btnCancelItem = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button67 = new System.Windows.Forms.Button();
            this.button66 = new System.Windows.Forms.Button();
            this.button65 = new System.Windows.Forms.Button();
            this.button64 = new System.Windows.Forms.Button();
            this.btnRemoveRow = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnMinus = new System.Windows.Forms.Button();
            this.btnPlus = new System.Windows.Forms.Button();
            this.lblGross = new atACCFramework.UserControls.atNumericLabel();
            this.dgItems = new System.Windows.Forms.DataGridView();
            this.colslno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colpcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colpname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Batch = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFreeQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVAT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFooter = new atACCFramework.UserControls.atPanel2();
            this.lblerror = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblsalestype = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblTypeCap = new System.Windows.Forms.Label();
            this.txttockenNumber = new RMS.Controls.TextBoxEx();
            this.lblcurrentdatetime = new System.Windows.Forms.Label();
            this.lbluser = new System.Windows.Forms.Label();
            this.lblUserCaption = new System.Windows.Forms.Label();
            this.lbldepo = new System.Windows.Forms.Label();
            this.lblDepotName = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.spPort = new System.IO.Ports.SerialPort(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.btnlocksplitter = new System.Windows.Forms.Button();
            this.pnlnumpad = new System.Windows.Forms.Panel();
            this.numkeypad = new atACCFramework.UserControls.NumKeyBoardPOS();
            this.btnclosenumpad = new System.Windows.Forms.Button();
            this.skyLabel2 = new RMS.Controls.SkyLabel();
            this.pnlpayments = new System.Windows.Forms.Panel();
            this.btnMorePay = new System.Windows.Forms.Button();
            this.btncredit = new System.Windows.Forms.Button();
            this.btnclosepay = new System.Windows.Forms.Button();
            this.btnCashPay = new System.Windows.Forms.Button();
            this.skyLabel1 = new RMS.Controls.SkyLabel();
            this.btnCardPay = new System.Windows.Forms.Button();
            this.btnEwallet = new System.Windows.Forms.Button();
            this.pnlmoreoptions = new RMS.Controls.SkyPanel();
            this.btnCancelOrder = new System.Windows.Forms.Button();
            this.btnTakeAwayDetails = new System.Windows.Forms.Button();
            this.btnSplitTable = new System.Windows.Forms.Button();
            this.btnWaiter = new System.Windows.Forms.Button();
            this.btnDeliveryMan = new System.Windows.Forms.Button();
            this.btnServiceProvider = new System.Windows.Forms.Button();
            this.btnMergeTable = new System.Windows.Forms.Button();
            this.btnclosemore = new System.Windows.Forms.Button();
            this.skyLabel3 = new RMS.Controls.SkyLabel();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnDriveThruDetails = new System.Windows.Forms.Button();
            this.btnKitchenNote = new System.Windows.Forms.Button();
            this.btnRetrive = new System.Windows.Forms.Button();
            this.btnHold = new System.Windows.Forms.Button();
            this.btnDeliveryDetails = new System.Windows.Forms.Button();
            this.pnlTotals = new RMS.Controls.SkyPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnoktotals = new System.Windows.Forms.Button();
            this.skyLabel5 = new RMS.Controls.SkyLabel();
            this.label7 = new System.Windows.Forms.Label();
            this.lblTotalDiscountCap = new System.Windows.Forms.Label();
            this.lblRoundOffCap = new System.Windows.Forms.Label();
            this.lblTotTax = new atACCFramework.UserControls.atNumericLabel();
            this.lblTotDiscount = new atACCFramework.UserControls.atNumericLabel();
            this.lblRoundoff = new atACCFramework.UserControls.atNumericLabel();
            this.pnlAddnlDiscount = new RMS.Controls.SkyPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnOK = new System.Windows.Forms.Button();
            this.numKeyBoardPOS1 = new atACCFramework.UserControls.NumKeyBoardPOS();
            this.label6 = new System.Windows.Forms.Label();
            this.txtAddnlRoundoff = new atACCFramework.UserControls.TextBoxExt();
            this.lblAddlRoundOff = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAddDisc = new atACCFramework.UserControls.TextBoxExt();
            this.lblAddnlDiscountPercCap = new System.Windows.Forms.Label();
            this.txtAddDiscPerc = new atACCFramework.UserControls.TextBoxExt();
            this.btnCloseAdnlDisc = new System.Windows.Forms.Button();
            this.skyLabel4 = new RMS.Controls.SkyLabel();
            this.pnlheader = new RMS.Controls.SkyPanel();
            this.btnBack = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtspecialNote = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.chkprintwhilesave = new RMS.Controls.CheckBoxTouch();
            this.btnPanelDown = new System.Windows.Forms.Button();
            this.btnPanelUp = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.dtVoucherDate = new System.Windows.Forms.DateTimePicker();
            this.btnCustomer = new System.Windows.Forms.Button();
            this.btnLookup = new System.Windows.Forms.Button();
            this.txtBarcode = new atACCFramework.UserControls.TextBoxExt();
            this.pnlCharges = new RMS.Controls.SkyPanel();
            this.btnDeliveryCharge = new System.Windows.Forms.Button();
            this.btnPackingCharge = new System.Windows.Forms.Button();
            this.btnServiceCharge = new System.Windows.Forms.Button();
            this.lblwaiter = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbldeliveryMan = new System.Windows.Forms.Label();
            this.lbldeliverymancap = new System.Windows.Forms.Label();
            this.pnltitle = new RMS.Controls.SkyPanel();
            this.label8 = new System.Windows.Forms.Label();
            this.lblnoofguestcap = new System.Windows.Forms.Label();
            this.lblnoofguests = new System.Windows.Forms.Label();
            this.lblkottype = new System.Windows.Forms.Label();
            this.lblmobilenumber = new System.Windows.Forms.Label();
            this.lblBilled = new System.Windows.Forms.Label();
            this.btnTable = new System.Windows.Forms.Button();
            this.btnkottype = new System.Windows.Forms.Button();
            this.lbltablename = new System.Windows.Forms.Label();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.txtVoucherNo = new RMS.Controls.TextBoxEx();
            this.button4 = new System.Windows.Forms.Button();
            this.btnKitchenNote2 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.flowlayoutgroups.SuspendLayout();
            this.skyPanel1.SuspendLayout();
            this.pnlPlusBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.pnlnumpad.SuspendLayout();
            this.pnlpayments.SuspendLayout();
            this.pnlmoreoptions.SuspendLayout();
            this.pnlTotals.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlAddnlDiscount.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlheader.SuspendLayout();
            this.pnlCharges.SuspendLayout();
            this.pnltitle.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            resources.ApplyResources(this.splitContainer1, "splitContainer1");
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.flowlayoutproducts);
            this.splitContainer1.Panel1.Controls.Add(this.flowlayoutgroups);
            this.splitContainer1.Panel1.Controls.Add(this.skyPanel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.lblcomplimentary);
            this.splitContainer1.Panel2.Controls.Add(this.chkcomplimentary);
            this.splitContainer1.Panel2.Controls.Add(this.btnDirectBill);
            this.splitContainer1.Panel2.Controls.Add(this.btnMakeBill);
            this.splitContainer1.Panel2.Controls.Add(this.lblGrandAmount);
            this.splitContainer1.Panel2.Controls.Add(this.lblTotalQty);
            this.splitContainer1.Panel2.Controls.Add(this.btnSave);
            this.splitContainer1.Panel2.Controls.Add(this.lblGrossAmountCap);
            this.splitContainer1.Panel2.Controls.Add(this.lblTotalQtyCap);
            this.splitContainer1.Panel2.Controls.Add(this.pnlPlusBar);
            this.splitContainer1.Panel2.Controls.Add(this.lblGross);
            this.splitContainer1.Panel2.Controls.Add(this.dgItems);
            this.splitContainer1.Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel2_Paint);
            // 
            // flowlayoutproducts
            // 
            this.flowlayoutproducts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.flowlayoutproducts, "flowlayoutproducts");
            this.flowlayoutproducts.Name = "flowlayoutproducts";
            // 
            // flowlayoutgroups
            // 
            resources.ApplyResources(this.flowlayoutgroups, "flowlayoutgroups");
            this.flowlayoutgroups.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowlayoutgroups.Controls.Add(this.touchableFlowLayoutPanel1);
            this.flowlayoutgroups.Name = "flowlayoutgroups";
            // 
            // touchableFlowLayoutPanel1
            // 
            resources.ApplyResources(this.touchableFlowLayoutPanel1, "touchableFlowLayoutPanel1");
            this.touchableFlowLayoutPanel1.Name = "touchableFlowLayoutPanel1";
            // 
            // skyPanel1
            // 
            this.skyPanel1.Controls.Add(this.btncustomerbill);
            this.skyPanel1.Controls.Add(this.flowpages);
            this.skyPanel1.Controls.Add(this.btnMoreOptions);
            this.skyPanel1.Controls.Add(this.btnPayments);
            this.skyPanel1.Controls.Add(this.btnNew);
            this.skyPanel1.Controls.Add(this.btnSearchBill);
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.Name = "skyPanel1";
            // 
            // btncustomerbill
            // 
            this.btncustomerbill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btncustomerbill.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btncustomerbill.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btncustomerbill, "btncustomerbill");
            this.btncustomerbill.ForeColor = System.Drawing.Color.White;
            this.btncustomerbill.Name = "btncustomerbill";
            this.btncustomerbill.UseVisualStyleBackColor = false;
            this.btncustomerbill.Click += new System.EventHandler(this.btncustomerbill_Click);
            // 
            // flowpages
            // 
            resources.ApplyResources(this.flowpages, "flowpages");
            this.flowpages.Name = "flowpages";
            // 
            // btnMoreOptions
            // 
            this.btnMoreOptions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnMoreOptions.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnMoreOptions.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnMoreOptions, "btnMoreOptions");
            this.btnMoreOptions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnMoreOptions.Name = "btnMoreOptions";
            this.btnMoreOptions.UseVisualStyleBackColor = false;
            this.btnMoreOptions.Click += new System.EventHandler(this.btnMoreOptions_Click);
            // 
            // btnPayments
            // 
            this.btnPayments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnPayments.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnPayments.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnPayments, "btnPayments");
            this.btnPayments.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnPayments.Name = "btnPayments";
            this.btnPayments.UseVisualStyleBackColor = false;
            this.btnPayments.Click += new System.EventHandler(this.btnPayments_Click);
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNew.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnNew.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnNew, "btnNew");
            this.btnNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnNew.Name = "btnNew";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSearchBill
            // 
            this.btnSearchBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSearchBill.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSearchBill.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSearchBill, "btnSearchBill");
            this.btnSearchBill.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnSearchBill.Name = "btnSearchBill";
            this.btnSearchBill.UseVisualStyleBackColor = false;
            this.btnSearchBill.Click += new System.EventHandler(this.btnSearchBill_Click);
            // 
            // lblcomplimentary
            // 
            resources.ApplyResources(this.lblcomplimentary, "lblcomplimentary");
            this.lblcomplimentary.ForeColor = System.Drawing.Color.Black;
            this.lblcomplimentary.Name = "lblcomplimentary";
            // 
            // chkcomplimentary
            // 
            resources.ApplyResources(this.chkcomplimentary, "chkcomplimentary");
            this.chkcomplimentary.Name = "chkcomplimentary";
            this.chkcomplimentary.UseVisualStyleBackColor = true;
            this.chkcomplimentary.CheckedChanged += new System.EventHandler(this.chkcomplimentary_CheckedChanged);
            this.chkcomplimentary.MouseEnter += new System.EventHandler(this.chkcomplimentary_MouseEnter);
            // 
            // btnDirectBill
            // 
            resources.ApplyResources(this.btnDirectBill, "btnDirectBill");
            this.btnDirectBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDirectBill.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnDirectBill.FlatAppearance.BorderSize = 0;
            this.btnDirectBill.ForeColor = System.Drawing.Color.White;
            this.btnDirectBill.Name = "btnDirectBill";
            this.btnDirectBill.UseVisualStyleBackColor = false;
            this.btnDirectBill.Click += new System.EventHandler(this.btnSaveOnly_Click);
            // 
            // btnMakeBill
            // 
            resources.ApplyResources(this.btnMakeBill, "btnMakeBill");
            this.btnMakeBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnMakeBill.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnMakeBill.FlatAppearance.BorderSize = 0;
            this.btnMakeBill.ForeColor = System.Drawing.Color.White;
            this.btnMakeBill.Name = "btnMakeBill";
            this.btnMakeBill.UseVisualStyleBackColor = false;
            this.btnMakeBill.Click += new System.EventHandler(this.btnMakeBill_Click);
            // 
            // lblGrandAmount
            // 
            resources.ApplyResources(this.lblGrandAmount, "lblGrandAmount");
            this.lblGrandAmount.BackColor = System.Drawing.Color.LightGray;
            this.lblGrandAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.lblGrandAmount.Format = "N2";
            this.lblGrandAmount.Name = "lblGrandAmount";
            this.lblGrandAmount.RequiredField = false;
            this.lblGrandAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblTotalQty
            // 
            resources.ApplyResources(this.lblTotalQty, "lblTotalQty");
            this.lblTotalQty.BackColor = System.Drawing.Color.White;
            this.lblTotalQty.Format = "N2";
            this.lblTotalQty.Name = "lblTotalQty";
            this.lblTotalQty.RequiredField = false;
            this.lblTotalQty.Value = new decimal(new int[] {
            0,
            0,
            0,
            65536});
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblGrossAmountCap
            // 
            resources.ApplyResources(this.lblGrossAmountCap, "lblGrossAmountCap");
            this.lblGrossAmountCap.ForeColor = System.Drawing.Color.Black;
            this.lblGrossAmountCap.Name = "lblGrossAmountCap";
            // 
            // lblTotalQtyCap
            // 
            resources.ApplyResources(this.lblTotalQtyCap, "lblTotalQtyCap");
            this.lblTotalQtyCap.ForeColor = System.Drawing.Color.Black;
            this.lblTotalQtyCap.Name = "lblTotalQtyCap";
            // 
            // pnlPlusBar
            // 
            resources.ApplyResources(this.pnlPlusBar, "pnlPlusBar");
            this.pnlPlusBar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlPlusBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPlusBar.Controls.Add(this.button7);
            this.pnlPlusBar.Controls.Add(this.btnKitchenNote2);
            this.pnlPlusBar.Controls.Add(this.button4);
            this.pnlPlusBar.Controls.Add(this.btntotals);
            this.pnlPlusBar.Controls.Add(this.button6);
            this.pnlPlusBar.Controls.Add(this.btnAddnlDisc);
            this.pnlPlusBar.Controls.Add(this.button3);
            this.pnlPlusBar.Controls.Add(this.button2);
            this.pnlPlusBar.Controls.Add(this.btnNumPad);
            this.pnlPlusBar.Controls.Add(this.btnKeyboard);
            this.pnlPlusBar.Controls.Add(this.btnCancelItem);
            this.pnlPlusBar.Controls.Add(this.button1);
            this.pnlPlusBar.Controls.Add(this.button67);
            this.pnlPlusBar.Controls.Add(this.button66);
            this.pnlPlusBar.Controls.Add(this.button65);
            this.pnlPlusBar.Controls.Add(this.button64);
            this.pnlPlusBar.Controls.Add(this.btnRemoveRow);
            this.pnlPlusBar.Controls.Add(this.btnSeperator0);
            this.pnlPlusBar.Controls.Add(this.btnMinus);
            this.pnlPlusBar.Controls.Add(this.btnPlus);
            this.pnlPlusBar.Name = "pnlPlusBar";
            // 
            // btntotals
            // 
            this.btntotals.BackColor = System.Drawing.Color.White;
            this.btntotals.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btntotals.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btntotals, "btntotals");
            this.btntotals.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btntotals.Name = "btntotals";
            this.btntotals.UseVisualStyleBackColor = false;
            this.btntotals.Click += new System.EventHandler(this.btntotals_Click);
            // 
            // button6
            // 
            this.button6.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.button6, "button6");
            this.button6.Name = "button6";
            this.button6.UseVisualStyleBackColor = true;
            // 
            // btnAddnlDisc
            // 
            this.btnAddnlDisc.BackColor = System.Drawing.Color.White;
            this.btnAddnlDisc.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnAddnlDisc.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnAddnlDisc, "btnAddnlDisc");
            this.btnAddnlDisc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAddnlDisc.Name = "btnAddnlDisc";
            this.btnAddnlDisc.UseVisualStyleBackColor = false;
            this.btnAddnlDisc.Click += new System.EventHandler(this.btnAddnlDisc_Click);
            // 
            // button3
            // 
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.button3, "button3");
            this.button3.Name = "button3";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.button2, "button2");
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // btnNumPad
            // 
            this.btnNumPad.BackColor = System.Drawing.Color.White;
            this.btnNumPad.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnNumPad.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnNumPad, "btnNumPad");
            this.btnNumPad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNumPad.Name = "btnNumPad";
            this.btnNumPad.UseVisualStyleBackColor = false;
            this.btnNumPad.Click += new System.EventHandler(this.btnNumPad_Click);
            // 
            // btnKeyboard
            // 
            this.btnKeyboard.BackColor = System.Drawing.Color.White;
            this.btnKeyboard.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnKeyboard.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnKeyboard, "btnKeyboard");
            this.btnKeyboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnKeyboard.Name = "btnKeyboard";
            this.btnKeyboard.UseVisualStyleBackColor = false;
            this.btnKeyboard.Click += new System.EventHandler(this.btnKeyboard_Click);
            // 
            // btnCancelItem
            // 
            this.btnCancelItem.BackColor = System.Drawing.Color.White;
            this.btnCancelItem.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnCancelItem.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCancelItem, "btnCancelItem");
            this.btnCancelItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancelItem.Name = "btnCancelItem";
            this.btnCancelItem.UseVisualStyleBackColor = false;
            this.btnCancelItem.Click += new System.EventHandler(this.btnCancelItem_Click);
            // 
            // button1
            // 
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button67
            // 
            this.button67.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.button67, "button67");
            this.button67.Name = "button67";
            this.button67.UseVisualStyleBackColor = true;
            // 
            // button66
            // 
            this.button66.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.button66, "button66");
            this.button66.Name = "button66";
            this.button66.UseVisualStyleBackColor = true;
            // 
            // button65
            // 
            this.button65.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.button65, "button65");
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
            this.btnRemoveRow.Click += new System.EventHandler(this.btnRemoveRow_Click);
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
            // lblGross
            // 
            resources.ApplyResources(this.lblGross, "lblGross");
            this.lblGross.BackColor = System.Drawing.Color.White;
            this.lblGross.Format = "N2";
            this.lblGross.Name = "lblGross";
            this.lblGross.RequiredField = false;
            this.lblGross.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // dgItems
            // 
            this.dgItems.AllowUserToAddRows = false;
            this.dgItems.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgItems.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgItems, "dgItems");
            this.dgItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgItems.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgItems.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgItems.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgItems.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colslno,
            this.colpcode,
            this.colpname,
            this.col_Batch,
            this.colQty,
            this.colUnit,
            this.colFreeQty,
            this.colRate,
            this.colCGST,
            this.colSGST,
            this.colIGST,
            this.colVAT,
            this.colNetAmount});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Open Sans", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgItems.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgItems.GridColor = System.Drawing.SystemColors.Control;
            this.dgItems.Name = "dgItems";
            this.dgItems.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgItems.RowHeadersVisible = false;
            this.dgItems.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgItems.RowTemplate.Height = 35;
            this.dgItems.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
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
            resources.ApplyResources(this.colpcode, "colpcode");
            this.colpcode.Name = "colpcode";
            this.colpcode.ReadOnly = true;
            // 
            // colpname
            // 
            this.colpname.DataPropertyName = "ProductName";
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colpname.DefaultCellStyle = dataGridViewCellStyle3;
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
            // colQty
            // 
            this.colQty.DataPropertyName = "Qty";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colQty.DefaultCellStyle = dataGridViewCellStyle4;
            this.colQty.FillWeight = 71.59125F;
            resources.ApplyResources(this.colQty, "colQty");
            this.colQty.Name = "colQty";
            this.colQty.ReadOnly = true;
            // 
            // colUnit
            // 
            this.colUnit.DataPropertyName = "UnitName";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colUnit.DefaultCellStyle = dataGridViewCellStyle5;
            resources.ApplyResources(this.colUnit, "colUnit");
            this.colUnit.Name = "colUnit";
            this.colUnit.ReadOnly = true;
            // 
            // colFreeQty
            // 
            this.colFreeQty.DataPropertyName = "FreeQty";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colFreeQty.DefaultCellStyle = dataGridViewCellStyle6;
            resources.ApplyResources(this.colFreeQty, "colFreeQty");
            this.colFreeQty.Name = "colFreeQty";
            this.colFreeQty.ReadOnly = true;
            // 
            // colRate
            // 
            this.colRate.DataPropertyName = "Rate";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colRate.DefaultCellStyle = dataGridViewCellStyle7;
            this.colRate.FillWeight = 97.0194F;
            resources.ApplyResources(this.colRate, "colRate");
            this.colRate.Name = "colRate";
            this.colRate.ReadOnly = true;
            // 
            // colCGST
            // 
            this.colCGST.DataPropertyName = "CGSTAmount";
            resources.ApplyResources(this.colCGST, "colCGST");
            this.colCGST.Name = "colCGST";
            this.colCGST.ReadOnly = true;
            // 
            // colSGST
            // 
            this.colSGST.DataPropertyName = "SGSTAmount";
            resources.ApplyResources(this.colSGST, "colSGST");
            this.colSGST.Name = "colSGST";
            this.colSGST.ReadOnly = true;
            // 
            // colIGST
            // 
            this.colIGST.DataPropertyName = "IGSTAmount";
            resources.ApplyResources(this.colIGST, "colIGST");
            this.colIGST.Name = "colIGST";
            this.colIGST.ReadOnly = true;
            // 
            // colVAT
            // 
            this.colVAT.DataPropertyName = "VATAmount";
            resources.ApplyResources(this.colVAT, "colVAT");
            this.colVAT.Name = "colVAT";
            this.colVAT.ReadOnly = true;
            // 
            // colNetAmount
            // 
            this.colNetAmount.DataPropertyName = "NetAmount";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colNetAmount.DefaultCellStyle = dataGridViewCellStyle8;
            this.colNetAmount.FillWeight = 126.9036F;
            resources.ApplyResources(this.colNetAmount, "colNetAmount");
            this.colNetAmount.Name = "colNetAmount";
            this.colNetAmount.ReadOnly = true;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlFooter.Controls.Add(this.lblerror);
            this.pnlFooter.Controls.Add(this.lblStatus);
            this.pnlFooter.Controls.Add(this.lblsalestype);
            this.pnlFooter.Controls.Add(this.label5);
            this.pnlFooter.Controls.Add(this.lblTypeCap);
            this.pnlFooter.Controls.Add(this.txttockenNumber);
            this.pnlFooter.Controls.Add(this.lblcurrentdatetime);
            this.pnlFooter.Controls.Add(this.lbluser);
            this.pnlFooter.Controls.Add(this.lblUserCaption);
            this.pnlFooter.Controls.Add(this.lbldepo);
            this.pnlFooter.Controls.Add(this.lblDepotName);
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.Name = "pnlFooter";
            // 
            // lblerror
            // 
            resources.ApplyResources(this.lblerror, "lblerror");
            this.lblerror.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(142)))), ((int)(((byte)(156)))));
            this.lblerror.Name = "lblerror";
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.ForeColor = System.Drawing.Color.Crimson;
            this.lblStatus.Name = "lblStatus";
            // 
            // lblsalestype
            // 
            resources.ApplyResources(this.lblsalestype, "lblsalestype");
            this.lblsalestype.Name = "lblsalestype";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Name = "label5";
            // 
            // lblTypeCap
            // 
            resources.ApplyResources(this.lblTypeCap, "lblTypeCap");
            this.lblTypeCap.Name = "lblTypeCap";
            // 
            // txttockenNumber
            // 
            this.txttockenNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            resources.ApplyResources(this.txttockenNumber, "txttockenNumber");
            this.txttockenNumber.Format = null;
            this.txttockenNumber.isAllowNegative = false;
            this.txttockenNumber.isNumeric = false;
            this.txttockenNumber.Name = "txttockenNumber";
            this.txttockenNumber.ReadOnly = true;
            this.txttockenNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            this.lblUserCaption.Click += new System.EventHandler(this.lblUserCaption_Click);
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
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btnlocksplitter
            // 
            this.btnlocksplitter.BackColor = System.Drawing.Color.White;
            this.btnlocksplitter.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnlocksplitter.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnlocksplitter, "btnlocksplitter");
            this.btnlocksplitter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnlocksplitter.Name = "btnlocksplitter";
            this.toolTip1.SetToolTip(this.btnlocksplitter, resources.GetString("btnlocksplitter.ToolTip"));
            this.btnlocksplitter.UseVisualStyleBackColor = false;
            this.btnlocksplitter.Click += new System.EventHandler(this.btnlocksplitter_Click);
            // 
            // pnlnumpad
            // 
            this.pnlnumpad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlnumpad.Controls.Add(this.numkeypad);
            this.pnlnumpad.Controls.Add(this.btnclosenumpad);
            this.pnlnumpad.Controls.Add(this.skyLabel2);
            resources.ApplyResources(this.pnlnumpad, "pnlnumpad");
            this.pnlnumpad.Name = "pnlnumpad";
            // 
            // numkeypad
            // 
            this.numkeypad.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.numkeypad, "numkeypad");
            this.numkeypad.Name = "numkeypad";
            // 
            // btnclosenumpad
            // 
            resources.ApplyResources(this.btnclosenumpad, "btnclosenumpad");
            this.btnclosenumpad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.btnclosenumpad.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnclosenumpad.FlatAppearance.BorderSize = 0;
            this.btnclosenumpad.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnclosenumpad.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnclosenumpad.ForeColor = System.Drawing.Color.Red;
            this.btnclosenumpad.Name = "btnclosenumpad";
            this.btnclosenumpad.TabStop = false;
            this.btnclosenumpad.UseVisualStyleBackColor = false;
            this.btnclosenumpad.Click += new System.EventHandler(this.btnclosenumpad_Click);
            // 
            // skyLabel2
            // 
            this.skyLabel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.skyLabel2, "skyLabel2");
            this.skyLabel2.ForeColor = System.Drawing.Color.White;
            this.skyLabel2.Name = "skyLabel2";
            // 
            // pnlpayments
            // 
            this.pnlpayments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlpayments.Controls.Add(this.btnMorePay);
            this.pnlpayments.Controls.Add(this.btncredit);
            this.pnlpayments.Controls.Add(this.btnclosepay);
            this.pnlpayments.Controls.Add(this.btnCashPay);
            this.pnlpayments.Controls.Add(this.skyLabel1);
            this.pnlpayments.Controls.Add(this.btnCardPay);
            this.pnlpayments.Controls.Add(this.btnEwallet);
            resources.ApplyResources(this.pnlpayments, "pnlpayments");
            this.pnlpayments.Name = "pnlpayments";
            // 
            // btnMorePay
            // 
            this.btnMorePay.BackColor = System.Drawing.Color.DimGray;
            this.btnMorePay.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnMorePay.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnMorePay, "btnMorePay");
            this.btnMorePay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnMorePay.Name = "btnMorePay";
            this.btnMorePay.UseVisualStyleBackColor = false;
            this.btnMorePay.Click += new System.EventHandler(this.btnMorePay_Click);
            // 
            // btncredit
            // 
            this.btncredit.BackColor = System.Drawing.Color.DimGray;
            this.btncredit.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btncredit.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btncredit, "btncredit");
            this.btncredit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btncredit.Name = "btncredit";
            this.btncredit.UseVisualStyleBackColor = false;
            this.btncredit.Click += new System.EventHandler(this.btncredit_Click);
            // 
            // btnclosepay
            // 
            resources.ApplyResources(this.btnclosepay, "btnclosepay");
            this.btnclosepay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.btnclosepay.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnclosepay.FlatAppearance.BorderSize = 0;
            this.btnclosepay.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnclosepay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnclosepay.ForeColor = System.Drawing.Color.Red;
            this.btnclosepay.Name = "btnclosepay";
            this.btnclosepay.TabStop = false;
            this.btnclosepay.UseVisualStyleBackColor = false;
            this.btnclosepay.Click += new System.EventHandler(this.btnclosepay_Click);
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
            // skyLabel1
            // 
            this.skyLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.skyLabel1, "skyLabel1");
            this.skyLabel1.ForeColor = System.Drawing.Color.White;
            this.skyLabel1.Name = "skyLabel1";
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
            // btnEwallet
            // 
            this.btnEwallet.BackColor = System.Drawing.Color.DimGray;
            this.btnEwallet.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnEwallet.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnEwallet, "btnEwallet");
            this.btnEwallet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnEwallet.Name = "btnEwallet";
            this.btnEwallet.UseVisualStyleBackColor = false;
            this.btnEwallet.Click += new System.EventHandler(this.btnEwallet_Click);
            // 
            // pnlmoreoptions
            // 
            this.pnlmoreoptions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlmoreoptions.Controls.Add(this.btnCancelOrder);
            this.pnlmoreoptions.Controls.Add(this.btnTakeAwayDetails);
            this.pnlmoreoptions.Controls.Add(this.btnSplitTable);
            this.pnlmoreoptions.Controls.Add(this.btnWaiter);
            this.pnlmoreoptions.Controls.Add(this.btnDeliveryMan);
            this.pnlmoreoptions.Controls.Add(this.btnServiceProvider);
            this.pnlmoreoptions.Controls.Add(this.btnMergeTable);
            this.pnlmoreoptions.Controls.Add(this.btnclosemore);
            this.pnlmoreoptions.Controls.Add(this.skyLabel3);
            this.pnlmoreoptions.Controls.Add(this.btnPrint);
            this.pnlmoreoptions.Controls.Add(this.btnDelete);
            this.pnlmoreoptions.Controls.Add(this.btnDriveThruDetails);
            this.pnlmoreoptions.Controls.Add(this.btnKitchenNote);
            this.pnlmoreoptions.Controls.Add(this.btnRetrive);
            this.pnlmoreoptions.Controls.Add(this.btnHold);
            this.pnlmoreoptions.Controls.Add(this.btnDeliveryDetails);
            resources.ApplyResources(this.pnlmoreoptions, "pnlmoreoptions");
            this.pnlmoreoptions.Name = "pnlmoreoptions";
            // 
            // btnCancelOrder
            // 
            this.btnCancelOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            resources.ApplyResources(this.btnCancelOrder, "btnCancelOrder");
            this.btnCancelOrder.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnCancelOrder.FlatAppearance.BorderSize = 0;
            this.btnCancelOrder.ForeColor = System.Drawing.Color.White;
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.UseVisualStyleBackColor = false;
            this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);
            // 
            // btnTakeAwayDetails
            // 
            this.btnTakeAwayDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            resources.ApplyResources(this.btnTakeAwayDetails, "btnTakeAwayDetails");
            this.btnTakeAwayDetails.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnTakeAwayDetails.FlatAppearance.BorderSize = 0;
            this.btnTakeAwayDetails.ForeColor = System.Drawing.Color.White;
            this.btnTakeAwayDetails.Name = "btnTakeAwayDetails";
            this.btnTakeAwayDetails.UseVisualStyleBackColor = false;
            this.btnTakeAwayDetails.Click += new System.EventHandler(this.btnTakeAwayDetails_Click);
            // 
            // btnSplitTable
            // 
            this.btnSplitTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            resources.ApplyResources(this.btnSplitTable, "btnSplitTable");
            this.btnSplitTable.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSplitTable.FlatAppearance.BorderSize = 0;
            this.btnSplitTable.ForeColor = System.Drawing.Color.White;
            this.btnSplitTable.Name = "btnSplitTable";
            this.btnSplitTable.UseVisualStyleBackColor = false;
            this.btnSplitTable.Click += new System.EventHandler(this.btnSplitTable_Click);
            // 
            // btnWaiter
            // 
            this.btnWaiter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            resources.ApplyResources(this.btnWaiter, "btnWaiter");
            this.btnWaiter.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnWaiter.FlatAppearance.BorderSize = 0;
            this.btnWaiter.ForeColor = System.Drawing.Color.White;
            this.btnWaiter.Name = "btnWaiter";
            this.btnWaiter.UseVisualStyleBackColor = false;
            this.btnWaiter.Click += new System.EventHandler(this.btnWaiter_Click);
            // 
            // btnDeliveryMan
            // 
            this.btnDeliveryMan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            resources.ApplyResources(this.btnDeliveryMan, "btnDeliveryMan");
            this.btnDeliveryMan.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnDeliveryMan.FlatAppearance.BorderSize = 0;
            this.btnDeliveryMan.ForeColor = System.Drawing.Color.White;
            this.btnDeliveryMan.Name = "btnDeliveryMan";
            this.btnDeliveryMan.UseVisualStyleBackColor = false;
            this.btnDeliveryMan.Click += new System.EventHandler(this.btnDeliveryMan_Click);
            // 
            // btnServiceProvider
            // 
            this.btnServiceProvider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            resources.ApplyResources(this.btnServiceProvider, "btnServiceProvider");
            this.btnServiceProvider.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnServiceProvider.FlatAppearance.BorderSize = 0;
            this.btnServiceProvider.ForeColor = System.Drawing.Color.White;
            this.btnServiceProvider.Name = "btnServiceProvider";
            this.btnServiceProvider.UseVisualStyleBackColor = false;
            this.btnServiceProvider.Click += new System.EventHandler(this.btnServiceProvider_Click);
            // 
            // btnMergeTable
            // 
            this.btnMergeTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnMergeTable.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnMergeTable.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnMergeTable, "btnMergeTable");
            this.btnMergeTable.ForeColor = System.Drawing.Color.White;
            this.btnMergeTable.Name = "btnMergeTable";
            this.btnMergeTable.UseVisualStyleBackColor = false;
            this.btnMergeTable.Click += new System.EventHandler(this.btnMergeTable_Click);
            // 
            // btnclosemore
            // 
            resources.ApplyResources(this.btnclosemore, "btnclosemore");
            this.btnclosemore.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.btnclosemore.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnclosemore.FlatAppearance.BorderSize = 0;
            this.btnclosemore.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnclosemore.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnclosemore.ForeColor = System.Drawing.Color.Red;
            this.btnclosemore.Name = "btnclosemore";
            this.btnclosemore.TabStop = false;
            this.btnclosemore.UseVisualStyleBackColor = false;
            this.btnclosemore.Click += new System.EventHandler(this.btnclosemore_Click);
            // 
            // skyLabel3
            // 
            this.skyLabel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.skyLabel3, "skyLabel3");
            this.skyLabel3.ForeColor = System.Drawing.Color.White;
            this.skyLabel3.Name = "skyLabel3";
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnPrint.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnPrint, "btnPrint");
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDelete, "btnDelete");
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnDriveThruDetails
            // 
            this.btnDriveThruDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            resources.ApplyResources(this.btnDriveThruDetails, "btnDriveThruDetails");
            this.btnDriveThruDetails.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnDriveThruDetails.FlatAppearance.BorderSize = 0;
            this.btnDriveThruDetails.ForeColor = System.Drawing.Color.White;
            this.btnDriveThruDetails.Name = "btnDriveThruDetails";
            this.btnDriveThruDetails.UseVisualStyleBackColor = false;
            this.btnDriveThruDetails.Click += new System.EventHandler(this.btnDriveThruDetails_Click);
            // 
            // btnKitchenNote
            // 
            this.btnKitchenNote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnKitchenNote.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnKitchenNote.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnKitchenNote, "btnKitchenNote");
            this.btnKitchenNote.ForeColor = System.Drawing.Color.White;
            this.btnKitchenNote.Name = "btnKitchenNote";
            this.btnKitchenNote.UseVisualStyleBackColor = false;
            this.btnKitchenNote.Click += new System.EventHandler(this.btnKitchenNote_Click);
            // 
            // btnRetrive
            // 
            this.btnRetrive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnRetrive.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnRetrive.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnRetrive, "btnRetrive");
            this.btnRetrive.ForeColor = System.Drawing.Color.White;
            this.btnRetrive.Name = "btnRetrive";
            this.btnRetrive.UseVisualStyleBackColor = false;
            this.btnRetrive.Click += new System.EventHandler(this.btnRetrive_Click);
            // 
            // btnHold
            // 
            this.btnHold.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnHold.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnHold.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnHold, "btnHold");
            this.btnHold.ForeColor = System.Drawing.Color.White;
            this.btnHold.Name = "btnHold";
            this.btnHold.UseVisualStyleBackColor = false;
            this.btnHold.Click += new System.EventHandler(this.btnHold_Click);
            // 
            // btnDeliveryDetails
            // 
            this.btnDeliveryDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            resources.ApplyResources(this.btnDeliveryDetails, "btnDeliveryDetails");
            this.btnDeliveryDetails.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnDeliveryDetails.FlatAppearance.BorderSize = 0;
            this.btnDeliveryDetails.ForeColor = System.Drawing.Color.White;
            this.btnDeliveryDetails.Name = "btnDeliveryDetails";
            this.btnDeliveryDetails.UseVisualStyleBackColor = false;
            this.btnDeliveryDetails.Click += new System.EventHandler(this.btnDeliveryDetails_Click);
            // 
            // pnlTotals
            // 
            this.pnlTotals.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotals.Controls.Add(this.panel2);
            this.pnlTotals.Controls.Add(this.skyLabel5);
            this.pnlTotals.Controls.Add(this.label7);
            this.pnlTotals.Controls.Add(this.lblTotalDiscountCap);
            this.pnlTotals.Controls.Add(this.lblRoundOffCap);
            this.pnlTotals.Controls.Add(this.lblTotTax);
            this.pnlTotals.Controls.Add(this.lblTotDiscount);
            this.pnlTotals.Controls.Add(this.lblRoundoff);
            resources.ApplyResources(this.pnlTotals, "pnlTotals");
            this.pnlTotals.Name = "pnlTotals";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.panel2.Controls.Add(this.btnoktotals);
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Name = "panel2";
            // 
            // btnoktotals
            // 
            resources.ApplyResources(this.btnoktotals, "btnoktotals");
            this.btnoktotals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnoktotals.FlatAppearance.BorderSize = 0;
            this.btnoktotals.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnoktotals.Name = "btnoktotals";
            this.btnoktotals.UseVisualStyleBackColor = false;
            this.btnoktotals.Click += new System.EventHandler(this.btnoktotals_Click);
            // 
            // skyLabel5
            // 
            this.skyLabel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.skyLabel5, "skyLabel5");
            this.skyLabel5.ForeColor = System.Drawing.Color.White;
            this.skyLabel5.Name = "skyLabel5";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Name = "label7";
            // 
            // lblTotalDiscountCap
            // 
            resources.ApplyResources(this.lblTotalDiscountCap, "lblTotalDiscountCap");
            this.lblTotalDiscountCap.ForeColor = System.Drawing.Color.Black;
            this.lblTotalDiscountCap.Name = "lblTotalDiscountCap";
            // 
            // lblRoundOffCap
            // 
            resources.ApplyResources(this.lblRoundOffCap, "lblRoundOffCap");
            this.lblRoundOffCap.ForeColor = System.Drawing.Color.Black;
            this.lblRoundOffCap.Name = "lblRoundOffCap";
            // 
            // lblTotTax
            // 
            this.lblTotTax.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.lblTotTax, "lblTotTax");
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
            this.lblTotDiscount.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.lblTotDiscount, "lblTotDiscount");
            this.lblTotDiscount.Format = "N2";
            this.lblTotDiscount.Name = "lblTotDiscount";
            this.lblTotDiscount.RequiredField = false;
            this.lblTotDiscount.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // lblRoundoff
            // 
            this.lblRoundoff.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.lblRoundoff, "lblRoundoff");
            this.lblRoundoff.Format = "N2";
            this.lblRoundoff.Name = "lblRoundoff";
            this.lblRoundoff.RequiredField = false;
            this.lblRoundoff.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // pnlAddnlDiscount
            // 
            this.pnlAddnlDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAddnlDiscount.Controls.Add(this.panel1);
            this.pnlAddnlDiscount.Controls.Add(this.numKeyBoardPOS1);
            this.pnlAddnlDiscount.Controls.Add(this.label6);
            this.pnlAddnlDiscount.Controls.Add(this.txtAddnlRoundoff);
            this.pnlAddnlDiscount.Controls.Add(this.lblAddlRoundOff);
            this.pnlAddnlDiscount.Controls.Add(this.label2);
            this.pnlAddnlDiscount.Controls.Add(this.txtAddDisc);
            this.pnlAddnlDiscount.Controls.Add(this.lblAddnlDiscountPercCap);
            this.pnlAddnlDiscount.Controls.Add(this.txtAddDiscPerc);
            this.pnlAddnlDiscount.Controls.Add(this.btnCloseAdnlDisc);
            this.pnlAddnlDiscount.Controls.Add(this.skyLabel4);
            resources.ApplyResources(this.pnlAddnlDiscount, "pnlAddnlDiscount");
            this.pnlAddnlDiscount.Name = "pnlAddnlDiscount";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.panel1.Controls.Add(this.btnOK);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // numKeyBoardPOS1
            // 
            this.numKeyBoardPOS1.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.numKeyBoardPOS1, "numKeyBoardPOS1");
            this.numKeyBoardPOS1.Name = "numKeyBoardPOS1";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Name = "label6";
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
            this.txtAddnlRoundoff.isTouchable = false;
            this.txtAddnlRoundoff.Name = "txtAddnlRoundoff";
            this.txtAddnlRoundoff.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAddnlRoundoff.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txtAddnlRoundoff_MouseClick);
            this.txtAddnlRoundoff.Enter += new System.EventHandler(this.txtAddnlRoundoff_Enter);
            this.txtAddnlRoundoff.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAddnlRoundoff_KeyUp);
            this.txtAddnlRoundoff.Leave += new System.EventHandler(this.txtAddnlRoundoff_Leave);
            // 
            // lblAddlRoundOff
            // 
            resources.ApplyResources(this.lblAddlRoundOff, "lblAddlRoundOff");
            this.lblAddlRoundOff.ForeColor = System.Drawing.Color.Black;
            this.lblAddlRoundOff.Name = "lblAddlRoundOff";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // txtAddDisc
            // 
            this.txtAddDisc.BackColor = System.Drawing.SystemColors.Window;
            this.txtAddDisc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtAddDisc, "txtAddDisc");
            this.txtAddDisc.Format = null;
            this.txtAddDisc.isAllowNegative = false;
            this.txtAddDisc.isAllowSpecialChar = false;
            this.txtAddDisc.isNumbersOnly = false;
            this.txtAddDisc.isNumeric = true;
            this.txtAddDisc.isTouchable = false;
            this.txtAddDisc.Name = "txtAddDisc";
            this.txtAddDisc.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAddDisc.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txtAddDisc_MouseClick);
            this.txtAddDisc.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAddDisc_KeyUp);
            // 
            // lblAddnlDiscountPercCap
            // 
            resources.ApplyResources(this.lblAddnlDiscountPercCap, "lblAddnlDiscountPercCap");
            this.lblAddnlDiscountPercCap.ForeColor = System.Drawing.Color.Black;
            this.lblAddnlDiscountPercCap.Name = "lblAddnlDiscountPercCap";
            // 
            // txtAddDiscPerc
            // 
            this.txtAddDiscPerc.BackColor = System.Drawing.SystemColors.Window;
            this.txtAddDiscPerc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtAddDiscPerc, "txtAddDiscPerc");
            this.txtAddDiscPerc.Format = null;
            this.txtAddDiscPerc.isAllowNegative = false;
            this.txtAddDiscPerc.isAllowSpecialChar = false;
            this.txtAddDiscPerc.isNumbersOnly = false;
            this.txtAddDiscPerc.isNumeric = true;
            this.txtAddDiscPerc.isTouchable = false;
            this.txtAddDiscPerc.Name = "txtAddDiscPerc";
            this.txtAddDiscPerc.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAddDiscPerc.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txtAddDiscPerc_MouseClick);
            this.txtAddDiscPerc.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAddDiscPerc_KeyUp);
            // 
            // btnCloseAdnlDisc
            // 
            resources.ApplyResources(this.btnCloseAdnlDisc, "btnCloseAdnlDisc");
            this.btnCloseAdnlDisc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.btnCloseAdnlDisc.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnCloseAdnlDisc.FlatAppearance.BorderSize = 0;
            this.btnCloseAdnlDisc.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnCloseAdnlDisc.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnCloseAdnlDisc.ForeColor = System.Drawing.Color.Red;
            this.btnCloseAdnlDisc.Name = "btnCloseAdnlDisc";
            this.btnCloseAdnlDisc.TabStop = false;
            this.btnCloseAdnlDisc.UseVisualStyleBackColor = false;
            this.btnCloseAdnlDisc.Click += new System.EventHandler(this.btnCloseAdnlDisc_Click);
            // 
            // skyLabel4
            // 
            this.skyLabel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            resources.ApplyResources(this.skyLabel4, "skyLabel4");
            this.skyLabel4.ForeColor = System.Drawing.Color.White;
            this.skyLabel4.Name = "skyLabel4";
            // 
            // pnlheader
            // 
            this.pnlheader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlheader.Controls.Add(this.btnlocksplitter);
            this.pnlheader.Controls.Add(this.btnBack);
            this.pnlheader.Controls.Add(this.label1);
            this.pnlheader.Controls.Add(this.txtspecialNote);
            this.pnlheader.Controls.Add(this.label11);
            this.pnlheader.Controls.Add(this.chkprintwhilesave);
            this.pnlheader.Controls.Add(this.btnPanelDown);
            this.pnlheader.Controls.Add(this.btnPanelUp);
            this.pnlheader.Controls.Add(this.label3);
            this.pnlheader.Controls.Add(this.dtVoucherDate);
            this.pnlheader.Controls.Add(this.btnCustomer);
            this.pnlheader.Controls.Add(this.btnLookup);
            this.pnlheader.Controls.Add(this.txtBarcode);
            this.pnlheader.Controls.Add(this.pnlCharges);
            resources.ApplyResources(this.pnlheader, "pnlheader");
            this.pnlheader.Name = "pnlheader";
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            resources.ApplyResources(this.btnBack, "btnBack");
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Name = "btnBack";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // txtspecialNote
            // 
            resources.ApplyResources(this.txtspecialNote, "txtspecialNote");
            this.txtspecialNote.Name = "txtspecialNote";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Name = "label11";
            // 
            // chkprintwhilesave
            // 
            resources.ApplyResources(this.chkprintwhilesave, "chkprintwhilesave");
            this.chkprintwhilesave.Name = "chkprintwhilesave";
            this.chkprintwhilesave.UseVisualStyleBackColor = true;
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
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // dtVoucherDate
            // 
            resources.ApplyResources(this.dtVoucherDate, "dtVoucherDate");
            this.dtVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtVoucherDate.Name = "dtVoucherDate";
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
            this.btnCustomer.Click += new System.EventHandler(this.btnCustomer_Click);
            // 
            // btnLookup
            // 
            this.btnLookup.BackColor = System.Drawing.Color.White;
            this.btnLookup.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            resources.ApplyResources(this.btnLookup, "btnLookup");
            this.btnLookup.ForeColor = System.Drawing.Color.DimGray;
            this.btnLookup.Name = "btnLookup";
            this.btnLookup.TabStop = false;
            this.btnLookup.UseVisualStyleBackColor = false;
            this.btnLookup.Click += new System.EventHandler(this.btnLookup_Click);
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
            this.txtBarcode.isTouchable = true;
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.TabStop = false;
            this.txtBarcode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);
            this.txtBarcode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBarcode_KeyPress);
            // 
            // pnlCharges
            // 
            this.pnlCharges.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCharges.Controls.Add(this.btnDeliveryCharge);
            this.pnlCharges.Controls.Add(this.btnPackingCharge);
            this.pnlCharges.Controls.Add(this.btnServiceCharge);
            resources.ApplyResources(this.pnlCharges, "pnlCharges");
            this.pnlCharges.Name = "pnlCharges";
            // 
            // btnDeliveryCharge
            // 
            this.btnDeliveryCharge.BackColor = System.Drawing.Color.White;
            this.btnDeliveryCharge.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnDeliveryCharge.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDeliveryCharge, "btnDeliveryCharge");
            this.btnDeliveryCharge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeliveryCharge.Name = "btnDeliveryCharge";
            this.btnDeliveryCharge.UseVisualStyleBackColor = false;
            this.btnDeliveryCharge.Click += new System.EventHandler(this.btnDeliveryCharge_Click);
            // 
            // btnPackingCharge
            // 
            this.btnPackingCharge.BackColor = System.Drawing.Color.White;
            this.btnPackingCharge.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnPackingCharge.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnPackingCharge, "btnPackingCharge");
            this.btnPackingCharge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnPackingCharge.Name = "btnPackingCharge";
            this.btnPackingCharge.UseVisualStyleBackColor = false;
            this.btnPackingCharge.Click += new System.EventHandler(this.btnPackingCharge_Click);
            // 
            // btnServiceCharge
            // 
            this.btnServiceCharge.BackColor = System.Drawing.Color.White;
            this.btnServiceCharge.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnServiceCharge.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnServiceCharge, "btnServiceCharge");
            this.btnServiceCharge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnServiceCharge.Name = "btnServiceCharge";
            this.btnServiceCharge.UseVisualStyleBackColor = false;
            this.btnServiceCharge.Click += new System.EventHandler(this.btnServiceCharge_Click);
            // 
            // lblwaiter
            // 
            resources.ApplyResources(this.lblwaiter, "lblwaiter");
            this.lblwaiter.ForeColor = System.Drawing.Color.White;
            this.lblwaiter.Name = "lblwaiter";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Name = "label4";
            // 
            // lbldeliveryMan
            // 
            resources.ApplyResources(this.lbldeliveryMan, "lbldeliveryMan");
            this.lbldeliveryMan.ForeColor = System.Drawing.Color.White;
            this.lbldeliveryMan.Name = "lbldeliveryMan";
            // 
            // lbldeliverymancap
            // 
            resources.ApplyResources(this.lbldeliverymancap, "lbldeliverymancap");
            this.lbldeliverymancap.ForeColor = System.Drawing.Color.White;
            this.lbldeliverymancap.Name = "lbldeliverymancap";
            // 
            // pnltitle
            // 
            this.pnltitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnltitle.Controls.Add(this.label8);
            this.pnltitle.Controls.Add(this.lblwaiter);
            this.pnltitle.Controls.Add(this.label4);
            this.pnltitle.Controls.Add(this.lblnoofguestcap);
            this.pnltitle.Controls.Add(this.lblnoofguests);
            this.pnltitle.Controls.Add(this.lbldeliveryMan);
            this.pnltitle.Controls.Add(this.lbldeliverymancap);
            this.pnltitle.Controls.Add(this.lblkottype);
            this.pnltitle.Controls.Add(this.lblmobilenumber);
            this.pnltitle.Controls.Add(this.lblBilled);
            this.pnltitle.Controls.Add(this.btnTable);
            this.pnltitle.Controls.Add(this.btnkottype);
            this.pnltitle.Controls.Add(this.lbltablename);
            this.pnltitle.Controls.Add(this.btnSettings);
            this.pnltitle.Controls.Add(this.btnMinimize);
            this.pnltitle.Controls.Add(this.btnClose);
            this.pnltitle.Controls.Add(this.txtVoucherNo);
            resources.ApplyResources(this.pnltitle, "pnltitle");
            this.pnltitle.Name = "pnltitle";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Name = "label8";
            // 
            // lblnoofguestcap
            // 
            resources.ApplyResources(this.lblnoofguestcap, "lblnoofguestcap");
            this.lblnoofguestcap.ForeColor = System.Drawing.Color.White;
            this.lblnoofguestcap.Name = "lblnoofguestcap";
            // 
            // lblnoofguests
            // 
            resources.ApplyResources(this.lblnoofguests, "lblnoofguests");
            this.lblnoofguests.ForeColor = System.Drawing.Color.White;
            this.lblnoofguests.Name = "lblnoofguests";
            // 
            // lblkottype
            // 
            resources.ApplyResources(this.lblkottype, "lblkottype");
            this.lblkottype.ForeColor = System.Drawing.Color.White;
            this.lblkottype.Name = "lblkottype";
            // 
            // lblmobilenumber
            // 
            resources.ApplyResources(this.lblmobilenumber, "lblmobilenumber");
            this.lblmobilenumber.ForeColor = System.Drawing.Color.White;
            this.lblmobilenumber.Name = "lblmobilenumber";
            // 
            // lblBilled
            // 
            resources.ApplyResources(this.lblBilled, "lblBilled");
            this.lblBilled.ForeColor = System.Drawing.Color.White;
            this.lblBilled.Name = "lblBilled";
            // 
            // btnTable
            // 
            this.btnTable.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.btnTable, "btnTable");
            this.btnTable.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnTable.FlatAppearance.BorderSize = 0;
            this.btnTable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnTable.Name = "btnTable";
            this.btnTable.UseVisualStyleBackColor = false;
            this.btnTable.Click += new System.EventHandler(this.btnTable_Click);
            // 
            // btnkottype
            // 
            resources.ApplyResources(this.btnkottype, "btnkottype");
            this.btnkottype.BackColor = System.Drawing.Color.Transparent;
            this.btnkottype.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnkottype.FlatAppearance.BorderSize = 0;
            this.btnkottype.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnkottype.Name = "btnkottype";
            this.btnkottype.UseVisualStyleBackColor = false;
            this.btnkottype.Click += new System.EventHandler(this.btnkottype_Click);
            // 
            // lbltablename
            // 
            this.lbltablename.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.lbltablename, "lbltablename");
            this.lbltablename.ForeColor = System.Drawing.Color.White;
            this.lbltablename.Name = "lbltablename";
            // 
            // btnSettings
            // 
            resources.ApplyResources(this.btnSettings, "btnSettings");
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
            this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnMinimize.ForeColor = System.Drawing.Color.DarkGray;
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.TabStop = false;
            this.btnMinimize.UseVisualStyleBackColor = true;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.Format = null;
            this.txtVoucherNo.isAllowNegative = false;
            this.txtVoucherNo.isNumeric = false;
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.ReadOnly = true;
            this.txtVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // button4
            // 
            this.button4.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.button4, "button4");
            this.button4.Name = "button4";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // btnKitchenNote2
            // 
            this.btnKitchenNote2.BackColor = System.Drawing.Color.White;
            this.btnKitchenNote2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnKitchenNote2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnKitchenNote2, "btnKitchenNote2");
            this.btnKitchenNote2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnKitchenNote2.Name = "btnKitchenNote2";
            this.btnKitchenNote2.UseVisualStyleBackColor = false;
            this.btnKitchenNote2.Click += new System.EventHandler(this.btnKitchenNote2_Click);
            // 
            // button7
            // 
            this.button7.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            resources.ApplyResources(this.button7, "button7");
            this.button7.Name = "button7";
            this.button7.UseVisualStyleBackColor = true;
            // 
            // KOTView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlpayments);
            this.Controls.Add(this.pnlmoreoptions);
            this.Controls.Add(this.pnlTotals);
            this.Controls.Add(this.pnlAddnlDiscount);
            this.Controls.Add(this.pnlnumpad);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlheader);
            this.Controls.Add(this.pnltitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "KOTView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.KOTView_FormClosing);
            this.Load += new System.EventHandler(this.KOTView_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.KOTView_KeyDown);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.flowlayoutgroups.ResumeLayout(false);
            this.skyPanel1.ResumeLayout(false);
            this.pnlPlusBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.pnlnumpad.ResumeLayout(false);
            this.pnlpayments.ResumeLayout(false);
            this.pnlmoreoptions.ResumeLayout(false);
            this.pnlTotals.ResumeLayout(false);
            this.pnlTotals.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.pnlAddnlDiscount.ResumeLayout(false);
            this.pnlAddnlDiscount.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            this.pnlCharges.ResumeLayout(false);
            this.pnltitle.ResumeLayout(false);
            this.pnltitle.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.SkyPanel pnltitle;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnClose;
        private Controls.SkyPanel pnlheader;
        private System.Windows.Forms.Button btnLookup;
        private atACCFramework.UserControls.TextBoxExt txtBarcode;
        public System.Windows.Forms.Button btnCustomer;
        private System.Windows.Forms.Button btnPanelDown;
        private atACCFramework.UserControls.atPanel2 pnlFooter;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblsalestype;
        private System.Windows.Forms.Label lblTypeCap;
        private System.Windows.Forms.Label lblcurrentdatetime;
        private System.Windows.Forms.Label lbluser;
        private System.Windows.Forms.Label lblUserCaption;
        private System.Windows.Forms.Label lbldepo;
        private System.Windows.Forms.Label lblDepotName;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private Controls.TouchableFlowLayoutPanel flowlayoutgroups;
        private Controls.TouchableFlowLayoutPanel flowlayoutproducts;
        private Controls.SkyPanel skyPanel1;
        private System.Windows.Forms.Label lblGrossAmountCap;
        private atACCFramework.UserControls.atNumericLabel lblRoundoff;
        private atACCFramework.UserControls.atNumericLabel lblTotalQty;
        private atACCFramework.UserControls.atNumericLabel lblTotDiscount;
        private atACCFramework.UserControls.atNumericLabel lblGross;
        private atACCFramework.UserControls.atNumericLabel lblGrandAmount;
        private atACCFramework.UserControls.TextBoxExt txtAddnlRoundoff;
        private System.Windows.Forms.Label lblRoundOffCap;
        private System.Windows.Forms.Label lblTotalQtyCap;
        private System.Windows.Forms.Label lblAddlRoundOff;
        private System.Windows.Forms.Label lblTotalDiscountCap;
        private atACCFramework.UserControls.atPanel2 pnlPlusBar;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button67;
        private System.Windows.Forms.Button button66;
        private System.Windows.Forms.Button button65;
        private System.Windows.Forms.Button button64;
        private System.Windows.Forms.Button btnRemoveRow;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnMinus;
        private System.Windows.Forms.Button btnPlus;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCardPay;
        private System.Windows.Forms.Button btnCashPay;
        private System.Windows.Forms.DataGridView dgItems;
        private Controls.TouchableFlowLayoutPanel touchableFlowLayoutPanel1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnSearchBill;
        private System.Windows.Forms.Button btnMakeBill;
        private System.Windows.Forms.Label lbltablename;
        private TextBoxEx txtVoucherNo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtVoucherDate;
        private System.Windows.Forms.Button btnPanelUp;
        private System.Windows.Forms.Button btnkottype;
        private System.Windows.Forms.Button btnTable;
        private System.Windows.Forms.Label lblBilled;
        public System.Windows.Forms.Button btnDeliveryDetails;
        private System.Windows.Forms.Button btnCancelItem;
        private System.Windows.Forms.Button btnKitchenNote;
        private System.Windows.Forms.Label label11;
        private CheckBoxTouch chkprintwhilesave;
        private System.IO.Ports.SerialPort spPort;
        private System.Windows.Forms.Label lblerror;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Button btnRetrive;
        private System.Windows.Forms.Button btnHold;
        private System.Windows.Forms.Button btnKeyboard;
        private System.Windows.Forms.Label label5;
        private TextBoxEx txttockenNumber;
        public System.Windows.Forms.Button btnDriveThruDetails;
        private System.Windows.Forms.Button btnEwallet;
        private System.Windows.Forms.TextBox txtspecialNote;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.Button btnServiceProvider;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel pnlpayments;
        private SkyLabel skyLabel1;
        private System.Windows.Forms.Panel pnlnumpad;
        private atACCFramework.UserControls.NumKeyBoardPOS numkeypad;
        private SkyPanel pnlmoreoptions;
        public System.Windows.Forms.Button btnclosemore;
        private SkyLabel skyLabel3;
        public System.Windows.Forms.Button btnclosepay;
        public System.Windows.Forms.Button btnclosenumpad;
        private SkyLabel skyLabel2;
        private System.Windows.Forms.Button btnMoreOptions;
        private System.Windows.Forms.Button btnPayments;
        private System.Windows.Forms.Button btnNumPad;
        private TouchableFlowLayoutPanel flowpages;
        private System.Windows.Forms.Button btnMergeTable;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private SkyPanel pnlAddnlDiscount;
        public System.Windows.Forms.Button btnCloseAdnlDisc;
        private SkyLabel skyLabel4;
        private atACCFramework.UserControls.TextBoxExt txtAddDisc;
        private System.Windows.Forms.Label lblAddnlDiscountPercCap;
        private atACCFramework.UserControls.TextBoxExt txtAddDiscPerc;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private atACCFramework.UserControls.NumKeyBoardPOS numKeyBoardPOS1;
        private System.Windows.Forms.Button btnAddnlDisc;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button button6;
        private SkyPanel pnlTotals;
        private System.Windows.Forms.Label label7;
        private atACCFramework.UserControls.atNumericLabel lblTotTax;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnoktotals;
        private SkyLabel skyLabel5;
        private System.Windows.Forms.Button btntotals;
        private System.Windows.Forms.Label lblmobilenumber;
        private System.Windows.Forms.Label lblkottype;
        private System.Windows.Forms.Label lblnoofguests;
        public System.Windows.Forms.Button btnDeliveryMan;
        private System.Windows.Forms.Label lbldeliveryMan;
        private System.Windows.Forms.Label lbldeliverymancap;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblnoofguestcap;
        public System.Windows.Forms.Button btnWaiter;
        private System.Windows.Forms.Label lblwaiter;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnServiceCharge;
        private SkyPanel pnlCharges;
        private System.Windows.Forms.Button btnDeliveryCharge;
        private System.Windows.Forms.Button btnPackingCharge;
        private System.Windows.Forms.DataGridViewTextBoxColumn colslno;
        private System.Windows.Forms.DataGridViewTextBoxColumn colpcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colpname;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Batch;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFreeQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVAT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetAmount;
        public System.Windows.Forms.Button btnSplitTable;
        private System.Windows.Forms.Button btncustomerbill;
        private System.Windows.Forms.Button btncredit;
        private System.Windows.Forms.Button btnlocksplitter;
        public System.Windows.Forms.Button btnTakeAwayDetails;
        private System.Windows.Forms.Button btnDirectBill;
        public System.Windows.Forms.Button btnCancelOrder;
        private System.Windows.Forms.Button btnMorePay;
        private System.Windows.Forms.Label lblcomplimentary;
        private CheckBoxTouch chkcomplimentary;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button btnKitchenNote2;
        private System.Windows.Forms.Button button4;
    }
}