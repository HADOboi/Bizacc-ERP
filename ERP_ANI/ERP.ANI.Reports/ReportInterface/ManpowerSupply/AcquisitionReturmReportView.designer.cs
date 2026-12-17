namespace atACC.ANI.Reports
{
    partial class AcquisitionReturnReportView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AcquisitionReturnReportView));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.GrpProductwise = new atACCFramework.UserControls.atGroupBox();
            this.pnlProduct = new atACCFramework.UserControls.atPanel();
            this.cmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.chkProductGroup = new atACCFramework.UserControls.atCheckBox();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblRemarks = new atACCFramework.UserControls.atLabel();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.GrpPartywise = new atACCFramework.UserControls.atGroupBox();
            this.txtSupplier = new atACCFramework.UserControls.TextBoxExt();
            this.lblSupplier = new atACCFramework.UserControls.atLabel();
            this.pnlPeriod = new atACCFramework.UserControls.atPanel();
            this.atGroupBox1 = new atACCFramework.UserControls.atGroupBox();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.GrpProductwise.SuspendLayout();
            this.pnlProduct.SuspendLayout();
            this.GrpPartywise.SuspendLayout();
            this.pnlPeriod.SuspendLayout();
            this.atGroupBox1.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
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
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.GrpProductwise);
            this.pnlMain.Controls.Add(this.lblBranchName);
            this.pnlMain.Controls.Add(this.cmbBranchName);
            this.pnlMain.Controls.Add(this.lblRemarks);
            this.pnlMain.Controls.Add(this.txtRemarks);
            this.pnlMain.Controls.Add(this.GrpPartywise);
            this.pnlMain.Name = "pnlMain";
            // 
            // GrpProductwise
            // 
            resources.ApplyResources(this.GrpProductwise, "GrpProductwise");
            this.GrpProductwise.BackColor = System.Drawing.Color.Transparent;
            this.GrpProductwise.Controls.Add(this.pnlProduct);
            this.GrpProductwise.Name = "GrpProductwise";
            this.GrpProductwise.TabStop = false;
            // 
            // pnlProduct
            // 
            resources.ApplyResources(this.pnlProduct, "pnlProduct");
            this.pnlProduct.BackColor = System.Drawing.SystemColors.Window;
            this.pnlProduct.Controls.Add(this.cmbProductGroup);
            this.pnlProduct.Controls.Add(this.txtProductName);
            this.pnlProduct.Controls.Add(this.chkProductGroup);
            this.pnlProduct.Controls.Add(this.lblProductName);
            this.pnlProduct.Name = "pnlProduct";
            // 
            // cmbProductGroup
            // 
            resources.ApplyResources(this.cmbProductGroup, "cmbProductGroup");
            this.cmbProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProductGroup.BackColor = System.Drawing.Color.White;
            this.cmbProductGroup.DropDownHeight = 300;
            this.cmbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProductGroup.FormattingEnabled = true;
            this.cmbProductGroup.Name = "cmbProductGroup";
            // 
            // txtProductName
            // 
            resources.ApplyResources(this.txtProductName, "txtProductName");
            this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProductName.Format = null;
            this.txtProductName.isAllowNegative = false;
            this.txtProductName.isAllowSpecialChar = false;
            this.txtProductName.isNumbersOnly = false;
            this.txtProductName.isNumeric = false;
            this.txtProductName.isReverseSign = false;
            this.txtProductName.isTouchable = false;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductName_KeyPress);
            // 
            // chkProductGroup
            // 
            resources.ApplyResources(this.chkProductGroup, "chkProductGroup");
            this.chkProductGroup.Name = "chkProductGroup";
            this.chkProductGroup.UseVisualStyleBackColor = true;
            this.chkProductGroup.CheckedChanged += new System.EventHandler(this.chkProductGroup_CheckedChanged);
            // 
            // lblProductName
            // 
            this.lblProductName.Editable = false;
            this.lblProductName.Edited = false;
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
            // 
            // lblBranchName
            // 
            this.lblBranchName.Editable = false;
            this.lblBranchName.Edited = false;
            resources.ApplyResources(this.lblBranchName, "lblBranchName");
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.RequiredField = false;
            // 
            // cmbBranchName
            // 
            resources.ApplyResources(this.cmbBranchName, "cmbBranchName");
            this.cmbBranchName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranchName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranchName.BackColor = System.Drawing.Color.White;
            this.cmbBranchName.DropDownHeight = 300;
            this.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranchName.FormattingEnabled = true;
            this.cmbBranchName.Name = "cmbBranchName";
            // 
            // lblRemarks
            // 
            this.lblRemarks.Editable = false;
            this.lblRemarks.Edited = false;
            resources.ApplyResources(this.lblRemarks, "lblRemarks");
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.RequiredField = false;
            // 
            // txtRemarks
            // 
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRemarks.Format = null;
            this.txtRemarks.isAllowNegative = false;
            this.txtRemarks.isAllowSpecialChar = false;
            this.txtRemarks.isNumbersOnly = false;
            this.txtRemarks.isNumeric = false;
            this.txtRemarks.isReverseSign = false;
            this.txtRemarks.isTouchable = false;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtRemarks.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // GrpPartywise
            // 
            resources.ApplyResources(this.GrpPartywise, "GrpPartywise");
            this.GrpPartywise.BackColor = System.Drawing.Color.Transparent;
            this.GrpPartywise.Controls.Add(this.txtSupplier);
            this.GrpPartywise.Controls.Add(this.lblSupplier);
            this.GrpPartywise.Name = "GrpPartywise";
            this.GrpPartywise.TabStop = false;
            // 
            // txtSupplier
            // 
            resources.ApplyResources(this.txtSupplier, "txtSupplier");
            this.txtSupplier.BackColor = System.Drawing.SystemColors.Window;
            this.txtSupplier.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSupplier.Format = null;
            this.txtSupplier.isAllowNegative = false;
            this.txtSupplier.isAllowSpecialChar = false;
            this.txtSupplier.isNumbersOnly = false;
            this.txtSupplier.isNumeric = false;
            this.txtSupplier.isReverseSign = false;
            this.txtSupplier.isTouchable = false;
            this.txtSupplier.Name = "txtSupplier";
            this.txtSupplier.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSupplier.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSupplier.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSupplier_KeyPress);
            // 
            // lblSupplier
            // 
            this.lblSupplier.Editable = false;
            this.lblSupplier.Edited = false;
            resources.ApplyResources(this.lblSupplier, "lblSupplier");
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.RequiredField = false;
            // 
            // pnlPeriod
            // 
            resources.ApplyResources(this.pnlPeriod, "pnlPeriod");
            this.pnlPeriod.BackColor = System.Drawing.SystemColors.Window;
            this.pnlPeriod.Controls.Add(this.atGroupBox1);
            this.pnlPeriod.Name = "pnlPeriod";
            // 
            // atGroupBox1
            // 
            resources.ApplyResources(this.atGroupBox1, "atGroupBox1");
            this.atGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox1.Controls.Add(this.cmbStatus);
            this.atGroupBox1.Controls.Add(this.atLabel1);
            this.atGroupBox1.Name = "atGroupBox1";
            this.atGroupBox1.TabStop = false;
            // 
            // cmbStatus
            // 
            resources.ApplyResources(this.cmbStatus, "cmbStatus");
            this.cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbStatus.BackColor = System.Drawing.Color.White;
            this.cmbStatus.DropDownHeight = 300;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            resources.GetString("cmbStatus.Items"),
            resources.GetString("cmbStatus.Items1"),
            resources.GetString("cmbStatus.Items2"),
            resources.GetString("cmbStatus.Items3"),
            resources.GetString("cmbStatus.Items4")});
            this.cmbStatus.Name = "cmbStatus";
            // 
            // atLabel1
            // 
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // AcquisitionReturnReportView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlPeriod);
            this.Controls.Add(this.pnlMain);
            this.KeyPreview = true;
            this.Name = "AcquisitionReturnReportView";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.AcquisitionReturnReportView_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.AcquisitionReturnReportView_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.AcquisitionReturnReportView_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.AcquisitionReturnReportView_atHyperLinkClick);
            this.Load += new System.EventHandler(this.AcquisitionReturnReportView_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AcquisitionReturnReportView_KeyDown);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlPeriod, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.GrpProductwise.ResumeLayout(false);
            this.pnlProduct.ResumeLayout(false);
            this.pnlProduct.PerformLayout();
            this.GrpPartywise.ResumeLayout(false);
            this.GrpPartywise.PerformLayout();
            this.pnlPeriod.ResumeLayout(false);
            this.atGroupBox1.ResumeLayout(false);
            this.pnlOptionalBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblRemarks;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.atGroupBox GrpPartywise;
        private atACCFramework.UserControls.TextBoxExt txtSupplier;
        private atACCFramework.UserControls.atLabel lblSupplier;
        private atACCFramework.UserControls.atGroupBox GrpProductwise;
        private atACCFramework.UserControls.atPanel pnlProduct;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atLabel lblProductName;
        private atACCFramework.UserControls.atCheckBox chkProductGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbProductGroup;
        private atACCFramework.UserControls.atPanel pnlPeriod;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
        private atACCFramework.UserControls.atGroupBox atGroupBox1;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
    }
}