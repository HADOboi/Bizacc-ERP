using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACCFramework
{
	public class CreditDebitNoteSearch
	{
		public int Id { get; set; }
		public string VoucherNo { get; set; }
		public string PartySuppl { get; set; }
		public DateTime? VoucherDate { get; set; }		
		public decimal? GrandTotal { get; set; }
		
	}
}
