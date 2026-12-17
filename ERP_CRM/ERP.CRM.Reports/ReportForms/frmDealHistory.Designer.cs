namespace atACC.CRM.Reports
{
    partial class frmDealHistory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDealHistory));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblReferenceParty = new atACCFramework.UserControls.atLabel();
            this.txtReferenceParty = new atACCFramework.UserControls.TextBoxExt();
            this.lblAgent = new atACCFramework.UserControls.atLabel();
            this.cmbAgent = new atACCFramework.UserControls.ComboBoxExt();
            this.lblHandledBy = new atACCFramework.UserControls.atLabel();
            this.cmbHandledBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblRegisteredBy = new atACCFramework.UserControls.atLabel();
            this.cmbRegisteredBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblPurposeOfDeal = new atACCFramework.UserControls.atLabel();
            this.cmbPurposeOfLead = new atACCFramework.UserControls.ComboBoxExt();
            this.lblIndustryType = new atACCFramework.UserControls.atLabel();
            this.cmbIndustryType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDealMode = new atACCFramework.UserControls.atLabel();
            this.cmbDealMode = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDealSource = new atACCFramework.UserControls.atLabel();
            this.cmbDealSource = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDealVoucher = new atACCFramework.UserControls.atLabel();
            this.txtDealVoucher = new atACCFramework.UserControls.TextBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHeading);
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblReferenceParty);
            this.pnlMain.Controls.Add(this.txtReferenceParty);
            this.pnlMain.Controls.Add(this.lblAgent);
            this.pnlMain.Controls.Add(this.cmbAgent);
            this.pnlMain.Controls.Add(this.lblHandledBy);
            this.pnlMain.Controls.Add(this.cmbHandledBy);
            this.pnlMain.Controls.Add(this.lblRegisteredBy);
            this.pnlMain.Controls.Add(this.cmbRegisteredBy);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.lblPurposeOfDeal);
            this.pnlMain.Controls.Add(this.cmbPurposeOfLead);
            this.pnlMain.Controls.Add(this.lblIndustryType);
            this.pnlMain.Controls.Add(this.cmbIndustryType);
            this.pnlMain.Controls.Add(this.lblDealMode);
            this.pnlMain.Controls.Add(this.cmbDealMode);
            this.pnlMain.Controls.Add(this.lblDealSource);
            this.pnlMain.Controls.Add(this.cmbDealSource);
            this.pnlMain.Controls.Add(this.lblBranch);
            this.pnlMain.Controls.Add(this.cmbBranch);
            this.pnlMain.Controls.Add(this.lblDealVoucher);
            this.pnlMain.Controls.Add(this.txtDealVoucher);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Name = "pnlMain";
            // 
            // lblReferenceParty
            // 
            resources.ApplyResources(this.lblReferenceParty, "lblReferenceParty");
            this.lblReferenceParty.Name = "lblReferenceParty";
            this.lblReferenceParty.RequiredField = false;
            // 
            // txtReferenceParty
            // 
            this.txtReferenceParty.BackColor = System.Drawing.SystemColors.Window;
            this.txtReferenceParty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReferenceParty.Format = null;
            this.txtReferenceParty.isAllowNegative = false;
            this.txtReferenceParty.isAllowSpecialChar = false;
            this.txtReferenceParty.isNumbersOnly = false;
            this.txtReferenceParty.isNumeric = false;
            this.txtReferenceParty.isTouchable = false;
            resources.ApplyResources(this.txtReferenceParty, "txtReferenceParty");
            this.txtReferenceParty.Name = "txtReferenceParty";
            this.txtReferenceParty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtReferenceParty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtReferenceParty_KeyPress);
            // 
            // lblAgent
            // 
            resources.ApplyResources(this.lblAgent, "lblAgent");
            this.lblAgent.Name = "lblAgent";
            this.lblAgent.RequiredField = false;
            // 
            // cmbAgent
            // 
            this.cmbAgent.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAgent.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAgent.DropDownHeight = 300;
            this.cmbAgent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbAgent, "cmbAgent");
            this.cmbAgent.FormattingEnabled = true;
            this.cmbAgent.Name = "cmbAgent";
            // 
            // lblHandledBy
            // 
            resources.ApplyResources(this.lblHandledBy, "lblHandledBy");
            this.lblHandledBy.Name = "lblHandledBy";
            this.lblHandledBy.RequiredField = false;
            // 
            // cmbHandledBy
            // 
            this.cmbHandledBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbHandledBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbHandledBy.DropDownHeight = 300;
            this.cmbHandledBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbHandledBy, "cmbHandledBy");
            this.cmbHandledBy.FormattingEnabled = true;
            this.cmbHandledBy.Name = "cmbHandledBy";
            // 
            // lblRegisteredBy
            // 
            resources.ApplyResources(this.lblRegisteredBy, "lblRegisteredBy");
            this.lblRegisteredBy.Name = "lblRegisteredBy";
            this.lblRegisteredBy.RequiredField = false;
            // 
            // cmbRegisteredBy
            // 
            this.cmbRegisteredBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRegisteredBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRegisteredBy.DropDownHeight = 300;
            this.cmbRegisteredBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbRegisteredBy, "cmbRegisteredBy");
            this.cmbRegisteredBy.FormattingEnabled = true;
            this.cmbRegisteredBy.Name = "cmbRegisteredBy";
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // cmbStatus
            // 
            this.cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbStatus.DropDownHeight = 300;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbStatus, "cmbStatus");
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Name = "cmbStatus";
            // 
            // lblPurposeOfDeal
            // 
            resources.ApplyResources(this.lblPurposeOfDeal, "lblPurposeOfDeal");
            this.lblPurposeOfDeal.Name = "lblPurposeOfDeal";
            this.lblPurposeOfDeal.RequiredField = false;
            // 
            // cmbPurposeOfLead
            // 
            this.cmbPurposeOfLead.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPurposeOfLead.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPurposeOfLead.DropDownHeight = 300;
            this.cmbPurposeOfLead.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbPurposeOfLead, "cmbPurposeOfLead");
            this.cmbPurposeOfLead.FormattingEnabled = true;
            this.cmbPurposeOfLead.Name = "cmbPurposeOfLead";
            // 
            // lblIndustryType
            // 
            resources.ApplyResources(this.lblIndustryType, "lblIndustryType");
            this.lblIndustryType.Name = "lblIndustryType";
            this.lblIndustryType.RequiredField = false;
            // 
            // cmbIndustryType
            // 
            this.cmbIndustryType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbIndustryType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbIndustryType.DropDownHeight = 300;
            this.cmbIndustryType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbIndustryType, "cmbIndustryType");
            this.cmbIndustryType.FormattingEnabled = true;
            this.cmbIndustryType.Name = "cmbIndustryType";
            // 
            // lblDealMode
            // 
            resources.ApplyResources(this.lblDealMode, "lblDealMode");
            this.lblDealMode.Name = "lblDealMode";
            this.lblDealMode.RequiredField = false;
            // 
            // cmbDealMode
            // 
            this.cmbDealMode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDealMode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDealMode.DropDownHeight = 300;
            this.cmbDealMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbDealMode, "cmbDealMode");
            this.cmbDealMode.FormattingEnabled = true;
            this.cmbDealMode.Name = "cmbDealMode";
            // 
            // lblDealSource
            // 
            resources.ApplyResources(this.lblDealSource, "lblDealSource");
            this.lblDealSource.Name = "lblDealSource";
            this.lblDealSource.RequiredField = false;
            // 
            // cmbDealSource
            // 
            this.cmbDealSource.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDealSource.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDealSource.DropDownHeight = 300;
            this.cmbDealSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbDealSource, "cmbDealSource");
            this.cmbDealSource.FormattingEnabled = true;
            this.cmbDealSource.Name = "cmbDealSource";
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
            // 
            // cmbBranch
            // 
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Name = "cmbBranch";
            // 
            // lblDealVoucher
            // 
            resources.ApplyResources(this.lblDealVoucher, "lblDealVoucher");
            this.lblDealVoucher.Name = "lblDealVoucher";
            this.lblDealVoucher.RequiredField = false;
            // 
            // txtDealVoucher
            // 
            this.txtDealVoucher.BackColor = System.Drawing.SystemColors.Window;
            this.txtDealVoucher.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDealVoucher.Format = null;
            this.txtDealVoucher.isAllowNegative = false;
            this.txtDealVoucher.isAllowSpecialChar = false;
            this.txtDealVoucher.isNumbersOnly = false;
            this.txtDealVoucher.isNumeric = false;
            this.txtDealVoucher.isTouchable = false;
            resources.ApplyResources(this.txtDealVoucher, "txtDealVoucher");
            this.txtDealVoucher.Name = "txtDealVoucher";
            this.txtDealVoucher.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDealVoucher.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDealVoucher_KeyPress);
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 428);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 430);
            // 
            // frmDealHistory
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmDealHistory";
            this.atPreviewClick += new atACC.CRM.UI.PreviewClickEventHandler(this.frmDealHistory_atPreviewClick);
            this.atDesignClick += new atACC.CRM.UI.DesignClickEventHandler(this.frmDealHistory_atDesignClick);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmDealHistory_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmDealHistory_Load);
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
        private atACCFramework.UserControls.atLabel lblReferenceParty;
        private atACCFramework.UserControls.TextBoxExt txtReferenceParty;
        private atACCFramework.UserControls.atLabel lblAgent;
        private atACCFramework.UserControls.ComboBoxExt cmbAgent;
        private atACCFramework.UserControls.atLabel lblHandledBy;
        private atACCFramework.UserControls.ComboBoxExt cmbHandledBy;
        private atACCFramework.UserControls.atLabel lblRegisteredBy;
        private atACCFramework.UserControls.ComboBoxExt cmbRegisteredBy;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblPurposeOfDeal;
        private atACCFramework.UserControls.ComboBoxExt cmbPurposeOfLead;
        private atACCFramework.UserControls.atLabel lblIndustryType;
        private atACCFramework.UserControls.ComboBoxExt cmbIndustryType;
        private atACCFramework.UserControls.atLabel lblDealMode;
        private atACCFramework.UserControls.ComboBoxExt cmbDealMode;
        private atACCFramework.UserControls.atLabel lblDealSource;
        private atACCFramework.UserControls.ComboBoxExt cmbDealSource;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atLabel lblDealVoucher;
        private atACCFramework.UserControls.TextBoxExt txtDealVoucher;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
    }
}