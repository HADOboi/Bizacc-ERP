namespace atACC.ADM.Masters
{
    partial class UserRoleView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserRoleView));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblAdminRole = new atACCFramework.UserControls.atLabel();
            this.cmbParRole = new atACCFramework.UserControls.ComboBoxExt();
            this.txtUserRole = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblUserRole = new atACCFramework.UserControls.atLabel();
            this.lblParentRole = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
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
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblAdminRole);
            this.pnlMain.Controls.Add(this.cmbParRole);
            this.pnlMain.Controls.Add(this.txtUserRole);
            this.pnlMain.Controls.Add(this.lblMandatory2);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblUserRole);
            this.pnlMain.Controls.Add(this.lblParentRole);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // lblAdminRole
            // 
            resources.ApplyResources(this.lblAdminRole, "lblAdminRole");
            this.errProvider.SetError(this.lblAdminRole, resources.GetString("lblAdminRole.Error"));
            this.lblAdminRole.ForeColor = System.Drawing.Color.RoyalBlue;
            this.errProvider.SetIconAlignment(this.lblAdminRole, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAdminRole.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAdminRole, ((int)(resources.GetObject("lblAdminRole.IconPadding"))));
            this.lblAdminRole.Name = "lblAdminRole";
            this.lblAdminRole.RequiredField = false;
            // 
            // cmbParRole
            // 
            resources.ApplyResources(this.cmbParRole, "cmbParRole");
            this.cmbParRole.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbParRole.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbParRole.DropDownHeight = 300;
            this.cmbParRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbParRole, resources.GetString("cmbParRole.Error"));
            this.cmbParRole.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbParRole, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbParRole.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbParRole, ((int)(resources.GetObject("cmbParRole.IconPadding"))));
            this.cmbParRole.Name = "cmbParRole";
            this.cmbParRole.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbParRole_KeyDown);
            // 
            // txtUserRole
            // 
            resources.ApplyResources(this.txtUserRole, "txtUserRole");
            this.txtUserRole.BackColor = System.Drawing.SystemColors.Window;
            this.txtUserRole.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtUserRole, resources.GetString("txtUserRole.Error"));
            this.txtUserRole.Format = null;
            this.errProvider.SetIconAlignment(this.txtUserRole, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtUserRole.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtUserRole, ((int)(resources.GetObject("txtUserRole.IconPadding"))));
            this.txtUserRole.isAllowNegative = false;
            this.txtUserRole.isAllowSpecialChar = false;
            this.txtUserRole.isNumeric = false;
            this.txtUserRole.isTouchable = false;
            this.txtUserRole.Name = "txtUserRole";
            this.txtUserRole.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.errProvider.SetError(this.lblMandatory1, resources.GetString("lblMandatory1.Error"));
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory1, ((int)(resources.GetObject("lblMandatory1.IconPadding"))));
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // lblUserRole
            // 
            resources.ApplyResources(this.lblUserRole, "lblUserRole");
            this.errProvider.SetError(this.lblUserRole, resources.GetString("lblUserRole.Error"));
            this.errProvider.SetIconAlignment(this.lblUserRole, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserRole.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserRole, ((int)(resources.GetObject("lblUserRole.IconPadding"))));
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.RequiredField = false;
            // 
            // lblParentRole
            // 
            resources.ApplyResources(this.lblParentRole, "lblParentRole");
            this.errProvider.SetError(this.lblParentRole, resources.GetString("lblParentRole.Error"));
            this.errProvider.SetIconAlignment(this.lblParentRole, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblParentRole.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblParentRole, ((int)(resources.GetObject("lblParentRole.IconPadding"))));
            this.lblParentRole.Name = "lblParentRole";
            this.lblParentRole.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.AllowMultiSelect = false;
            this.pnlOptionalBar.Angle = 120F;
            this.pnlOptionalBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.pnlOptionalBar.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(67)))), ((int)(((byte)(108)))));
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            this.pnlOptionalBar.Selected = false;
            this.pnlOptionalBar.TextAdjestmentHeight = 0;
            this.pnlOptionalBar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlOptionalBar.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(227)))), ((int)(((byte)(240)))));
            // 
            // UserRoleView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "UserRoleView";
            this.NewRecord = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.UserRoleView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.UserRoleView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.UserRoleView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.UserRoleView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.UserRoleView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.UserRoleView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.UserRoleView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.UserRoleView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.UserRoleView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.UserRoleView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.UserRoleView_atBeforeSearch);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblParentRole;
        private atACCFramework.UserControls.atLabel lblUserRole;
        private atACCFramework.UserControls.TextBoxExt txtUserRole;
        private atACCFramework.UserControls.ComboBoxExt cmbParRole;
        private atACCFramework.UserControls.atLabel lblAdminRole;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;

    }
}