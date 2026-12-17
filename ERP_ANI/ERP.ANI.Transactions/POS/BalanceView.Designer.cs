namespace atACC.ANI.Transactions
{
	partial class BalanceView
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
			if(disposing && (components != null))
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BalanceView));
            this.lblBillAmountCap = new atACCFramework.UserControls.atLabel();
            this.lblCardPaidCap = new atACCFramework.UserControls.atLabel();
            this.lblBalanceCap = new atACCFramework.UserControls.atLabel();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.lblCashPaidCap = new atACCFramework.UserControls.atLabel();
            this.lblBillAmount = new atACCFramework.UserControls.atNumericLabel();
            this.lblCardPaid = new atACCFramework.UserControls.atNumericLabel();
            this.lblCashPaid = new atACCFramework.UserControls.atNumericLabel();
            this.lblBalance = new atACCFramework.UserControls.atNumericLabel();
            this.pnlOutLine = new atACCFramework.UserControls.atPanel2();
            this.lblOtherPayment = new atACCFramework.UserControls.atNumericLabel();
            this.lblOtherPaymentCap = new atACCFramework.UserControls.atLabel();
            this.pnlOutLine.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBillAmountCap
            // 
            resources.ApplyResources(this.lblBillAmountCap, "lblBillAmountCap");
            this.lblBillAmountCap.Editable = false;
            this.lblBillAmountCap.Edited = false;
            this.lblBillAmountCap.Name = "lblBillAmountCap";
            this.lblBillAmountCap.RequiredField = false;
            // 
            // lblCardPaidCap
            // 
            resources.ApplyResources(this.lblCardPaidCap, "lblCardPaidCap");
            this.lblCardPaidCap.Editable = false;
            this.lblCardPaidCap.Edited = false;
            this.lblCardPaidCap.Name = "lblCardPaidCap";
            this.lblCardPaidCap.RequiredField = false;
            // 
            // lblBalanceCap
            // 
            resources.ApplyResources(this.lblBalanceCap, "lblBalanceCap");
            this.lblBalanceCap.Editable = false;
            this.lblBalanceCap.Edited = false;
            this.lblBalanceCap.ForeColor = System.Drawing.Color.Crimson;
            this.lblBalanceCap.Name = "lblBalanceCap";
            this.lblBalanceCap.RequiredField = false;
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblCashPaidCap
            // 
            resources.ApplyResources(this.lblCashPaidCap, "lblCashPaidCap");
            this.lblCashPaidCap.Editable = false;
            this.lblCashPaidCap.Edited = false;
            this.lblCashPaidCap.Name = "lblCashPaidCap";
            this.lblCashPaidCap.RequiredField = false;
            // 
            // lblBillAmount
            // 
            resources.ApplyResources(this.lblBillAmount, "lblBillAmount");
            this.lblBillAmount.Editable = false;
            this.lblBillAmount.Edited = false;
            this.lblBillAmount.Format = null;
            this.lblBillAmount.Name = "lblBillAmount";
            this.lblBillAmount.RequiredField = false;
            this.lblBillAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblCardPaid
            // 
            resources.ApplyResources(this.lblCardPaid, "lblCardPaid");
            this.lblCardPaid.Editable = false;
            this.lblCardPaid.Edited = false;
            this.lblCardPaid.Format = null;
            this.lblCardPaid.Name = "lblCardPaid";
            this.lblCardPaid.RequiredField = false;
            this.lblCardPaid.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblCashPaid
            // 
            resources.ApplyResources(this.lblCashPaid, "lblCashPaid");
            this.lblCashPaid.Editable = false;
            this.lblCashPaid.Edited = false;
            this.lblCashPaid.Format = null;
            this.lblCashPaid.Name = "lblCashPaid";
            this.lblCashPaid.RequiredField = false;
            this.lblCashPaid.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBalance
            // 
            resources.ApplyResources(this.lblBalance, "lblBalance");
            this.lblBalance.Editable = false;
            this.lblBalance.Edited = false;
            this.lblBalance.ForeColor = System.Drawing.Color.Crimson;
            this.lblBalance.Format = null;
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.RequiredField = false;
            this.lblBalance.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // pnlOutLine
            // 
            resources.ApplyResources(this.pnlOutLine, "pnlOutLine");
            this.pnlOutLine.BackColor = System.Drawing.Color.White;
            this.pnlOutLine.Controls.Add(this.lblOtherPayment);
            this.pnlOutLine.Controls.Add(this.lblOtherPaymentCap);
            this.pnlOutLine.Controls.Add(this.lblBillAmountCap);
            this.pnlOutLine.Controls.Add(this.lblBalance);
            this.pnlOutLine.Controls.Add(this.lblCardPaidCap);
            this.pnlOutLine.Controls.Add(this.lblCashPaid);
            this.pnlOutLine.Controls.Add(this.lblBalanceCap);
            this.pnlOutLine.Controls.Add(this.lblCardPaid);
            this.pnlOutLine.Controls.Add(this.btnOK);
            this.pnlOutLine.Controls.Add(this.lblBillAmount);
            this.pnlOutLine.Controls.Add(this.lblCashPaidCap);
            this.pnlOutLine.Name = "pnlOutLine";
            // 
            // lblOtherPayment
            // 
            resources.ApplyResources(this.lblOtherPayment, "lblOtherPayment");
            this.lblOtherPayment.Editable = false;
            this.lblOtherPayment.Edited = false;
            this.lblOtherPayment.Format = null;
            this.lblOtherPayment.Name = "lblOtherPayment";
            this.lblOtherPayment.RequiredField = false;
            this.lblOtherPayment.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblOtherPaymentCap
            // 
            resources.ApplyResources(this.lblOtherPaymentCap, "lblOtherPaymentCap");
            this.lblOtherPaymentCap.Editable = false;
            this.lblOtherPaymentCap.Edited = false;
            this.lblOtherPaymentCap.Name = "lblOtherPaymentCap";
            this.lblOtherPaymentCap.RequiredField = false;
            // 
            // BalanceView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Controls.Add(this.pnlOutLine);
            this.Name = "BalanceView";
            this.pnlOutLine.ResumeLayout(false);
            this.pnlOutLine.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

		private atACCFramework.UserControls.atLabel lblBillAmountCap;
		private atACCFramework.UserControls.atLabel lblCardPaidCap;
		private atACCFramework.UserControls.atLabel lblBalanceCap;
		private atACCFramework.UserControls.atButton btnOK;
		private atACCFramework.UserControls.atLabel lblCashPaidCap;
		private atACCFramework.UserControls.atNumericLabel lblBillAmount;
		private atACCFramework.UserControls.atNumericLabel lblCardPaid;
		private atACCFramework.UserControls.atNumericLabel lblCashPaid;
		private atACCFramework.UserControls.atNumericLabel lblBalance;
		private atACCFramework.UserControls.atPanel2 pnlOutLine;
        private atACCFramework.UserControls.atNumericLabel lblOtherPayment;
        private atACCFramework.UserControls.atLabel lblOtherPaymentCap;
    }
}