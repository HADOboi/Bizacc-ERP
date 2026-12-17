namespace atACC.ANI.Reports
{ 
    partial class frmAgentCommission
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAgentCommission));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.pnlCommon = new atACCFramework.UserControls.atPanel();
            this.grpCommon = new atACCFramework.UserControls.atGroupBox();
            this.cmbAgent = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.lblAgentName = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.chkZeroCommission = new atACCFramework.UserControls.atCheckBox();
            this.atPanel6 = new atACCFramework.UserControls.atPanel();
            this.rbtPurchaseReturn = new atACCFramework.UserControls.atRadioButton();
            this.rbtSalesReturn = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtPurchase = new atACCFramework.UserControls.atRadioButton();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.rbtSales = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlCommon.SuspendLayout();
            this.grpCommon.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.atPanel6.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHeading);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            // 
            // pnlCommon
            // 
            resources.ApplyResources(this.pnlCommon, "pnlCommon");
            this.pnlCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCommon.Controls.Add(this.grpCommon);
            this.pnlCommon.Controls.Add(this.ucrDatePicker);
            this.pnlCommon.Name = "pnlCommon";
            // 
            // grpCommon
            // 
            this.grpCommon.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon.Controls.Add(this.cmbAgent);
            this.grpCommon.Controls.Add(this.cmbBranch);
            this.grpCommon.Controls.Add(this.lblBranch);
            this.grpCommon.Controls.Add(this.lblAgentName);
            resources.ApplyResources(this.grpCommon, "grpCommon");
            this.grpCommon.Name = "grpCommon";
            this.grpCommon.TabStop = false;
            // 
            // cmbAgent
            // 
            this.cmbAgent.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAgent.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAgent.DropDownHeight = 300;
            resources.ApplyResources(this.cmbAgent, "cmbAgent");
            this.cmbAgent.FormattingEnabled = true;
            this.cmbAgent.Name = "cmbAgent";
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
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
            // 
            // lblAgentName
            // 
            resources.ApplyResources(this.lblAgentName, "lblAgentName");
            this.lblAgentName.Name = "lblAgentName";
            this.lblAgentName.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.chkZeroCommission);
            this.pnlOptionalBar.Controls.Add(this.atPanel6);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // chkZeroCommission
            // 
            resources.ApplyResources(this.chkZeroCommission, "chkZeroCommission");
            this.chkZeroCommission.Name = "chkZeroCommission";
            this.chkZeroCommission.UseVisualStyleBackColor = true;
            // 
            // atPanel6
            // 
            this.atPanel6.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel6.Controls.Add(this.rbtPurchaseReturn);
            this.atPanel6.Controls.Add(this.rbtSalesReturn);
            this.atPanel6.Controls.Add(this.btnSeperator2);
            this.atPanel6.Controls.Add(this.rbtAll);
            this.atPanel6.Controls.Add(this.rbtPurchase);
            this.atPanel6.Controls.Add(this.atLabel1);
            this.atPanel6.Controls.Add(this.rbtSales);
            this.atPanel6.Controls.Add(this.btnSeperator1);
            resources.ApplyResources(this.atPanel6, "atPanel6");
            this.atPanel6.Name = "atPanel6";
            // 
            // rbtPurchaseReturn
            // 
            resources.ApplyResources(this.rbtPurchaseReturn, "rbtPurchaseReturn");
            this.rbtPurchaseReturn.Name = "rbtPurchaseReturn";
            this.rbtPurchaseReturn.TabStop = true;
            this.rbtPurchaseReturn.UseVisualStyleBackColor = true;
            // 
            // rbtSalesReturn
            // 
            resources.ApplyResources(this.rbtSalesReturn, "rbtSalesReturn");
            this.rbtSalesReturn.Name = "rbtSalesReturn";
            this.rbtSalesReturn.TabStop = true;
            this.rbtSalesReturn.UseVisualStyleBackColor = true;
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            // 
            // rbtPurchase
            // 
            resources.ApplyResources(this.rbtPurchase, "rbtPurchase");
            this.rbtPurchase.Name = "rbtPurchase";
            this.rbtPurchase.UseVisualStyleBackColor = true;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // rbtSales
            // 
            resources.ApplyResources(this.rbtSales, "rbtSales");
            this.rbtSales.Name = "rbtSales";
            this.rbtSales.UseVisualStyleBackColor = true;
            // 
            // btnSeperator1
            // 
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // frmAgentCommission
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCommon);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmAgentCommission";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmAgentCommission_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmAgentCommission_atDesignClick);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmAgentCommission_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmAgentCommission_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlCommon, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlCommon.ResumeLayout(false);
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.atPanel6.ResumeLayout(false);
            this.atPanel6.PerformLayout();
            this.ResumeLayout(false);

        }

    #endregion

    private atACCFramework.UserControls.atLabel lblHeading;
    private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
    private atACCFramework.UserControls.atPanel pnlCommon;
    private atACCFramework.UserControls.ComboBoxExt cmbBranch;
    private atACCFramework.UserControls.ComboBoxExt cmbAgent;
    private atACCFramework.UserControls.atLabel lblAgentName;
    private atACCFramework.UserControls.atLabel lblBranch;
    private atACCFramework.UserControls.atPanel pnlOptionalBar;
    private atACCFramework.UserControls.atPanel atPanel6;
    private atACCFramework.UserControls.atRadioButton rbtAll;
    private atACCFramework.UserControls.atLabel atLabel1;
    private System.Windows.Forms.Button btnSeperator1;
    private System.Windows.Forms.Button btnSeperator0;
    private atACCFramework.UserControls.atGroupBox grpCommon;
    private atACCFramework.UserControls.atRadioButton rbtPurchase;
    private atACCFramework.UserControls.atRadioButton rbtSales;
        private atACCFramework.UserControls.atCheckBox chkZeroCommission;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atRadioButton rbtPurchaseReturn;
        private atACCFramework.UserControls.atRadioButton rbtSalesReturn;
    }
}