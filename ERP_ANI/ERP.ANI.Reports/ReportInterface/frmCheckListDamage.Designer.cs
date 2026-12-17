namespace atACC.ANI.Reports
{
    partial class frmCheckListDamage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckListDamage));
            this.rbtDetailed = new atACCFramework.UserControls.atRadioButton();
            this.rbtSummarised = new atACCFramework.UserControls.atRadioButton();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.grpProductWise = new atACCFramework.UserControls.atGroupBox();
            this.lblDepotName = new atACCFramework.UserControls.atLabel();
            this.atLabel10 = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNumber = new atACCFramework.UserControls.TextBoxExt();
            this.cmbDepotName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBy = new atACCFramework.UserControls.atPanel();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpProductWise.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBy.SuspendLayout();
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
            // rbtDetailed
            // 
            resources.ApplyResources(this.rbtDetailed, "rbtDetailed");
            this.rbtDetailed.Name = "rbtDetailed";
            this.rbtDetailed.UseVisualStyleBackColor = true;
            // 
            // rbtSummarised
            // 
            resources.ApplyResources(this.rbtSummarised, "rbtSummarised");
            this.rbtSummarised.Checked = true;
            this.rbtSummarised.Name = "rbtSummarised";
            this.rbtSummarised.TabStop = true;
            this.rbtSummarised.UseVisualStyleBackColor = true;
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.lblReportFormat.Editable = false;
            this.lblReportFormat.Edited = false;
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Controls.Add(this.grpProductWise);
            this.pnlMain.Name = "pnlMain";
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 0);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 997);
            // 
            // grpProductWise
            // 
            resources.ApplyResources(this.grpProductWise, "grpProductWise");
            this.grpProductWise.BackColor = System.Drawing.Color.Transparent;
            this.grpProductWise.Controls.Add(this.lblDepotName);
            this.grpProductWise.Controls.Add(this.atLabel10);
            this.grpProductWise.Controls.Add(this.txtVoucherNumber);
            this.grpProductWise.Controls.Add(this.cmbDepotName);
            this.grpProductWise.Name = "grpProductWise";
            this.grpProductWise.TabStop = false;
            // 
            // lblDepotName
            // 
            resources.ApplyResources(this.lblDepotName, "lblDepotName");
            this.lblDepotName.Editable = false;
            this.lblDepotName.Edited = false;
            this.lblDepotName.Name = "lblDepotName";
            this.lblDepotName.RequiredField = false;
            // 
            // atLabel10
            // 
            resources.ApplyResources(this.atLabel10, "atLabel10");
            this.atLabel10.Editable = false;
            this.atLabel10.Edited = false;
            this.atLabel10.Name = "atLabel10";
            this.atLabel10.RequiredField = false;
            // 
            // txtVoucherNumber
            // 
            resources.ApplyResources(this.txtVoucherNumber, "txtVoucherNumber");
            this.txtVoucherNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVoucherNumber.Format = null;
            this.txtVoucherNumber.isAllowNegative = false;
            this.txtVoucherNumber.isAllowSpecialChar = false;
            this.txtVoucherNumber.isNumbersOnly = false;
            this.txtVoucherNumber.isNumeric = false;
            this.txtVoucherNumber.isReverseSign = false;
            this.txtVoucherNumber.isTouchable = false;
            this.txtVoucherNumber.Name = "txtVoucherNumber";
            this.txtVoucherNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbDepotName
            // 
            resources.ApplyResources(this.cmbDepotName, "cmbDepotName");
            this.cmbDepotName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDepotName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDepotName.DropDownHeight = 300;
            this.cmbDepotName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepotName.FormattingEnabled = true;
            this.cmbDepotName.Name = "cmbDepotName";
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBy);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchBy
            // 
            this.pnlSearchBy.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBy.Controls.Add(this.rbtDetailed);
            this.pnlSearchBy.Controls.Add(this.lblReportFormat);
            this.pnlSearchBy.Controls.Add(this.rbtSummarised);
            this.pnlSearchBy.Controls.Add(this.btnSeperator1);
            resources.ApplyResources(this.pnlSearchBy, "pnlSearchBy");
            this.pnlSearchBy.Name = "pnlSearchBy";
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
            // frmCheckListDamage
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmCheckListDamage";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmCheckListDamage_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmCheckListDamage_atDesignClick);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmCheckListDamage_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCheckListDamage_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmCheckListDamage_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpProductWise.ResumeLayout(false);
            this.grpProductWise.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchBy.ResumeLayout(false);
            this.pnlSearchBy.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atRadioButton rbtDetailed;
        private atACCFramework.UserControls.atRadioButton rbtSummarised;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpProductWise;
        private atACCFramework.UserControls.atLabel lblDepotName;
        private atACCFramework.UserControls.atLabel atLabel10;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNumber;
        private atACCFramework.UserControls.ComboBoxExt cmbDepotName;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBy;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperator0;

    }
}