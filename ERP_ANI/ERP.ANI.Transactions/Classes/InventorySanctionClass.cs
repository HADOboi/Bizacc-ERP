using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
    public class InventorySanctionClass
    {
        int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        string _VoucherNo;

        public string VoucherNo
        {
            get { return _VoucherNo; }
            set { _VoucherNo = value; }
        }
        DateTime? _VoucherDate;

        public DateTime? VoucherDate
        {
            get { return _VoucherDate; }
            set { _VoucherDate = value; }
        }
       
        decimal? _dcVoucherAmount;

        public decimal? DcVoucherAmount
        {
            get { return _dcVoucherAmount; }
            set { _dcVoucherAmount = value; }
        }
        bool? _Sanctioned;

        public bool? Sanctioned
        {
            get { return _Sanctioned; }
            set { _Sanctioned = value; }
        }
    }
}
