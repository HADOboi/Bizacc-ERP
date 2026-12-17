using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.CRM.Masters.Classes
{
    public class SearchDealClass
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

        string _DealName;
        public string DealName
        {
            get { return _DealName; }
            set { _DealName = value; }
        }

        string _DealOwner;
        public string DealOwner
        {
            get { return _DealOwner; }
            set { _DealOwner = value; }
        }

        string _MobileNumber;
        public string MobileNumber
        {
            get { return _MobileNumber; }
            set { _MobileNumber = value; }
        }

        string _DealMode;
        public string DealMode
        {
            get { return _DealMode; }
            set { _DealMode = value; }
        }

        string _DealSource;
        public string DealSource
        {
            get { return _DealSource; }
            set { _DealSource = value; }
        }
    }
}
