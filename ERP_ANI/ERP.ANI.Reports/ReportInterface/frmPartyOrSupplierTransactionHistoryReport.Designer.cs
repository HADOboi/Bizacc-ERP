namespace atACC.ANI.Reports
{
    partial class frmPartyOrSupplierTransactionHistoryReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPartyOrSupplierTransactionHistoryReport));
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchCriteria = new atACCFramework.UserControls.atPanel();
            this.radAll = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.radGroupUnder = new atACCFramework.UserControls.atRadioButton();
            this.radPartyOrSupplier = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.lblReportFormatof = new atACCFramework.UserControls.atLabel();
            this.txtPeriod = new atACCFramework.UserControls.TextBoxExt();
            this.lblPeriod = new atACCFramework.UserControls.atLabel();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.rbtPurchase = new atACCFramework.UserControls.atRadioButton();
            this.rbtSales = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpAccGrp = new atACCFramework.UserControls.atGroupBox();
            this.cmbAccGrp = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.grpBranch = new atACCFramework.UserControls.atGroupBox();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.chkBranchUnder = new atACCFramework.UserControls.atCheckBox();
            this.GrpPartyandSupplierwise = new atACCFramework.UserControls.atGroupBox();
            this.chkPartySupplierGroupwise = new atACCFramework.UserControls.atCheckBox();
            this.CmbPartySupplierGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.txtPartySupplierName = new atACCFramework.UserControls.TextBoxExt();
            this.lblPartyandSupplier = new atACCFramework.UserControls.atLabel();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchCriteria.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpAccGrp.SuspendLayout();
            this.grpBranch.SuspendLayout();
            this.GrpPartyandSupplierwise.SuspendLayout();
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
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchCriteria);
            this.pnlOptionalBar.Controls.Add(this.lblReportFormatof);
            this.pnlOptionalBar.Controls.Add(this.txtPeriod);
            this.pnlOptionalBar.Controls.Add(this.lblPeriod);
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchCriteria
            // 
            this.pnlSearchCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchCriteria.Controls.Add(this.radAll);
            this.pnlSearchCriteria.Controls.Add(this.btnSeperator4);
            this.pnlSearchCriteria.Controls.Add(this.lblSearchBy);
            this.pnlSearchCriteria.Controls.Add(this.radGroupUnder);
            this.pnlSearchCriteria.Controls.Add(this.radPartyOrSupplier);
            this.pnlSearchCriteria.Controls.Add(this.btnSeperator3);
            resources.ApplyResources(this.pnlSearchCriteria, "pnlSearchCriteria");
            this.pnlSearchCriteria.Name = "pnlSearchCriteria";
            // 
            // radAll
            // 
            resources.ApplyResources(this.radAll, "radAll");
            this.radAll.Checked = true;
            this.radAll.Name = "radAll";
            this.radAll.TabStop = true;
            this.radAll.UseVisualStyleBackColor = true;
            this.radAll.CheckedChanged += new System.EventHandler(this.radAll_CheckedChanged);
            // 
            // btnSeperator4
            // 
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // radGroupUnder
            // 
            resources.ApplyResources(this.radGroupUnder, "radGroupUnder");
            this.radGroupUnder.Name = "radGroupUnder";
            this.radGroupUnder.UseVisualStyleBackColor = true;
            this.radGroupUnder.CheckedChanged += new System.EventHandler(this.radGroupUnder_CheckedChanged);
            // 
            // radPartyOrSupplier
            // 
            resources.ApplyResources(this.radPartyOrSupplier, "radPartyOrSupplier");
            this.radPartyOrSupplier.Name = "radPartyOrSupplier";
            this.radPartyOrSupplier.UseVisualStyleBackColor = true;
            this.radPartyOrSupplier.CheckedChanged += new System.EventHandler(this.radPartyOrSupplier_CheckedChanged);
            // 
            // btnSeperator3
            // 
            this.btnSeperator3.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator3.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator3, "btnSeperator3");
            this.btnSeperator3.Name = "btnSeperator3";
            this.btnSeperator3.UseVisualStyleBackColor = false;
            // 
            // lblReportFormatof
            // 
            resources.ApplyResources(this.lblReportFormatof, "lblReportFormatof");
            this.lblReportFormatof.Name = "lblReportFormatof";
            this.lblReportFormatof.RequiredField = false;
            // 
            // txtPeriod
            // 
            resources.ApplyResources(this.txtPeriod, "txtPeriod");
            this.txtPeriod.BackColor = System.Drawing.SystemColors.Window;
            this.txtPeriod.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPeriod.Format = null;
            this.txtPeriod.isAllowNegative = false;
            this.txtPeriod.isAllowSpecialChar = false;
            this.txtPeriod.isNumbersOnly = true;
            this.txtPeriod.isNumeric = true;
            this.txtPeriod.isTouchable = false;
            this.txtPeriod.Name = "txtPeriod";
            this.txtPeriod.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblPeriod
            // 
            resources.ApplyResources(this.lblPeriod, "lblPeriod");
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.RequiredField = false;
            // 
            // pnlFormatslist
            // 
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.rbtPurchase);
            this.pnlFormatslist.Controls.Add(this.rbtSales);
            this.pnlFormatslist.Controls.Add(this.btnSeperator2);
            this.pnlFormatslist.Controls.Add(this.btnSeperator1);
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // rbtPurchase
            // 
            resources.ApplyResources(this.rbtPurchase, "rbtPurchase");
            this.rbtPurchase.Checked = true;
            this.rbtPurchase.Name = "rbtPurchase";
            this.rbtPurchase.TabStop = true;
            this.rbtPurchase.UseVisualStyleBackColor = true;
            this.rbtPurchase.CheckedChanged += new System.EventHandler(this.rbtPurchase_CheckedChanged);
            // 
            // rbtSales
            // 
            resources.ApplyResources(this.rbtSales, "rbtSales");
            this.rbtSales.Name = "rbtSales";
            this.rbtSales.UseVisualStyleBackColor = true;
            this.rbtSales.CheckedChanged += new System.EventHandler(this.rbtSales_CheckedChanged);
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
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
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpAccGrp);
            this.pnlMain.Controls.Add(this.grpBranch);
            this.pnlMain.Controls.Add(this.GrpPartyandSupplierwise);
            this.pnlMain.Name = "pnlMain";
            // 
            // grpAccGrp
            // 
            this.grpAccGrp.BackColor = System.Drawing.Color.Transparent;
            this.grpAccGrp.Controls.Add(this.cmbAccGrp);
            this.grpAccGrp.Controls.Add(this.atLabel3);
            resources.ApplyResources(this.grpAccGrp, "grpAccGrp");
            this.grpAccGrp.Name = "grpAccGrp";
            this.grpAccGrp.TabStop = false;
            // 
            // cmbAccGrp
            // 
            resources.ApplyResources(this.cmbAccGrp, "cmbAccGrp");
            this.cmbAccGrp.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAccGrp.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAccGrp.DropDownHeight = 300;
            this.cmbAccGrp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAccGrp.FormattingEnabled = true;
            this.cmbAccGrp.Name = "cmbAccGrp";
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // grpBranch
            // 
            this.grpBranch.BackColor = System.Drawing.Color.Transparent;
            this.grpBranch.Controls.Add(this.cmbBranchName);
            this.grpBranch.Controls.Add(this.lblBranchName);
            this.grpBranch.Controls.Add(this.chkBranchUnder);
            resources.ApplyResources(this.grpBranch, "grpBranch");
            this.grpBranch.Name = "grpBranch";
            this.grpBranch.TabStop = false;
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
            // lblBranchName
            // 
            resources.ApplyResources(this.lblBranchName, "lblBranchName");
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.RequiredField = false;
            // 
            // chkBranchUnder
            // 
            resources.ApplyResources(this.chkBranchUnder, "chkBranchUnder");
            this.chkBranchUnder.Checked = true;
            this.chkBranchUnder.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBranchUnder.Name = "chkBranchUnder";
            this.chkBranchUnder.UseVisualStyleBackColor = true;
            // 
            // GrpPartyandSupplierwise
            // 
            resources.ApplyResources(this.GrpPartyandSupplierwise, "GrpPartyandSupplierwise");
            this.GrpPartyandSupplierwise.BackColor = System.Drawing.Color.Transparent;
            this.GrpPartyandSupplierwise.Controls.Add(this.chkPartySupplierGroupwise);
            this.GrpPartyandSupplierwise.Controls.Add(this.CmbPartySupplierGroup);
            this.GrpPartyandSupplierwise.Controls.Add(this.txtPartySupplierName);
            this.GrpPartyandSupplierwise.Controls.Add(this.lblPartyandSupplier);
            this.GrpPartyandSupplierwise.Name = "GrpPartyandSupplierwise";
            this.GrpPartyandSupplierwise.TabStop = false;
            // 
            // chkPartySupplierGroupwise
            // 
            resources.ApplyResources(this.chkPartySupplierGroupwise, "chkPartySupplierGroupwise");
            this.chkPartySupplierGroupwise.Name = "chkPartySupplierGroupwise";
            this.chkPartySupplierGroupwise.UseVisualStyleBackColor = true;
            this.chkPartySupplierGroupwise.CheckedChanged += new System.EventHandler(this.chkPartySupplierGroupwise_CheckedChanged);
            // 
            // CmbPartySupplierGroup
            // 
            resources.ApplyResources(this.CmbPartySupplierGroup, "CmbPartySupplierGroup");
            this.CmbPartySupplierGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbPartySupplierGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbPartySupplierGroup.DropDownHeight = 300;
            this.CmbPartySupplierGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbPartySupplierGroup.FormattingEnabled = true;
            this.CmbPartySupplierGroup.Name = "CmbPartySupplierGroup";
            // 
            // txtPartySupplierName
            // 
            resources.ApplyResources(this.txtPartySupplierName, "txtPartySupplierName");
            this.txtPartySupplierName.BackColor = System.Drawing.SystemColors.Window;
            this.txtPartySupplierName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPartySupplierName.Format = null;
            this.txtPartySupplierName.isAllowNegative = false;
            this.txtPartySupplierName.isAllowSpecialChar = false;
            this.txtPartySupplierName.isNumbersOnly = false;
            this.txtPartySupplierName.isNumeric = false;
            this.txtPartySupplierName.isTouchable = false;
            this.txtPartySupplierName.Name = "txtPartySupplierName";
            this.txtPartySupplierName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPartySupplierName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPartySupplierName_KeyPress);
            // 
            // lblPartyandSupplier
            // 
            resources.ApplyResources(this.lblPartyandSupplier, "lblPartyandSupplier");
            this.lblPartyandSupplier.Name = "lblPartyandSupplier";
            this.lblPartyandSupplier.RequiredField = false;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // frmPartyOrSupplierTransactionHistoryReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmPartyOrSupplierTransactionHistoryReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmPartyOrSupplierTransactionHistoryReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmPartyOrSupplierTransactionHistoryReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmPartyOrSupplierTransactionHistoryReport_atValidate);
            this.Load += new System.EventHandler(this.frmPartyOrSupplierTransactionHistoryReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlSearchCriteria.ResumeLayout(false);
            this.pnlSearchCriteria.PerformLayout();
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpAccGrp.ResumeLayout(false);
            this.grpBranch.ResumeLayout(false);
            this.grpBranch.PerformLayout();
            this.GrpPartyandSupplierwise.ResumeLayout(false);
            this.GrpPartyandSupplierwise.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atLabel lblReportFormatof;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private atACCFramework.UserControls.atRadioButton rbtPurchase;
        private atACCFramework.UserControls.atRadioButton rbtSales;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atCheckBox chkBranchUnder;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.atGroupBox GrpPartyandSupplierwise;
        private atACCFramework.UserControls.atCheckBox chkPartySupplierGroupwise;
        private atACCFramework.UserControls.ComboBoxExt CmbPartySupplierGroup;
        private atACCFramework.UserControls.TextBoxExt txtPartySupplierName;
        private atACCFramework.UserControls.atLabel lblPartyandSupplier;
        private atACCFramework.UserControls.TextBoxExt txtPeriod;
        private atACCFramework.UserControls.atLabel lblPeriod;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atGroupBox grpBranch;
        private atACCFramework.UserControls.atPanel pnlSearchCriteria;
        private atACCFramework.UserControls.atRadioButton radGroupUnder;
        private atACCFramework.UserControls.atRadioButton radPartyOrSupplier;
        private System.Windows.Forms.Button btnSeperator3;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.atGroupBox grpAccGrp;
        private atACCFramework.UserControls.ComboBoxExt cmbAccGrp;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atRadioButton radAll;
    }
}