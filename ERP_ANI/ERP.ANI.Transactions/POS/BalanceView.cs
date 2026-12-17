using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;

namespace atACC.ANI.Transactions
{
	public partial class BalanceView : FormBase
	{

		public BalanceView(string format, decimal billAmount, decimal OthersPay,decimal cardPaid, decimal cashPaid)
		{
			InitializeComponent();
			lblBillAmount.Format = lblOtherPayment.Format = lblCardPaid.Format = lblCashPaid.Format = lblBalance.Format = format;
			lblBillAmount.Value = billAmount;
			lblCardPaid.Value = cardPaid;
			lblCashPaid.Value = cashPaid;
			lblOtherPayment.Value = OthersPay;
			lblBalance.Value = billAmount - OthersPay- cardPaid - cashPaid;
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
