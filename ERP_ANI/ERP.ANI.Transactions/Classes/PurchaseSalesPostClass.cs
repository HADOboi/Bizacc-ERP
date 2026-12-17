using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
    public class PurchaseSalesPostClass
    {
        public int id { get; set; }
        public int? FK_AccountID { get; set; }
        public string AccountName { get; set; }
        public string ProductName { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Qty { get; set; }
        public decimal? MultiQty { get; set; }
        public decimal? Amount { get; set; }
        public string VoucherNo { get; set; }
        public DateTime? VoucherDate { get; set; }
        public string Supplier { get; set; }
    }
}
