namespace atACC.UI
{
    partial class frmOpenCompany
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOpenCompany));
            this.lblServer = new System.Windows.Forms.Label();
            this.errorprvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.btnPopulateInstances = new System.Windows.Forms.Button();
            this.lstCompanies = new atACCFramework.UserControls.atListBox();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.cmbServer = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnCreateNewCompany = new atACCFramework.UserControls.atButton();
            this.btnOpen = new atACCFramework.UserControls.atButton();
            this.btnChangeSqlAuthentication = new atACCFramework.UserControls.atButton();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnPanel = new atACCFramework.UserControls.atPOSButton2();
            this.lblLogin = new atACCFramework.UserControls.atLabel();
            this.btnSepearator1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errorprvdr)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.btnPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblServer
            // 
            resources.ApplyResources(this.lblServer, "lblServer");
            this.errorprvdr.SetError(this.lblServer, resources.GetString("lblServer.Error"));
            this.errorprvdr.SetIconAlignment(this.lblServer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblServer.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.lblServer, ((int)(resources.GetObject("lblServer.IconPadding"))));
            this.lblServer.Name = "lblServer";
            // 
            // errorprvdr
            // 
            this.errorprvdr.ContainerControl = this;
            resources.ApplyResources(this.errorprvdr, "errorprvdr");
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.errorprvdr.SetError(this.btnClose, resources.GetString("btnClose.Error"));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.errorprvdr.SetIconAlignment(this.btnClose, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnClose.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.btnClose, ((int)(resources.GetObject("btnClose.IconPadding"))));
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // btnPopulateInstances
            // 
            resources.ApplyResources(this.btnPopulateInstances, "btnPopulateInstances");
            this.btnPopulateInstances.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errorprvdr.SetError(this.btnPopulateInstances, resources.GetString("btnPopulateInstances.Error"));
            this.btnPopulateInstances.FlatAppearance.BorderSize = 0;
            this.btnPopulateInstances.ForeColor = System.Drawing.Color.White;
            this.errorprvdr.SetIconAlignment(this.btnPopulateInstances, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnPopulateInstances.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.btnPopulateInstances, ((int)(resources.GetObject("btnPopulateInstances.IconPadding"))));
            this.btnPopulateInstances.Name = "btnPopulateInstances";
            this.btnPopulateInstances.UseVisualStyleBackColor = false;
            this.btnPopulateInstances.Click += new System.EventHandler(this.btnPopulateInstances_Click);
            // 
            // lstCompanies
            // 
            resources.ApplyResources(this.lstCompanies, "lstCompanies");
            this.lstCompanies.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lstCompanies.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errorprvdr.SetError(this.lstCompanies, resources.GetString("lstCompanies.Error"));
            this.lstCompanies.FormattingEnabled = true;
            this.errorprvdr.SetIconAlignment(this.lstCompanies, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lstCompanies.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.lstCompanies, ((int)(resources.GetObject("lstCompanies.IconPadding"))));
            this.lstCompanies.Name = "lstCompanies";
            this.lstCompanies.SelectedIndexChanged += new System.EventHandler(this.lstCompanies_SelectedIndexChanged);
            this.lstCompanies.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstCompanies_MouseDoubleClick);
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Editable = false;
            this.atLabel5.Edited = false;
            this.errorprvdr.SetError(this.atLabel5, resources.GetString("atLabel5.Error"));
            this.errorprvdr.SetIconAlignment(this.atLabel5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel5.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.atLabel5, ((int)(resources.GetObject("atLabel5.IconPadding"))));
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // cmbServer
            // 
            resources.ApplyResources(this.cmbServer, "cmbServer");
            this.cmbServer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbServer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbServer.DropDownHeight = 300;
            this.errorprvdr.SetError(this.cmbServer, resources.GetString("cmbServer.Error"));
            this.cmbServer.FormattingEnabled = true;
            this.errorprvdr.SetIconAlignment(this.cmbServer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbServer.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.cmbServer, ((int)(resources.GetObject("cmbServer.IconPadding"))));
            this.cmbServer.Name = "cmbServer";
            this.cmbServer.SelectedIndexChanged += new System.EventHandler(this.cmbServer_SelectedIndexChanged);
            this.cmbServer.TextChanged += new System.EventHandler(this.cmbServer_TextChanged);
            this.cmbServer.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbServer_KeyDown);
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnCreateNewCompany);
            this.pnlFooter.Controls.Add(this.btnOpen);
            this.errorprvdr.SetError(this.pnlFooter, resources.GetString("pnlFooter.Error"));
            this.errorprvdr.SetIconAlignment(this.pnlFooter, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlFooter.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.pnlFooter, ((int)(resources.GetObject("pnlFooter.IconPadding"))));
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnCreateNewCompany
            // 
            resources.ApplyResources(this.btnCreateNewCompany, "btnCreateNewCompany");
            this.btnCreateNewCompany.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errorprvdr.SetError(this.btnCreateNewCompany, resources.GetString("btnCreateNewCompany.Error"));
            this.btnCreateNewCompany.FlatAppearance.BorderSize = 0;
            this.btnCreateNewCompany.ForeColor = System.Drawing.Color.White;
            this.errorprvdr.SetIconAlignment(this.btnCreateNewCompany, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCreateNewCompany.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.btnCreateNewCompany, ((int)(resources.GetObject("btnCreateNewCompany.IconPadding"))));
            this.btnCreateNewCompany.Name = "btnCreateNewCompany";
            this.btnCreateNewCompany.UseVisualStyleBackColor = false;
            this.btnCreateNewCompany.Click += new System.EventHandler(this.btnCreateNewCompany_Click);
            // 
            // btnOpen
            // 
            resources.ApplyResources(this.btnOpen, "btnOpen");
            this.btnOpen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errorprvdr.SetError(this.btnOpen, resources.GetString("btnOpen.Error"));
            this.btnOpen.FlatAppearance.BorderSize = 0;
            this.btnOpen.ForeColor = System.Drawing.Color.White;
            this.errorprvdr.SetIconAlignment(this.btnOpen, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnOpen.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.btnOpen, ((int)(resources.GetObject("btnOpen.IconPadding"))));
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.UseVisualStyleBackColor = false;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // btnChangeSqlAuthentication
            // 
            resources.ApplyResources(this.btnChangeSqlAuthentication, "btnChangeSqlAuthentication");
            this.btnChangeSqlAuthentication.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errorprvdr.SetError(this.btnChangeSqlAuthentication, resources.GetString("btnChangeSqlAuthentication.Error"));
            this.btnChangeSqlAuthentication.FlatAppearance.BorderSize = 0;
            this.btnChangeSqlAuthentication.ForeColor = System.Drawing.Color.White;
            this.errorprvdr.SetIconAlignment(this.btnChangeSqlAuthentication, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnChangeSqlAuthentication.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.btnChangeSqlAuthentication, ((int)(resources.GetObject("btnChangeSqlAuthentication.IconPadding"))));
            this.btnChangeSqlAuthentication.Name = "btnChangeSqlAuthentication";
            this.btnChangeSqlAuthentication.UseVisualStyleBackColor = false;
            this.btnChangeSqlAuthentication.Click += new System.EventHandler(this.btnChangeSqlAuthentication_Click);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errorprvdr.SetError(this.btnCancel, resources.GetString("btnCancel.Error"));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.errorprvdr.SetIconAlignment(this.btnCancel, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCancel.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.btnCancel, ((int)(resources.GetObject("btnCancel.IconPadding"))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.errorprvdr.SetError(this.lblStatus, resources.GetString("lblStatus.Error"));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errorprvdr.SetIconAlignment(this.lblStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStatus.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.lblStatus, ((int)(resources.GetObject("lblStatus.IconPadding"))));
            this.lblStatus.Name = "lblStatus";
            // 
            // btnPanel
            // 
            resources.ApplyResources(this.btnPanel, "btnPanel");
            this.btnPanel.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.btnPanel.AllowMultiSelect = false;
            this.btnPanel.BackColor = System.Drawing.Color.Transparent;
            this.btnPanel.Color = System.Drawing.Color.White;
            this.btnPanel.Controls.Add(this.lblLogin);
            this.btnPanel.Controls.Add(this.lblStatus);
            this.btnPanel.Controls.Add(this.pnlFooter);
            this.btnPanel.Controls.Add(this.btnSepearator1);
            this.btnPanel.Controls.Add(this.btnChangeSqlAuthentication);
            this.btnPanel.Controls.Add(this.btnClose);
            this.btnPanel.Controls.Add(this.btnPopulateInstances);
            this.btnPanel.Controls.Add(this.lblServer);
            this.btnPanel.Controls.Add(this.btnCancel);
            this.btnPanel.Controls.Add(this.cmbServer);
            this.btnPanel.Controls.Add(this.lstCompanies);
            this.btnPanel.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnPanel.Disabled = false;
            this.btnPanel.DisabledColor = System.Drawing.SystemColors.InactiveBorder;
            this.errorprvdr.SetError(this.btnPanel, resources.GetString("btnPanel.Error"));
            this.btnPanel.Icon = null;
            this.btnPanel.IconAdjestmentHeight = 0;
            this.btnPanel.IconAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.errorprvdr.SetIconAlignment(this.btnPanel, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnPanel.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.btnPanel, ((int)(resources.GetObject("btnPanel.IconPadding"))));
            this.btnPanel.InColor = System.Drawing.Color.White;
            this.btnPanel.Name = "btnPanel";
            this.btnPanel.Selected = false;
            this.btnPanel.SelectTypeButton = false;
            this.btnPanel.TextAdjestmentHeight = 0;
            this.btnPanel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLogin
            // 
            resources.ApplyResources(this.lblLogin, "lblLogin");
            this.lblLogin.BackColor = System.Drawing.Color.Transparent;
            this.lblLogin.Editable = false;
            this.lblLogin.Edited = false;
            this.errorprvdr.SetError(this.lblLogin, resources.GetString("lblLogin.Error"));
            this.lblLogin.ForeColor = System.Drawing.Color.SteelBlue;
            this.errorprvdr.SetIconAlignment(this.lblLogin, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLogin.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.lblLogin, ((int)(resources.GetObject("lblLogin.IconPadding"))));
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.RequiredField = false;
            // 
            // btnSepearator1
            // 
            resources.ApplyResources(this.btnSepearator1, "btnSepearator1");
            this.btnSepearator1.BackColor = System.Drawing.Color.LightGray;
            this.errorprvdr.SetError(this.btnSepearator1, resources.GetString("btnSepearator1.Error"));
            this.btnSepearator1.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSepearator1.FlatAppearance.BorderSize = 0;
            this.errorprvdr.SetIconAlignment(this.btnSepearator1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSepearator1.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.btnSepearator1, ((int)(resources.GetObject("btnSepearator1.IconPadding"))));
            this.btnSepearator1.Name = "btnSepearator1";
            this.btnSepearator1.UseVisualStyleBackColor = false;
            // 
            // frmOpenCompany
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.Controls.Add(this.btnPanel);
            this.Controls.Add(this.atLabel5);
            this.MaximizeBox = false;
            this.Name = "frmOpenCompany";
            this.Load += new System.EventHandler(this.frmOpenCompany_Load);
            this.Shown += new System.EventHandler(this.frmOpenCompany_Shown);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.frmOpenCompany_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.errorprvdr)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.btnPanel.ResumeLayout(false);
            this.btnPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblServer;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.ComboBoxExt cmbServer;
        private atACCFramework.UserControls.atListBox lstCompanies;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOpen;
        private System.Windows.Forms.ErrorProvider errorprvdr;
        private atACCFramework.UserControls.atButton btnCreateNewCompany;
        private atACCFramework.UserControls.atButton btnChangeSqlAuthentication;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnPopulateInstances;
        private System.Windows.Forms.Label lblStatus;
        private atACCFramework.UserControls.atPOSButton2 btnPanel;
        private atACCFramework.UserControls.atLabel lblLogin;
        private System.Windows.Forms.Button btnSepearator1;
    }
}