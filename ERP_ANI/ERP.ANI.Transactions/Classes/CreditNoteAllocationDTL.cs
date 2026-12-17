using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
	
	public class CreditNoteAllocationDTL
	{

		public decimal? Amount { get; set; }

		public decimal? ReturnAmount { get; set; }

		public decimal? Balance { get; set; }

		public decimal? CreditNote { get; set; }

		public int? FK_MVTransactionTypeID { get; set; }

		public int? FK_TransactionID { get; set; }

		public int? FK_TransactionDTLID { get; set; }

		public int? FK_ProductID { get; set; }

		public decimal? Paid { get; set; }

		public decimal? Allocation { get; set; }
		
		public decimal? Discount { get; set; }
												
		public string TransactionChar { get; set; }
		
		public DateTime? VoucherDate { get; set; }
		
		public string VoucherNo { get; set; }

		public Boolean Selected { get; set; }

	}
}
