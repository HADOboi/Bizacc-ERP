namespace atACC.CRM.Reports
{
    partial class frmCustomerList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCustomerList));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblIndustryType = new atACCFramework.UserControls.atLabel();
            this.cmbIndustryType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDealMode = new atACCFramework.UserControls.atLabel();
            this.cmbDealMode = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDealSource = new atACCFramework.UserControls.atLabel();
            this.cmbDealSource = new atACCFramework.UserControls.ComboBoxExt();
            this.lblContactPerson = new atACCFramework.UserControls.atLabel();
            this.txtContactPerson = new atACCFramework.UserControls.TextBoxExt();
            this.lblCompanyName = new atACCFramework.UserControls.atLabel();
            this.txtCompanyName = new atACCFramework.UserControls.TextBoxExt();
            this.lblGroupUnder = new atACCFramework.UserControls.atLabel();
            this.cmbGroupUnder = new atACCFramework.UserControls.ComboBoxExt();
            this.lblParty = new atACCFramework.UserControls.atLabel();
            this.txtParty = new atACCFramework.UserControls.TextBoxExt();
            this.lblAgent = new atACCFramework.UserControls.atLabel();
            this.cmbAgent = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCustomerType = new atACCFramework.UserControls.atLabel();
            this.cmbCustomerType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.errProvider.SetError(this.pnlBottom, resources.GetString("pnlBottom.Error"));
            this.errProvider.SetIconAlignment(this.pnlBottom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlBottom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlBottom, ((int)(resources.GetObject("pnlBottom.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.lblHeading);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errProvider.SetError(this.lblHeading, resources.GetString("lblHeading.Error"));
            this.errProvider.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHeading, ((int)(resources.GetObject("lblHeading.IconPadding"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblIndustryType);
            this.pnlMain.Controls.Add(this.cmbIndustryType);
            this.pnlMain.Controls.Add(this.lblDealMode);
            this.pnlMain.Controls.Add(this.cmbDealMode);
            this.pnlMain.Controls.Add(this.lblDealSource);
            this.pnlMain.Controls.Add(this.cmbDealSource);
            this.pnlMain.Controls.Add(this.lblContactPerson);
            this.pnlMain.Controls.Add(this.txtContactPerson);
            this.pnlMain.Controls.Add(this.lblCompanyName);
            this.pnlMain.Controls.Add(this.txtCompanyName);
            this.pnlMain.Controls.Add(this.lblGroupUnder);
            this.pnlMain.Controls.Add(this.cmbGroupUnder);
            this.pnlMain.Controls.Add(this.lblParty);
            this.pnlMain.Controls.Add(this.txtParty);
            this.pnlMain.Controls.Add(this.lblAgent);
            this.pnlMain.Controls.Add(this.cmbAgent);
            this.pnlMain.Controls.Add(this.lblCustomerType);
            this.pnlMain.Controls.Add(this.cmbCustomerType);
            this.pnlMain.Controls.Add(this.lblBranch);
            this.pnlMain.Controls.Add(this.cmbBranch);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // lblIndustryType
            // 
            resources.ApplyResources(this.lblIndustryType, "lblIndustryType");
            this.errProvider.SetError(this.lblIndustryType, resources.GetString("lblIndustryType.Error"));
            this.errProvider.SetIconAlignment(this.lblIndustryType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblIndustryType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblIndustryType, ((int)(resources.GetObject("lblIndustryType.IconPadding"))));
            this.lblIndustryType.Name = "lblIndustryType";
            this.lblIndustryType.RequiredField = false;
            // 
            // cmbIndustryType
            // 
            resources.ApplyResources(this.cmbIndustryType, "cmbIndustryType");
            this.cmbIndustryType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbIndustryType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbIndustryType.DropDownHeight = 300;
            this.cmbIndustryType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbIndustryType, resources.GetString("cmbIndustryType.Error"));
            this.cmbIndustryType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbIndustryType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbIndustryType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbIndustryType, ((int)(resources.GetObject("cmbIndustryType.IconPadding"))));
            this.cmbIndustryType.Name = "cmbIndustryType";
            // 
            // lblDealMode
            // 
            resources.ApplyResources(this.lblDealMode, "lblDealMode");
            this.errProvider.SetError(this.lblDealMode, resources.GetString("lblDealMode.Error"));
            this.errProvider.SetIconAlignment(this.lblDealMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDealMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDealMode, ((int)(resources.GetObject("lblDealMode.IconPadding"))));
            this.lblDealMode.Name = "lblDealMode";
            this.lblDealMode.RequiredField = false;
            // 
            // cmbDealMode
            // 
            resources.ApplyResources(this.cmbDealMode, "cmbDealMode");
            this.cmbDealMode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDealMode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDealMode.DropDownHeight = 300;
            this.cmbDealMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbDealMode, resources.GetString("cmbDealMode.Error"));
            this.cmbDealMode.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbDealMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbDealMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbDealMode, ((int)(resources.GetObject("cmbDealMode.IconPadding"))));
            this.cmbDealMode.Name = "cmbDealMode";
            // 
            // lblDealSource
            // 
            resources.ApplyResources(this.lblDealSource, "lblDealSource");
            this.errProvider.SetError(this.lblDealSource, resources.GetString("lblDealSource.Error"));
            this.errProvider.SetIconAlignment(this.lblDealSource, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDealSource.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDealSource, ((int)(resources.GetObject("lblDealSource.IconPadding"))));
            this.lblDealSource.Name = "lblDealSource";
            this.lblDealSource.RequiredField = false;
            // 
            // cmbDealSource
            // 
            resources.ApplyResources(this.cmbDealSource, "cmbDealSource");
            this.cmbDealSource.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDealSource.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDealSource.DropDownHeight = 300;
            this.cmbDealSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbDealSource, resources.GetString("cmbDealSource.Error"));
            this.cmbDealSource.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbDealSource, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbDealSource.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbDealSource, ((int)(resources.GetObject("cmbDealSource.IconPadding"))));
            this.cmbDealSource.Name = "cmbDealSource";
            // 
            // lblContactPerson
            // 
            resources.ApplyResources(this.lblContactPerson, "lblContactPerson");
            this.errProvider.SetError(this.lblContactPerson, resources.GetString("lblContactPerson.Error"));
            this.errProvider.SetIconAlignment(this.lblContactPerson, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblContactPerson.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblContactPerson, ((int)(resources.GetObject("lblContactPerson.IconPadding"))));
            this.lblContactPerson.Name = "lblContactPerson";
            this.lblContactPerson.RequiredField = false;
            // 
            // txtContactPerson
            // 
            resources.ApplyResources(this.txtContactPerson, "txtContactPerson");
            this.txtContactPerson.BackColor = System.Drawing.SystemColors.Window;
            this.txtContactPerson.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtContactPerson, resources.GetString("txtContactPerson.Error"));
            this.txtContactPerson.Format = null;
            this.errProvider.SetIconAlignment(this.txtContactPerson, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtContactPerson.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtContactPerson, ((int)(resources.GetObject("txtContactPerson.IconPadding"))));
            this.txtContactPerson.isAllowNegative = false;
            this.txtContactPerson.isAllowSpecialChar = false;
            this.txtContactPerson.isNumbersOnly = false;
            this.txtContactPerson.isNumeric = false;
            this.txtContactPerson.isTouchable = false;
            this.txtContactPerson.Name = "txtContactPerson";
            this.txtContactPerson.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblCompanyName
            // 
            resources.ApplyResources(this.lblCompanyName, "lblCompanyName");
            this.errProvider.SetError(this.lblCompanyName, resources.GetString("lblCompanyName.Error"));
            this.errProvider.SetIconAlignment(this.lblCompanyName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCompanyName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCompanyName, ((int)(resources.GetObject("lblCompanyName.IconPadding"))));
            this.lblCompanyName.Name = "lblCompanyName";
            this.lblCompanyName.RequiredField = false;
            // 
            // txtCompanyName
            // 
            resources.ApplyResources(this.txtCompanyName, "txtCompanyName");
            this.txtCompanyName.BackColor = System.Drawing.SystemColors.Window;
            this.txtCompanyName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtCompanyName, resources.GetString("txtCompanyName.Error"));
            this.txtCompanyName.Format = null;
            this.errProvider.SetIconAlignment(this.txtCompanyName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCompanyName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCompanyName, ((int)(resources.GetObject("txtCompanyName.IconPadding"))));
            this.txtCompanyName.isAllowNegative = false;
            this.txtCompanyName.isAllowSpecialChar = false;
            this.txtCompanyName.isNumbersOnly = false;
            this.txtCompanyName.isNumeric = false;
            this.txtCompanyName.isTouchable = false;
            this.txtCompanyName.Name = "txtCompanyName";
            this.txtCompanyName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblGroupUnder
            // 
            resources.ApplyResources(this.lblGroupUnder, "lblGroupUnder");
            this.errProvider.SetError(this.lblGroupUnder, resources.GetString("lblGroupUnder.Error"));
            this.errProvider.SetIconAlignment(this.lblGroupUnder, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGroupUnder.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblGroupUnder, ((int)(resources.GetObject("lblGroupUnder.IconPadding"))));
            this.lblGroupUnder.Name = "lblGroupUnder";
            this.lblGroupUnder.RequiredField = false;
            // 
            // cmbGroupUnder
            // 
            resources.ApplyResources(this.cmbGroupUnder, "cmbGroupUnder");
            this.cmbGroupUnder.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbGroupUnder.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbGroupUnder.DropDownHeight = 300;
            this.cmbGroupUnder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbGroupUnder, resources.GetString("cmbGroupUnder.Error"));
            this.cmbGroupUnder.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbGroupUnder, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbGroupUnder.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbGroupUnder, ((int)(resources.GetObject("cmbGroupUnder.IconPadding"))));
            this.cmbGroupUnder.Name = "cmbGroupUnder";
            // 
            // lblParty
            // 
            resources.ApplyResources(this.lblParty, "lblParty");
            this.errProvider.SetError(this.lblParty, resources.GetString("lblParty.Error"));
            this.errProvider.SetIconAlignment(this.lblParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblParty, ((int)(resources.GetObject("lblParty.IconPadding"))));
            this.lblParty.Name = "lblParty";
            this.lblParty.RequiredField = false;
            // 
            // txtParty
            // 
            resources.ApplyResources(this.txtParty, "txtParty");
            this.txtParty.BackColor = System.Drawing.SystemColors.Window;
            this.txtParty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtParty, resources.GetString("txtParty.Error"));
            this.txtParty.Format = null;
            this.errProvider.SetIconAlignment(this.txtParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtParty, ((int)(resources.GetObject("txtParty.IconPadding"))));
            this.txtParty.isAllowNegative = false;
            this.txtParty.isAllowSpecialChar = false;
            this.txtParty.isNumbersOnly = false;
            this.txtParty.isNumeric = false;
            this.txtParty.isTouchable = false;
            this.txtParty.Name = "txtParty";
            this.txtParty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtParty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtParty_KeyPress);
            // 
            // lblAgent
            // 
            resources.ApplyResources(this.lblAgent, "lblAgent");
            this.errProvider.SetError(this.lblAgent, resources.GetString("lblAgent.Error"));
            this.errProvider.SetIconAlignment(this.lblAgent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAgent.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAgent, ((int)(resources.GetObject("lblAgent.IconPadding"))));
            this.lblAgent.Name = "lblAgent";
            this.lblAgent.RequiredField = false;
            // 
            // cmbAgent
            // 
            resources.ApplyResources(this.cmbAgent, "cmbAgent");
            this.cmbAgent.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAgent.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAgent.DropDownHeight = 300;
            this.cmbAgent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbAgent, resources.GetString("cmbAgent.Error"));
            this.cmbAgent.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAgent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAgent.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAgent, ((int)(resources.GetObject("cmbAgent.IconPadding"))));
            this.cmbAgent.Name = "cmbAgent";
            // 
            // lblCustomerType
            // 
            resources.ApplyResources(this.lblCustomerType, "lblCustomerType");
            this.errProvider.SetError(this.lblCustomerType, resources.GetString("lblCustomerType.Error"));
            this.errProvider.SetIconAlignment(this.lblCustomerType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCustomerType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCustomerType, ((int)(resources.GetObject("lblCustomerType.IconPadding"))));
            this.lblCustomerType.Name = "lblCustomerType";
            this.lblCustomerType.RequiredField = false;
            // 
            // cmbCustomerType
            // 
            resources.ApplyResources(this.cmbCustomerType, "cmbCustomerType");
            this.cmbCustomerType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCustomerType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCustomerType.DropDownHeight = 300;
            this.cmbCustomerType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbCustomerType, resources.GetString("cmbCustomerType.Error"));
            this.cmbCustomerType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbCustomerType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbCustomerType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbCustomerType, ((int)(resources.GetObject("cmbCustomerType.IconPadding"))));
            this.cmbCustomerType.Name = "cmbCustomerType";
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.errProvider.SetError(this.lblBranch, resources.GetString("lblBranch.Error"));
            this.errProvider.SetIconAlignment(this.lblBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBranch, ((int)(resources.GetObject("lblBranch.IconPadding"))));
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
            // 
            // cmbBranch
            // 
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBranch, resources.GetString("cmbBranch.Error"));
            this.cmbBranch.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBranch, ((int)(resources.GetObject("cmbBranch.IconPadding"))));
            this.cmbBranch.Name = "cmbBranch";
            // 
            // frmCustomerList
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmCustomerList";
            this.atPreviewClick += new atACC.CRM.UI.PreviewClickEventHandler(this.frmCustomerList_atPreviewClick);
            this.atDesignClick += new atACC.CRM.UI.DesignClickEventHandler(this.frmCustomerList_atDesignClick);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCustomerList_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmCustomerList_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atLabel lblParty;
        private atACCFramework.UserControls.TextBoxExt txtParty;
        private atACCFramework.UserControls.atLabel lblAgent;
        private atACCFramework.UserControls.ComboBoxExt cmbAgent;
        private atACCFramework.UserControls.atLabel lblCustomerType;
        private atACCFramework.UserControls.ComboBoxExt cmbCustomerType;
        private atACCFramework.UserControls.atLabel lblCompanyName;
        private atACCFramework.UserControls.TextBoxExt txtCompanyName;
        private atACCFramework.UserControls.atLabel lblGroupUnder;
        private atACCFramework.UserControls.ComboBoxExt cmbGroupUnder;
        private atACCFramework.UserControls.atLabel lblContactPerson;
        private atACCFramework.UserControls.TextBoxExt txtContactPerson;
        private atACCFramework.UserControls.atLabel lblIndustryType;
        private atACCFramework.UserControls.ComboBoxExt cmbIndustryType;
        private atACCFramework.UserControls.atLabel lblDealMode;
        private atACCFramework.UserControls.ComboBoxExt cmbDealMode;
        private atACCFramework.UserControls.atLabel lblDealSource;
        private atACCFramework.UserControls.ComboBoxExt cmbDealSource;
    }
}