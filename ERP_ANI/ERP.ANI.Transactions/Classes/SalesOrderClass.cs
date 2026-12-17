using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
    public class SalesOrderClass
    {
        public int id { get; set; }
        public int? iProductID { get; set; }
        public int? slno { get; set; }
        public string Code { get; set; }
        public string ProductName { get; set; }
        public string Unit { get; set; }
        public bool blnselect { get; set; }
        public int? iUnitID { get; set; }
        public decimal? Qty { get; set; }
        public int? FK_HDRID { get; set; }
        public string VoucherNo { get; set; }
    }
    public class SalesOrderHDRClass
    {
        public int id { get; set; }
        public string VoucherNo { get; set; }
        public DateTime? VoucherDate { get; set; }
        public decimal? GrandTotal { get; set; }
        public bool Select { get; set; }
    }
}
