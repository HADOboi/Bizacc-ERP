using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
    public class DiscountVoucherHistoryClass
    {
        public string TransactionType { get; set; }
        public string VoucherNo { get; set; }
        public decimal Value { get; set; }
        public DateTime VoucherDate { get; set; }
    }
}
