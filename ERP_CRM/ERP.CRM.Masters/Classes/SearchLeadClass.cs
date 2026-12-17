using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.CRM.Masters.Classes
{
    public class SearchLeadClass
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

        string _LeadName;
        public string LeadName
        {
            get { return _LeadName; }
            set { _LeadName = value; }
        }

        string _LeadOwner;
        public string LeadOwner
        {
            get { return _LeadOwner; }
            set { _LeadOwner = value; }
        }

        string _MobileNumber;
        public string MobileNumber
        {
            get { return _MobileNumber; }
            set { _MobileNumber = value; }
        }

        string _LeadMode;
        public string LeadMode
        {
            get { return _LeadMode; }
            set { _LeadMode = value; }
        }

        string _LeadSource;
        public string LeadSource
        {
            get { return _LeadSource; }
            set { _LeadSource = value; }
        }
    }
}
