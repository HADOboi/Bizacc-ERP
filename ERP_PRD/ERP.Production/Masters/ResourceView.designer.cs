namespace atACC.Production.Masters
{
    partial class ResourceView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ResourceView));
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.cmbCreditAccount = new atACCFramework.UserControls.ComboBoxExt();
            this.rbtInactive = new atACCFramework.UserControls.atRadioButton();
            this.rbtActive = new atACCFramework.UserControls.atRadioButton();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.lblAccount = new atACCFramework.UserControls.atLabel();
            this.txtRate = new atACCFramework.UserControls.TextBoxExt();
            this.lblUnit = new atACCFramework.UserControls.atLabel();
            this.txtUnit = new atACCFramework.UserControls.TextBoxExt();
            this.cmbDebitAccount = new atACCFramework.UserControls.ComboBoxExt();
            this.lblRate = new atACCFramework.UserControls.atLabel();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.atLabel1);
            this.pnlMain.Controls.Add(this.cmbCreditAccount);
            this.pnlMain.Controls.Add(this.rbtInactive);
            this.pnlMain.Controls.Add(this.rbtActive);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.lblName);
            this.pnlMain.Controls.Add(this.txtName);
            this.pnlMain.Controls.Add(this.lblAccount);
            this.pnlMain.Controls.Add(this.txtRate);
            this.pnlMain.Controls.Add(this.lblUnit);
            this.pnlMain.Controls.Add(this.txtUnit);
            this.pnlMain.Controls.Add(this.cmbDebitAccount);
            this.pnlMain.Controls.Add(this.lblRate);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblMandatory2);
            this.pnlMain.Controls.Add(this.label2);
            this.pnlMain.Controls.Add(this.label1);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errProvider.SetError(this.atLabel1, resources.GetString("atLabel1.Error"));
            this.errProvider.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel1, ((int)(resources.GetObject("atLabel1.IconPadding"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // cmbCreditAccount
            // 
            resources.ApplyResources(this.cmbCreditAccount, "cmbCreditAccount");
            this.cmbCreditAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCreditAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCreditAccount.DropDownHeight = 300;
            this.cmbCreditAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbCreditAccount, resources.GetString("cmbCreditAccount.Error"));
            this.cmbCreditAccount.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbCreditAccount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbCreditAccount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbCreditAccount, ((int)(resources.GetObject("cmbCreditAccount.IconPadding"))));
            this.cmbCreditAccount.Name = "cmbCreditAccount";
            this.cmbCreditAccount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbCreditAccount_KeyDown);
            // 
            // rbtInactive
            // 
            resources.ApplyResources(this.rbtInactive, "rbtInactive");
            this.errProvider.SetError(this.rbtInactive, resources.GetString("rbtInactive.Error"));
            this.errProvider.SetIconAlignment(this.rbtInactive, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtInactive.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtInactive, ((int)(resources.GetObject("rbtInactive.IconPadding"))));
            this.rbtInactive.Name = "rbtInactive";
            this.rbtInactive.UseVisualStyleBackColor = true;
            // 
            // rbtActive
            // 
            resources.ApplyResources(this.rbtActive, "rbtActive");
            this.rbtActive.Checked = true;
            this.errProvider.SetError(this.rbtActive, resources.GetString("rbtActive.Error"));
            this.errProvider.SetIconAlignment(this.rbtActive, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtActive.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtActive, ((int)(resources.GetObject("rbtActive.IconPadding"))));
            this.rbtActive.Name = "rbtActive";
            this.rbtActive.TabStop = true;
            this.rbtActive.UseVisualStyleBackColor = true;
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
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.errProvider.SetError(this.lblName, resources.GetString("lblName.Error"));
            this.errProvider.SetIconAlignment(this.lblName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblName, ((int)(resources.GetObject("lblName.IconPadding"))));
            this.lblName.Name = "lblName";
            this.lblName.RequiredField = false;
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtName, resources.GetString("txtName.Error"));
            this.txtName.Format = null;
            this.errProvider.SetIconAlignment(this.txtName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtName, ((int)(resources.GetObject("txtName.IconPadding"))));
            this.txtName.isAllowNegative = false;
            this.txtName.isAllowSpecialChar = false;
            this.txtName.isNumbersOnly = false;
            this.txtName.isNumeric = false;
            this.txtName.isTouchable = true;
            this.txtName.Name = "txtName";
            this.txtName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblAccount
            // 
            resources.ApplyResources(this.lblAccount, "lblAccount");
            this.errProvider.SetError(this.lblAccount, resources.GetString("lblAccount.Error"));
            this.errProvider.SetIconAlignment(this.lblAccount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAccount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAccount, ((int)(resources.GetObject("lblAccount.IconPadding"))));
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.RequiredField = false;
            // 
            // txtRate
            // 
            resources.ApplyResources(this.txtRate, "txtRate");
            this.txtRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtRate, resources.GetString("txtRate.Error"));
            this.txtRate.Format = null;
            this.errProvider.SetIconAlignment(this.txtRate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtRate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtRate, ((int)(resources.GetObject("txtRate.IconPadding"))));
            this.txtRate.isAllowNegative = false;
            this.txtRate.isAllowSpecialChar = false;
            this.txtRate.isNumbersOnly = false;
            this.txtRate.isNumeric = true;
            this.txtRate.isTouchable = true;
            this.txtRate.Name = "txtRate";
            this.txtRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblUnit
            // 
            resources.ApplyResources(this.lblUnit, "lblUnit");
            this.errProvider.SetError(this.lblUnit, resources.GetString("lblUnit.Error"));
            this.errProvider.SetIconAlignment(this.lblUnit, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUnit.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUnit, ((int)(resources.GetObject("lblUnit.IconPadding"))));
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.RequiredField = false;
            // 
            // txtUnit
            // 
            resources.ApplyResources(this.txtUnit, "txtUnit");
            this.txtUnit.BackColor = System.Drawing.SystemColors.Window;
            this.txtUnit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtUnit, resources.GetString("txtUnit.Error"));
            this.txtUnit.Format = null;
            this.errProvider.SetIconAlignment(this.txtUnit, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtUnit.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtUnit, ((int)(resources.GetObject("txtUnit.IconPadding"))));
            this.txtUnit.isAllowNegative = false;
            this.txtUnit.isAllowSpecialChar = false;
            this.txtUnit.isNumbersOnly = false;
            this.txtUnit.isNumeric = false;
            this.txtUnit.isTouchable = true;
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbDebitAccount
            // 
            resources.ApplyResources(this.cmbDebitAccount, "cmbDebitAccount");
            this.cmbDebitAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDebitAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDebitAccount.DropDownHeight = 300;
            this.cmbDebitAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbDebitAccount, resources.GetString("cmbDebitAccount.Error"));
            this.cmbDebitAccount.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbDebitAccount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbDebitAccount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbDebitAccount, ((int)(resources.GetObject("cmbDebitAccount.IconPadding"))));
            this.cmbDebitAccount.Name = "cmbDebitAccount";
            // 
            // lblRate
            // 
            resources.ApplyResources(this.lblRate, "lblRate");
            this.errProvider.SetError(this.lblRate, resources.GetString("lblRate.Error"));
            this.errProvider.SetIconAlignment(this.lblRate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRate, ((int)(resources.GetObject("lblRate.IconPadding"))));
            this.lblRate.Name = "lblRate";
            this.lblRate.RequiredField = false;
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
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.errProvider.SetError(this.label2, resources.GetString("label2.Error"));
            this.label2.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.label2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label2, ((int)(resources.GetObject("label2.IconPadding"))));
            this.label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.errProvider.SetError(this.label1, resources.GetString("label1.Error"));
            this.label1.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.label1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label1, ((int)(resources.GetObject("label1.IconPadding"))));
            this.label1.Name = "label1";
            // 
            // ResourceView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "ResourceView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.ResourceView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.ResourceView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.ResourceView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.ResourceView_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.ResourceView_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.ResourceView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.ResourceView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.ResourceView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.ResourceView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.ResourceView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.ResourceView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.ResourceView_atBeforeSearch);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlMain;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory1;
        private atACCFramework.UserControls.atLabel lblRate;
        private atACCFramework.UserControls.ComboBoxExt cmbDebitAccount;
        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.atLabel lblAccount;
        private atACCFramework.UserControls.TextBoxExt txtRate;
        private atACCFramework.UserControls.atLabel lblUnit;
        private atACCFramework.UserControls.TextBoxExt txtUnit;
        private atACCFramework.UserControls.atRadioButton rbtInactive;
        private atACCFramework.UserControls.atRadioButton rbtActive;
        private atACCFramework.UserControls.atLabel lblStatus;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.ComboBoxExt cmbCreditAccount;
    }
}