namespace atACC.ANI.Reports
{
    partial class BankReconciliationReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BankReconciliationReport));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.chkIsStatement = new atACCFramework.UserControls.atCheckBox();
            this.atPanel2 = new atACCFramework.UserControls.atPanel();
            this.button2 = new System.Windows.Forms.Button();
            this.rbtTransactionDate = new atACCFramework.UserControls.atRadioButton();
            this.rbtChequeDate = new atACCFramework.UserControls.atRadioButton();
            this.pnlTransactionType = new atACCFramework.UserControls.atPanel();
            this.rbtAllTransactionType = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.rbtReceipt = new atACCFramework.UserControls.atRadioButton();
            this.rbtPayment = new atACCFramework.UserControls.atRadioButton();
            this.pnlSearchCriteria = new atACCFramework.UserControls.atPanel();
            this.btnSeperator5 = new System.Windows.Forms.Button();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.rbtAllAccountLedger = new atACCFramework.UserControls.atRadioButton();
            this.rbtAccountLedger = new atACCFramework.UserControls.atRadioButton();
            this.lblReportFormatof = new atACCFramework.UserControls.atLabel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.grpCommon = new atACCFramework.UserControls.atGroupBox();
            this.lblBankAccount = new atACCFramework.UserControls.atLabel();
            this.cmbBankAccount = new atACCFramework.UserControls.ComboBoxExt();
            this.GrpAmountwise = new atACCFramework.UserControls.atGroupBox();
            this.lblTo = new atACCFramework.UserControls.atLabel();
            this.lblFrom = new atACCFramework.UserControls.atLabel();
            this.txtAmountTo = new atACCFramework.UserControls.TextBoxExt();
            this.txtAmountFrom = new atACCFramework.UserControls.TextBoxExt();
            this.grpLedger = new atACCFramework.UserControls.atGroupBox();
            this.lblAccountLedger = new atACCFramework.UserControls.atLabel();
            this.cmbAccountLedger = new atACCFramework.UserControls.ComboBoxExt();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.atPanel2.SuspendLayout();
            this.pnlTransactionType.SuspendLayout();
            this.pnlSearchCriteria.SuspendLayout();
            this.grpCommon.SuspendLayout();
            this.GrpAmountwise.SuspendLayout();
            this.grpLedger.SuspendLayout();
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
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.chkIsStatement);
            this.pnlOptionalBar.Controls.Add(this.atPanel2);
            this.pnlOptionalBar.Controls.Add(this.pnlTransactionType);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchCriteria);
            this.pnlOptionalBar.Controls.Add(this.lblReportFormatof);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator2);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator1);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // chkIsStatement
            // 
            resources.ApplyResources(this.chkIsStatement, "chkIsStatement");
            this.chkIsStatement.Name = "chkIsStatement";
            this.chkIsStatement.UseVisualStyleBackColor = true;
            // 
            // atPanel2
            // 
            this.atPanel2.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel2.Controls.Add(this.button2);
            this.atPanel2.Controls.Add(this.rbtTransactionDate);
            this.atPanel2.Controls.Add(this.rbtChequeDate);
            resources.ApplyResources(this.atPanel2, "atPanel2");
            this.atPanel2.Name = "atPanel2";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.LightGray;
            this.button2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button2, "button2");
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // rbtTransactionDate
            // 
            resources.ApplyResources(this.rbtTransactionDate, "rbtTransactionDate");
            this.rbtTransactionDate.Checked = true;
            this.rbtTransactionDate.Name = "rbtTransactionDate";
            this.rbtTransactionDate.TabStop = true;
            this.rbtTransactionDate.UseVisualStyleBackColor = true;
            // 
            // rbtChequeDate
            // 
            resources.ApplyResources(this.rbtChequeDate, "rbtChequeDate");
            this.rbtChequeDate.Name = "rbtChequeDate";
            this.rbtChequeDate.UseVisualStyleBackColor = true;
            // 
            // pnlTransactionType
            // 
            this.pnlTransactionType.BackColor = System.Drawing.SystemColors.Window;
            this.pnlTransactionType.Controls.Add(this.rbtAllTransactionType);
            this.pnlTransactionType.Controls.Add(this.button1);
            this.pnlTransactionType.Controls.Add(this.rbtReceipt);
            this.pnlTransactionType.Controls.Add(this.rbtPayment);
            resources.ApplyResources(this.pnlTransactionType, "pnlTransactionType");
            this.pnlTransactionType.Name = "pnlTransactionType";
            // 
            // rbtAllTransactionType
            // 
            resources.ApplyResources(this.rbtAllTransactionType, "rbtAllTransactionType");
            this.rbtAllTransactionType.Checked = true;
            this.rbtAllTransactionType.Name = "rbtAllTransactionType";
            this.rbtAllTransactionType.TabStop = true;
            this.rbtAllTransactionType.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // rbtReceipt
            // 
            resources.ApplyResources(this.rbtReceipt, "rbtReceipt");
            this.rbtReceipt.Name = "rbtReceipt";
            this.rbtReceipt.UseVisualStyleBackColor = true;
            // 
            // rbtPayment
            // 
            resources.ApplyResources(this.rbtPayment, "rbtPayment");
            this.rbtPayment.Name = "rbtPayment";
            this.rbtPayment.UseVisualStyleBackColor = true;
            // 
            // pnlSearchCriteria
            // 
            this.pnlSearchCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchCriteria.Controls.Add(this.btnSeperator5);
            this.pnlSearchCriteria.Controls.Add(this.btnSeperator4);
            this.pnlSearchCriteria.Controls.Add(this.lblSearchBy);
            this.pnlSearchCriteria.Controls.Add(this.rbtAllAccountLedger);
            this.pnlSearchCriteria.Controls.Add(this.rbtAccountLedger);
            resources.ApplyResources(this.pnlSearchCriteria, "pnlSearchCriteria");
            this.pnlSearchCriteria.Name = "pnlSearchCriteria";
            // 
            // btnSeperator5
            // 
            this.btnSeperator5.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator5.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator5, "btnSeperator5");
            this.btnSeperator5.Name = "btnSeperator5";
            this.btnSeperator5.UseVisualStyleBackColor = false;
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
            this.lblSearchBy.Editable = false;
            this.lblSearchBy.Edited = false;
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // rbtAllAccountLedger
            // 
            resources.ApplyResources(this.rbtAllAccountLedger, "rbtAllAccountLedger");
            this.rbtAllAccountLedger.Checked = true;
            this.rbtAllAccountLedger.Name = "rbtAllAccountLedger";
            this.rbtAllAccountLedger.TabStop = true;
            this.rbtAllAccountLedger.UseVisualStyleBackColor = true;
            // 
            // rbtAccountLedger
            // 
            resources.ApplyResources(this.rbtAccountLedger, "rbtAccountLedger");
            this.rbtAccountLedger.Name = "rbtAccountLedger";
            this.rbtAccountLedger.UseVisualStyleBackColor = true;
            this.rbtAccountLedger.CheckedChanged += new System.EventHandler(this.rbtAccountLedger_CheckedChanged);
            // 
            // lblReportFormatof
            // 
            resources.ApplyResources(this.lblReportFormatof, "lblReportFormatof");
            this.lblReportFormatof.Editable = false;
            this.lblReportFormatof.Edited = false;
            this.lblReportFormatof.Name = "lblReportFormatof";
            this.lblReportFormatof.RequiredField = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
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
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 0);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 997);
            // 
            // grpCommon
            // 
            resources.ApplyResources(this.grpCommon, "grpCommon");
            this.grpCommon.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon.Controls.Add(this.lblBankAccount);
            this.grpCommon.Controls.Add(this.cmbBankAccount);
            this.grpCommon.Name = "grpCommon";
            this.grpCommon.TabStop = false;
            // 
            // lblBankAccount
            // 
            resources.ApplyResources(this.lblBankAccount, "lblBankAccount");
            this.lblBankAccount.Editable = false;
            this.lblBankAccount.Edited = false;
            this.lblBankAccount.Name = "lblBankAccount";
            this.lblBankAccount.RequiredField = false;
            // 
            // cmbBankAccount
            // 
            this.cmbBankAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBankAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBankAccount.DropDownHeight = 300;
            resources.ApplyResources(this.cmbBankAccount, "cmbBankAccount");
            this.cmbBankAccount.FormattingEnabled = true;
            this.cmbBankAccount.Name = "cmbBankAccount";
            // 
            // GrpAmountwise
            // 
            this.GrpAmountwise.BackColor = System.Drawing.Color.Transparent;
            this.GrpAmountwise.Controls.Add(this.lblTo);
            this.GrpAmountwise.Controls.Add(this.lblFrom);
            this.GrpAmountwise.Controls.Add(this.txtAmountTo);
            this.GrpAmountwise.Controls.Add(this.txtAmountFrom);
            resources.ApplyResources(this.GrpAmountwise, "GrpAmountwise");
            this.GrpAmountwise.Name = "GrpAmountwise";
            this.GrpAmountwise.TabStop = false;
            // 
            // lblTo
            // 
            this.lblTo.Editable = false;
            this.lblTo.Edited = false;
            resources.ApplyResources(this.lblTo, "lblTo");
            this.lblTo.Name = "lblTo";
            this.lblTo.RequiredField = false;
            // 
            // lblFrom
            // 
            this.lblFrom.Editable = false;
            this.lblFrom.Edited = false;
            resources.ApplyResources(this.lblFrom, "lblFrom");
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.RequiredField = false;
            // 
            // txtAmountTo
            // 
            resources.ApplyResources(this.txtAmountTo, "txtAmountTo");
            this.txtAmountTo.BackColor = System.Drawing.SystemColors.Window;
            this.txtAmountTo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountTo.Format = null;
            this.txtAmountTo.isAllowNegative = false;
            this.txtAmountTo.isAllowSpecialChar = false;
            this.txtAmountTo.isNumbersOnly = false;
            this.txtAmountTo.isNumeric = true;
            this.txtAmountTo.isReverseSign = false;
            this.txtAmountTo.isTouchable = false;
            this.txtAmountTo.Name = "txtAmountTo";
            this.txtAmountTo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAmountTo.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtAmountFrom
            // 
            this.txtAmountFrom.BackColor = System.Drawing.SystemColors.Window;
            this.txtAmountFrom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountFrom.Format = null;
            this.txtAmountFrom.isAllowNegative = false;
            this.txtAmountFrom.isAllowSpecialChar = false;
            this.txtAmountFrom.isNumbersOnly = false;
            this.txtAmountFrom.isNumeric = true;
            this.txtAmountFrom.isReverseSign = false;
            this.txtAmountFrom.isTouchable = false;
            resources.ApplyResources(this.txtAmountFrom, "txtAmountFrom");
            this.txtAmountFrom.Name = "txtAmountFrom";
            this.txtAmountFrom.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAmountFrom.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // grpLedger
            // 
            resources.ApplyResources(this.grpLedger, "grpLedger");
            this.grpLedger.BackColor = System.Drawing.Color.Transparent;
            this.grpLedger.Controls.Add(this.lblAccountLedger);
            this.grpLedger.Controls.Add(this.cmbAccountLedger);
            this.grpLedger.Name = "grpLedger";
            this.grpLedger.TabStop = false;
            // 
            // lblAccountLedger
            // 
            resources.ApplyResources(this.lblAccountLedger, "lblAccountLedger");
            this.lblAccountLedger.Editable = false;
            this.lblAccountLedger.Edited = false;
            this.lblAccountLedger.Name = "lblAccountLedger";
            this.lblAccountLedger.RequiredField = false;
            // 
            // cmbAccountLedger
            // 
            this.cmbAccountLedger.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAccountLedger.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAccountLedger.DropDownHeight = 300;
            this.cmbAccountLedger.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbAccountLedger, "cmbAccountLedger");
            this.cmbAccountLedger.FormattingEnabled = true;
            this.cmbAccountLedger.Name = "cmbAccountLedger";
            // 
            // BankReconciliationReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.grpLedger);
            this.Controls.Add(this.GrpAmountwise);
            this.Controls.Add(this.grpCommon);
            this.Controls.Add(this.ucrDatePicker);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "BankReconciliationReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.BankReconciliationReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.BankReconciliationReport_atDesignClick);
            this.Load += new System.EventHandler(this.BankReconciliationReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.ucrDatePicker, 0);
            this.Controls.SetChildIndex(this.grpCommon, 0);
            this.Controls.SetChildIndex(this.GrpAmountwise, 0);
            this.Controls.SetChildIndex(this.grpLedger, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.atPanel2.ResumeLayout(false);
            this.atPanel2.PerformLayout();
            this.pnlTransactionType.ResumeLayout(false);
            this.pnlTransactionType.PerformLayout();
            this.pnlSearchCriteria.ResumeLayout(false);
            this.pnlSearchCriteria.PerformLayout();
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.GrpAmountwise.ResumeLayout(false);
            this.GrpAmountwise.PerformLayout();
            this.grpLedger.ResumeLayout(false);
            this.grpLedger.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlTransactionType;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atRadioButton rbtReceipt;
        private atACCFramework.UserControls.atRadioButton rbtPayment;
        private atACCFramework.UserControls.atPanel pnlSearchCriteria;
        private System.Windows.Forms.Button btnSeperator5;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atRadioButton rbtAllAccountLedger;
        private atACCFramework.UserControls.atRadioButton rbtAccountLedger;
        private atACCFramework.UserControls.atLabel lblReportFormatof;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atPanel atPanel2;
        private System.Windows.Forms.Button button2;
        private atACCFramework.UserControls.atRadioButton rbtTransactionDate;
        private atACCFramework.UserControls.atRadioButton rbtChequeDate;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atGroupBox grpCommon;
        private atACCFramework.UserControls.atLabel lblBankAccount;
        private atACCFramework.UserControls.ComboBoxExt cmbBankAccount;
        private atACCFramework.UserControls.atGroupBox GrpAmountwise;
        private atACCFramework.UserControls.atLabel lblTo;
        private atACCFramework.UserControls.atLabel lblFrom;
        private atACCFramework.UserControls.TextBoxExt txtAmountTo;
        private atACCFramework.UserControls.TextBoxExt txtAmountFrom;
        private atACCFramework.UserControls.atRadioButton rbtAllTransactionType;
        private atACCFramework.UserControls.atGroupBox grpLedger;
        private atACCFramework.UserControls.atLabel lblAccountLedger;
        private atACCFramework.UserControls.ComboBoxExt cmbAccountLedger;
        private atACCFramework.UserControls.atCheckBox chkIsStatement;
    }
}