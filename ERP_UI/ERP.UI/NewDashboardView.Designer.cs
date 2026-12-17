using atACC.UI.UserControls;
namespace atACC.UI
{
    partial class NewDashboardView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewDashboardView));
            this.notify = new System.Windows.Forms.NotifyIcon(this.components);
            this.tooltips = new System.Windows.Forms.ToolTip(this.components);
            this.pnlReminderHeading = new atACCFramework.UserControls.atGradientPanel();
            this.lblReminderCap = new System.Windows.Forms.Label();
            this.lblCloseReminder = new System.Windows.Forms.Label();
            this.tmrdash = new System.Windows.Forms.Timer(this.components);
            this.tmrTime = new System.Windows.Forms.Timer(this.components);
            this.bndAllmenus = new System.Windows.Forms.BindingSource(this.components);
            this.pnlCenter = new atACC.UI.UserControls.DashPanel();
            this.pnlRemindContain = new System.Windows.Forms.Panel();
            this.pnlReminderItems = new System.Windows.Forms.FlowLayoutPanel();
            this.tabMain = new atACC.UI.UserControls.atDashTab();
            this.tbpDashboard = new System.Windows.Forms.TabPage();
            this.atdashflowpanel = new atACC.UI.UserControls.atDashFlowLayout();
            this.pnlHeader = new atACC.UI.UserControls.DashPanel();
            this.btnTime = new System.Windows.Forms.Button();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblLoading = new System.Windows.Forms.Label();
            this.lblCompany = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.btnUserImage = new System.Windows.Forms.Button();
            this.btnNotify = new System.Windows.Forms.Panel();
            this.lblnoofNotifications = new System.Windows.Forms.Label();
            this.btnMaximize = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.dummymenustrip = new System.Windows.Forms.MenuStrip();
            this.pnlLeft = new atACC.UI.UserControls.DashPanel();
            this.dashPanel2 = new atACC.UI.UserControls.DashPanel();
            this.dashPanel1 = new atACC.UI.UserControls.DashPanel();
            this.btnMenu = new System.Windows.Forms.Button();
            this.grpsearch = new System.Windows.Forms.Panel();
            this.txtSearch = new atACC.UI.UserControls.usrDashTextbox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.picBox = new System.Windows.Forms.PictureBox();
            this.btnFav = new System.Windows.Forms.Button();
            this.pnlFavourites = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlfavline1 = new atACC.UI.UserControls.DashPanel();
            this.btnFavourites = new System.Windows.Forms.Button();
            this.pnlMainMenus = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlReminderHeading.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bndAllmenus)).BeginInit();
            this.pnlCenter.SuspendLayout();
            this.pnlRemindContain.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tbpDashboard.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.btnNotify.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.grpsearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBox)).BeginInit();
            this.SuspendLayout();
            // 
            // notify
            // 
            resources.ApplyResources(this.notify, "notify");
            // 
            // pnlReminderHeading
            // 
            this.pnlReminderHeading.AllowMultiSelect = false;
            resources.ApplyResources(this.pnlReminderHeading, "pnlReminderHeading");
            this.pnlReminderHeading.Angle = 110F;
            this.pnlReminderHeading.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlReminderHeading.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(145)))), ((int)(((byte)(235)))));
            this.pnlReminderHeading.Controls.Add(this.lblReminderCap);
            this.pnlReminderHeading.Controls.Add(this.lblCloseReminder);
            this.pnlReminderHeading.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlReminderHeading.Name = "pnlReminderHeading";
            this.pnlReminderHeading.Selected = false;
            this.pnlReminderHeading.TextAdjestmentHeight = 0;
            this.pnlReminderHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.tooltips.SetToolTip(this.pnlReminderHeading, resources.GetString("pnlReminderHeading.ToolTip"));
            this.pnlReminderHeading.TopColor = System.Drawing.Color.LightSkyBlue;
            this.pnlReminderHeading.Click += new System.EventHandler(this.lblRemindCap_Click);
            // 
            // lblReminderCap
            // 
            this.lblReminderCap.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.lblReminderCap, "lblReminderCap");
            this.lblReminderCap.ForeColor = System.Drawing.Color.White;
            this.lblReminderCap.Name = "lblReminderCap";
            this.tooltips.SetToolTip(this.lblReminderCap, resources.GetString("lblReminderCap.ToolTip"));
            this.lblReminderCap.Click += new System.EventHandler(this.lblRemindCap_Click);
            // 
            // lblCloseReminder
            // 
            resources.ApplyResources(this.lblCloseReminder, "lblCloseReminder");
            this.lblCloseReminder.BackColor = System.Drawing.Color.Transparent;
            this.lblCloseReminder.ForeColor = System.Drawing.Color.White;
            this.lblCloseReminder.Name = "lblCloseReminder";
            this.lblCloseReminder.Click += new System.EventHandler(this.lblCloseReminder_Click);
            // 
            // tmrdash
            // 
            this.tmrdash.Interval = 50;
            this.tmrdash.Tick += new System.EventHandler(this.tmrdash_Tick);
            // 
            // tmrTime
            // 
            this.tmrTime.Enabled = true;
            this.tmrTime.Interval = 2000;
            this.tmrTime.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // bndAllmenus
            // 
            this.bndAllmenus.AllowNew = false;
            // 
            // pnlCenter
            // 
            resources.ApplyResources(this.pnlCenter, "pnlCenter");
            this.pnlCenter.Controls.Add(this.pnlRemindContain);
            this.pnlCenter.Controls.Add(this.tabMain);
            this.pnlCenter.Name = "pnlCenter";
            // 
            // pnlRemindContain
            // 
            resources.ApplyResources(this.pnlRemindContain, "pnlRemindContain");
            this.pnlRemindContain.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlRemindContain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRemindContain.Controls.Add(this.pnlReminderHeading);
            this.pnlRemindContain.Controls.Add(this.pnlReminderItems);
            this.pnlRemindContain.Name = "pnlRemindContain";
            // 
            // pnlReminderItems
            // 
            resources.ApplyResources(this.pnlReminderItems, "pnlReminderItems");
            this.pnlReminderItems.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlReminderItems.Name = "pnlReminderItems";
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
            this.tbpDashboard.Controls.Add(this.atdashflowpanel);
            resources.ApplyResources(this.tbpDashboard, "tbpDashboard");
            this.tbpDashboard.Name = "tbpDashboard";
            this.tbpDashboard.UseVisualStyleBackColor = true;
            // 
            // atdashflowpanel
            // 
            resources.ApplyResources(this.atdashflowpanel, "atdashflowpanel");
            this.atdashflowpanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.atdashflowpanel.Name = "atdashflowpanel";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlHeader.Controls.Add(this.btnTime);
            this.pnlHeader.Controls.Add(this.lblTime);
            this.pnlHeader.Controls.Add(this.lblLoading);
            this.pnlHeader.Controls.Add(this.lblCompany);
            this.pnlHeader.Controls.Add(this.lblUserName);
            this.pnlHeader.Controls.Add(this.btnUserImage);
            this.pnlHeader.Controls.Add(this.btnNotify);
            this.pnlHeader.Controls.Add(this.btnMaximize);
            this.pnlHeader.Controls.Add(this.btnMinimize);
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Controls.Add(this.dummymenustrip);
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.Name = "pnlHeader";
            // 
            // btnTime
            // 
            this.btnTime.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.btnTime, "btnTime");
            this.btnTime.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnTime.FlatAppearance.BorderSize = 0;
            this.btnTime.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnTime.ForeColor = System.Drawing.Color.White;
            this.btnTime.Name = "btnTime";
            this.btnTime.UseVisualStyleBackColor = false;
            // 
            // lblTime
            // 
            resources.ApplyResources(this.lblTime, "lblTime");
            this.lblTime.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblTime.Name = "lblTime";
            // 
            // lblLoading
            // 
            resources.ApplyResources(this.lblLoading, "lblLoading");
            this.lblLoading.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblLoading.Name = "lblLoading";
            // 
            // lblCompany
            // 
            resources.ApplyResources(this.lblCompany, "lblCompany");
            this.lblCompany.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblCompany.Name = "lblCompany";
            // 
            // lblUserName
            // 
            resources.ApplyResources(this.lblUserName, "lblUserName");
            this.lblUserName.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblUserName.Name = "lblUserName";
            // 
            // btnUserImage
            // 
            resources.ApplyResources(this.btnUserImage, "btnUserImage");
            this.btnUserImage.FlatAppearance.BorderSize = 0;
            this.btnUserImage.ForeColor = System.Drawing.Color.DarkGray;
            this.btnUserImage.Name = "btnUserImage";
            this.btnUserImage.UseVisualStyleBackColor = true;
            this.btnUserImage.MouseClick += new System.Windows.Forms.MouseEventHandler(this.btnUserImage_MouseClick);
            // 
            // btnNotify
            // 
            resources.ApplyResources(this.btnNotify, "btnNotify");
            this.btnNotify.Controls.Add(this.lblnoofNotifications);
            this.btnNotify.ForeColor = System.Drawing.Color.White;
            this.btnNotify.Name = "btnNotify";
            this.btnNotify.Click += new System.EventHandler(this.btnNotify_Click);
            // 
            // lblnoofNotifications
            // 
            resources.ApplyResources(this.lblnoofNotifications, "lblnoofNotifications");
            this.lblnoofNotifications.BackColor = System.Drawing.Color.Transparent;
            this.lblnoofNotifications.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblnoofNotifications.ForeColor = System.Drawing.Color.White;
            this.lblnoofNotifications.Name = "lblnoofNotifications";
            this.lblnoofNotifications.Click += new System.EventHandler(this.btnNotify_Click);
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
            // dummymenustrip
            // 
            resources.ApplyResources(this.dummymenustrip, "dummymenustrip");
            this.dummymenustrip.Name = "dummymenustrip";
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(33)))), ((int)(((byte)(51)))));
            this.pnlLeft.Controls.Add(this.dashPanel2);
            this.pnlLeft.Controls.Add(this.dashPanel1);
            this.pnlLeft.Controls.Add(this.btnMenu);
            this.pnlLeft.Controls.Add(this.grpsearch);
            this.pnlLeft.Controls.Add(this.picBox);
            this.pnlLeft.Controls.Add(this.btnFav);
            this.pnlLeft.Controls.Add(this.pnlFavourites);
            this.pnlLeft.Controls.Add(this.pnlfavline1);
            this.pnlLeft.Controls.Add(this.btnFavourites);
            this.pnlLeft.Controls.Add(this.pnlMainMenus);
            resources.ApplyResources(this.pnlLeft, "pnlLeft");
            this.pnlLeft.Name = "pnlLeft";
            // 
            // dashPanel2
            // 
            this.dashPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dashPanel2.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.dashPanel2, "dashPanel2");
            this.dashPanel2.Name = "dashPanel2";
            // 
            // dashPanel1
            // 
            this.dashPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dashPanel1.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.dashPanel1, "dashPanel1");
            this.dashPanel1.Name = "dashPanel1";
            // 
            // btnMenu
            // 
            resources.ApplyResources(this.btnMenu, "btnMenu");
            this.btnMenu.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.ForeColor = System.Drawing.Color.White;
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.UseVisualStyleBackColor = true;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // grpsearch
            // 
            resources.ApplyResources(this.grpsearch, "grpsearch");
            this.grpsearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(33)))), ((int)(((byte)(51)))));
            this.grpsearch.Controls.Add(this.txtSearch);
            this.grpsearch.Controls.Add(this.btnSearch);
            this.grpsearch.Name = "grpsearch";
            // 
            // txtSearch
            // 
            resources.ApplyResources(this.txtSearch, "txtSearch");
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(33)))), ((int)(((byte)(50)))));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.ForeColor = System.Drawing.Color.White;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // btnSearch
            // 
            resources.ApplyResources(this.btnSearch, "btnSearch");
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // picBox
            // 
            resources.ApplyResources(this.picBox, "picBox");
            this.picBox.Name = "picBox";
            this.picBox.TabStop = false;
            // 
            // btnFav
            // 
            resources.ApplyResources(this.btnFav, "btnFav");
            this.btnFav.FlatAppearance.BorderSize = 0;
            this.btnFav.ForeColor = System.Drawing.Color.DarkGray;
            this.btnFav.Name = "btnFav";
            this.btnFav.UseVisualStyleBackColor = true;
            this.btnFav.Click += new System.EventHandler(this.btnFav_Click);
            // 
            // pnlFavourites
            // 
            resources.ApplyResources(this.pnlFavourites, "pnlFavourites");
            this.pnlFavourites.Name = "pnlFavourites";
            // 
            // pnlfavline1
            // 
            this.pnlfavline1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlfavline1.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.pnlfavline1, "pnlfavline1");
            this.pnlfavline1.Name = "pnlfavline1";
            // 
            // btnFavourites
            // 
            this.btnFavourites.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnFavourites.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnFavourites, "btnFavourites");
            this.btnFavourites.ForeColor = System.Drawing.Color.White;
            this.btnFavourites.Name = "btnFavourites";
            this.btnFavourites.UseVisualStyleBackColor = true;
            // 
            // pnlMainMenus
            // 
            resources.ApplyResources(this.pnlMainMenus, "pnlMainMenus");
            this.pnlMainMenus.Name = "pnlMainMenus";
            // 
            // NewDashboardView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlCenter);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.MainMenuStrip = this.dummymenustrip;
            this.Name = "NewDashboardView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.NewDashboardView_FormClosing);
            this.Load += new System.EventHandler(this.NewDashboardView_Load);
            this.Shown += new System.EventHandler(this.NewDashboardView_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.NewDashboardView_KeyDown);
            this.pnlReminderHeading.ResumeLayout(false);
            this.pnlReminderHeading.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bndAllmenus)).EndInit();
            this.pnlCenter.ResumeLayout(false);
            this.pnlRemindContain.ResumeLayout(false);
            this.tabMain.ResumeLayout(false);
            this.tbpDashboard.ResumeLayout(false);
            this.tbpDashboard.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.btnNotify.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            this.grpsearch.ResumeLayout(false);
            this.grpsearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DashPanel pnlLeft;
        private System.Windows.Forms.FlowLayoutPanel pnlMainMenus;
        private System.Windows.Forms.FlowLayoutPanel pnlFavourites;
        private DashPanel pnlfavline1;
        private System.Windows.Forms.Button btnFavourites;
        private DashPanel pnlCenter;
        private System.Windows.Forms.NotifyIcon notify;
        private System.Windows.Forms.TabPage tbpDashboard;
        public atDashTab tabMain;
        private System.Windows.Forms.ToolTip tooltips;
        private System.Windows.Forms.Button btnFav;
        private System.Windows.Forms.BindingSource bndAllmenus;
        private System.Windows.Forms.Timer tmrdash;
        private atDashFlowLayout atdashflowpanel;
        private System.Windows.Forms.PictureBox picBox;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.MenuStrip dummymenustrip;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnMaximize;
        private System.Windows.Forms.Panel btnNotify;
        public System.Windows.Forms.Button btnUserImage;
        public System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblnoofNotifications;
        private System.Windows.Forms.Panel grpsearch;
        private usrDashTextbox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private DashPanel pnlHeader;
        public System.Windows.Forms.Label lblLoading;
        private System.Windows.Forms.Panel pnlRemindContain;
        private System.Windows.Forms.Timer tmrTime;
        public System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Button btnTime;
        public System.Windows.Forms.Label lblCloseReminder;
        private atACCFramework.UserControls.atGradientPanel pnlReminderHeading;
        public System.Windows.Forms.Label lblReminderCap;
        private System.Windows.Forms.FlowLayoutPanel pnlReminderItems;
        public System.Windows.Forms.Label lblCompany;
        private DashPanel dashPanel2;
        private DashPanel dashPanel1;
    }
}