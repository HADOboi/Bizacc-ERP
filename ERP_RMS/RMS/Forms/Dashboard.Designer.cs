namespace RMS.Forms
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.pnlMain = new System.Windows.Forms.Panel();
            this.tabMain = new RMS.Controls.atTab();
            this.tbpDash = new System.Windows.Forms.TabPage();
            this.pnlMenuContain = new atACCFramework.UserControls.atFlowLayoutPanel();
            this.btnDining = new System.Windows.Forms.Button();
            this.btnTakeaway = new System.Windows.Forms.Button();
            this.btnDelivery = new System.Windows.Forms.Button();
            this.btnDriveThru = new System.Windows.Forms.Button();
            this.btnQuickServe = new System.Windows.Forms.Button();
            this.btnBooking = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnTableList = new System.Windows.Forms.Button();
            this.btnproduction = new System.Windows.Forms.Button();
            this.btnbookingreport = new System.Windows.Forms.Button();
            this.btnclosesession = new System.Windows.Forms.Button();
            this.btnDeliveryPayment = new System.Windows.Forms.Button();
            this.btnAuditLog = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblFinancialPeriod = new atACCFramework.UserControls.atLabel();
            this.lblFinancialPeriodCap = new atACCFramework.UserControls.atLabel();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.lblBranchCap = new atACCFramework.UserControls.atLabel();
            this.lblSystemName = new atACCFramework.UserControls.atLabel();
            this.lblSystemNameCaption = new atACCFramework.UserControls.atLabel();
            this.lblTimeCaption = new atACCFramework.UserControls.atLabel();
            this.lblTime = new atACCFramework.UserControls.atLabel();
            this.lblPoweredBy = new atACCFramework.UserControls.atLabel();
            this.pcCompanyLogo = new System.Windows.Forms.PictureBox();
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            this.btnFastMovingItem = new System.Windows.Forms.Button();
            this.btnBookingRepo = new System.Windows.Forms.Button();
            this.btnSeperator1 = new atACCFramework.UserControls.atGradientPanel();
            this.btnDeliveryMan = new System.Windows.Forms.Button();
            this.btnSelected = new atACCFramework.UserControls.atGradientPanel();
            this.lblVersion = new atACCFramework.UserControls.atLabel();
            this.lblVersCap = new atACCFramework.UserControls.atLabel();
            this.lblMastersCaption = new atACCFramework.UserControls.atLabel();
            this.btnWaiter = new System.Windows.Forms.Button();
            this.btnFloor = new System.Windows.Forms.Button();
            this.btnProductWise = new System.Windows.Forms.Button();
            this.btnTable = new System.Windows.Forms.Button();
            this.btnCashCollected = new System.Windows.Forms.Button();
            this.btnModifiers = new System.Windows.Forms.Button();
            this.btnSales = new System.Windows.Forms.Button();
            this.lblReportsCaption = new atACCFramework.UserControls.atLabel();
            this.pnlHead = new System.Windows.Forms.Panel();
            this.lblCompanyDetails = new atACCFramework.UserControls.atLabel();
            this.btnMaximize = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblLoginName = new atACCFramework.UserControls.atLabel();
            this.piclogo = new System.Windows.Forms.PictureBox();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.pnlMain.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tbpDash.SuspendLayout();
            this.pnlMenuContain.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcCompanyLogo)).BeginInit();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlHead.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.piclogo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.tabMain);
            this.pnlMain.Controls.Add(this.pnlFooter);
            this.pnlMain.Controls.Add(this.pnlOptionalBar);
            this.pnlMain.Controls.Add(this.pnlHead);
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Name = "pnlMain";
            // 
            // tabMain
            // 
            resources.ApplyResources(this.tabMain, "tabMain");
            this.tabMain.Controls.Add(this.tbpDash);
            this.tabMain.Multiline = true;
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            // 
            // tbpDash
            // 
            this.tbpDash.Controls.Add(this.pnlMenuContain);
            resources.ApplyResources(this.tbpDash, "tbpDash");
            this.tbpDash.Name = "tbpDash";
            this.tbpDash.UseVisualStyleBackColor = true;
            this.tbpDash.Click += new System.EventHandler(this.tbpDash_Click);
            // 
            // pnlMenuContain
            // 
            this.pnlMenuContain.BackColor = System.Drawing.Color.DarkGray;
            this.pnlMenuContain.Controls.Add(this.btnDining);
            this.pnlMenuContain.Controls.Add(this.btnTakeaway);
            this.pnlMenuContain.Controls.Add(this.btnDelivery);
            this.pnlMenuContain.Controls.Add(this.btnDriveThru);
            this.pnlMenuContain.Controls.Add(this.btnQuickServe);
            this.pnlMenuContain.Controls.Add(this.btnBooking);
            this.pnlMenuContain.Controls.Add(this.btnSettings);
            this.pnlMenuContain.Controls.Add(this.btnTableList);
            this.pnlMenuContain.Controls.Add(this.btnproduction);
            this.pnlMenuContain.Controls.Add(this.btnbookingreport);
            this.pnlMenuContain.Controls.Add(this.btnclosesession);
            this.pnlMenuContain.Controls.Add(this.btnDeliveryPayment);
            this.pnlMenuContain.Controls.Add(this.btnAuditLog);
            resources.ApplyResources(this.pnlMenuContain, "pnlMenuContain");
            this.pnlMenuContain.Name = "pnlMenuContain";
            // 
            // btnDining
            // 
            resources.ApplyResources(this.btnDining, "btnDining");
            this.btnDining.BackColor = System.Drawing.Color.White;
            this.btnDining.FlatAppearance.BorderSize = 0;
            this.btnDining.Name = "btnDining";
            this.btnDining.UseVisualStyleBackColor = false;
            this.btnDining.Click += new System.EventHandler(this.btnDining_Click);
            // 
            // btnTakeaway
            // 
            resources.ApplyResources(this.btnTakeaway, "btnTakeaway");
            this.btnTakeaway.BackColor = System.Drawing.Color.White;
            this.btnTakeaway.FlatAppearance.BorderSize = 0;
            this.btnTakeaway.Name = "btnTakeaway";
            this.btnTakeaway.UseVisualStyleBackColor = false;
            this.btnTakeaway.Click += new System.EventHandler(this.btnTakeaway_Click);
            // 
            // btnDelivery
            // 
            resources.ApplyResources(this.btnDelivery, "btnDelivery");
            this.btnDelivery.BackColor = System.Drawing.Color.White;
            this.btnDelivery.FlatAppearance.BorderSize = 0;
            this.btnDelivery.Name = "btnDelivery";
            this.btnDelivery.UseVisualStyleBackColor = false;
            this.btnDelivery.Click += new System.EventHandler(this.btnDelivery_Click);
            // 
            // btnDriveThru
            // 
            resources.ApplyResources(this.btnDriveThru, "btnDriveThru");
            this.btnDriveThru.BackColor = System.Drawing.Color.White;
            this.btnDriveThru.FlatAppearance.BorderSize = 0;
            this.btnDriveThru.Name = "btnDriveThru";
            this.btnDriveThru.UseVisualStyleBackColor = false;
            this.btnDriveThru.Click += new System.EventHandler(this.btnDriveThru_Click);
            // 
            // btnQuickServe
            // 
            resources.ApplyResources(this.btnQuickServe, "btnQuickServe");
            this.btnQuickServe.BackColor = System.Drawing.Color.White;
            this.btnQuickServe.FlatAppearance.BorderSize = 0;
            this.btnQuickServe.Name = "btnQuickServe";
            this.btnQuickServe.UseVisualStyleBackColor = false;
            this.btnQuickServe.Click += new System.EventHandler(this.btnQuickServe_Click);
            // 
            // btnBooking
            // 
            resources.ApplyResources(this.btnBooking, "btnBooking");
            this.btnBooking.BackColor = System.Drawing.Color.White;
            this.btnBooking.FlatAppearance.BorderSize = 0;
            this.btnBooking.Name = "btnBooking";
            this.btnBooking.UseVisualStyleBackColor = false;
            this.btnBooking.Click += new System.EventHandler(this.btnBooking_Click);
            // 
            // btnSettings
            // 
            resources.ApplyResources(this.btnSettings, "btnSettings");
            this.btnSettings.BackColor = System.Drawing.Color.White;
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnTableList
            // 
            resources.ApplyResources(this.btnTableList, "btnTableList");
            this.btnTableList.BackColor = System.Drawing.Color.White;
            this.btnTableList.FlatAppearance.BorderSize = 0;
            this.btnTableList.Name = "btnTableList";
            this.btnTableList.UseVisualStyleBackColor = false;
            this.btnTableList.Click += new System.EventHandler(this.btnTableList_Click);
            // 
            // btnproduction
            // 
            resources.ApplyResources(this.btnproduction, "btnproduction");
            this.btnproduction.BackColor = System.Drawing.Color.White;
            this.btnproduction.FlatAppearance.BorderSize = 0;
            this.btnproduction.Name = "btnproduction";
            this.btnproduction.UseVisualStyleBackColor = false;
            this.btnproduction.Click += new System.EventHandler(this.btnproduction_Click);
            // 
            // btnbookingreport
            // 
            resources.ApplyResources(this.btnbookingreport, "btnbookingreport");
            this.btnbookingreport.BackColor = System.Drawing.Color.White;
            this.btnbookingreport.FlatAppearance.BorderSize = 0;
            this.btnbookingreport.Name = "btnbookingreport";
            this.btnbookingreport.UseVisualStyleBackColor = false;
            this.btnbookingreport.Click += new System.EventHandler(this.btnbookingreport_Click);
            // 
            // btnclosesession
            // 
            resources.ApplyResources(this.btnclosesession, "btnclosesession");
            this.btnclosesession.BackColor = System.Drawing.Color.White;
            this.btnclosesession.FlatAppearance.BorderSize = 0;
            this.btnclosesession.Name = "btnclosesession";
            this.btnclosesession.UseVisualStyleBackColor = false;
            this.btnclosesession.Click += new System.EventHandler(this.btnclosesession_Click);
            // 
            // btnDeliveryPayment
            // 
            resources.ApplyResources(this.btnDeliveryPayment, "btnDeliveryPayment");
            this.btnDeliveryPayment.BackColor = System.Drawing.Color.White;
            this.btnDeliveryPayment.FlatAppearance.BorderSize = 0;
            this.btnDeliveryPayment.Name = "btnDeliveryPayment";
            this.btnDeliveryPayment.UseVisualStyleBackColor = false;
            this.btnDeliveryPayment.Click += new System.EventHandler(this.btnDeliveryPayment_Click);
            // 
            // btnAuditLog
            // 
            resources.ApplyResources(this.btnAuditLog, "btnAuditLog");
            this.btnAuditLog.BackColor = System.Drawing.Color.White;
            this.btnAuditLog.FlatAppearance.BorderSize = 0;
            this.btnAuditLog.Name = "btnAuditLog";
            this.btnAuditLog.UseVisualStyleBackColor = false;
            this.btnAuditLog.Click += new System.EventHandler(this.btnAuditLog_Click);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.Silver;
            this.pnlFooter.Controls.Add(this.lblFinancialPeriod);
            this.pnlFooter.Controls.Add(this.lblFinancialPeriodCap);
            this.pnlFooter.Controls.Add(this.lblBranch);
            this.pnlFooter.Controls.Add(this.lblBranchCap);
            this.pnlFooter.Controls.Add(this.lblSystemName);
            this.pnlFooter.Controls.Add(this.lblSystemNameCaption);
            this.pnlFooter.Controls.Add(this.lblTimeCaption);
            this.pnlFooter.Controls.Add(this.lblTime);
            this.pnlFooter.Controls.Add(this.lblPoweredBy);
            this.pnlFooter.Controls.Add(this.pcCompanyLogo);
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.Name = "pnlFooter";
            // 
            // lblFinancialPeriod
            // 
            resources.ApplyResources(this.lblFinancialPeriod, "lblFinancialPeriod");
            this.lblFinancialPeriod.Editable = false;
            this.lblFinancialPeriod.Edited = false;
            this.lblFinancialPeriod.ForeColor = System.Drawing.Color.Black;
            this.lblFinancialPeriod.Name = "lblFinancialPeriod";
            this.lblFinancialPeriod.RequiredField = false;
            // 
            // lblFinancialPeriodCap
            // 
            resources.ApplyResources(this.lblFinancialPeriodCap, "lblFinancialPeriodCap");
            this.lblFinancialPeriodCap.Editable = false;
            this.lblFinancialPeriodCap.Edited = false;
            this.lblFinancialPeriodCap.ForeColor = System.Drawing.Color.Black;
            this.lblFinancialPeriodCap.Name = "lblFinancialPeriodCap";
            this.lblFinancialPeriodCap.RequiredField = false;
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.lblBranch.Editable = false;
            this.lblBranch.Edited = false;
            this.lblBranch.ForeColor = System.Drawing.Color.Black;
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
            // 
            // lblBranchCap
            // 
            resources.ApplyResources(this.lblBranchCap, "lblBranchCap");
            this.lblBranchCap.Editable = false;
            this.lblBranchCap.Edited = false;
            this.lblBranchCap.ForeColor = System.Drawing.Color.Black;
            this.lblBranchCap.Name = "lblBranchCap";
            this.lblBranchCap.RequiredField = false;
            // 
            // lblSystemName
            // 
            resources.ApplyResources(this.lblSystemName, "lblSystemName");
            this.lblSystemName.Editable = false;
            this.lblSystemName.Edited = false;
            this.lblSystemName.ForeColor = System.Drawing.Color.Black;
            this.lblSystemName.Name = "lblSystemName";
            this.lblSystemName.RequiredField = false;
            // 
            // lblSystemNameCaption
            // 
            resources.ApplyResources(this.lblSystemNameCaption, "lblSystemNameCaption");
            this.lblSystemNameCaption.Editable = false;
            this.lblSystemNameCaption.Edited = false;
            this.lblSystemNameCaption.ForeColor = System.Drawing.Color.Black;
            this.lblSystemNameCaption.Name = "lblSystemNameCaption";
            this.lblSystemNameCaption.RequiredField = false;
            // 
            // lblTimeCaption
            // 
            resources.ApplyResources(this.lblTimeCaption, "lblTimeCaption");
            this.lblTimeCaption.Editable = false;
            this.lblTimeCaption.Edited = false;
            this.lblTimeCaption.ForeColor = System.Drawing.Color.Black;
            this.lblTimeCaption.Name = "lblTimeCaption";
            this.lblTimeCaption.RequiredField = false;
            // 
            // lblTime
            // 
            resources.ApplyResources(this.lblTime, "lblTime");
            this.lblTime.Editable = false;
            this.lblTime.Edited = false;
            this.lblTime.ForeColor = System.Drawing.Color.Black;
            this.lblTime.Name = "lblTime";
            this.lblTime.RequiredField = false;
            // 
            // lblPoweredBy
            // 
            resources.ApplyResources(this.lblPoweredBy, "lblPoweredBy");
            this.lblPoweredBy.BackColor = System.Drawing.Color.Transparent;
            this.lblPoweredBy.Editable = false;
            this.lblPoweredBy.Edited = false;
            this.lblPoweredBy.ForeColor = System.Drawing.Color.Black;
            this.lblPoweredBy.Name = "lblPoweredBy";
            this.lblPoweredBy.RequiredField = false;
            // 
            // pcCompanyLogo
            // 
            resources.ApplyResources(this.pcCompanyLogo, "pcCompanyLogo");
            this.pcCompanyLogo.BackColor = System.Drawing.Color.Transparent;
            this.pcCompanyLogo.Name = "pcCompanyLogo";
            this.pcCompanyLogo.TabStop = false;
            // 
            // pnlOptionalBar
            // 
            this.pnlOptionalBar.AllowMultiSelect = false;
            this.pnlOptionalBar.Angle = 180F;
            this.pnlOptionalBar.BackColor = System.Drawing.Color.Gray;
            this.pnlOptionalBar.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(65)))), ((int)(((byte)(100)))));
            this.pnlOptionalBar.Controls.Add(this.btnFastMovingItem);
            this.pnlOptionalBar.Controls.Add(this.btnBookingRepo);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator1);
            this.pnlOptionalBar.Controls.Add(this.btnDeliveryMan);
            this.pnlOptionalBar.Controls.Add(this.btnSelected);
            this.pnlOptionalBar.Controls.Add(this.lblVersion);
            this.pnlOptionalBar.Controls.Add(this.lblVersCap);
            this.pnlOptionalBar.Controls.Add(this.lblMastersCaption);
            this.pnlOptionalBar.Controls.Add(this.btnWaiter);
            this.pnlOptionalBar.Controls.Add(this.btnFloor);
            this.pnlOptionalBar.Controls.Add(this.btnProductWise);
            this.pnlOptionalBar.Controls.Add(this.btnTable);
            this.pnlOptionalBar.Controls.Add(this.btnCashCollected);
            this.pnlOptionalBar.Controls.Add(this.btnModifiers);
            this.pnlOptionalBar.Controls.Add(this.btnSales);
            this.pnlOptionalBar.Controls.Add(this.lblReportsCaption);
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            this.pnlOptionalBar.Selected = false;
            this.pnlOptionalBar.TextAdjestmentHeight = 0;
            this.pnlOptionalBar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlOptionalBar.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            // 
            // btnFastMovingItem
            // 
            this.btnFastMovingItem.BackColor = System.Drawing.Color.Transparent;
            this.btnFastMovingItem.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnFastMovingItem, "btnFastMovingItem");
            this.btnFastMovingItem.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnFastMovingItem.FlatAppearance.BorderSize = 0;
            this.btnFastMovingItem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnFastMovingItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnFastMovingItem.ForeColor = System.Drawing.Color.White;
            this.btnFastMovingItem.Name = "btnFastMovingItem";
            this.btnFastMovingItem.UseVisualStyleBackColor = false;
            this.btnFastMovingItem.Click += new System.EventHandler(this.btnFastMovingItem_Click);
            this.btnFastMovingItem.MouseLeave += new System.EventHandler(this.btnFastMovingItem_MouseLeave);
            this.btnFastMovingItem.MouseHover += new System.EventHandler(this.btnFastMovingItem_MouseHover);
            // 
            // btnBookingRepo
            // 
            this.btnBookingRepo.BackColor = System.Drawing.Color.Transparent;
            this.btnBookingRepo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBookingRepo.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnBookingRepo.FlatAppearance.BorderSize = 0;
            this.btnBookingRepo.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnBookingRepo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.btnBookingRepo, "btnBookingRepo");
            this.btnBookingRepo.ForeColor = System.Drawing.Color.White;
            this.btnBookingRepo.Name = "btnBookingRepo";
            this.btnBookingRepo.UseVisualStyleBackColor = false;
            this.btnBookingRepo.Click += new System.EventHandler(this.btnBookingRepo_Click);
            // 
            // btnSeperator1
            // 
            this.btnSeperator1.AllowMultiSelect = false;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.Angle = 110F;
            this.btnSeperator1.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSeperator1.BottomColor = System.Drawing.Color.MediumSpringGreen;
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.Selected = false;
            this.btnSeperator1.TextAdjestmentHeight = 0;
            this.btnSeperator1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSeperator1.TopColor = System.Drawing.Color.DodgerBlue;
            // 
            // btnDeliveryMan
            // 
            this.btnDeliveryMan.BackColor = System.Drawing.Color.Transparent;
            this.btnDeliveryMan.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnDeliveryMan, "btnDeliveryMan");
            this.btnDeliveryMan.FlatAppearance.BorderSize = 0;
            this.btnDeliveryMan.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnDeliveryMan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnDeliveryMan.ForeColor = System.Drawing.Color.White;
            this.btnDeliveryMan.Name = "btnDeliveryMan";
            this.btnDeliveryMan.UseVisualStyleBackColor = false;
            this.btnDeliveryMan.Click += new System.EventHandler(this.btnDeliveryMan_Click);
            // 
            // btnSelected
            // 
            this.btnSelected.AllowMultiSelect = false;
            this.btnSelected.Angle = 110F;
            this.btnSelected.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSelected.BottomColor = System.Drawing.Color.MediumSpringGreen;
            resources.ApplyResources(this.btnSelected, "btnSelected");
            this.btnSelected.Name = "btnSelected";
            this.btnSelected.Selected = false;
            this.btnSelected.TextAdjestmentHeight = 0;
            this.btnSelected.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSelected.TopColor = System.Drawing.Color.DodgerBlue;
            // 
            // lblVersion
            // 
            resources.ApplyResources(this.lblVersion, "lblVersion");
            this.lblVersion.BackColor = System.Drawing.Color.Transparent;
            this.lblVersion.Editable = false;
            this.lblVersion.Edited = false;
            this.lblVersion.ForeColor = System.Drawing.Color.White;
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.RequiredField = false;
            // 
            // lblVersCap
            // 
            resources.ApplyResources(this.lblVersCap, "lblVersCap");
            this.lblVersCap.BackColor = System.Drawing.Color.Transparent;
            this.lblVersCap.Editable = false;
            this.lblVersCap.Edited = false;
            this.lblVersCap.ForeColor = System.Drawing.Color.White;
            this.lblVersCap.Name = "lblVersCap";
            this.lblVersCap.RequiredField = false;
            // 
            // lblMastersCaption
            // 
            resources.ApplyResources(this.lblMastersCaption, "lblMastersCaption");
            this.lblMastersCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblMastersCaption.Editable = false;
            this.lblMastersCaption.Edited = false;
            this.lblMastersCaption.ForeColor = System.Drawing.Color.White;
            this.lblMastersCaption.Name = "lblMastersCaption";
            this.lblMastersCaption.RequiredField = false;
            // 
            // btnWaiter
            // 
            this.btnWaiter.BackColor = System.Drawing.Color.Transparent;
            this.btnWaiter.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnWaiter, "btnWaiter");
            this.btnWaiter.FlatAppearance.BorderSize = 0;
            this.btnWaiter.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnWaiter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnWaiter.ForeColor = System.Drawing.Color.White;
            this.btnWaiter.Name = "btnWaiter";
            this.btnWaiter.UseVisualStyleBackColor = false;
            this.btnWaiter.Click += new System.EventHandler(this.btnWaiter_Click);
            this.btnWaiter.MouseLeave += new System.EventHandler(this.btnCustomers_MouseLeave);
            this.btnWaiter.MouseHover += new System.EventHandler(this.btnCustomers_MouseHover);
            // 
            // btnFloor
            // 
            this.btnFloor.BackColor = System.Drawing.Color.Transparent;
            this.btnFloor.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnFloor, "btnFloor");
            this.btnFloor.FlatAppearance.BorderSize = 0;
            this.btnFloor.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnFloor.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnFloor.ForeColor = System.Drawing.Color.White;
            this.btnFloor.Name = "btnFloor";
            this.btnFloor.UseVisualStyleBackColor = false;
            this.btnFloor.Click += new System.EventHandler(this.btnFloor_Click);
            this.btnFloor.MouseLeave += new System.EventHandler(this.btnFloor_MouseLeave);
            this.btnFloor.MouseHover += new System.EventHandler(this.btnFloor_MouseHover);
            // 
            // btnProductWise
            // 
            this.btnProductWise.BackColor = System.Drawing.Color.Transparent;
            this.btnProductWise.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnProductWise, "btnProductWise");
            this.btnProductWise.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnProductWise.FlatAppearance.BorderSize = 0;
            this.btnProductWise.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnProductWise.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnProductWise.ForeColor = System.Drawing.Color.White;
            this.btnProductWise.Name = "btnProductWise";
            this.btnProductWise.UseVisualStyleBackColor = false;
            this.btnProductWise.Click += new System.EventHandler(this.btnProductWise_Click);
            this.btnProductWise.MouseLeave += new System.EventHandler(this.btnProductWise_MouseLeave);
            this.btnProductWise.MouseHover += new System.EventHandler(this.btnProductWise_MouseHover);
            // 
            // btnTable
            // 
            this.btnTable.BackColor = System.Drawing.Color.Transparent;
            this.btnTable.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnTable, "btnTable");
            this.btnTable.FlatAppearance.BorderSize = 0;
            this.btnTable.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnTable.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnTable.ForeColor = System.Drawing.Color.White;
            this.btnTable.Name = "btnTable";
            this.btnTable.UseVisualStyleBackColor = false;
            this.btnTable.Click += new System.EventHandler(this.btnTable_Click);
            this.btnTable.MouseLeave += new System.EventHandler(this.btnTable_MouseLeave);
            this.btnTable.MouseHover += new System.EventHandler(this.btnTable_MouseHover);
            // 
            // btnCashCollected
            // 
            this.btnCashCollected.BackColor = System.Drawing.Color.Transparent;
            this.btnCashCollected.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnCashCollected, "btnCashCollected");
            this.btnCashCollected.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnCashCollected.FlatAppearance.BorderSize = 0;
            this.btnCashCollected.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnCashCollected.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnCashCollected.ForeColor = System.Drawing.Color.White;
            this.btnCashCollected.Name = "btnCashCollected";
            this.btnCashCollected.UseVisualStyleBackColor = false;
            this.btnCashCollected.Click += new System.EventHandler(this.btnCashCollected_Click);
            this.btnCashCollected.MouseLeave += new System.EventHandler(this.btnCashCollected_MouseLeave);
            this.btnCashCollected.MouseHover += new System.EventHandler(this.btnCashCollected_MouseHover);
            // 
            // btnModifiers
            // 
            this.btnModifiers.BackColor = System.Drawing.Color.Transparent;
            this.btnModifiers.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnModifiers, "btnModifiers");
            this.btnModifiers.FlatAppearance.BorderSize = 0;
            this.btnModifiers.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnModifiers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnModifiers.ForeColor = System.Drawing.Color.White;
            this.btnModifiers.Name = "btnModifiers";
            this.btnModifiers.UseVisualStyleBackColor = false;
            this.btnModifiers.Click += new System.EventHandler(this.btnModifiers_Click);
            this.btnModifiers.MouseLeave += new System.EventHandler(this.btnProduct_MouseLeave);
            this.btnModifiers.MouseHover += new System.EventHandler(this.btnProduct_MouseHover);
            // 
            // btnSales
            // 
            this.btnSales.BackColor = System.Drawing.Color.Transparent;
            this.btnSales.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnSales, "btnSales");
            this.btnSales.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnSales.FlatAppearance.BorderSize = 0;
            this.btnSales.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnSales.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnSales.ForeColor = System.Drawing.Color.White;
            this.btnSales.Name = "btnSales";
            this.btnSales.UseVisualStyleBackColor = false;
            this.btnSales.Click += new System.EventHandler(this.btnSales_Click);
            this.btnSales.MouseLeave += new System.EventHandler(this.btnSales_MouseLeave);
            this.btnSales.MouseHover += new System.EventHandler(this.btnSales_MouseHover);
            // 
            // lblReportsCaption
            // 
            resources.ApplyResources(this.lblReportsCaption, "lblReportsCaption");
            this.lblReportsCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblReportsCaption.Editable = false;
            this.lblReportsCaption.Edited = false;
            this.lblReportsCaption.ForeColor = System.Drawing.Color.White;
            this.lblReportsCaption.Name = "lblReportsCaption";
            this.lblReportsCaption.RequiredField = false;
            // 
            // pnlHead
            // 
            this.pnlHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnlHead.Controls.Add(this.lblCompanyDetails);
            this.pnlHead.Controls.Add(this.btnMaximize);
            this.pnlHead.Controls.Add(this.btnMinimize);
            this.pnlHead.Controls.Add(this.btnClose);
            this.pnlHead.Controls.Add(this.btnLogin);
            this.pnlHead.Controls.Add(this.lblLoginName);
            this.pnlHead.Controls.Add(this.piclogo);
            resources.ApplyResources(this.pnlHead, "pnlHead");
            this.pnlHead.Name = "pnlHead";
            this.pnlHead.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlHead_MouseDown);
            this.pnlHead.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlHead_MouseMove);
            this.pnlHead.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlHead_MouseUp);
            // 
            // lblCompanyDetails
            // 
            resources.ApplyResources(this.lblCompanyDetails, "lblCompanyDetails");
            this.lblCompanyDetails.Editable = false;
            this.lblCompanyDetails.Edited = false;
            this.lblCompanyDetails.ForeColor = System.Drawing.Color.Black;
            this.lblCompanyDetails.Name = "lblCompanyDetails";
            this.lblCompanyDetails.RequiredField = false;
            // 
            // btnMaximize
            // 
            resources.ApplyResources(this.btnMaximize, "btnMaximize");
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.ForeColor = System.Drawing.Color.DarkGray;
            this.btnMaximize.Name = "btnMaximize";
            this.btnMaximize.UseVisualStyleBackColor = true;
            this.btnMaximize.Click += new System.EventHandler(this.btnMaximize_Click);
            // 
            // btnMinimize
            // 
            resources.ApplyResources(this.btnMinimize, "btnMinimize");
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.ForeColor = System.Drawing.Color.DarkGray;
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.UseVisualStyleBackColor = true;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // btnLogin
            // 
            resources.ApplyResources(this.btnLogin, "btnLogin");
            this.btnLogin.BackColor = System.Drawing.Color.Transparent;
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnLogin.ForeColor = System.Drawing.Color.Black;
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // lblLoginName
            // 
            resources.ApplyResources(this.lblLoginName, "lblLoginName");
            this.lblLoginName.Editable = false;
            this.lblLoginName.Edited = false;
            this.lblLoginName.ForeColor = System.Drawing.Color.Black;
            this.lblLoginName.Name = "lblLoginName";
            this.lblLoginName.RequiredField = false;
            // 
            // piclogo
            // 
            resources.ApplyResources(this.piclogo, "piclogo");
            this.piclogo.Name = "piclogo";
            this.piclogo.TabStop = false;
            // 
            // timer
            // 
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // Dashboard
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.pnlMain.ResumeLayout(false);
            this.tabMain.ResumeLayout(false);
            this.tbpDash.ResumeLayout(false);
            this.pnlMenuContain.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcCompanyLogo)).EndInit();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlHead.ResumeLayout(false);
            this.pnlHead.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.piclogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDining;
        private System.Windows.Forms.Button btnTakeaway;
        private System.Windows.Forms.Button btnDelivery;
        private System.Windows.Forms.Button btnQuickServe;
        private System.Windows.Forms.Button btnBooking;
        private System.Windows.Forms.Button btnproduction;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Panel pnlHead;
        private atACCFramework.UserControls.atFlowLayoutPanel pnlMenuContain;
        private atACCFramework.UserControls.atLabel lblSystemName;
        private atACCFramework.UserControls.atLabel lblSystemNameCaption;
        private atACCFramework.UserControls.atLabel lblTimeCaption;
        private atACCFramework.UserControls.atLabel lblTime;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
        private atACCFramework.UserControls.atLabel lblPoweredBy;
        private atACCFramework.UserControls.atLabel lblMastersCaption;
        private System.Windows.Forms.PictureBox pcCompanyLogo;
        private System.Windows.Forms.Button btnWaiter;
        private System.Windows.Forms.Button btnFloor;
        private System.Windows.Forms.Button btnProductWise;
        private System.Windows.Forms.Button btnTable;
        private System.Windows.Forms.Button btnCashCollected;
        private System.Windows.Forms.Button btnModifiers;
        private System.Windows.Forms.Button btnSales;
        private atACCFramework.UserControls.atLabel lblReportsCaption;
        private atACCFramework.UserControls.atLabel lblVersion;
        private atACCFramework.UserControls.atLabel lblVersCap;
        private System.Windows.Forms.Button btnDriveThru;
        private System.Windows.Forms.PictureBox piclogo;
        private atACCFramework.UserControls.atLabel lblLoginName;
        private RMS.Controls.atRoundPictureBox pcLogin;
        private atACCFramework.UserControls.atGradientPanel btnSelected;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.TabPage tbpDash;
        public Controls.atTab tabMain;
        private System.Windows.Forms.Button btnDeliveryMan;
        private System.Windows.Forms.Button btnTableList;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnMaximize;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atGradientPanel btnSeperator1;
        private atACCFramework.UserControls.atLabel lblFinancialPeriod;
        private atACCFramework.UserControls.atLabel lblFinancialPeriodCap;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.atLabel lblBranchCap;
        private atACCFramework.UserControls.atLabel lblCompanyDetails;
        private System.Windows.Forms.Button btnbookingreport;
        private System.Windows.Forms.Button btnBookingRepo;
        private System.Windows.Forms.Button btnclosesession;
        private System.Windows.Forms.Button btnFastMovingItem;
        private System.Windows.Forms.Button btnDeliveryPayment;
        private System.Windows.Forms.Button btnAuditLog;
    }
}