using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Reports
{
    public class TotalBillBalance
    {
        public int AccountID { get; set; }
        public decimal Amount { get; set; }
        public decimal CreditNote { get; set; }
        public decimal Returned { get; set; }
        public decimal Discount { get; set; }
        public decimal Payment { get; set; }
        public decimal Balance { get; set; }

    }
}
