namespace atACC.CRM.Reports
{
    partial class frmLeadHistory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLeadHistory));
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
            this.lblPurposeOfLead = new atACCFramework.UserControls.atLabel();
            this.cmbPurposeOfLead = new atACCFramework.UserControls.ComboBoxExt();
            this.lblIndustryType = new atACCFramework.UserControls.atLabel();
            this.cmbIndustryType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblLeadMode = new atACCFramework.UserControls.atLabel();
            this.cmbLeadMode = new atACCFramework.UserControls.ComboBoxExt();
            this.lblLeadSource = new atACCFramework.UserControls.atLabel();
            this.cmbLeadSource = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.lblLeadVoucher = new atACCFramework.UserControls.atLabel();
            this.txtLeadVoucher = new atACCFramework.UserControls.TextBoxExt();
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
            this.pnlMain.Controls.Add(this.lblPurposeOfLead);
            this.pnlMain.Controls.Add(this.cmbPurposeOfLead);
            this.pnlMain.Controls.Add(this.lblIndustryType);
            this.pnlMain.Controls.Add(this.cmbIndustryType);
            this.pnlMain.Controls.Add(this.lblLeadMode);
            this.pnlMain.Controls.Add(this.cmbLeadMode);
            this.pnlMain.Controls.Add(this.lblLeadSource);
            this.pnlMain.Controls.Add(this.cmbLeadSource);
            this.pnlMain.Controls.Add(this.lblBranch);
            this.pnlMain.Controls.Add(this.cmbBranch);
            this.pnlMain.Controls.Add(this.lblLeadVoucher);
            this.pnlMain.Controls.Add(this.txtLeadVoucher);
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
            // lblPurposeOfLead
            // 
            resources.ApplyResources(this.lblPurposeOfLead, "lblPurposeOfLead");
            this.lblPurposeOfLead.Name = "lblPurposeOfLead";
            this.lblPurposeOfLead.RequiredField = false;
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
            // lblLeadMode
            // 
            resources.ApplyResources(this.lblLeadMode, "lblLeadMode");
            this.lblLeadMode.Name = "lblLeadMode";
            this.lblLeadMode.RequiredField = false;
            // 
            // cmbLeadMode
            // 
            this.cmbLeadMode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLeadMode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLeadMode.DropDownHeight = 300;
            this.cmbLeadMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbLeadMode, "cmbLeadMode");
            this.cmbLeadMode.FormattingEnabled = true;
            this.cmbLeadMode.Name = "cmbLeadMode";
            // 
            // lblLeadSource
            // 
            resources.ApplyResources(this.lblLeadSource, "lblLeadSource");
            this.lblLeadSource.Name = "lblLeadSource";
            this.lblLeadSource.RequiredField = false;
            // 
            // cmbLeadSource
            // 
            this.cmbLeadSource.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLeadSource.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLeadSource.DropDownHeight = 300;
            this.cmbLeadSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbLeadSource, "cmbLeadSource");
            this.cmbLeadSource.FormattingEnabled = true;
            this.cmbLeadSource.Name = "cmbLeadSource";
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
            // lblLeadVoucher
            // 
            resources.ApplyResources(this.lblLeadVoucher, "lblLeadVoucher");
            this.lblLeadVoucher.Name = "lblLeadVoucher";
            this.lblLeadVoucher.RequiredField = false;
            // 
            // txtLeadVoucher
            // 
            this.txtLeadVoucher.BackColor = System.Drawing.SystemColors.Window;
            this.txtLeadVoucher.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLeadVoucher.Format = null;
            this.txtLeadVoucher.isAllowNegative = false;
            this.txtLeadVoucher.isAllowSpecialChar = false;
            this.txtLeadVoucher.isNumbersOnly = false;
            this.txtLeadVoucher.isNumeric = false;
            this.txtLeadVoucher.isTouchable = false;
            resources.ApplyResources(this.txtLeadVoucher, "txtLeadVoucher");
            this.txtLeadVoucher.Name = "txtLeadVoucher";
            this.txtLeadVoucher.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtLeadVoucher.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLeadVoucher_KeyPress);
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 428);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 430);
            // 
            // frmLeadHistory
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmLeadHistory";
            this.atPreviewClick += new atACC.CRM.UI.PreviewClickEventHandler(this.frmLeadHistory_atPreviewClick);
            this.atDesignClick += new atACC.CRM.UI.DesignClickEventHandler(this.frmLeadHistory_atDesignClick);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmLeadHistory_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmLeadHistory_Load);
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
        private atACCFramework.UserControls.atLabel lblLeadVoucher;
        private atACCFramework.UserControls.TextBoxExt txtLeadVoucher;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblPurposeOfLead;
        private atACCFramework.UserControls.ComboBoxExt cmbPurposeOfLead;
        private atACCFramework.UserControls.atLabel lblIndustryType;
        private atACCFramework.UserControls.ComboBoxExt cmbIndustryType;
        private atACCFramework.UserControls.atLabel lblLeadMode;
        private atACCFramework.UserControls.ComboBoxExt cmbLeadMode;
        private atACCFramework.UserControls.atLabel lblLeadSource;
        private atACCFramework.UserControls.ComboBoxExt cmbLeadSource;
        private atACCFramework.UserControls.atLabel lblHandledBy;
        private atACCFramework.UserControls.ComboBoxExt cmbHandledBy;
        private atACCFramework.UserControls.atLabel lblRegisteredBy;
        private atACCFramework.UserControls.ComboBoxExt cmbRegisteredBy;
        private atACCFramework.UserControls.atLabel lblReferenceParty;
        private atACCFramework.UserControls.TextBoxExt txtReferenceParty;
        private atACCFramework.UserControls.atLabel lblAgent;
        private atACCFramework.UserControls.ComboBoxExt cmbAgent;
    }
}