namespace atACC.CRM.Reports
{
    partial class frmLeadEmailSubmission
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLeadEmailSubmission));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlFilterBy = new atACCFramework.UserControls.atPanel();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.button5 = new System.Windows.Forms.Button();
            this.rbtVoucherDate = new atACCFramework.UserControls.atRadioButton();
            this.button4 = new System.Windows.Forms.Button();
            this.rbtSendDate = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.txtBCC = new atACCFramework.UserControls.TextBoxExt();
            this.txtSubject = new atACCFramework.UserControls.TextBoxExt();
            this.txtCC = new atACCFramework.UserControls.TextBoxExt();
            this.lblLead = new atACCFramework.UserControls.atLabel();
            this.txtLead = new atACCFramework.UserControls.TextBoxExt();
            this.lblEmail = new atACCFramework.UserControls.atLabel();
            this.txtEmail = new atACCFramework.UserControls.TextBoxExt();
            this.lblReceipent = new atACCFramework.UserControls.atLabel();
            this.txtReceipent = new atACCFramework.UserControls.TextBoxExt();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSendBy = new atACCFramework.UserControls.atLabel();
            this.cmbSendBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSubject = new atACCFramework.UserControls.atLabel();
            this.lblBCC = new atACCFramework.UserControls.atLabel();
            this.lblCC = new atACCFramework.UserControls.atLabel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlFilterBy.SuspendLayout();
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
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlFilterBy);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlFilterBy
            // 
            this.pnlFilterBy.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFilterBy.Controls.Add(this.lblSearchBy);
            this.pnlFilterBy.Controls.Add(this.button5);
            this.pnlFilterBy.Controls.Add(this.rbtVoucherDate);
            this.pnlFilterBy.Controls.Add(this.button4);
            this.pnlFilterBy.Controls.Add(this.rbtSendDate);
            resources.ApplyResources(this.pnlFilterBy, "pnlFilterBy");
            this.pnlFilterBy.Name = "pnlFilterBy";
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
            // rbtSendDate
            // 
            resources.ApplyResources(this.rbtSendDate, "rbtSendDate");
            this.rbtSendDate.Name = "rbtSendDate";
            this.rbtSendDate.UseVisualStyleBackColor = true;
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
            this.pnlMain.Controls.Add(this.txtBCC);
            this.pnlMain.Controls.Add(this.txtSubject);
            this.pnlMain.Controls.Add(this.txtCC);
            this.pnlMain.Controls.Add(this.lblLead);
            this.pnlMain.Controls.Add(this.txtLead);
            this.pnlMain.Controls.Add(this.lblEmail);
            this.pnlMain.Controls.Add(this.txtEmail);
            this.pnlMain.Controls.Add(this.lblReceipent);
            this.pnlMain.Controls.Add(this.txtReceipent);
            this.pnlMain.Controls.Add(this.lblVoucherNo);
            this.pnlMain.Controls.Add(this.txtVoucherNumber);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.lblSendBy);
            this.pnlMain.Controls.Add(this.cmbSendBy);
            this.pnlMain.Controls.Add(this.lblSubject);
            this.pnlMain.Controls.Add(this.lblBCC);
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
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Name = "cmbBranch";
            // 
            // txtBCC
            // 
            this.txtBCC.BackColor = System.Drawing.SystemColors.Window;
            this.txtBCC.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBCC.Format = null;
            this.txtBCC.isAllowNegative = false;
            this.txtBCC.isAllowSpecialChar = false;
            this.txtBCC.isNumbersOnly = false;
            this.txtBCC.isNumeric = false;
            this.txtBCC.isTouchable = false;
            resources.ApplyResources(this.txtBCC, "txtBCC");
            this.txtBCC.Name = "txtBCC";
            this.txtBCC.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // txtCC
            // 
            this.txtCC.BackColor = System.Drawing.SystemColors.Window;
            this.txtCC.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCC.Format = null;
            this.txtCC.isAllowNegative = false;
            this.txtCC.isAllowSpecialChar = false;
            this.txtCC.isNumbersOnly = false;
            this.txtCC.isNumeric = false;
            this.txtCC.isTouchable = false;
            resources.ApplyResources(this.txtCC, "txtCC");
            this.txtCC.Name = "txtCC";
            this.txtCC.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblLead
            // 
            resources.ApplyResources(this.lblLead, "lblLead");
            this.lblLead.Name = "lblLead";
            this.lblLead.RequiredField = false;
            // 
            // txtLead
            // 
            this.txtLead.BackColor = System.Drawing.SystemColors.Window;
            this.txtLead.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLead.Format = null;
            this.txtLead.isAllowNegative = false;
            this.txtLead.isAllowSpecialChar = false;
            this.txtLead.isNumbersOnly = false;
            this.txtLead.isNumeric = false;
            this.txtLead.isTouchable = false;
            resources.ApplyResources(this.txtLead, "txtLead");
            this.txtLead.Name = "txtLead";
            this.txtLead.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtLead.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLead_KeyPress);
            // 
            // lblEmail
            // 
            resources.ApplyResources(this.lblEmail, "lblEmail");
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.RequiredField = false;
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.SystemColors.Window;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Format = null;
            this.txtEmail.isAllowNegative = false;
            this.txtEmail.isAllowSpecialChar = false;
            this.txtEmail.isNumbersOnly = false;
            this.txtEmail.isNumeric = false;
            this.txtEmail.isTouchable = false;
            resources.ApplyResources(this.txtEmail, "txtEmail");
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblReceipent
            // 
            resources.ApplyResources(this.lblReceipent, "lblReceipent");
            this.lblReceipent.Name = "lblReceipent";
            this.lblReceipent.RequiredField = false;
            // 
            // txtReceipent
            // 
            this.txtReceipent.BackColor = System.Drawing.SystemColors.Window;
            this.txtReceipent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReceipent.Format = null;
            this.txtReceipent.isAllowNegative = false;
            this.txtReceipent.isAllowSpecialChar = false;
            this.txtReceipent.isNumbersOnly = false;
            this.txtReceipent.isNumeric = false;
            this.txtReceipent.isTouchable = false;
            resources.ApplyResources(this.txtReceipent, "txtReceipent");
            this.txtReceipent.Name = "txtReceipent";
            this.txtReceipent.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // lblSendBy
            // 
            resources.ApplyResources(this.lblSendBy, "lblSendBy");
            this.lblSendBy.Name = "lblSendBy";
            this.lblSendBy.RequiredField = false;
            // 
            // cmbSendBy
            // 
            this.cmbSendBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSendBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSendBy.DropDownHeight = 300;
            this.cmbSendBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbSendBy, "cmbSendBy");
            this.cmbSendBy.FormattingEnabled = true;
            this.cmbSendBy.Name = "cmbSendBy";
            // 
            // lblSubject
            // 
            resources.ApplyResources(this.lblSubject, "lblSubject");
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.RequiredField = false;
            // 
            // lblBCC
            // 
            resources.ApplyResources(this.lblBCC, "lblBCC");
            this.lblBCC.Name = "lblBCC";
            this.lblBCC.RequiredField = false;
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
            // frmLeadEmailSubmission
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmLeadEmailSubmission";
            this.atPreviewClick += new atACC.CRM.UI.PreviewClickEventHandler(this.frmLeadEmailSubmission_atPreviewClick);
            this.atDesignClick += new atACC.CRM.UI.DesignClickEventHandler(this.frmLeadEmailSubmission_atDesignClick);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmLeadEmailSubmission_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmLeadEmailSubmission_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlFilterBy.ResumeLayout(false);
            this.pnlFilterBy.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlFilterBy;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button button5;
        private atACCFramework.UserControls.atRadioButton rbtVoucherDate;
        private System.Windows.Forms.Button button4;
        private atACCFramework.UserControls.atRadioButton rbtSendDate;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.TextBoxExt txtBCC;
        private atACCFramework.UserControls.TextBoxExt txtSubject;
        private atACCFramework.UserControls.TextBoxExt txtCC;
        private atACCFramework.UserControls.atLabel lblLead;
        private atACCFramework.UserControls.TextBoxExt txtLead;
        private atACCFramework.UserControls.atLabel lblEmail;
        private atACCFramework.UserControls.TextBoxExt txtEmail;
        private atACCFramework.UserControls.atLabel lblReceipent;
        private atACCFramework.UserControls.TextBoxExt txtReceipent;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNumber;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblSendBy;
        private atACCFramework.UserControls.ComboBoxExt cmbSendBy;
        private atACCFramework.UserControls.atLabel lblSubject;
        private atACCFramework.UserControls.atLabel lblBCC;
        private atACCFramework.UserControls.atLabel lblCC;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
    }
}