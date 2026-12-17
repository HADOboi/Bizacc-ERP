using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
   public class POSFind
    {
        public int id { get; set; }
        public string VoucherNo { get; set; }
        public DateTime? VoucherDate {get;set;}
        public string CashorParty { get; set; }
        public string PartyName { get; set; }
        public string TableName { get; set; }
        public int? TableID { get; set; }
        public decimal? BillAmount { get; set; }     
    }
}
