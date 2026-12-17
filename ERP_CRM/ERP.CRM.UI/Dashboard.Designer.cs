namespace atACC.CRM.UI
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
            this.pnlOptional = new atACCFramework.UserControls.atGradientPanel();
            this.btnReports = new System.Windows.Forms.Button();
            this.picBox = new System.Windows.Forms.PictureBox();
            this.lblLineBar = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblVersionCap = new System.Windows.Forms.Label();
            this.btnHelp = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnTask = new System.Windows.Forms.Button();
            this.btnWarranty = new System.Windows.Forms.Button();
            this.btnSupport = new System.Windows.Forms.Button();
            this.btnSales = new System.Windows.Forms.Button();
            this.btnDeal = new System.Windows.Forms.Button();
            this.btnLead = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.btnMaximize = new System.Windows.Forms.Button();
            this.pnlTopBar = new atACCFramework.UserControls.atGradientPanel();
            this.btnLanguageIcon = new System.Windows.Forms.Button();
            this.lblDownArrowLanguage = new atACCFramework.UserControls.atLabel();
            this.lblLanguage = new atACCFramework.UserControls.atLabel();
            this.lblReminderCount = new System.Windows.Forms.Label();
            this.lblnoofNotifications = new System.Windows.Forms.Label();
            this.btnNotification = new System.Windows.Forms.Button();
            this.cmbLanguage = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlRemindContain = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.pnlUserdetails = new atACCFramework.UserControls.atGradientPanel();
            this.lblDbName = new atACCFramework.UserControls.atLabel();
            this.btnIcon = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnBranchImage = new System.Windows.Forms.Button();
            this.btnDatePicker = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.lblFavourites = new atACCFramework.UserControls.atLabel();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.pnlFavourites = new atACCFramework.UserControls.atFlowLayoutPanel();
            this.llblLogOut = new System.Windows.Forms.LinkLabel();
            this.btnTimeLogo = new System.Windows.Forms.Button();
            this.lblUserName = new atACCFramework.UserControls.atLabel();
            this.lblEmployeeType = new atACCFramework.UserControls.atLabel();
            this.lblFinancialYear = new atACCFramework.UserControls.atLabel();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.lblDate = new atACCFramework.UserControls.atLabel();
            this.lblTime = new atACCFramework.UserControls.atLabel();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.tooltips = new System.Windows.Forms.ToolTip(this.components);
            this.notify = new System.Windows.Forms.NotifyIcon(this.components);
            this.tabMain = new atACC.CRM.UI.User_Controls.atDashTab();
            this.tbpDashboard = new System.Windows.Forms.TabPage();
            this.pnlDashboard = new atACC.CRM.UI.User_Controls.atDashFlowLayout();
            this.btnUserImage = new atACC.CRM.UI.User_Controls.atRoundedPictureBox();
            this.pnlOptional.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBox)).BeginInit();
            this.pnlTopBar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlUserdetails.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tbpDashboard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlOptional
            // 
            this.pnlOptional.AllowMultiSelect = false;
            this.pnlOptional.Angle = 30F;
            this.pnlOptional.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(133)))), ((int)(((byte)(71)))));
            this.pnlOptional.Controls.Add(this.btnReports);
            this.pnlOptional.Controls.Add(this.picBox);
            this.pnlOptional.Controls.Add(this.lblLineBar);
            this.pnlOptional.Controls.Add(this.lblVersion);
            this.pnlOptional.Controls.Add(this.lblVersionCap);
            this.pnlOptional.Controls.Add(this.btnHelp);
            this.pnlOptional.Controls.Add(this.btnSettings);
            this.pnlOptional.Controls.Add(this.btnTask);
            this.pnlOptional.Controls.Add(this.btnWarranty);
            this.pnlOptional.Controls.Add(this.btnSupport);
            this.pnlOptional.Controls.Add(this.btnSales);
            this.pnlOptional.Controls.Add(this.btnDeal);
            this.pnlOptional.Controls.Add(this.btnLead);
            resources.ApplyResources(this.pnlOptional, "pnlOptional");
            this.pnlOptional.Name = "pnlOptional";
            this.pnlOptional.Selected = false;
            this.pnlOptional.TextAdjestmentHeight = 0;
            this.pnlOptional.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlOptional.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(12)))), ((int)(((byte)(0)))));
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.Transparent;
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(87)))), ((int)(((byte)(47)))));
            resources.ApplyResources(this.btnReports, "btnReports");
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Name = "btnReports";
            this.btnReports.TabStop = false;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // picBox
            // 
            this.picBox.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.picBox, "picBox");
            this.picBox.Name = "picBox";
            this.picBox.TabStop = false;
            // 
            // lblLineBar
            // 
            resources.ApplyResources(this.lblLineBar, "lblLineBar");
            this.lblLineBar.BackColor = System.Drawing.Color.Transparent;
            this.lblLineBar.Name = "lblLineBar";
            // 
            // lblVersion
            // 
            resources.ApplyResources(this.lblVersion, "lblVersion");
            this.lblVersion.BackColor = System.Drawing.Color.Transparent;
            this.lblVersion.Name = "lblVersion";
            // 
            // lblVersionCap
            // 
            resources.ApplyResources(this.lblVersionCap, "lblVersionCap");
            this.lblVersionCap.BackColor = System.Drawing.Color.Transparent;
            this.lblVersionCap.Name = "lblVersionCap";
            // 
            // btnHelp
            // 
            this.btnHelp.BackColor = System.Drawing.Color.Transparent;
            this.btnHelp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHelp.FlatAppearance.BorderSize = 0;
            this.btnHelp.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(87)))), ((int)(((byte)(47)))));
            resources.ApplyResources(this.btnHelp, "btnHelp");
            this.btnHelp.ForeColor = System.Drawing.Color.White;
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.TabStop = false;
            this.btnHelp.UseVisualStyleBackColor = false;
            this.btnHelp.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.Transparent;
            this.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(87)))), ((int)(((byte)(47)))));
            resources.ApplyResources(this.btnSettings, "btnSettings");
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.TabStop = false;
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnTask
            // 
            this.btnTask.BackColor = System.Drawing.Color.Transparent;
            this.btnTask.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTask.FlatAppearance.BorderSize = 0;
            this.btnTask.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(87)))), ((int)(((byte)(47)))));
            resources.ApplyResources(this.btnTask, "btnTask");
            this.btnTask.ForeColor = System.Drawing.Color.White;
            this.btnTask.Name = "btnTask";
            this.btnTask.TabStop = false;
            this.btnTask.UseVisualStyleBackColor = false;
            this.btnTask.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnWarranty
            // 
            this.btnWarranty.BackColor = System.Drawing.Color.Transparent;
            this.btnWarranty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWarranty.FlatAppearance.BorderSize = 0;
            this.btnWarranty.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(87)))), ((int)(((byte)(47)))));
            resources.ApplyResources(this.btnWarranty, "btnWarranty");
            this.btnWarranty.ForeColor = System.Drawing.Color.White;
            this.btnWarranty.Name = "btnWarranty";
            this.btnWarranty.TabStop = false;
            this.btnWarranty.UseVisualStyleBackColor = false;
            this.btnWarranty.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnSupport
            // 
            this.btnSupport.BackColor = System.Drawing.Color.Transparent;
            this.btnSupport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSupport.FlatAppearance.BorderSize = 0;
            this.btnSupport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(87)))), ((int)(((byte)(47)))));
            resources.ApplyResources(this.btnSupport, "btnSupport");
            this.btnSupport.ForeColor = System.Drawing.Color.White;
            this.btnSupport.Name = "btnSupport";
            this.btnSupport.TabStop = false;
            this.btnSupport.UseVisualStyleBackColor = false;
            this.btnSupport.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnSales
            // 
            this.btnSales.BackColor = System.Drawing.Color.Transparent;
            this.btnSales.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSales.FlatAppearance.BorderSize = 0;
            this.btnSales.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(87)))), ((int)(((byte)(47)))));
            resources.ApplyResources(this.btnSales, "btnSales");
            this.btnSales.ForeColor = System.Drawing.Color.White;
            this.btnSales.Name = "btnSales";
            this.btnSales.TabStop = false;
            this.btnSales.UseVisualStyleBackColor = false;
            this.btnSales.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnDeal
            // 
            this.btnDeal.BackColor = System.Drawing.Color.Transparent;
            this.btnDeal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeal.FlatAppearance.BorderSize = 0;
            this.btnDeal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(87)))), ((int)(((byte)(47)))));
            resources.ApplyResources(this.btnDeal, "btnDeal");
            this.btnDeal.ForeColor = System.Drawing.Color.White;
            this.btnDeal.Name = "btnDeal";
            this.btnDeal.TabStop = false;
            this.btnDeal.UseVisualStyleBackColor = false;
            this.btnDeal.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnLead
            // 
            this.btnLead.BackColor = System.Drawing.Color.Transparent;
            this.btnLead.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLead.FlatAppearance.BorderSize = 0;
            this.btnLead.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(87)))), ((int)(((byte)(47)))));
            resources.ApplyResources(this.btnLead, "btnLead");
            this.btnLead.ForeColor = System.Drawing.Color.White;
            this.btnLead.Name = "btnLead";
            this.btnLead.TabStop = false;
            this.btnLead.UseVisualStyleBackColor = false;
            this.btnLead.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnClose.Name = "btnClose";
            this.btnClose.TabStop = false;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // btnMinimize
            // 
            resources.ApplyResources(this.btnMinimize, "btnMinimize");
            this.btnMinimize.BackColor = System.Drawing.Color.Transparent;
            this.btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnMinimize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.TabStop = false;
            this.btnMinimize.UseVisualStyleBackColor = false;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnMaximize
            // 
            resources.ApplyResources(this.btnMaximize, "btnMaximize");
            this.btnMaximize.BackColor = System.Drawing.Color.Transparent;
            this.btnMaximize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnMaximize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnMaximize.Name = "btnMaximize";
            this.btnMaximize.TabStop = false;
            this.btnMaximize.UseVisualStyleBackColor = false;
            this.btnMaximize.Click += new System.EventHandler(this.btnMaximize_Click);
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.AllowMultiSelect = false;
            this.pnlTopBar.Angle = 75F;
            this.pnlTopBar.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(81)))), ((int)(((byte)(63)))));
            this.pnlTopBar.Controls.Add(this.btnLanguageIcon);
            this.pnlTopBar.Controls.Add(this.lblDownArrowLanguage);
            this.pnlTopBar.Controls.Add(this.lblLanguage);
            this.pnlTopBar.Controls.Add(this.lblReminderCount);
            this.pnlTopBar.Controls.Add(this.lblnoofNotifications);
            this.pnlTopBar.Controls.Add(this.btnNotification);
            this.pnlTopBar.Controls.Add(this.btnClose);
            this.pnlTopBar.Controls.Add(this.btnMaximize);
            this.pnlTopBar.Controls.Add(this.btnMinimize);
            this.pnlTopBar.Controls.Add(this.cmbLanguage);
            resources.ApplyResources(this.pnlTopBar, "pnlTopBar");
            this.pnlTopBar.ForeColor = System.Drawing.Color.White;
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Selected = false;
            this.pnlTopBar.TextAdjestmentHeight = 0;
            this.pnlTopBar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlTopBar.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(70)))), ((int)(((byte)(38)))));
            // 
            // btnLanguageIcon
            // 
            resources.ApplyResources(this.btnLanguageIcon, "btnLanguageIcon");
            this.btnLanguageIcon.BackColor = System.Drawing.Color.Transparent;
            this.btnLanguageIcon.FlatAppearance.BorderSize = 0;
            this.btnLanguageIcon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnLanguageIcon.ForeColor = System.Drawing.Color.White;
            this.btnLanguageIcon.Name = "btnLanguageIcon";
            this.btnLanguageIcon.UseVisualStyleBackColor = false;
            // 
            // lblDownArrowLanguage
            // 
            resources.ApplyResources(this.lblDownArrowLanguage, "lblDownArrowLanguage");
            this.lblDownArrowLanguage.BackColor = System.Drawing.Color.Transparent;
            this.lblDownArrowLanguage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDownArrowLanguage.Editable = false;
            this.lblDownArrowLanguage.Edited = false;
            this.lblDownArrowLanguage.Name = "lblDownArrowLanguage";
            this.lblDownArrowLanguage.RequiredField = false;
            this.lblDownArrowLanguage.Click += new System.EventHandler(this.lblDownArrowLanguage_Click);
            // 
            // lblLanguage
            // 
            resources.ApplyResources(this.lblLanguage, "lblLanguage");
            this.lblLanguage.BackColor = System.Drawing.Color.Transparent;
            this.lblLanguage.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblLanguage.Editable = false;
            this.lblLanguage.Edited = false;
            this.lblLanguage.Name = "lblLanguage";
            this.lblLanguage.RequiredField = false;
            // 
            // lblReminderCount
            // 
            resources.ApplyResources(this.lblReminderCount, "lblReminderCount");
            this.lblReminderCount.BackColor = System.Drawing.Color.Red;
            this.lblReminderCount.ForeColor = System.Drawing.SystemColors.Window;
            this.lblReminderCount.Name = "lblReminderCount";
            // 
            // lblnoofNotifications
            // 
            resources.ApplyResources(this.lblnoofNotifications, "lblnoofNotifications");
            this.lblnoofNotifications.BackColor = System.Drawing.Color.Red;
            this.lblnoofNotifications.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblnoofNotifications.ForeColor = System.Drawing.Color.White;
            this.lblnoofNotifications.Name = "lblnoofNotifications";
            // 
            // btnNotification
            // 
            resources.ApplyResources(this.btnNotification, "btnNotification");
            this.btnNotification.BackColor = System.Drawing.Color.Transparent;
            this.btnNotification.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNotification.FlatAppearance.BorderSize = 0;
            this.btnNotification.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnNotification.ForeColor = System.Drawing.Color.White;
            this.btnNotification.Name = "btnNotification";
            this.btnNotification.TabStop = false;
            this.btnNotification.UseVisualStyleBackColor = false;
            this.btnNotification.Click += new System.EventHandler(this.btnNotification_Click);
            // 
            // cmbLanguage
            // 
            resources.ApplyResources(this.cmbLanguage, "cmbLanguage");
            this.cmbLanguage.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLanguage.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLanguage.BackColor = System.Drawing.Color.DarkGray;
            this.cmbLanguage.DropDownHeight = 300;
            this.cmbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLanguage.FormattingEnabled = true;
            this.cmbLanguage.Name = "cmbLanguage";
            this.cmbLanguage.SelectedIndexChanged += new System.EventHandler(this.cmbLanguage_SelectedIndexChanged);
            this.cmbLanguage.SelectedValueChanged += new System.EventHandler(this.cmbLanguage_SelectedValueChanged);
            // 
            // pnlRemindContain
            // 
            resources.ApplyResources(this.pnlRemindContain, "pnlRemindContain");
            this.pnlRemindContain.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlRemindContain.Name = "pnlRemindContain";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.pnlRemindContain);
            this.pnlMain.Controls.Add(this.tabMain);
            this.pnlMain.Controls.Add(this.pnlUserdetails);
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Name = "pnlMain";
            // 
            // pnlUserdetails
            // 
            this.pnlUserdetails.AllowMultiSelect = false;
            this.pnlUserdetails.Angle = 0F;
            this.pnlUserdetails.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(81)))), ((int)(((byte)(43)))));
            this.pnlUserdetails.Controls.Add(this.lblDbName);
            this.pnlUserdetails.Controls.Add(this.btnIcon);
            this.pnlUserdetails.Controls.Add(this.button1);
            this.pnlUserdetails.Controls.Add(this.btnBranchImage);
            this.pnlUserdetails.Controls.Add(this.btnDatePicker);
            this.pnlUserdetails.Controls.Add(this.btnSeperator1);
            this.pnlUserdetails.Controls.Add(this.lblFavourites);
            this.pnlUserdetails.Controls.Add(this.btnDashboard);
            this.pnlUserdetails.Controls.Add(this.pnlFavourites);
            this.pnlUserdetails.Controls.Add(this.btnUserImage);
            this.pnlUserdetails.Controls.Add(this.llblLogOut);
            this.pnlUserdetails.Controls.Add(this.btnTimeLogo);
            this.pnlUserdetails.Controls.Add(this.lblUserName);
            this.pnlUserdetails.Controls.Add(this.lblEmployeeType);
            this.pnlUserdetails.Controls.Add(this.lblFinancialYear);
            this.pnlUserdetails.Controls.Add(this.lblBranchName);
            this.pnlUserdetails.Controls.Add(this.lblDate);
            this.pnlUserdetails.Controls.Add(this.lblTime);
            resources.ApplyResources(this.pnlUserdetails, "pnlUserdetails");
            this.pnlUserdetails.Name = "pnlUserdetails";
            this.pnlUserdetails.Selected = false;
            this.pnlUserdetails.TextAdjestmentHeight = 0;
            this.pnlUserdetails.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlUserdetails.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(100)))), ((int)(((byte)(53)))));
            // 
            // lblDbName
            // 
            resources.ApplyResources(this.lblDbName, "lblDbName");
            this.lblDbName.BackColor = System.Drawing.Color.Transparent;
            this.lblDbName.Editable = false;
            this.lblDbName.Edited = false;
            this.lblDbName.ForeColor = System.Drawing.Color.White;
            this.lblDbName.Name = "lblDbName";
            this.lblDbName.RequiredField = false;
            // 
            // btnIcon
            // 
            resources.ApplyResources(this.btnIcon, "btnIcon");
            this.btnIcon.BackColor = System.Drawing.Color.Transparent;
            this.btnIcon.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnIcon.FlatAppearance.BorderSize = 0;
            this.btnIcon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnIcon.ForeColor = System.Drawing.Color.White;
            this.btnIcon.Name = "btnIcon";
            this.btnIcon.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnBranchImage
            // 
            resources.ApplyResources(this.btnBranchImage, "btnBranchImage");
            this.btnBranchImage.BackColor = System.Drawing.Color.Transparent;
            this.btnBranchImage.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnBranchImage.FlatAppearance.BorderSize = 0;
            this.btnBranchImage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnBranchImage.ForeColor = System.Drawing.Color.White;
            this.btnBranchImage.Name = "btnBranchImage";
            this.btnBranchImage.UseVisualStyleBackColor = false;
            // 
            // btnDatePicker
            // 
            resources.ApplyResources(this.btnDatePicker, "btnDatePicker");
            this.btnDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.btnDatePicker.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnDatePicker.FlatAppearance.BorderSize = 0;
            this.btnDatePicker.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnDatePicker.ForeColor = System.Drawing.Color.White;
            this.btnDatePicker.Name = "btnDatePicker";
            this.btnDatePicker.UseVisualStyleBackColor = false;
            // 
            // btnSeperator1
            // 
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = true;
            // 
            // lblFavourites
            // 
            resources.ApplyResources(this.lblFavourites, "lblFavourites");
            this.lblFavourites.BackColor = System.Drawing.Color.Transparent;
            this.lblFavourites.Editable = false;
            this.lblFavourites.Edited = false;
            this.lblFavourites.ForeColor = System.Drawing.Color.White;
            this.lblFavourites.Name = "lblFavourites";
            this.lblFavourites.RequiredField = false;
            // 
            // btnDashboard
            // 
            resources.ApplyResources(this.btnDashboard, "btnDashboard");
            this.btnDashboard.BackColor = System.Drawing.Color.Transparent;
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // pnlFavourites
            // 
            resources.ApplyResources(this.pnlFavourites, "pnlFavourites");
            this.pnlFavourites.BackColor = System.Drawing.Color.Transparent;
            this.pnlFavourites.Name = "pnlFavourites";
            // 
            // llblLogOut
            // 
            resources.ApplyResources(this.llblLogOut, "llblLogOut");
            this.llblLogOut.BackColor = System.Drawing.Color.Transparent;
            this.llblLogOut.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.llblLogOut.Name = "llblLogOut";
            this.llblLogOut.TabStop = true;
            this.llblLogOut.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llblLogOut_LinkClicked);
            // 
            // btnTimeLogo
            // 
            resources.ApplyResources(this.btnTimeLogo, "btnTimeLogo");
            this.btnTimeLogo.BackColor = System.Drawing.Color.Transparent;
            this.btnTimeLogo.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnTimeLogo.FlatAppearance.BorderSize = 0;
            this.btnTimeLogo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnTimeLogo.ForeColor = System.Drawing.Color.White;
            this.btnTimeLogo.Name = "btnTimeLogo";
            this.btnTimeLogo.UseVisualStyleBackColor = false;
            // 
            // lblUserName
            // 
            resources.ApplyResources(this.lblUserName, "lblUserName");
            this.lblUserName.BackColor = System.Drawing.Color.Transparent;
            this.lblUserName.Editable = false;
            this.lblUserName.Edited = false;
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.RequiredField = false;
            // 
            // lblEmployeeType
            // 
            resources.ApplyResources(this.lblEmployeeType, "lblEmployeeType");
            this.lblEmployeeType.BackColor = System.Drawing.Color.Transparent;
            this.lblEmployeeType.Editable = false;
            this.lblEmployeeType.Edited = false;
            this.lblEmployeeType.ForeColor = System.Drawing.Color.White;
            this.lblEmployeeType.Name = "lblEmployeeType";
            this.lblEmployeeType.RequiredField = false;
            // 
            // lblFinancialYear
            // 
            resources.ApplyResources(this.lblFinancialYear, "lblFinancialYear");
            this.lblFinancialYear.BackColor = System.Drawing.Color.Transparent;
            this.lblFinancialYear.Editable = false;
            this.lblFinancialYear.Edited = false;
            this.lblFinancialYear.ForeColor = System.Drawing.Color.White;
            this.lblFinancialYear.Name = "lblFinancialYear";
            this.lblFinancialYear.RequiredField = false;
            // 
            // lblBranchName
            // 
            resources.ApplyResources(this.lblBranchName, "lblBranchName");
            this.lblBranchName.BackColor = System.Drawing.Color.Transparent;
            this.lblBranchName.Editable = false;
            this.lblBranchName.Edited = false;
            this.lblBranchName.ForeColor = System.Drawing.Color.White;
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.RequiredField = false;
            // 
            // lblDate
            // 
            resources.ApplyResources(this.lblDate, "lblDate");
            this.lblDate.BackColor = System.Drawing.Color.Transparent;
            this.lblDate.Editable = false;
            this.lblDate.Edited = false;
            this.lblDate.ForeColor = System.Drawing.Color.White;
            this.lblDate.Name = "lblDate";
            this.lblDate.RequiredField = false;
            // 
            // lblTime
            // 
            resources.ApplyResources(this.lblTime, "lblTime");
            this.lblTime.BackColor = System.Drawing.Color.Transparent;
            this.lblTime.Editable = false;
            this.lblTime.Edited = false;
            this.lblTime.ForeColor = System.Drawing.Color.White;
            this.lblTime.Name = "lblTime";
            this.lblTime.RequiredField = false;
            // 
            // timer
            // 
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // notify
            // 
            resources.ApplyResources(this.notify, "notify");
            // 
            // tabMain
            // 
            resources.ApplyResources(this.tabMain, "tabMain");
            this.tabMain.Controls.Add(this.tbpDashboard);
            this.tabMain.Multiline = true;
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.SelectedIndexChanged += new System.EventHandler(this.tabMain_SelectedIndexChanged);
            // 
            // tbpDashboard
            // 
            this.tbpDashboard.Controls.Add(this.pnlDashboard);
            resources.ApplyResources(this.tbpDashboard, "tbpDashboard");
            this.tbpDashboard.Name = "tbpDashboard";
            this.tbpDashboard.UseVisualStyleBackColor = true;
            // 
            // pnlDashboard
            // 
            resources.ApplyResources(this.pnlDashboard, "pnlDashboard");
            this.pnlDashboard.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlDashboard.Name = "pnlDashboard";
            // 
            // btnUserImage
            // 
            resources.ApplyResources(this.btnUserImage, "btnUserImage");
            this.btnUserImage.FlatAppearance.BorderSize = 0;
            this.btnUserImage.Name = "btnUserImage";
            this.btnUserImage.UseVisualStyleBackColor = true;
            // 
            // Dashboard
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlOptional);
            this.Name = "Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Activated += new System.EventHandler(this.Dashboard_Activated);
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.pnlOptional.ResumeLayout(false);
            this.pnlOptional.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBox)).EndInit();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlUserdetails.ResumeLayout(false);
            this.pnlUserdetails.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tbpDashboard.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atGradientPanel pnlOptional;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnTask;
        private System.Windows.Forms.Button btnWarranty;
        private System.Windows.Forms.Button btnSupport;
        private System.Windows.Forms.Button btnSales;
        private System.Windows.Forms.Button btnDeal;
        private System.Windows.Forms.Button btnLead;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblVersionCap;
        private System.Windows.Forms.Label lblLineBar;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnMaximize;
        private atACCFramework.UserControls.atGradientPanel pnlTopBar;
        private System.Windows.Forms.Label lblReminderCount;
        private atACCFramework.UserControls.ComboBoxExt cmbLanguage;
        private System.Windows.Forms.Label lblnoofNotifications;
        private System.Windows.Forms.Button btnNotification;
        private atACCFramework.UserControls.atPanel pnlMain;
        private System.Windows.Forms.Button btnDashboard;
        private atACCFramework.UserControls.atGradientPanel pnlUserdetails;
        private User_Controls.atRoundedPictureBox atRoundedPictureBox1;
        private atACCFramework.UserControls.atLabel lblUserName;
        private System.Windows.Forms.Button btnTimeLogo;
        private atACCFramework.UserControls.atLabel lblTime;
        private atACCFramework.UserControls.atLabel lblDate;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.atLabel lblFinancialYear;
        private atACCFramework.UserControls.atLabel lblEmployeeType;
        public User_Controls.atDashTab tabMain;
        private System.Windows.Forms.TabPage tbpDashboard;
        private User_Controls.atDashFlowLayout pnlDashboard;
        private System.Windows.Forms.PictureBox picBox;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.LinkLabel llblLogOut;
        private User_Controls.atRoundedPictureBox btnUserImage;
        private atACCFramework.UserControls.atFlowLayoutPanel pnlFavourites;
        private System.Windows.Forms.ToolTip tooltips;
        private System.Windows.Forms.NotifyIcon notify;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atLabel lblFavourites;
        private atACCFramework.UserControls.atLabel lblDownArrowLanguage;
        private atACCFramework.UserControls.atLabel lblLanguage;
        private System.Windows.Forms.Button btnLanguageIcon;
        private System.Windows.Forms.Button btnDatePicker;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnBranchImage;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.FlowLayoutPanel pnlRemindContain;
        private atACCFramework.UserControls.atLabel lblDbName;
        private System.Windows.Forms.Button btnIcon;
    }
}