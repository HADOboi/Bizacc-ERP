namespace atACC.ANI.Reports
{
    partial class CustomerReportView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerReportView));
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.rbtMobileNumberWise = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtPartyWise = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.lblMobileNumber = new atACCFramework.UserControls.atLabel();
            this.txtMobileNumber = new atACCFramework.UserControls.TextBoxExt();
            this.grpVoucherWise = new atACCFramework.UserControls.atGroupBox();
            this.txtMinCount = new atACCFramework.UserControls.TextBoxExt();
            this.lblPartyName = new atACCFramework.UserControls.atLabel();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.grpMobileNumberwise = new atACCFramework.UserControls.atGroupBox();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.grpBranchwise = new atACCFramework.UserControls.atGroupBox();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.txtMinDays = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.grpVoucherWise.SuspendLayout();
            this.grpMobileNumberwise.SuspendLayout();
            this.grpBranchwise.SuspendLayout();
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
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.rbtMobileNumberWise);
            this.pnlOptionalBar.Controls.Add(this.rbtAll);
            this.pnlOptionalBar.Controls.Add(this.rbtPartyWise);
            this.pnlOptionalBar.Controls.Add(this.button1);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator2);
            this.pnlOptionalBar.Controls.Add(this.lblReportFormat);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // rbtMobileNumberWise
            // 
            resources.ApplyResources(this.rbtMobileNumberWise, "rbtMobileNumberWise");
            this.rbtMobileNumberWise.Name = "rbtMobileNumberWise";
            this.rbtMobileNumberWise.UseVisualStyleBackColor = true;
            this.rbtMobileNumberWise.CheckedChanged += new System.EventHandler(this.rbtMobileNumberWise_CheckedChanged);
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // rbtPartyWise
            // 
            resources.ApplyResources(this.rbtPartyWise, "rbtPartyWise");
            this.rbtPartyWise.Checked = true;
            this.rbtPartyWise.Name = "rbtPartyWise";
            this.rbtPartyWise.TabStop = true;
            this.rbtPartyWise.UseVisualStyleBackColor = true;
            this.rbtPartyWise.CheckedChanged += new System.EventHandler(this.rbtPartyWise_CheckedChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.lblReportFormat.Editable = false;
            this.lblReportFormat.Edited = false;
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // lblMobileNumber
            // 
            resources.ApplyResources(this.lblMobileNumber, "lblMobileNumber");
            this.lblMobileNumber.Editable = false;
            this.lblMobileNumber.Edited = false;
            this.lblMobileNumber.Name = "lblMobileNumber";
            this.lblMobileNumber.RequiredField = false;
            // 
            // txtMobileNumber
            // 
            resources.ApplyResources(this.txtMobileNumber, "txtMobileNumber");
            this.txtMobileNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtMobileNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMobileNumber.Format = null;
            this.txtMobileNumber.isAllowNegative = false;
            this.txtMobileNumber.isAllowSpecialChar = false;
            this.txtMobileNumber.isNumbersOnly = false;
            this.txtMobileNumber.isNumeric = false;
            this.txtMobileNumber.isReverseSign = false;
            this.txtMobileNumber.isTouchable = false;
            this.txtMobileNumber.Name = "txtMobileNumber";
            this.txtMobileNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtMobileNumber.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtMobileNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMobileNumber_KeyPress);
            this.txtMobileNumber.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtMobileNumber_KeyUp);
            // 
            // grpVoucherWise
            // 
            this.grpVoucherWise.BackColor = System.Drawing.Color.Transparent;
            this.grpVoucherWise.Controls.Add(this.txtMinDays);
            this.grpVoucherWise.Controls.Add(this.atLabel1);
            this.grpVoucherWise.Controls.Add(this.txtMinCount);
            this.grpVoucherWise.Controls.Add(this.lblPartyName);
            resources.ApplyResources(this.grpVoucherWise, "grpVoucherWise");
            this.grpVoucherWise.Name = "grpVoucherWise";
            this.grpVoucherWise.TabStop = false;
            // 
            // txtMinCount
            // 
            resources.ApplyResources(this.txtMinCount, "txtMinCount");
            this.txtMinCount.BackColor = System.Drawing.SystemColors.Window;
            this.txtMinCount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMinCount.Format = null;
            this.txtMinCount.isAllowNegative = false;
            this.txtMinCount.isAllowSpecialChar = false;
            this.txtMinCount.isNumbersOnly = true;
            this.txtMinCount.isNumeric = true;
            this.txtMinCount.isReverseSign = false;
            this.txtMinCount.isTouchable = false;
            this.txtMinCount.Name = "txtMinCount";
            this.txtMinCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtMinCount.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtMinCount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPartyName_KeyPress);
            // 
            // lblPartyName
            // 
            resources.ApplyResources(this.lblPartyName, "lblPartyName");
            this.lblPartyName.Editable = false;
            this.lblPartyName.Edited = false;
            this.lblPartyName.Name = "lblPartyName";
            this.lblPartyName.RequiredField = false;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // grpMobileNumberwise
            // 
            this.grpMobileNumberwise.BackColor = System.Drawing.Color.Transparent;
            this.grpMobileNumberwise.Controls.Add(this.lblMobileNumber);
            this.grpMobileNumberwise.Controls.Add(this.txtMobileNumber);
            resources.ApplyResources(this.grpMobileNumberwise, "grpMobileNumberwise");
            this.grpMobileNumberwise.Name = "grpMobileNumberwise";
            this.grpMobileNumberwise.TabStop = false;
            // 
            // ucrDatePicker
            // 
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 0);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 997);
            // 
            // grpBranchwise
            // 
            this.grpBranchwise.BackColor = System.Drawing.Color.Transparent;
            this.grpBranchwise.Controls.Add(this.lblBranchName);
            this.grpBranchwise.Controls.Add(this.cmbBranch);
            resources.ApplyResources(this.grpBranchwise, "grpBranchwise");
            this.grpBranchwise.Name = "grpBranchwise";
            this.grpBranchwise.TabStop = false;
            // 
            // lblBranchName
            // 
            resources.ApplyResources(this.lblBranchName, "lblBranchName");
            this.lblBranchName.Editable = false;
            this.lblBranchName.Edited = false;
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.RequiredField = false;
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
            // txtMinDays
            // 
            resources.ApplyResources(this.txtMinDays, "txtMinDays");
            this.txtMinDays.BackColor = System.Drawing.SystemColors.Window;
            this.txtMinDays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMinDays.Format = null;
            this.txtMinDays.isAllowNegative = false;
            this.txtMinDays.isAllowSpecialChar = false;
            this.txtMinDays.isNumbersOnly = true;
            this.txtMinDays.isNumeric = true;
            this.txtMinDays.isReverseSign = false;
            this.txtMinDays.isTouchable = false;
            this.txtMinDays.Name = "txtMinDays";
            this.txtMinDays.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtMinDays.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // CustomerReportView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.grpBranchwise);
            this.Controls.Add(this.ucrDatePicker);
            this.Controls.Add(this.grpMobileNumberwise);
            this.Controls.Add(this.grpVoucherWise);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "CustomerReportView";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.CustomerReportView_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.CustomerReportView_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.CustomerReportView_atValidate);
            this.Load += new System.EventHandler(this.CustomerReportView_Load);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.grpVoucherWise, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.grpMobileNumberwise, 0);
            this.Controls.SetChildIndex(this.ucrDatePicker, 0);
            this.Controls.SetChildIndex(this.grpBranchwise, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.grpVoucherWise.ResumeLayout(false);
            this.grpVoucherWise.PerformLayout();
            this.grpMobileNumberwise.ResumeLayout(false);
            this.grpMobileNumberwise.PerformLayout();
            this.grpBranchwise.ResumeLayout(false);
            this.grpBranchwise.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton rbtPartyWise;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel lblMobileNumber;
        private atACCFramework.UserControls.TextBoxExt txtMobileNumber;
        private atACCFramework.UserControls.atGroupBox grpVoucherWise;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atLabel lblPartyName;
        private atACCFramework.UserControls.TextBoxExt txtMinCount;
        private atACCFramework.UserControls.atRadioButton rbtMobileNumberWise;
        private atACCFramework.UserControls.atGroupBox grpMobileNumberwise;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atGroupBox grpBranchwise;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.TextBoxExt txtMinDays;
        private atACCFramework.UserControls.atLabel atLabel1;
    }
}