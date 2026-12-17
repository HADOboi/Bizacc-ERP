namespace atACC.ADM.Masters
{
    partial class MenuAccessRightsView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuAccessRightsView));
            this.trvMenue = new System.Windows.Forms.TreeView();
            this.lblUserPath = new System.Windows.Forms.Label();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.lblSelected = new atACCFramework.UserControls.atLabel();
            this.chkPrint = new atACCFramework.UserControls.atCheckBox();
            this.chkDelete = new atACCFramework.UserControls.atCheckBox();
            this.chkEdit = new atACCFramework.UserControls.atCheckBox();
            this.chkSave = new atACCFramework.UserControls.atCheckBox();
            this.errPvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.trvRoles = new System.Windows.Forms.TreeView();
            this.cmdSelectAll = new atACCFramework.UserControls.atButton();
            this.cmdSelectNone = new atACCFramework.UserControls.atButton();
            this.lstLoginSettings = new System.Windows.Forms.CheckedListBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpCrud = new atACCFramework.UserControls.atGroupBox();
            this.grpIsLoginSettings = new atACCFramework.UserControls.atGroupBox();
            this.pnlDiscountLimit = new atACCFramework.UserControls.atPanel();
            this.lblPercCap = new atACCFramework.UserControls.atLabel();
            this.lblDiscountLimit = new atACCFramework.UserControls.atLabel();
            this.txtDiscountLimit = new atACCFramework.UserControls.TextBoxExt();
            this.pnlFooter2 = new System.Windows.Forms.Panel();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPvdr)).BeginInit();
            this.grpCrud.SuspendLayout();
            this.grpIsLoginSettings.SuspendLayout();
            this.pnlDiscountLimit.SuspendLayout();
            this.pnlFooter2.SuspendLayout();
            this.SuspendLayout();
            // 
            // trvMenue
            // 
            resources.ApplyResources(this.trvMenue, "trvMenue");
            this.trvMenue.BackColor = System.Drawing.Color.WhiteSmoke;
            this.trvMenue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.trvMenue.CheckBoxes = true;
            this.errPvdr.SetError(this.trvMenue, resources.GetString("trvMenue.Error"));
            this.errPvdr.SetIconAlignment(this.trvMenue, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("trvMenue.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.trvMenue, ((int)(resources.GetObject("trvMenue.IconPadding"))));
            this.trvMenue.Name = "trvMenue";
            this.trvMenue.BeforeCheck += new System.Windows.Forms.TreeViewCancelEventHandler(this.trvMenue_BeforeCheck);
            this.trvMenue.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.trvMenue_AfterCheck);
            this.trvMenue.BeforeSelect += new System.Windows.Forms.TreeViewCancelEventHandler(this.trvMenue_BeforeSelect);
            this.trvMenue.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.trvMenue_AfterSelect);
            // 
            // lblUserPath
            // 
            resources.ApplyResources(this.lblUserPath, "lblUserPath");
            this.errPvdr.SetError(this.lblUserPath, resources.GetString("lblUserPath.Error"));
            this.lblUserPath.ForeColor = System.Drawing.Color.Black;
            this.errPvdr.SetIconAlignment(this.lblUserPath, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserPath.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.lblUserPath, ((int)(resources.GetObject("lblUserPath.IconPadding"))));
            this.lblUserPath.Name = "lblUserPath";
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errPvdr.SetError(this.lblHeading, resources.GetString("lblHeading.Error"));
            this.errPvdr.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.lblHeading, ((int)(resources.GetObject("lblHeading.IconPadding"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOK);
            this.errPvdr.SetError(this.pnlFooter, resources.GetString("pnlFooter.Error"));
            this.errPvdr.SetIconAlignment(this.pnlFooter, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlFooter.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.pnlFooter, ((int)(resources.GetObject("pnlFooter.IconPadding"))));
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errPvdr.SetError(this.btnCancel, resources.GetString("btnCancel.Error"));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.errPvdr.SetIconAlignment(this.btnCancel, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCancel.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.btnCancel, ((int)(resources.GetObject("btnCancel.IconPadding"))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errPvdr.SetError(this.btnOK, resources.GetString("btnOK.Error"));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.errPvdr.SetIconAlignment(this.btnOK, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnOK.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.btnOK, ((int)(resources.GetObject("btnOK.IconPadding"))));
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblSelected
            // 
            resources.ApplyResources(this.lblSelected, "lblSelected");
            this.errPvdr.SetError(this.lblSelected, resources.GetString("lblSelected.Error"));
            this.errPvdr.SetIconAlignment(this.lblSelected, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSelected.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.lblSelected, ((int)(resources.GetObject("lblSelected.IconPadding"))));
            this.lblSelected.Name = "lblSelected";
            this.lblSelected.RequiredField = false;
            // 
            // chkPrint
            // 
            resources.ApplyResources(this.chkPrint, "chkPrint");
            this.errPvdr.SetError(this.chkPrint, resources.GetString("chkPrint.Error"));
            this.errPvdr.SetIconAlignment(this.chkPrint, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkPrint.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.chkPrint, ((int)(resources.GetObject("chkPrint.IconPadding"))));
            this.chkPrint.Name = "chkPrint";
            this.chkPrint.UseVisualStyleBackColor = true;
            this.chkPrint.CheckedChanged += new System.EventHandler(this.chkPrint_CheckedChanged);
            // 
            // chkDelete
            // 
            resources.ApplyResources(this.chkDelete, "chkDelete");
            this.errPvdr.SetError(this.chkDelete, resources.GetString("chkDelete.Error"));
            this.errPvdr.SetIconAlignment(this.chkDelete, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkDelete.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.chkDelete, ((int)(resources.GetObject("chkDelete.IconPadding"))));
            this.chkDelete.Name = "chkDelete";
            this.chkDelete.UseVisualStyleBackColor = true;
            this.chkDelete.CheckedChanged += new System.EventHandler(this.chkDelete_CheckedChanged);
            // 
            // chkEdit
            // 
            resources.ApplyResources(this.chkEdit, "chkEdit");
            this.errPvdr.SetError(this.chkEdit, resources.GetString("chkEdit.Error"));
            this.errPvdr.SetIconAlignment(this.chkEdit, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkEdit.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.chkEdit, ((int)(resources.GetObject("chkEdit.IconPadding"))));
            this.chkEdit.Name = "chkEdit";
            this.chkEdit.UseVisualStyleBackColor = true;
            this.chkEdit.CheckedChanged += new System.EventHandler(this.chkEdit_CheckedChanged);
            // 
            // chkSave
            // 
            resources.ApplyResources(this.chkSave, "chkSave");
            this.errPvdr.SetError(this.chkSave, resources.GetString("chkSave.Error"));
            this.errPvdr.SetIconAlignment(this.chkSave, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkSave.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.chkSave, ((int)(resources.GetObject("chkSave.IconPadding"))));
            this.chkSave.Name = "chkSave";
            this.chkSave.UseVisualStyleBackColor = true;
            this.chkSave.CheckedChanged += new System.EventHandler(this.chkSave_CheckedChanged);
            // 
            // errPvdr
            // 
            this.errPvdr.ContainerControl = this;
            resources.ApplyResources(this.errPvdr, "errPvdr");
            // 
            // trvRoles
            // 
            resources.ApplyResources(this.trvRoles, "trvRoles");
            this.trvRoles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.trvRoles.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errPvdr.SetError(this.trvRoles, resources.GetString("trvRoles.Error"));
            this.errPvdr.SetIconAlignment(this.trvRoles, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("trvRoles.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.trvRoles, ((int)(resources.GetObject("trvRoles.IconPadding"))));
            this.trvRoles.Name = "trvRoles";
            this.trvRoles.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.trvRoles_AfterSelect);
            this.trvRoles.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.trvRoles_NodeMouseClick);
            // 
            // cmdSelectAll
            // 
            resources.ApplyResources(this.cmdSelectAll, "cmdSelectAll");
            this.cmdSelectAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errPvdr.SetError(this.cmdSelectAll, resources.GetString("cmdSelectAll.Error"));
            this.cmdSelectAll.FlatAppearance.BorderSize = 0;
            this.cmdSelectAll.ForeColor = System.Drawing.Color.White;
            this.errPvdr.SetIconAlignment(this.cmdSelectAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmdSelectAll.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.cmdSelectAll, ((int)(resources.GetObject("cmdSelectAll.IconPadding"))));
            this.cmdSelectAll.Name = "cmdSelectAll";
            this.cmdSelectAll.UseVisualStyleBackColor = false;
            this.cmdSelectAll.Click += new System.EventHandler(this.cmdSelectAll_Click);
            // 
            // cmdSelectNone
            // 
            resources.ApplyResources(this.cmdSelectNone, "cmdSelectNone");
            this.cmdSelectNone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errPvdr.SetError(this.cmdSelectNone, resources.GetString("cmdSelectNone.Error"));
            this.cmdSelectNone.FlatAppearance.BorderSize = 0;
            this.cmdSelectNone.ForeColor = System.Drawing.Color.White;
            this.errPvdr.SetIconAlignment(this.cmdSelectNone, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmdSelectNone.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.cmdSelectNone, ((int)(resources.GetObject("cmdSelectNone.IconPadding"))));
            this.cmdSelectNone.Name = "cmdSelectNone";
            this.cmdSelectNone.UseVisualStyleBackColor = false;
            this.cmdSelectNone.Click += new System.EventHandler(this.cmdSelectNone_Click);
            // 
            // lstLoginSettings
            // 
            resources.ApplyResources(this.lstLoginSettings, "lstLoginSettings");
            this.lstLoginSettings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errPvdr.SetError(this.lstLoginSettings, resources.GetString("lstLoginSettings.Error"));
            this.lstLoginSettings.FormattingEnabled = true;
            this.errPvdr.SetIconAlignment(this.lstLoginSettings, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lstLoginSettings.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.lstLoginSettings, ((int)(resources.GetObject("lstLoginSettings.IconPadding"))));
            this.lstLoginSettings.Name = "lstLoginSettings";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.errPvdr.SetError(this.btnClose, resources.GetString("btnClose.Error"));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.errPvdr.SetIconAlignment(this.btnClose, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnClose.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.btnClose, ((int)(resources.GetObject("btnClose.IconPadding"))));
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // grpCrud
            // 
            resources.ApplyResources(this.grpCrud, "grpCrud");
            this.grpCrud.BackColor = System.Drawing.Color.Transparent;
            this.grpCrud.Controls.Add(this.chkPrint);
            this.grpCrud.Controls.Add(this.chkDelete);
            this.grpCrud.Controls.Add(this.lblSelected);
            this.grpCrud.Controls.Add(this.chkEdit);
            this.grpCrud.Controls.Add(this.chkSave);
            this.errPvdr.SetError(this.grpCrud, resources.GetString("grpCrud.Error"));
            this.errPvdr.SetIconAlignment(this.grpCrud, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpCrud.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.grpCrud, ((int)(resources.GetObject("grpCrud.IconPadding"))));
            this.grpCrud.Name = "grpCrud";
            this.grpCrud.TabStop = false;
            // 
            // grpIsLoginSettings
            // 
            resources.ApplyResources(this.grpIsLoginSettings, "grpIsLoginSettings");
            this.grpIsLoginSettings.BackColor = System.Drawing.Color.Transparent;
            this.grpIsLoginSettings.Controls.Add(this.pnlDiscountLimit);
            this.grpIsLoginSettings.Controls.Add(this.lstLoginSettings);
            this.errPvdr.SetError(this.grpIsLoginSettings, resources.GetString("grpIsLoginSettings.Error"));
            this.errPvdr.SetIconAlignment(this.grpIsLoginSettings, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpIsLoginSettings.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.grpIsLoginSettings, ((int)(resources.GetObject("grpIsLoginSettings.IconPadding"))));
            this.grpIsLoginSettings.Name = "grpIsLoginSettings";
            this.grpIsLoginSettings.TabStop = false;
            // 
            // pnlDiscountLimit
            // 
            resources.ApplyResources(this.pnlDiscountLimit, "pnlDiscountLimit");
            this.pnlDiscountLimit.BackColor = System.Drawing.SystemColors.Window;
            this.pnlDiscountLimit.Controls.Add(this.lblPercCap);
            this.pnlDiscountLimit.Controls.Add(this.lblDiscountLimit);
            this.pnlDiscountLimit.Controls.Add(this.txtDiscountLimit);
            this.errPvdr.SetError(this.pnlDiscountLimit, resources.GetString("pnlDiscountLimit.Error"));
            this.errPvdr.SetIconAlignment(this.pnlDiscountLimit, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlDiscountLimit.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.pnlDiscountLimit, ((int)(resources.GetObject("pnlDiscountLimit.IconPadding"))));
            this.pnlDiscountLimit.Name = "pnlDiscountLimit";
            // 
            // lblPercCap
            // 
            resources.ApplyResources(this.lblPercCap, "lblPercCap");
            this.errPvdr.SetError(this.lblPercCap, resources.GetString("lblPercCap.Error"));
            this.errPvdr.SetIconAlignment(this.lblPercCap, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPercCap.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.lblPercCap, ((int)(resources.GetObject("lblPercCap.IconPadding"))));
            this.lblPercCap.Name = "lblPercCap";
            this.lblPercCap.RequiredField = false;
            // 
            // lblDiscountLimit
            // 
            resources.ApplyResources(this.lblDiscountLimit, "lblDiscountLimit");
            this.errPvdr.SetError(this.lblDiscountLimit, resources.GetString("lblDiscountLimit.Error"));
            this.errPvdr.SetIconAlignment(this.lblDiscountLimit, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDiscountLimit.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.lblDiscountLimit, ((int)(resources.GetObject("lblDiscountLimit.IconPadding"))));
            this.lblDiscountLimit.Name = "lblDiscountLimit";
            this.lblDiscountLimit.RequiredField = false;
            // 
            // txtDiscountLimit
            // 
            resources.ApplyResources(this.txtDiscountLimit, "txtDiscountLimit");
            this.txtDiscountLimit.BackColor = System.Drawing.SystemColors.Window;
            this.txtDiscountLimit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errPvdr.SetError(this.txtDiscountLimit, resources.GetString("txtDiscountLimit.Error"));
            this.txtDiscountLimit.Format = "N2";
            this.errPvdr.SetIconAlignment(this.txtDiscountLimit, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDiscountLimit.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.txtDiscountLimit, ((int)(resources.GetObject("txtDiscountLimit.IconPadding"))));
            this.txtDiscountLimit.isAllowNegative = false;
            this.txtDiscountLimit.isAllowSpecialChar = false;
            this.txtDiscountLimit.isNumeric = true;
            this.txtDiscountLimit.isTouchable = false;
            this.txtDiscountLimit.Name = "txtDiscountLimit";
            this.txtDiscountLimit.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // pnlFooter2
            // 
            resources.ApplyResources(this.pnlFooter2, "pnlFooter2");
            this.pnlFooter2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlFooter2.Controls.Add(this.cmdSelectAll);
            this.pnlFooter2.Controls.Add(this.cmdSelectNone);
            this.errPvdr.SetError(this.pnlFooter2, resources.GetString("pnlFooter2.Error"));
            this.errPvdr.SetIconAlignment(this.pnlFooter2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlFooter2.IconAlignment"))));
            this.errPvdr.SetIconPadding(this.pnlFooter2, ((int)(resources.GetObject("pnlFooter2.IconPadding"))));
            this.pnlFooter2.Name = "pnlFooter2";
            // 
            // MenuAccessRightsView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlFooter2);
            this.Controls.Add(this.grpIsLoginSettings);
            this.Controls.Add(this.grpCrud);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.lblUserPath);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.trvMenue);
            this.Controls.Add(this.trvRoles);
            this.Controls.Add(this.pnlFooter);
            this.Name = "MenuAccessRightsView";
            this.Load += new System.EventHandler(this.MenuAccessRightsView_Load);
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errPvdr)).EndInit();
            this.grpCrud.ResumeLayout(false);
            this.grpCrud.PerformLayout();
            this.grpIsLoginSettings.ResumeLayout(false);
            this.pnlDiscountLimit.ResumeLayout(false);
            this.pnlDiscountLimit.PerformLayout();
            this.pnlFooter2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TreeView trvMenue;
        public atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atCheckBox chkPrint;
        private atACCFramework.UserControls.atCheckBox chkDelete;
        private atACCFramework.UserControls.atCheckBox chkEdit;
        private atACCFramework.UserControls.atCheckBox chkSave;
        private System.Windows.Forms.ErrorProvider errPvdr;
        private atACCFramework.UserControls.atLabel lblSelected;
        public System.Windows.Forms.TreeView trvRoles;
        private System.Windows.Forms.Label lblUserPath;
        private atACCFramework.UserControls.atButton cmdSelectNone;
        private atACCFramework.UserControls.atButton cmdSelectAll;
        private System.Windows.Forms.CheckedListBox lstLoginSettings;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atGroupBox grpCrud;
        private atACCFramework.UserControls.atGroupBox grpIsLoginSettings;
        private System.Windows.Forms.Panel pnlFooter2;
        private atACCFramework.UserControls.TextBoxExt txtDiscountLimit;
        private atACCFramework.UserControls.atLabel lblDiscountLimit;
        private atACCFramework.UserControls.atLabel lblPercCap;
        private atACCFramework.UserControls.atPanel pnlDiscountLimit;
    }
}