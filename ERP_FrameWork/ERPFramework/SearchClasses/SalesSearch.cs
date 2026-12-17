using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACCFramework
{
    public class SalesSearch
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        private DateTime? _VoucherDate;

        public DateTime? VoucherDate
        {
            get { return _VoucherDate; }
            set { _VoucherDate = value; }
        }
        private string _VoucherNo;

        public string VoucherNo
        {
            get { return _VoucherNo; }
            set { _VoucherNo = value; }
        }
        private string _Party;

        public string Party
        {
            get { return _Party; }
            set { _Party = value; }
        }
        private decimal? _BillAmount;

        public decimal? BillAmount
        {
            get { return _BillAmount; }
            set { _BillAmount = value; }
        }
        public string VANSalesNo { get; set; }
        
    }

}
