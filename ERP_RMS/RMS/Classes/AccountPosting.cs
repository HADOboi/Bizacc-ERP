using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RMS
{
    public class AccountPosting
    {
        
    }
    public class VoucherHDR
    {
        public int id { get; set; }
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public int TransactionCurrencyID { get; set; }
        public decimal dcmVoucherTotal { get; set; }
        public string ReferenceNo { get; set; }
        public string TransactionType { get; set; }
        public int? SessionID { get; set; }

    }
    public class VoucherDTL
    {
        public int id { get; set; }
        public int? FK_VoucherHDRID { get; set; }
        public int? FK_AccountID { get; set; }
        public string Narration { get; set; }
        public decimal ExRate { get; set; }
        public decimal HomeCurrencyAmount { get; set; }
        public decimal TransactionCurrencyAmount { get; set; }
        public int? FK_SessionID { get; set; }
        public string Comments { get; set; }
        public string Remarks { get; set; }

    }
}
