namespace atACC.CRM.Reports
{
    partial class frmDealMeeting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDealMeeting));
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.button5 = new System.Windows.Forms.Button();
            this.rbtVoucherDate = new atACCFramework.UserControls.atRadioButton();
            this.button4 = new System.Windows.Forms.Button();
            this.rbtMeetingDate = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSubject = new atACCFramework.UserControls.atLabel();
            this.txtSubject = new atACCFramework.UserControls.TextBoxExt();
            this.cmbMeetingMode = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbAssignedTo = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDealVoucher = new atACCFramework.UserControls.atLabel();
            this.txtDealVoucher = new atACCFramework.UserControls.TextBoxExt();
            this.lblEmail = new atACCFramework.UserControls.atLabel();
            this.lblMeetingMode = new atACCFramework.UserControls.atLabel();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbAssignedBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCC = new atACCFramework.UserControls.atLabel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.atPanel1.SuspendLayout();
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
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.atPanel1);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.lblSearchBy);
            this.atPanel1.Controls.Add(this.button5);
            this.atPanel1.Controls.Add(this.rbtVoucherDate);
            this.atPanel1.Controls.Add(this.button4);
            this.atPanel1.Controls.Add(this.rbtMeetingDate);
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.Name = "atPanel1";
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.LightGray;
            this.button5.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.button5.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button5, "button5");
            this.button5.Name = "button5";
            this.button5.UseVisualStyleBackColor = false;
            // 
            // rbtVoucherDate
            // 
            resources.ApplyResources(this.rbtVoucherDate, "rbtVoucherDate");
            this.rbtVoucherDate.Checked = true;
            this.rbtVoucherDate.Name = "rbtVoucherDate";
            this.rbtVoucherDate.TabStop = true;
            this.rbtVoucherDate.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.LightGray;
            this.button4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button4, "button4");
            this.button4.Name = "button4";
            this.button4.UseVisualStyleBackColor = false;
            // 
            // rbtMeetingDate
            // 
            resources.ApplyResources(this.rbtMeetingDate, "rbtMeetingDate");
            this.rbtMeetingDate.Name = "rbtMeetingDate";
            this.rbtMeetingDate.UseVisualStyleBackColor = true;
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
            this.pnlMain.Controls.Add(this.lblBranch);
            this.pnlMain.Controls.Add(this.cmbBranch);
            this.pnlMain.Controls.Add(this.lblSubject);
            this.pnlMain.Controls.Add(this.txtSubject);
            this.pnlMain.Controls.Add(this.cmbMeetingMode);
            this.pnlMain.Controls.Add(this.cmbAssignedTo);
            this.pnlMain.Controls.Add(this.lblDealVoucher);
            this.pnlMain.Controls.Add(this.txtDealVoucher);
            this.pnlMain.Controls.Add(this.lblEmail);
            this.pnlMain.Controls.Add(this.lblMeetingMode);
            this.pnlMain.Controls.Add(this.lblVoucherNo);
            this.pnlMain.Controls.Add(this.txtVoucherNumber);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.cmbAssignedBy);
            this.pnlMain.Controls.Add(this.lblCC);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Name = "pnlMain";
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
            // lblSubject
            // 
            resources.ApplyResources(this.lblSubject, "lblSubject");
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.RequiredField = false;
            // 
            // txtSubject
            // 
            this.txtSubject.BackColor = System.Drawing.SystemColors.Window;
            this.txtSubject.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSubject.Format = null;
            this.txtSubject.isAllowNegative = false;
            this.txtSubject.isAllowSpecialChar = false;
            this.txtSubject.isNumbersOnly = false;
            this.txtSubject.isNumeric = false;
            this.txtSubject.isTouchable = false;
            resources.ApplyResources(this.txtSubject, "txtSubject");
            this.txtSubject.Name = "txtSubject";
            this.txtSubject.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbMeetingMode
            // 
            this.cmbMeetingMode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbMeetingMode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbMeetingMode.DropDownHeight = 300;
            this.cmbMeetingMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbMeetingMode, "cmbMeetingMode");
            this.cmbMeetingMode.FormattingEnabled = true;
            this.cmbMeetingMode.Name = "cmbMeetingMode";
            // 
            // cmbAssignedTo
            // 
            this.cmbAssignedTo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAssignedTo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAssignedTo.DropDownHeight = 300;
            this.cmbAssignedTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbAssignedTo, "cmbAssignedTo");
            this.cmbAssignedTo.FormattingEnabled = true;
            this.cmbAssignedTo.Name = "cmbAssignedTo";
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
            // lblEmail
            // 
            resources.ApplyResources(this.lblEmail, "lblEmail");
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.RequiredField = false;
            // 
            // lblMeetingMode
            // 
            resources.ApplyResources(this.lblMeetingMode, "lblMeetingMode");
            this.lblMeetingMode.Name = "lblMeetingMode";
            this.lblMeetingMode.RequiredField = false;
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
            // cmbAssignedBy
            // 
            this.cmbAssignedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAssignedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAssignedBy.DropDownHeight = 300;
            this.cmbAssignedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbAssignedBy, "cmbAssignedBy");
            this.cmbAssignedBy.FormattingEnabled = true;
            this.cmbAssignedBy.Name = "cmbAssignedBy";
            // 
            // lblCC
            // 
            resources.ApplyResources(this.lblCC, "lblCC");
            this.lblCC.Name = "lblCC";
            this.lblCC.RequiredField = false;
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 428);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 430);
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // frmDealMeeting
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmDealMeeting";
            this.atPreviewClick += new atACC.CRM.UI.PreviewClickEventHandler(this.frmDealMeeting_atPreviewClick);
            this.atDesignClick += new atACC.CRM.UI.DesignClickEventHandler(this.frmDealMeeting_atDesignClick);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmDealMeeting_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmDealMeeting_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblSubject;
        private atACCFramework.UserControls.TextBoxExt txtSubject;
        private atACCFramework.UserControls.ComboBoxExt cmbMeetingMode;
        private atACCFramework.UserControls.ComboBoxExt cmbAssignedTo;
        private atACCFramework.UserControls.atLabel lblDealVoucher;
        private atACCFramework.UserControls.TextBoxExt txtDealVoucher;
        private atACCFramework.UserControls.atLabel lblEmail;
        private atACCFramework.UserControls.atLabel lblMeetingMode;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNumber;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbAssignedBy;
        private atACCFramework.UserControls.atLabel lblCC;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button button5;
        private atACCFramework.UserControls.atRadioButton rbtVoucherDate;
        private System.Windows.Forms.Button button4;
        private atACCFramework.UserControls.atRadioButton rbtMeetingDate;
    }
}