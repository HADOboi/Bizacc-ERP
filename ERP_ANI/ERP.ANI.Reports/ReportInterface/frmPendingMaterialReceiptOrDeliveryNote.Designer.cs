namespace atACC.ANI.Reports
{
    partial class frmPendingMaterialReceiptOrDeliveryNote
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPendingMaterialReceiptOrDeliveryNote));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.GrpProductwise = new atACCFramework.UserControls.atGroupBox();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.ChkProductGroupwise = new atACCFramework.UserControls.atCheckBox();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.CmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.GrpPartyandSupplierwise = new atACCFramework.UserControls.atGroupBox();
            this.chkPartySupplierGroupwise = new atACCFramework.UserControls.atCheckBox();
            this.CmbPartySupplierGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.txtPartySupplierName = new atACCFramework.UserControls.TextBoxExt();
            this.lblPartyandSupplier = new atACCFramework.UserControls.atLabel();
            this.chkBranchUnder = new atACCFramework.UserControls.atCheckBox();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchOptions = new atACCFramework.UserControls.atPanel();
            this.rbtProductwise = new atACCFramework.UserControls.atRadioButton();
            this.rbtPartyandSupplierwise = new atACCFramework.UserControls.atRadioButton();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.lblReportFormatof = new atACCFramework.UserControls.atLabel();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.rbtMaterialReceipt = new atACCFramework.UserControls.atRadioButton();
            this.rbtDeliveryNote = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.grpCommon = new atACCFramework.UserControls.atGroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.GrpProductwise.SuspendLayout();
            this.GrpPartyandSupplierwise.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchOptions.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
            this.grpCommon.SuspendLayout();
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
            this.pnlMain.Controls.Add(this.grpCommon);
            this.pnlMain.Controls.Add(this.GrpProductwise);
            this.pnlMain.Controls.Add(this.GrpPartyandSupplierwise);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Name = "pnlMain";
            // 
            // GrpProductwise
            // 
            resources.ApplyResources(this.GrpProductwise, "GrpProductwise");
            this.GrpProductwise.BackColor = System.Drawing.Color.Transparent;
            this.GrpProductwise.Controls.Add(this.lblProductName);
            this.GrpProductwise.Controls.Add(this.ChkProductGroupwise);
            this.GrpProductwise.Controls.Add(this.txtProductName);
            this.GrpProductwise.Controls.Add(this.CmbProductGroup);
            this.GrpProductwise.Name = "GrpProductwise";
            this.GrpProductwise.TabStop = false;
            // 
            // lblProductName
            // 
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
            // 
            // ChkProductGroupwise
            // 
            resources.ApplyResources(this.ChkProductGroupwise, "ChkProductGroupwise");
            this.ChkProductGroupwise.Name = "ChkProductGroupwise";
            this.ChkProductGroupwise.UseVisualStyleBackColor = true;
            this.ChkProductGroupwise.CheckedChanged += new System.EventHandler(this.ChkProductGroupwise_CheckedChanged);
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
            this.txtProductName.isTouchable = false;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductName_KeyPress);
            // 
            // CmbProductGroup
            // 
            resources.ApplyResources(this.CmbProductGroup, "CmbProductGroup");
            this.CmbProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbProductGroup.DropDownHeight = 300;
            this.CmbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbProductGroup.FormattingEnabled = true;
            this.CmbProductGroup.Name = "CmbProductGroup";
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
            // chkBranchUnder
            // 
            resources.ApplyResources(this.chkBranchUnder, "chkBranchUnder");
            this.chkBranchUnder.Name = "chkBranchUnder";
            this.chkBranchUnder.UseVisualStyleBackColor = true;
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
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchOptions);
            this.pnlOptionalBar.Controls.Add(this.lblReportFormatof);
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchOptions
            // 
            this.pnlSearchOptions.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchOptions.Controls.Add(this.rbtProductwise);
            this.pnlSearchOptions.Controls.Add(this.rbtPartyandSupplierwise);
            this.pnlSearchOptions.Controls.Add(this.lblSearchBy);
            this.pnlSearchOptions.Controls.Add(this.btnSeperator4);
            resources.ApplyResources(this.pnlSearchOptions, "pnlSearchOptions");
            this.pnlSearchOptions.Name = "pnlSearchOptions";
            // 
            // rbtProductwise
            // 
            resources.ApplyResources(this.rbtProductwise, "rbtProductwise");
            this.rbtProductwise.Name = "rbtProductwise";
            this.rbtProductwise.UseVisualStyleBackColor = true;
            this.rbtProductwise.CheckedChanged += new System.EventHandler(this.rbtProductwise_CheckedChanged);
            // 
            // rbtPartyandSupplierwise
            // 
            resources.ApplyResources(this.rbtPartyandSupplierwise, "rbtPartyandSupplierwise");
            this.rbtPartyandSupplierwise.Checked = true;
            this.rbtPartyandSupplierwise.Name = "rbtPartyandSupplierwise";
            this.rbtPartyandSupplierwise.TabStop = true;
            this.rbtPartyandSupplierwise.UseVisualStyleBackColor = true;
            this.rbtPartyandSupplierwise.CheckedChanged += new System.EventHandler(this.rbtPartyandSupplierwise_CheckedChanged);
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // btnSeperator4
            // 
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // lblReportFormatof
            // 
            resources.ApplyResources(this.lblReportFormatof, "lblReportFormatof");
            this.lblReportFormatof.Name = "lblReportFormatof";
            this.lblReportFormatof.RequiredField = false;
            // 
            // pnlFormatslist
            // 
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.rbtMaterialReceipt);
            this.pnlFormatslist.Controls.Add(this.rbtDeliveryNote);
            this.pnlFormatslist.Controls.Add(this.btnSeperator2);
            this.pnlFormatslist.Controls.Add(this.btnSeperator1);
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // rbtMaterialReceipt
            // 
            resources.ApplyResources(this.rbtMaterialReceipt, "rbtMaterialReceipt");
            this.rbtMaterialReceipt.Checked = true;
            this.rbtMaterialReceipt.Name = "rbtMaterialReceipt";
            this.rbtMaterialReceipt.TabStop = true;
            this.rbtMaterialReceipt.UseVisualStyleBackColor = true;
            this.rbtMaterialReceipt.CheckedChanged += new System.EventHandler(this.rbtPurchase_CheckedChanged);
            // 
            // rbtDeliveryNote
            // 
            resources.ApplyResources(this.rbtDeliveryNote, "rbtDeliveryNote");
            this.rbtDeliveryNote.Name = "rbtDeliveryNote";
            this.rbtDeliveryNote.UseVisualStyleBackColor = true;
            this.rbtDeliveryNote.CheckedChanged += new System.EventHandler(this.rbtSales_CheckedChanged);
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
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // grpCommon
            // 
            this.grpCommon.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon.Controls.Add(this.chkBranchUnder);
            this.grpCommon.Controls.Add(this.lblBranchName);
            this.grpCommon.Controls.Add(this.cmbBranchName);
            resources.ApplyResources(this.grpCommon, "grpCommon");
            this.grpCommon.Name = "grpCommon";
            this.grpCommon.TabStop = false;
            // 
            // frmPendingMaterialReceiptOrDeliveryNote
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmPendingMaterialReceiptOrDeliveryNote";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmPendingMaterialReceiptOrDeliveryNote_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmPendingMaterialReceiptOrDeliveryNote_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmPendingMaterialReceiptOrDeliveryNote_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmPendingMaterialReceiptOrDeliveryNote_atSubReportProcessing);
            this.Load += new System.EventHandler(this.frmPendingMaterialReceiptOrDeliveryNote_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.GrpProductwise.ResumeLayout(false);
            this.GrpProductwise.PerformLayout();
            this.GrpPartyandSupplierwise.ResumeLayout(false);
            this.GrpPartyandSupplierwise.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlSearchOptions.ResumeLayout(false);
            this.pnlSearchOptions.PerformLayout();
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atCheckBox chkBranchUnder;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atLabel lblReportFormatof;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private atACCFramework.UserControls.atRadioButton rbtMaterialReceipt;
        private atACCFramework.UserControls.atRadioButton rbtDeliveryNote;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atGroupBox GrpPartyandSupplierwise;
        private atACCFramework.UserControls.atCheckBox chkPartySupplierGroupwise;
        private atACCFramework.UserControls.ComboBoxExt CmbPartySupplierGroup;
        private atACCFramework.UserControls.TextBoxExt txtPartySupplierName;
        private atACCFramework.UserControls.atLabel lblPartyandSupplier;
        private atACCFramework.UserControls.atGroupBox GrpProductwise;
        private atACCFramework.UserControls.atLabel lblProductName;
        private atACCFramework.UserControls.atCheckBox ChkProductGroupwise;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.ComboBoxExt CmbProductGroup;
        private atACCFramework.UserControls.atPanel pnlSearchOptions;
        private atACCFramework.UserControls.atRadioButton rbtProductwise;
        private atACCFramework.UserControls.atRadioButton rbtPartyandSupplierwise;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.atGroupBox grpCommon;
    }
}