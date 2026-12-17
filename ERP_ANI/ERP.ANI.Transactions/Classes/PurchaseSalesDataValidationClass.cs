using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
    public class PurchaseSalesDataValidationClass
    {
        public int? SlNo { get; set; }
        public string Code { get; set; }
        public string Product { get; set; }
        public decimal? PurchaseQty { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? Commission { get; set; }
        public decimal? PurchaseRate { get; set; }
        public decimal? SalesRate { get; set; }
        public string Party { get; set; }
        
    }
}
