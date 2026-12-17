namespace atACC.ANI.Reports
{
    partial class frmPostDatedCheques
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPostDatedCheques));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpBankandBranch = new atACCFramework.UserControls.atGroupBox();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBankName = new atACCFramework.UserControls.atLabel();
            this.cmbBankName = new atACCFramework.UserControls.ComboBoxExt();
            this.grpPartyandSupplier = new atACCFramework.UserControls.atGroupBox();
            this.chkAll = new atACCFramework.UserControls.atCheckBox();
            this.cmbPartySupplierGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.chkGroup = new atACCFramework.UserControls.atCheckBox();
            this.txtPartyandSupplier = new atACCFramework.UserControls.TextBoxExt();
            this.lblPartySupplier = new atACCFramework.UserControls.atLabel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.radBounced = new atACCFramework.UserControls.atRadioButton();
            this.radAllStatus = new atACCFramework.UserControls.atRadioButton();
            this.radCleared = new atACCFramework.UserControls.atRadioButton();
            this.radChequeDate = new atACCFramework.UserControls.atRadioButton();
            this.radTransactionDate = new atACCFramework.UserControls.atRadioButton();
            this.lblStatusBy = new atACCFramework.UserControls.atLabel();
            this.pnlSearchCriteria = new atACCFramework.UserControls.atPanel();
            this.radReceivedCheques = new atACCFramework.UserControls.atRadioButton();
            this.radAll = new atACCFramework.UserControls.atRadioButton();
            this.radPaidCheques = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlTranOrCheqDate = new atACCFramework.UserControls.atPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.pnlStatusCriteria = new atACCFramework.UserControls.atPanel();
            this.radSubmitted = new atACCFramework.UserControls.atRadioButton();
            this.radNone = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpBankandBranch.SuspendLayout();
            this.grpPartyandSupplier.SuspendLayout();
            this.pnlSearchCriteria.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlTranOrCheqDate.SuspendLayout();
            this.pnlStatusCriteria.SuspendLayout();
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpBankandBranch);
            this.pnlMain.Controls.Add(this.grpPartyandSupplier);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Name = "pnlMain";
            // 
            // grpBankandBranch
            // 
            resources.ApplyResources(this.grpBankandBranch, "grpBankandBranch");
            this.grpBankandBranch.BackColor = System.Drawing.Color.Transparent;
            this.grpBankandBranch.Controls.Add(this.atLabel1);
            this.grpBankandBranch.Controls.Add(this.cmbBranchName);
            this.grpBankandBranch.Controls.Add(this.lblBankName);
            this.grpBankandBranch.Controls.Add(this.cmbBankName);
            this.grpBankandBranch.Name = "grpBankandBranch";
            this.grpBankandBranch.TabStop = false;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // cmbBranchName
            // 
            resources.ApplyResources(this.cmbBranchName, "cmbBranchName");
            this.cmbBranchName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranchName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranchName.DropDownHeight = 300;
            this.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranchName.FormattingEnabled = true;
            this.cmbBranchName.Name = "cmbBranchName";
            // 
            // lblBankName
            // 
            resources.ApplyResources(this.lblBankName, "lblBankName");
            this.lblBankName.Name = "lblBankName";
            this.lblBankName.RequiredField = false;
            // 
            // cmbBankName
            // 
            resources.ApplyResources(this.cmbBankName, "cmbBankName");
            this.cmbBankName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBankName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBankName.DropDownHeight = 300;
            this.cmbBankName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBankName.FormattingEnabled = true;
            this.cmbBankName.Name = "cmbBankName";
            // 
            // grpPartyandSupplier
            // 
            resources.ApplyResources(this.grpPartyandSupplier, "grpPartyandSupplier");
            this.grpPartyandSupplier.BackColor = System.Drawing.Color.Transparent;
            this.grpPartyandSupplier.Controls.Add(this.chkAll);
            this.grpPartyandSupplier.Controls.Add(this.cmbPartySupplierGroup);
            this.grpPartyandSupplier.Controls.Add(this.chkGroup);
            this.grpPartyandSupplier.Controls.Add(this.txtPartyandSupplier);
            this.grpPartyandSupplier.Controls.Add(this.lblPartySupplier);
            this.grpPartyandSupplier.Name = "grpPartyandSupplier";
            this.grpPartyandSupplier.TabStop = false;
            // 
            // chkAll
            // 
            resources.ApplyResources(this.chkAll, "chkAll");
            this.chkAll.Name = "chkAll";
            this.chkAll.UseVisualStyleBackColor = true;
            this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
            // 
            // cmbPartySupplierGroup
            // 
            resources.ApplyResources(this.cmbPartySupplierGroup, "cmbPartySupplierGroup");
            this.cmbPartySupplierGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPartySupplierGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPartySupplierGroup.DropDownHeight = 300;
            this.cmbPartySupplierGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPartySupplierGroup.FormattingEnabled = true;
            this.cmbPartySupplierGroup.Name = "cmbPartySupplierGroup";
            // 
            // chkGroup
            // 
            resources.ApplyResources(this.chkGroup, "chkGroup");
            this.chkGroup.Name = "chkGroup";
            this.chkGroup.UseVisualStyleBackColor = true;
            this.chkGroup.CheckedChanged += new System.EventHandler(this.chkGroup_CheckedChanged);
            // 
            // txtPartyandSupplier
            // 
            resources.ApplyResources(this.txtPartyandSupplier, "txtPartyandSupplier");
            this.txtPartyandSupplier.BackColor = System.Drawing.SystemColors.Window;
            this.txtPartyandSupplier.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPartyandSupplier.Format = null;
            this.txtPartyandSupplier.isAllowNegative = false;
            this.txtPartyandSupplier.isAllowSpecialChar = false;
            this.txtPartyandSupplier.isNumbersOnly = false;
            this.txtPartyandSupplier.isNumeric = false;
            this.txtPartyandSupplier.isTouchable = false;
            this.txtPartyandSupplier.Name = "txtPartyandSupplier";
            this.txtPartyandSupplier.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPartyandSupplier.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPartyandSupplier_KeyPress);
            // 
            // lblPartySupplier
            // 
            resources.ApplyResources(this.lblPartySupplier, "lblPartySupplier");
            this.lblPartySupplier.Name = "lblPartySupplier";
            this.lblPartySupplier.RequiredField = false;
            // 
            // ucrDatePicker
            // 
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 2, 27, 16, 33, 29, 124);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 2, 27, 16, 33, 29, 124);
            // 
            // radBounced
            // 
            resources.ApplyResources(this.radBounced, "radBounced");
            this.radBounced.Name = "radBounced";
            this.radBounced.UseVisualStyleBackColor = true;
            // 
            // radAllStatus
            // 
            resources.ApplyResources(this.radAllStatus, "radAllStatus");
            this.radAllStatus.Checked = true;
            this.radAllStatus.Name = "radAllStatus";
            this.radAllStatus.TabStop = true;
            this.radAllStatus.UseVisualStyleBackColor = true;
            // 
            // radCleared
            // 
            resources.ApplyResources(this.radCleared, "radCleared");
            this.radCleared.Name = "radCleared";
            this.radCleared.UseVisualStyleBackColor = true;
            // 
            // radChequeDate
            // 
            resources.ApplyResources(this.radChequeDate, "radChequeDate");
            this.radChequeDate.Name = "radChequeDate";
            this.radChequeDate.UseVisualStyleBackColor = true;
            // 
            // radTransactionDate
            // 
            resources.ApplyResources(this.radTransactionDate, "radTransactionDate");
            this.radTransactionDate.Checked = true;
            this.radTransactionDate.Name = "radTransactionDate";
            this.radTransactionDate.TabStop = true;
            this.radTransactionDate.UseVisualStyleBackColor = true;
            // 
            // lblStatusBy
            // 
            resources.ApplyResources(this.lblStatusBy, "lblStatusBy");
            this.lblStatusBy.Name = "lblStatusBy";
            this.lblStatusBy.RequiredField = false;
            // 
            // pnlSearchCriteria
            // 
            this.pnlSearchCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchCriteria.Controls.Add(this.radReceivedCheques);
            this.pnlSearchCriteria.Controls.Add(this.radAll);
            this.pnlSearchCriteria.Controls.Add(this.radPaidCheques);
            this.pnlSearchCriteria.Controls.Add(this.btnSeperator2);
            resources.ApplyResources(this.pnlSearchCriteria, "pnlSearchCriteria");
            this.pnlSearchCriteria.Name = "pnlSearchCriteria";
            // 
            // radReceivedCheques
            // 
            resources.ApplyResources(this.radReceivedCheques, "radReceivedCheques");
            this.radReceivedCheques.Name = "radReceivedCheques";
            this.radReceivedCheques.UseVisualStyleBackColor = true;
            // 
            // radAll
            // 
            resources.ApplyResources(this.radAll, "radAll");
            this.radAll.Checked = true;
            this.radAll.Name = "radAll";
            this.radAll.TabStop = true;
            this.radAll.UseVisualStyleBackColor = true;
            // 
            // radPaidCheques
            // 
            resources.ApplyResources(this.radPaidCheques, "radPaidCheques");
            this.radPaidCheques.Name = "radPaidCheques";
            this.radPaidCheques.UseVisualStyleBackColor = true;
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.lblSearchBy);
            this.pnlOptionalBar.Controls.Add(this.pnlTranOrCheqDate);
            this.pnlOptionalBar.Controls.Add(this.pnlStatusCriteria);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchCriteria);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlTranOrCheqDate
            // 
            this.pnlTranOrCheqDate.BackColor = System.Drawing.SystemColors.Window;
            this.pnlTranOrCheqDate.Controls.Add(this.radChequeDate);
            this.pnlTranOrCheqDate.Controls.Add(this.button1);
            this.pnlTranOrCheqDate.Controls.Add(this.radTransactionDate);
            this.pnlTranOrCheqDate.Controls.Add(this.btnSeperator1);
            resources.ApplyResources(this.pnlTranOrCheqDate, "pnlTranOrCheqDate");
            this.pnlTranOrCheqDate.Name = "pnlTranOrCheqDate";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnSeperator1
            // 
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // pnlStatusCriteria
            // 
            this.pnlStatusCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlStatusCriteria.Controls.Add(this.radSubmitted);
            this.pnlStatusCriteria.Controls.Add(this.radNone);
            this.pnlStatusCriteria.Controls.Add(this.radBounced);
            this.pnlStatusCriteria.Controls.Add(this.lblStatusBy);
            this.pnlStatusCriteria.Controls.Add(this.radCleared);
            this.pnlStatusCriteria.Controls.Add(this.radAllStatus);
            this.pnlStatusCriteria.Controls.Add(this.btnSeperator4);
            resources.ApplyResources(this.pnlStatusCriteria, "pnlStatusCriteria");
            this.pnlStatusCriteria.Name = "pnlStatusCriteria";
            // 
            // radSubmitted
            // 
            resources.ApplyResources(this.radSubmitted, "radSubmitted");
            this.radSubmitted.Name = "radSubmitted";
            this.radSubmitted.UseVisualStyleBackColor = true;
            // 
            // radNone
            // 
            resources.ApplyResources(this.radNone, "radNone");
            this.radNone.Name = "radNone";
            this.radNone.UseVisualStyleBackColor = true;
            // 
            // btnSeperator4
            // 
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // frmPostDatedCheques
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmPostDatedCheques";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmPostDatedCheques_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmPostDatedCheques_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmPostDatedCheques_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmPostDatedCheques_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmPostDatedCheques_Load);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpBankandBranch.ResumeLayout(false);
            this.grpPartyandSupplier.ResumeLayout(false);
            this.grpPartyandSupplier.PerformLayout();
            this.pnlSearchCriteria.ResumeLayout(false);
            this.pnlSearchCriteria.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlTranOrCheqDate.ResumeLayout(false);
            this.pnlTranOrCheqDate.PerformLayout();
            this.pnlStatusCriteria.ResumeLayout(false);
            this.pnlStatusCriteria.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpBankandBranch;
        private atACCFramework.UserControls.atLabel lblBankName;
        private atACCFramework.UserControls.ComboBoxExt cmbBankName;
        private atACCFramework.UserControls.atGroupBox grpPartyandSupplier;
        private atACCFramework.UserControls.atCheckBox chkAll;
        private atACCFramework.UserControls.ComboBoxExt cmbPartySupplierGroup;
        private atACCFramework.UserControls.atCheckBox chkGroup;
        private atACCFramework.UserControls.TextBoxExt txtPartyandSupplier;
        private atACCFramework.UserControls.atLabel lblPartySupplier;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atPanel pnlSearchCriteria;
        private atACCFramework.UserControls.atRadioButton radReceivedCheques;
        private atACCFramework.UserControls.atRadioButton radAll;
        private atACCFramework.UserControls.atRadioButton radPaidCheques;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atRadioButton radBounced;
        private atACCFramework.UserControls.atRadioButton radAllStatus;
        private atACCFramework.UserControls.atRadioButton radCleared;
        private atACCFramework.UserControls.atRadioButton radChequeDate;
        private atACCFramework.UserControls.atRadioButton radTransactionDate;
        private atACCFramework.UserControls.atLabel lblStatusBy;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlTranOrCheqDate;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atPanel pnlStatusCriteria;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atRadioButton radSubmitted;
        private atACCFramework.UserControls.atRadioButton radNone;
    }
}