using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACCFramework
{
    public class WACSearch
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
        //private string _Supplier;

        //public string Supplier
        //{
        //    get { return _Supplier; }
        //    set { _Supplier = value; }
        //}
        private decimal? _BillAmount;

        public decimal? BillAmount
        {
            get { return _BillAmount; }
            set { _BillAmount = value; }
        }
        private string _Against;

        public string Against
        {
            get { return _Against; }
            set { _Against = value; }
        }
    }
}
