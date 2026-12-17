namespace atACC.ANI.Reports
{
	partial class CreditCardReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreditCardReport));
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.atPanel6 = new atACCFramework.UserControls.atPanel();
            this.chkBankPayment = new atACCFramework.UserControls.atCheckBox();
            this.chkBankReceipt = new atACCFramework.UserControls.atCheckBox();
            this.chkPurchase = new atACCFramework.UserControls.atCheckBox();
            this.chkPOS = new atACCFramework.UserControls.atCheckBox();
            this.chkSales = new atACCFramework.UserControls.atCheckBox();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbBank = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbCardType = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbSalesman = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbLedger = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBank = new atACCFramework.UserControls.atLabel();
            this.lblSalesman = new atACCFramework.UserControls.atLabel();
            this.lblCardType = new atACCFramework.UserControls.atLabel();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.lblLedger = new atACCFramework.UserControls.atLabel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.atPanel6.SuspendLayout();
            this.atPanel1.SuspendLayout();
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
            this.pnlOptionalBar.Controls.Add(this.atPanel6);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // atPanel6
            // 
            this.atPanel6.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel6.Controls.Add(this.chkBankPayment);
            this.atPanel6.Controls.Add(this.chkBankReceipt);
            this.atPanel6.Controls.Add(this.chkPurchase);
            this.atPanel6.Controls.Add(this.chkPOS);
            this.atPanel6.Controls.Add(this.chkSales);
            this.atPanel6.Controls.Add(this.lblSearchBy);
            this.atPanel6.Controls.Add(this.btnSeperator1);
            resources.ApplyResources(this.atPanel6, "atPanel6");
            this.atPanel6.Name = "atPanel6";
            // 
            // chkBankPayment
            // 
            resources.ApplyResources(this.chkBankPayment, "chkBankPayment");
            this.chkBankPayment.Checked = true;
            this.chkBankPayment.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBankPayment.Name = "chkBankPayment";
            this.chkBankPayment.UseVisualStyleBackColor = true;
            // 
            // chkBankReceipt
            // 
            resources.ApplyResources(this.chkBankReceipt, "chkBankReceipt");
            this.chkBankReceipt.Checked = true;
            this.chkBankReceipt.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBankReceipt.Name = "chkBankReceipt";
            this.chkBankReceipt.UseVisualStyleBackColor = true;
            // 
            // chkPurchase
            // 
            resources.ApplyResources(this.chkPurchase, "chkPurchase");
            this.chkPurchase.Checked = true;
            this.chkPurchase.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPurchase.Name = "chkPurchase";
            this.chkPurchase.UseVisualStyleBackColor = true;
            // 
            // chkPOS
            // 
            resources.ApplyResources(this.chkPOS, "chkPOS");
            this.chkPOS.Checked = true;
            this.chkPOS.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPOS.Name = "chkPOS";
            this.chkPOS.UseVisualStyleBackColor = true;
            // 
            // chkSales
            // 
            resources.ApplyResources(this.chkSales, "chkSales");
            this.chkSales.Checked = true;
            this.chkSales.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSales.Name = "chkSales";
            this.chkSales.UseVisualStyleBackColor = true;
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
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
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // atPanel1
            // 
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.cmbBranch);
            this.atPanel1.Controls.Add(this.cmbBank);
            this.atPanel1.Controls.Add(this.cmbCardType);
            this.atPanel1.Controls.Add(this.cmbSalesman);
            this.atPanel1.Controls.Add(this.cmbLedger);
            this.atPanel1.Controls.Add(this.lblBank);
            this.atPanel1.Controls.Add(this.lblSalesman);
            this.atPanel1.Controls.Add(this.lblCardType);
            this.atPanel1.Controls.Add(this.lblBranch);
            this.atPanel1.Controls.Add(this.lblLedger);
            this.atPanel1.Name = "atPanel1";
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
            // cmbBank
            // 
            this.cmbBank.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBank.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBank.DropDownHeight = 300;
            resources.ApplyResources(this.cmbBank, "cmbBank");
            this.cmbBank.FormattingEnabled = true;
            this.cmbBank.Name = "cmbBank";
            // 
            // cmbCardType
            // 
            this.cmbCardType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCardType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCardType.DropDownHeight = 300;
            this.cmbCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbCardType, "cmbCardType");
            this.cmbCardType.FormattingEnabled = true;
            this.cmbCardType.Name = "cmbCardType";
            // 
            // cmbSalesman
            // 
            this.cmbSalesman.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalesman.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalesman.DropDownHeight = 300;
            resources.ApplyResources(this.cmbSalesman, "cmbSalesman");
            this.cmbSalesman.FormattingEnabled = true;
            this.cmbSalesman.Name = "cmbSalesman";
            // 
            // cmbLedger
            // 
            this.cmbLedger.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLedger.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLedger.DropDownHeight = 300;
            resources.ApplyResources(this.cmbLedger, "cmbLedger");
            this.cmbLedger.FormattingEnabled = true;
            this.cmbLedger.Name = "cmbLedger";
            // 
            // lblBank
            // 
            resources.ApplyResources(this.lblBank, "lblBank");
            this.lblBank.Name = "lblBank";
            this.lblBank.RequiredField = false;
            // 
            // lblSalesman
            // 
            resources.ApplyResources(this.lblSalesman, "lblSalesman");
            this.lblSalesman.Name = "lblSalesman";
            this.lblSalesman.RequiredField = false;
            // 
            // lblCardType
            // 
            resources.ApplyResources(this.lblCardType, "lblCardType");
            this.lblCardType.Name = "lblCardType";
            this.lblCardType.RequiredField = false;
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
            // 
            // lblLedger
            // 
            resources.ApplyResources(this.lblLedger, "lblLedger");
            this.lblLedger.Name = "lblLedger";
            this.lblLedger.RequiredField = false;
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            // 
            // CreditCardReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ucrDatePicker);
            this.Controls.Add(this.atPanel1);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "CreditCardReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.CreditCardReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.CreditCardReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.CreditCardReport_atValidate);
            this.Load += new System.EventHandler(this.CreditCardReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.atPanel1, 0);
            this.Controls.SetChildIndex(this.ucrDatePicker, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.atPanel6.ResumeLayout(false);
            this.atPanel6.PerformLayout();
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel atPanel6;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atLabel lblBank;
        private atACCFramework.UserControls.atLabel lblSalesman;
        private atACCFramework.UserControls.atLabel lblCardType;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.atLabel lblLedger;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBank;
        private atACCFramework.UserControls.ComboBoxExt cmbCardType;
        private atACCFramework.UserControls.ComboBoxExt cmbSalesman;
        private atACCFramework.UserControls.ComboBoxExt cmbLedger;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atCheckBox chkBankPayment;
        private atACCFramework.UserControls.atCheckBox chkBankReceipt;
        private atACCFramework.UserControls.atCheckBox chkPurchase;
        private atACCFramework.UserControls.atCheckBox chkPOS;
        private atACCFramework.UserControls.atCheckBox chkSales;
	}
}