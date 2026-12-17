using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
    public class BatchClass
    {
        public int id { get; set; }
        public string BatchName { get; set; }
        public DateTime? ManufDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string ManufDatePart { get; set; }
        public string ExpiryDatePart { get; set; }
        public string PurchaseRate { get; set; }
        public string SalesRate { get; set; }
        public string Stock { get; set; }
    }
}
