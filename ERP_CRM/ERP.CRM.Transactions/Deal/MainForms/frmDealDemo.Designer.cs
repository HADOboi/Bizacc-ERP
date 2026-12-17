namespace atACC.CRM.Transactions
{
    partial class frmDealDemo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDealDemo));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.atDealInfo = new atACC.CRM.Transactions.User_Controls.atDealInfo();
            this.btnCreateNewDemoMode = new atACCFramework.UserControls.atButton();
            this.btnCreateAssignedTo = new atACCFramework.UserControls.atButton();
            this.btnCreateAssignedBy = new atACCFramework.UserControls.atButton();
            this.btnNewStatus = new atACCFramework.UserControls.atButton();
            this.lblMandatory8 = new System.Windows.Forms.Label();
            this.lblMandatory6 = new System.Windows.Forms.Label();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.lblDealVoucher = new atACCFramework.UserControls.atLabel();
            this.txtDealVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblCancelStatus = new System.Windows.Forms.Label();
            this.btnDemoCountPlus = new atACCFramework.UserControls.atButton();
            this.btnDemoCountMinus = new atACCFramework.UserControls.atButton();
            this.txtDemoCount = new atACCFramework.UserControls.TextBoxExt();
            this.dtDemoTo = new atACCFramework.UserControls.atDateTimePicker();
            this.dtDemoFrom = new atACCFramework.UserControls.atDateTimePicker();
            this.lblNote2 = new atACCFramework.UserControls.atLabel();
            this.txtNote2 = new atACCFramework.UserControls.TextBoxExt();
            this.txtNote1 = new atACCFramework.UserControls.TextBoxExt();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbAssignedTo = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbAssignedBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblNote1 = new atACCFramework.UserControls.atLabel();
            this.lblDemoCount = new atACCFramework.UserControls.atLabel();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.lblDemoTo = new atACCFramework.UserControls.atLabel();
            this.lblDemoFrom = new atACCFramework.UserControls.atLabel();
            this.lblAssignedTo = new atACCFramework.UserControls.atLabel();
            this.lblAssignedBy = new atACCFramework.UserControls.atLabel();
            this.lblDemoMode = new atACCFramework.UserControls.atLabel();
            this.lblDealName = new atACCFramework.UserControls.atLabel();
            this.cmbDemoMode = new atACCFramework.UserControls.ComboBoxExt();
            this.txtDealName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory5 = new System.Windows.Forms.Label();
            this.lblMandatory7 = new System.Windows.Forms.Label();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.atDealInfo);
            this.pnlMain.Controls.Add(this.btnCreateNewDemoMode);
            this.pnlMain.Controls.Add(this.btnCreateAssignedTo);
            this.pnlMain.Controls.Add(this.btnCreateAssignedBy);
            this.pnlMain.Controls.Add(this.btnNewStatus);
            this.pnlMain.Controls.Add(this.lblMandatory8);
            this.pnlMain.Controls.Add(this.lblMandatory6);
            this.pnlMain.Controls.Add(this.lblMandatory4);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.lblDealVoucher);
            this.pnlMain.Controls.Add(this.txtDealVoucherNo);
            this.pnlMain.Controls.Add(this.lblCancelStatus);
            this.pnlMain.Controls.Add(this.btnDemoCountPlus);
            this.pnlMain.Controls.Add(this.btnDemoCountMinus);
            this.pnlMain.Controls.Add(this.txtDemoCount);
            this.pnlMain.Controls.Add(this.dtDemoTo);
            this.pnlMain.Controls.Add(this.dtDemoFrom);
            this.pnlMain.Controls.Add(this.lblNote2);
            this.pnlMain.Controls.Add(this.txtNote2);
            this.pnlMain.Controls.Add(this.txtNote1);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.cmbAssignedTo);
            this.pnlMain.Controls.Add(this.cmbAssignedBy);
            this.pnlMain.Controls.Add(this.lblNote1);
            this.pnlMain.Controls.Add(this.lblDemoCount);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.lblDemoTo);
            this.pnlMain.Controls.Add(this.lblDemoFrom);
            this.pnlMain.Controls.Add(this.lblAssignedTo);
            this.pnlMain.Controls.Add(this.lblAssignedBy);
            this.pnlMain.Controls.Add(this.lblDemoMode);
            this.pnlMain.Controls.Add(this.lblDealName);
            this.pnlMain.Controls.Add(this.cmbDemoMode);
            this.pnlMain.Controls.Add(this.txtDealName);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblMandatory2);
            this.pnlMain.Controls.Add(this.lblMandatory5);
            this.pnlMain.Controls.Add(this.lblMandatory7);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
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
            // btnCreateNewDemoMode
            // 
            resources.ApplyResources(this.btnCreateNewDemoMode, "btnCreateNewDemoMode");
            this.btnCreateNewDemoMode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnCreateNewDemoMode, resources.GetString("btnCreateNewDemoMode.Error"));
            this.btnCreateNewDemoMode.FlatAppearance.BorderSize = 0;
            this.btnCreateNewDemoMode.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnCreateNewDemoMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCreateNewDemoMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnCreateNewDemoMode, ((int)(resources.GetObject("btnCreateNewDemoMode.IconPadding"))));
            this.btnCreateNewDemoMode.Name = "btnCreateNewDemoMode";
            this.btnCreateNewDemoMode.TabStop = false;
            this.btnCreateNewDemoMode.Tag = "";
            this.btnCreateNewDemoMode.UseVisualStyleBackColor = false;
            this.btnCreateNewDemoMode.Click += new System.EventHandler(this.btnCreateNewDemoMode_Click);
            // 
            // btnCreateAssignedTo
            // 
            resources.ApplyResources(this.btnCreateAssignedTo, "btnCreateAssignedTo");
            this.btnCreateAssignedTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnCreateAssignedTo, resources.GetString("btnCreateAssignedTo.Error"));
            this.btnCreateAssignedTo.FlatAppearance.BorderSize = 0;
            this.btnCreateAssignedTo.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnCreateAssignedTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCreateAssignedTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnCreateAssignedTo, ((int)(resources.GetObject("btnCreateAssignedTo.IconPadding"))));
            this.btnCreateAssignedTo.Name = "btnCreateAssignedTo";
            this.btnCreateAssignedTo.TabStop = false;
            this.btnCreateAssignedTo.Tag = "";
            this.btnCreateAssignedTo.UseVisualStyleBackColor = false;
            this.btnCreateAssignedTo.Click += new System.EventHandler(this.btnCreateAssignedTo_Click);
            // 
            // btnCreateAssignedBy
            // 
            resources.ApplyResources(this.btnCreateAssignedBy, "btnCreateAssignedBy");
            this.btnCreateAssignedBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnCreateAssignedBy, resources.GetString("btnCreateAssignedBy.Error"));
            this.btnCreateAssignedBy.FlatAppearance.BorderSize = 0;
            this.btnCreateAssignedBy.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnCreateAssignedBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCreateAssignedBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnCreateAssignedBy, ((int)(resources.GetObject("btnCreateAssignedBy.IconPadding"))));
            this.btnCreateAssignedBy.Name = "btnCreateAssignedBy";
            this.btnCreateAssignedBy.TabStop = false;
            this.btnCreateAssignedBy.Tag = "";
            this.btnCreateAssignedBy.UseVisualStyleBackColor = false;
            this.btnCreateAssignedBy.Click += new System.EventHandler(this.btnCreateAssignedBy_Click);
            // 
            // btnNewStatus
            // 
            resources.ApplyResources(this.btnNewStatus, "btnNewStatus");
            this.btnNewStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnNewStatus, resources.GetString("btnNewStatus.Error"));
            this.btnNewStatus.FlatAppearance.BorderSize = 0;
            this.btnNewStatus.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnNewStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnNewStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnNewStatus, ((int)(resources.GetObject("btnNewStatus.IconPadding"))));
            this.btnNewStatus.Name = "btnNewStatus";
            this.btnNewStatus.TabStop = false;
            this.btnNewStatus.Tag = "";
            this.btnNewStatus.UseVisualStyleBackColor = false;
            this.btnNewStatus.Click += new System.EventHandler(this.btnNewStatus_Click);
            // 
            // lblMandatory8
            // 
            resources.ApplyResources(this.lblMandatory8, "lblMandatory8");
            this.errProvider.SetError(this.lblMandatory8, resources.GetString("lblMandatory8.Error"));
            this.lblMandatory8.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory8, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory8.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory8, ((int)(resources.GetObject("lblMandatory8.IconPadding"))));
            this.lblMandatory8.Name = "lblMandatory8";
            // 
            // lblMandatory6
            // 
            resources.ApplyResources(this.lblMandatory6, "lblMandatory6");
            this.errProvider.SetError(this.lblMandatory6, resources.GetString("lblMandatory6.Error"));
            this.lblMandatory6.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory6, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory6.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory6, ((int)(resources.GetObject("lblMandatory6.IconPadding"))));
            this.lblMandatory6.Name = "lblMandatory6";
            // 
            // lblMandatory4
            // 
            resources.ApplyResources(this.lblMandatory4, "lblMandatory4");
            this.errProvider.SetError(this.lblMandatory4, resources.GetString("lblMandatory4.Error"));
            this.lblMandatory4.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory4, ((int)(resources.GetObject("lblMandatory4.IconPadding"))));
            this.lblMandatory4.Name = "lblMandatory4";
            // 
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.errProvider.SetError(this.lblMandatory3, resources.GetString("lblMandatory3.Error"));
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory3, ((int)(resources.GetObject("lblMandatory3.IconPadding"))));
            this.lblMandatory3.Name = "lblMandatory3";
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
            // lblDealVoucher
            // 
            resources.ApplyResources(this.lblDealVoucher, "lblDealVoucher");
            this.errProvider.SetError(this.lblDealVoucher, resources.GetString("lblDealVoucher.Error"));
            this.errProvider.SetIconAlignment(this.lblDealVoucher, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDealVoucher.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDealVoucher, ((int)(resources.GetObject("lblDealVoucher.IconPadding"))));
            this.lblDealVoucher.Name = "lblDealVoucher";
            this.lblDealVoucher.RequiredField = false;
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
            // btnDemoCountPlus
            // 
            resources.ApplyResources(this.btnDemoCountPlus, "btnDemoCountPlus");
            this.btnDemoCountPlus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnDemoCountPlus, resources.GetString("btnDemoCountPlus.Error"));
            this.btnDemoCountPlus.FlatAppearance.BorderSize = 0;
            this.btnDemoCountPlus.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnDemoCountPlus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnDemoCountPlus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnDemoCountPlus, ((int)(resources.GetObject("btnDemoCountPlus.IconPadding"))));
            this.btnDemoCountPlus.Name = "btnDemoCountPlus";
            this.btnDemoCountPlus.TabStop = false;
            this.btnDemoCountPlus.Tag = "";
            this.btnDemoCountPlus.UseVisualStyleBackColor = false;
            this.btnDemoCountPlus.Click += new System.EventHandler(this.btnDemoCountPlus_Click);
            // 
            // btnDemoCountMinus
            // 
            resources.ApplyResources(this.btnDemoCountMinus, "btnDemoCountMinus");
            this.btnDemoCountMinus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnDemoCountMinus, resources.GetString("btnDemoCountMinus.Error"));
            this.btnDemoCountMinus.FlatAppearance.BorderSize = 0;
            this.btnDemoCountMinus.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnDemoCountMinus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnDemoCountMinus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnDemoCountMinus, ((int)(resources.GetObject("btnDemoCountMinus.IconPadding"))));
            this.btnDemoCountMinus.Name = "btnDemoCountMinus";
            this.btnDemoCountMinus.TabStop = false;
            this.btnDemoCountMinus.Tag = "";
            this.btnDemoCountMinus.UseVisualStyleBackColor = false;
            this.btnDemoCountMinus.Click += new System.EventHandler(this.btnDemoCountMinus_Click);
            // 
            // txtDemoCount
            // 
            resources.ApplyResources(this.txtDemoCount, "txtDemoCount");
            this.txtDemoCount.BackColor = System.Drawing.SystemColors.Window;
            this.txtDemoCount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtDemoCount, resources.GetString("txtDemoCount.Error"));
            this.txtDemoCount.Format = null;
            this.errProvider.SetIconAlignment(this.txtDemoCount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDemoCount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtDemoCount, ((int)(resources.GetObject("txtDemoCount.IconPadding"))));
            this.txtDemoCount.isAllowNegative = false;
            this.txtDemoCount.isAllowSpecialChar = false;
            this.txtDemoCount.isNumbersOnly = true;
            this.txtDemoCount.isNumeric = false;
            this.txtDemoCount.isTouchable = false;
            this.txtDemoCount.Name = "txtDemoCount";
            this.txtDemoCount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDemoCount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDemoCount_KeyDown);
            // 
            // dtDemoTo
            // 
            resources.ApplyResources(this.dtDemoTo, "dtDemoTo");
            this.dtDemoTo.BackColor = System.Drawing.Color.Transparent;
            this.dtDemoTo.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtDemoTo.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtDemoTo.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtDemoTo.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtDemoTo.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtDemoTo.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtDemoTo.Checked = true;
            this.dtDemoTo.DisableCheckingFinancialPeriod = true;
            this.dtDemoTo.DisbaleDateTimeFormat = false;
            this.dtDemoTo.DisbaleShortDateTimeFormat = false;
            this.errProvider.SetError(this.dtDemoTo, resources.GetString("dtDemoTo.Error"));
            this.dtDemoTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtDemoTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtDemoTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtDemoTo, ((int)(resources.GetObject("dtDemoTo.IconPadding"))));
            this.dtDemoTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtDemoTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtDemoTo.Name = "dtDemoTo";
            this.dtDemoTo.TabStop = false;
            this.dtDemoTo.Value = new System.DateTime(2019, 5, 21, 10, 14, 19, 592);
            // 
            // dtDemoFrom
            // 
            resources.ApplyResources(this.dtDemoFrom, "dtDemoFrom");
            this.dtDemoFrom.BackColor = System.Drawing.Color.Transparent;
            this.dtDemoFrom.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtDemoFrom.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtDemoFrom.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtDemoFrom.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtDemoFrom.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtDemoFrom.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtDemoFrom.Checked = true;
            this.dtDemoFrom.DisableCheckingFinancialPeriod = true;
            this.dtDemoFrom.DisbaleDateTimeFormat = false;
            this.dtDemoFrom.DisbaleShortDateTimeFormat = false;
            this.errProvider.SetError(this.dtDemoFrom, resources.GetString("dtDemoFrom.Error"));
            this.dtDemoFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtDemoFrom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtDemoFrom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtDemoFrom, ((int)(resources.GetObject("dtDemoFrom.IconPadding"))));
            this.dtDemoFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtDemoFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtDemoFrom.Name = "dtDemoFrom";
            this.dtDemoFrom.TabStop = false;
            this.dtDemoFrom.Value = new System.DateTime(2019, 5, 21, 10, 14, 19, 592);
            // 
            // lblNote2
            // 
            resources.ApplyResources(this.lblNote2, "lblNote2");
            this.errProvider.SetError(this.lblNote2, resources.GetString("lblNote2.Error"));
            this.errProvider.SetIconAlignment(this.lblNote2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblNote2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblNote2, ((int)(resources.GetObject("lblNote2.IconPadding"))));
            this.lblNote2.Name = "lblNote2";
            this.lblNote2.RequiredField = false;
            // 
            // txtNote2
            // 
            resources.ApplyResources(this.txtNote2, "txtNote2");
            this.txtNote2.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtNote2, resources.GetString("txtNote2.Error"));
            this.txtNote2.Format = null;
            this.errProvider.SetIconAlignment(this.txtNote2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtNote2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtNote2, ((int)(resources.GetObject("txtNote2.IconPadding"))));
            this.txtNote2.isAllowNegative = false;
            this.txtNote2.isAllowSpecialChar = false;
            this.txtNote2.isNumbersOnly = false;
            this.txtNote2.isNumeric = false;
            this.txtNote2.isTouchable = false;
            this.txtNote2.Name = "txtNote2";
            this.txtNote2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtNote1
            // 
            resources.ApplyResources(this.txtNote1, "txtNote1");
            this.txtNote1.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtNote1, resources.GetString("txtNote1.Error"));
            this.txtNote1.Format = null;
            this.errProvider.SetIconAlignment(this.txtNote1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtNote1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtNote1, ((int)(resources.GetObject("txtNote1.IconPadding"))));
            this.txtNote1.isAllowNegative = false;
            this.txtNote1.isAllowSpecialChar = false;
            this.txtNote1.isNumbersOnly = false;
            this.txtNote1.isNumeric = false;
            this.txtNote1.isTouchable = false;
            this.txtNote1.Name = "txtNote1";
            this.txtNote1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbStatus
            // 
            resources.ApplyResources(this.cmbStatus, "cmbStatus");
            this.cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbStatus.DropDownHeight = 300;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbStatus, resources.GetString("cmbStatus.Error"));
            this.cmbStatus.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbStatus, ((int)(resources.GetObject("cmbStatus.IconPadding"))));
            this.cmbStatus.Name = "cmbStatus";
            // 
            // cmbAssignedTo
            // 
            resources.ApplyResources(this.cmbAssignedTo, "cmbAssignedTo");
            this.cmbAssignedTo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAssignedTo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAssignedTo.DropDownHeight = 300;
            this.cmbAssignedTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbAssignedTo, resources.GetString("cmbAssignedTo.Error"));
            this.cmbAssignedTo.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAssignedTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAssignedTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAssignedTo, ((int)(resources.GetObject("cmbAssignedTo.IconPadding"))));
            this.cmbAssignedTo.Name = "cmbAssignedTo";
            // 
            // cmbAssignedBy
            // 
            resources.ApplyResources(this.cmbAssignedBy, "cmbAssignedBy");
            this.cmbAssignedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAssignedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAssignedBy.DropDownHeight = 300;
            this.cmbAssignedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbAssignedBy, resources.GetString("cmbAssignedBy.Error"));
            this.cmbAssignedBy.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAssignedBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAssignedBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAssignedBy, ((int)(resources.GetObject("cmbAssignedBy.IconPadding"))));
            this.cmbAssignedBy.Name = "cmbAssignedBy";
            // 
            // lblNote1
            // 
            resources.ApplyResources(this.lblNote1, "lblNote1");
            this.errProvider.SetError(this.lblNote1, resources.GetString("lblNote1.Error"));
            this.errProvider.SetIconAlignment(this.lblNote1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblNote1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblNote1, ((int)(resources.GetObject("lblNote1.IconPadding"))));
            this.lblNote1.Name = "lblNote1";
            this.lblNote1.RequiredField = false;
            // 
            // lblDemoCount
            // 
            resources.ApplyResources(this.lblDemoCount, "lblDemoCount");
            this.errProvider.SetError(this.lblDemoCount, resources.GetString("lblDemoCount.Error"));
            this.errProvider.SetIconAlignment(this.lblDemoCount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDemoCount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDemoCount, ((int)(resources.GetObject("lblDemoCount.IconPadding"))));
            this.lblDemoCount.Name = "lblDemoCount";
            this.lblDemoCount.RequiredField = false;
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.errProvider.SetError(this.lblStatus, resources.GetString("lblStatus.Error"));
            this.errProvider.SetIconAlignment(this.lblStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblStatus, ((int)(resources.GetObject("lblStatus.IconPadding"))));
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // lblDemoTo
            // 
            resources.ApplyResources(this.lblDemoTo, "lblDemoTo");
            this.errProvider.SetError(this.lblDemoTo, resources.GetString("lblDemoTo.Error"));
            this.errProvider.SetIconAlignment(this.lblDemoTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDemoTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDemoTo, ((int)(resources.GetObject("lblDemoTo.IconPadding"))));
            this.lblDemoTo.Name = "lblDemoTo";
            this.lblDemoTo.RequiredField = false;
            // 
            // lblDemoFrom
            // 
            resources.ApplyResources(this.lblDemoFrom, "lblDemoFrom");
            this.errProvider.SetError(this.lblDemoFrom, resources.GetString("lblDemoFrom.Error"));
            this.errProvider.SetIconAlignment(this.lblDemoFrom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDemoFrom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDemoFrom, ((int)(resources.GetObject("lblDemoFrom.IconPadding"))));
            this.lblDemoFrom.Name = "lblDemoFrom";
            this.lblDemoFrom.RequiredField = false;
            // 
            // lblAssignedTo
            // 
            resources.ApplyResources(this.lblAssignedTo, "lblAssignedTo");
            this.errProvider.SetError(this.lblAssignedTo, resources.GetString("lblAssignedTo.Error"));
            this.errProvider.SetIconAlignment(this.lblAssignedTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAssignedTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAssignedTo, ((int)(resources.GetObject("lblAssignedTo.IconPadding"))));
            this.lblAssignedTo.Name = "lblAssignedTo";
            this.lblAssignedTo.RequiredField = false;
            // 
            // lblAssignedBy
            // 
            resources.ApplyResources(this.lblAssignedBy, "lblAssignedBy");
            this.errProvider.SetError(this.lblAssignedBy, resources.GetString("lblAssignedBy.Error"));
            this.errProvider.SetIconAlignment(this.lblAssignedBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAssignedBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAssignedBy, ((int)(resources.GetObject("lblAssignedBy.IconPadding"))));
            this.lblAssignedBy.Name = "lblAssignedBy";
            this.lblAssignedBy.RequiredField = false;
            // 
            // lblDemoMode
            // 
            resources.ApplyResources(this.lblDemoMode, "lblDemoMode");
            this.errProvider.SetError(this.lblDemoMode, resources.GetString("lblDemoMode.Error"));
            this.errProvider.SetIconAlignment(this.lblDemoMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDemoMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDemoMode, ((int)(resources.GetObject("lblDemoMode.IconPadding"))));
            this.lblDemoMode.Name = "lblDemoMode";
            this.lblDemoMode.RequiredField = false;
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
            // cmbDemoMode
            // 
            resources.ApplyResources(this.cmbDemoMode, "cmbDemoMode");
            this.cmbDemoMode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDemoMode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDemoMode.DropDownHeight = 300;
            this.cmbDemoMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbDemoMode, resources.GetString("cmbDemoMode.Error"));
            this.cmbDemoMode.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbDemoMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbDemoMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbDemoMode, ((int)(resources.GetObject("cmbDemoMode.IconPadding"))));
            this.cmbDemoMode.Name = "cmbDemoMode";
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
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.errProvider.SetError(this.lblMandatory2, resources.GetString("lblMandatory2.Error"));
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory2, ((int)(resources.GetObject("lblMandatory2.IconPadding"))));
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // lblMandatory5
            // 
            resources.ApplyResources(this.lblMandatory5, "lblMandatory5");
            this.errProvider.SetError(this.lblMandatory5, resources.GetString("lblMandatory5.Error"));
            this.lblMandatory5.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory5.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory5, ((int)(resources.GetObject("lblMandatory5.IconPadding"))));
            this.lblMandatory5.Name = "lblMandatory5";
            // 
            // lblMandatory7
            // 
            resources.ApplyResources(this.lblMandatory7, "lblMandatory7");
            this.errProvider.SetError(this.lblMandatory7, resources.GetString("lblMandatory7.Error"));
            this.lblMandatory7.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory7, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory7.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory7, ((int)(resources.GetObject("lblMandatory7.IconPadding"))));
            this.lblMandatory7.Name = "lblMandatory7";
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
            // frmDealDemo
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmDealDemo";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.frmDealDemo_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.frmDealDemo_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.frmDealDemo_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.frmDealDemo_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.frmDealDemo_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.frmDealDemo_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.frmDealDemo_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.frmDealDemo_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.frmDealDemo_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmDealDemo_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.frmDealDemo_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.frmDealDemo_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.frmDealDemo_atBeforeSearch);
            this.Load += new System.EventHandler(this.frmDealDemo_Load);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atButton btnCreateNewDemoMode;
        private atACCFramework.UserControls.atButton btnCreateAssignedTo;
        private atACCFramework.UserControls.atButton btnCreateAssignedBy;
        private atACCFramework.UserControls.atButton btnNewStatus;
        private System.Windows.Forms.Label lblMandatory8;
        private System.Windows.Forms.Label lblMandatory6;
        private System.Windows.Forms.Label lblMandatory4;
        private System.Windows.Forms.Label lblMandatory3;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atLabel lblDealVoucher;
        private atACCFramework.UserControls.TextBoxExt txtDealVoucherNo;
        private System.Windows.Forms.Label lblCancelStatus;
        private atACCFramework.UserControls.atButton btnDemoCountPlus;
        private atACCFramework.UserControls.atButton btnDemoCountMinus;
        private atACCFramework.UserControls.TextBoxExt txtDemoCount;
        private atACCFramework.UserControls.atDateTimePicker dtDemoTo;
        private atACCFramework.UserControls.atDateTimePicker dtDemoFrom;
        private atACCFramework.UserControls.atLabel lblNote2;
        private atACCFramework.UserControls.TextBoxExt txtNote2;
        private atACCFramework.UserControls.TextBoxExt txtNote1;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbAssignedTo;
        private atACCFramework.UserControls.ComboBoxExt cmbAssignedBy;
        private atACCFramework.UserControls.atLabel lblNote1;
        private atACCFramework.UserControls.atLabel lblDemoCount;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.atLabel lblDemoTo;
        private atACCFramework.UserControls.atLabel lblDemoFrom;
        private atACCFramework.UserControls.atLabel lblAssignedTo;
        private atACCFramework.UserControls.atLabel lblAssignedBy;
        private atACCFramework.UserControls.atLabel lblDemoMode;
        private atACCFramework.UserControls.atLabel lblDealName;
        private atACCFramework.UserControls.ComboBoxExt cmbDemoMode;
        private atACCFramework.UserControls.TextBoxExt txtDealName;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory5;
        private System.Windows.Forms.Label lblMandatory7;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private User_Controls.atDealInfo atDealInfo;
    }
}