namespace atACC.ANI.Settings
{
    partial class frmSelectCompany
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSelectCompany));
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOpen = new atACCFramework.UserControls.atButton();
            this.lstCompanies = new atACCFramework.UserControls.atListBox();
            this.cmbServer = new atACCFramework.UserControls.ComboBoxExt();
            this.errorprvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnPopulateInstances = new atACCFramework.UserControls.atButton();
            this.label1 = new System.Windows.Forms.Label();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorprvdr)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOpen);
            this.errorprvdr.SetError(this.pnlFooter, resources.GetString("pnlFooter.Error"));
            this.errorprvdr.SetIconAlignment(this.pnlFooter, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlFooter.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.pnlFooter, ((int)(resources.GetObject("pnlFooter.IconPadding"))));
            this.pnlFooter.Name = "pnlFooter";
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
            this.lstCompanies.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstCompanies_MouseDoubleClick);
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
            this.cmbServer.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbServer_KeyDown);
            // 
            // errorprvdr
            // 
            this.errorprvdr.ContainerControl = this;
            resources.ApplyResources(this.errorprvdr, "errorprvdr");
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
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.errorprvdr.SetError(this.label1, resources.GetString("label1.Error"));
            this.errorprvdr.SetIconAlignment(this.label1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label1.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.label1, ((int)(resources.GetObject("label1.IconPadding"))));
            this.label1.Name = "label1";
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errorprvdr.SetError(this.lblHeading, resources.GetString("lblHeading.Error"));
            this.errorprvdr.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.errorprvdr.SetIconPadding(this.lblHeading, ((int)(resources.GetObject("lblHeading.IconPadding"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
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
            // frmSelectCompany
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.lstCompanies);
            this.Controls.Add(this.cmbServer);
            this.Controls.Add(this.btnPopulateInstances);
            this.Controls.Add(this.label1);
            this.Name = "frmSelectCompany";
            this.Load += new System.EventHandler(this.frmOpenCompany_Load);
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorprvdr)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOpen;
        private atACCFramework.UserControls.atListBox lstCompanies;
        private atACCFramework.UserControls.ComboBoxExt cmbServer;
        private System.Windows.Forms.ErrorProvider errorprvdr;
        private atACCFramework.UserControls.atButton btnPopulateInstances;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.Button btnClose;
    }
}