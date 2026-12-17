using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
    public class PDTClass
    {
        public string Barcode { get; set; }
        public string ProductName { get; set; }
        public decimal Qty { get; set; }
        public string Unit { get; set; }
        public string Code { get; set; }
        public decimal cf { get; set; }
        public decimal BaseQty { get; set; }
        public int iproductID { get; set; }
        public int iUnitID { get; set; }
        public string Batch { get; set; }
        public int? iBatchID { get; set; }
    }
}
