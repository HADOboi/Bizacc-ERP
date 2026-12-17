namespace atACC.CRM.Reports
{
    partial class frmLeadTransfer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLeadTransfer));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.txtTransferingReason = new atACCFramework.UserControls.TextBoxExt();
            this.cmbTransferingTo = new atACCFramework.UserControls.ComboBoxExt();
            this.lblLeadVoucher = new atACCFramework.UserControls.atLabel();
            this.txtLeadVoucher = new atACCFramework.UserControls.TextBoxExt();
            this.lblTransferingFrom = new atACCFramework.UserControls.atLabel();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.lblTransferingReason = new atACCFramework.UserControls.atLabel();
            this.cmbTransferingFrom = new atACCFramework.UserControls.ComboBoxExt();
            this.lblTransferingTo = new atACCFramework.UserControls.atLabel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.button2 = new System.Windows.Forms.Button();
            this.rbtSummary = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.rbtDeatil = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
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
            this.pnlMain.Controls.Add(this.txtTransferingReason);
            this.pnlMain.Controls.Add(this.cmbTransferingTo);
            this.pnlMain.Controls.Add(this.lblLeadVoucher);
            this.pnlMain.Controls.Add(this.txtLeadVoucher);
            this.pnlMain.Controls.Add(this.lblTransferingFrom);
            this.pnlMain.Controls.Add(this.lblVoucherNo);
            this.pnlMain.Controls.Add(this.txtVoucherNumber);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.lblTransferingReason);
            this.pnlMain.Controls.Add(this.cmbTransferingFrom);
            this.pnlMain.Controls.Add(this.lblTransferingTo);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Name = "pnlMain";
            // 
            // txtTransferingReason
            // 
            this.txtTransferingReason.BackColor = System.Drawing.SystemColors.Window;
            this.txtTransferingReason.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTransferingReason.Format = null;
            this.txtTransferingReason.isAllowNegative = false;
            this.txtTransferingReason.isAllowSpecialChar = false;
            this.txtTransferingReason.isNumbersOnly = false;
            this.txtTransferingReason.isNumeric = false;
            this.txtTransferingReason.isTouchable = false;
            resources.ApplyResources(this.txtTransferingReason, "txtTransferingReason");
            this.txtTransferingReason.Name = "txtTransferingReason";
            this.txtTransferingReason.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbTransferingTo
            // 
            this.cmbTransferingTo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTransferingTo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTransferingTo.DropDownHeight = 300;
            resources.ApplyResources(this.cmbTransferingTo, "cmbTransferingTo");
            this.cmbTransferingTo.FormattingEnabled = true;
            this.cmbTransferingTo.Name = "cmbTransferingTo";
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
            // 
            // lblTransferingFrom
            // 
            resources.ApplyResources(this.lblTransferingFrom, "lblTransferingFrom");
            this.lblTransferingFrom.Name = "lblTransferingFrom";
            this.lblTransferingFrom.RequiredField = false;
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // txtVoucherNumber
            // 
            this.txtVoucherNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVoucherNumber.Format = null;
            this.txtVoucherNumber.isAllowNegative = false;
            this.txtVoucherNumber.isAllowSpecialChar = false;
            this.txtVoucherNumber.isNumbersOnly = false;
            this.txtVoucherNumber.isNumeric = false;
            this.txtVoucherNumber.isTouchable = false;
            resources.ApplyResources(this.txtVoucherNumber, "txtVoucherNumber");
            this.txtVoucherNumber.Name = "txtVoucherNumber";
            this.txtVoucherNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblCustomer
            // 
            resources.ApplyResources(this.lblCustomer, "lblCustomer");
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.RequiredField = false;
            // 
            // txtCustomer
            // 
            this.txtCustomer.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomer.Format = null;
            this.txtCustomer.isAllowNegative = false;
            this.txtCustomer.isAllowSpecialChar = false;
            this.txtCustomer.isNumbersOnly = false;
            this.txtCustomer.isNumeric = false;
            this.txtCustomer.isTouchable = false;
            resources.ApplyResources(this.txtCustomer, "txtCustomer");
            this.txtCustomer.Name = "txtCustomer";
            this.txtCustomer.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblTransferingReason
            // 
            resources.ApplyResources(this.lblTransferingReason, "lblTransferingReason");
            this.lblTransferingReason.Name = "lblTransferingReason";
            this.lblTransferingReason.RequiredField = false;
            // 
            // cmbTransferingFrom
            // 
            this.cmbTransferingFrom.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTransferingFrom.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTransferingFrom.DropDownHeight = 300;
            resources.ApplyResources(this.cmbTransferingFrom, "cmbTransferingFrom");
            this.cmbTransferingFrom.FormattingEnabled = true;
            this.cmbTransferingFrom.Name = "cmbTransferingFrom";
            // 
            // lblTransferingTo
            // 
            resources.ApplyResources(this.lblTransferingTo, "lblTransferingTo");
            this.lblTransferingTo.Name = "lblTransferingTo";
            this.lblTransferingTo.RequiredField = false;
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 428);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 430);
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlFormatslist
            // 
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.lblReportFormat);
            this.pnlFormatslist.Controls.Add(this.button2);
            this.pnlFormatslist.Controls.Add(this.rbtSummary);
            this.pnlFormatslist.Controls.Add(this.button1);
            this.pnlFormatslist.Controls.Add(this.rbtDeatil);
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.LightGray;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.button2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button2, "button2");
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // rbtSummary
            // 
            resources.ApplyResources(this.rbtSummary, "rbtSummary");
            this.rbtSummary.Checked = true;
            this.rbtSummary.Name = "rbtSummary";
            this.rbtSummary.TabStop = true;
            this.rbtSummary.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // rbtDeatil
            // 
            resources.ApplyResources(this.rbtDeatil, "rbtDeatil");
            this.rbtDeatil.Name = "rbtDeatil";
            this.rbtDeatil.UseVisualStyleBackColor = true;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // frmLeadTransfer
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmLeadTransfer";
            this.atPreviewClick += new atACC.CRM.UI.PreviewClickEventHandler(this.frmLeadTransfer_atPreviewClick);
            this.Load += new System.EventHandler(this.frmLeadTransfer_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.ComboBoxExt cmbTransferingTo;
        private atACCFramework.UserControls.atLabel lblLeadVoucher;
        private atACCFramework.UserControls.TextBoxExt txtLeadVoucher;
        private atACCFramework.UserControls.atLabel lblTransferingFrom;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNumber;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atLabel lblTransferingReason;
        private atACCFramework.UserControls.ComboBoxExt cmbTransferingFrom;
        private atACCFramework.UserControls.atLabel lblTransferingTo;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private System.Windows.Forms.Button button2;
        private atACCFramework.UserControls.atRadioButton rbtSummary;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atRadioButton rbtDeatil;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.TextBoxExt txtTransferingReason;
    }
}