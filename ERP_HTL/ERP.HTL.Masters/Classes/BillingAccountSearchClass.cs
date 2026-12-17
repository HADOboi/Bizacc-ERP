using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.HTL.Masters.Classes
{
    class BillingAccountSearchClass
    {
        int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        string _LedgerCode;
        public string LedgerCode
        {
            get { return _LedgerCode; }
            set { _LedgerCode = value; }
        }

        string _LedgerName;
        public string LedgerName
        {
            get { return _LedgerName; }
            set { _LedgerName = value; }
        }

        string _ContactPerson;
        public string ContactPerson
        {
            get { return _ContactPerson; }
            set { _ContactPerson = value; }
        }

        string _MobileNumber;
        public string MobileNumber
        {
            get { return _MobileNumber; }
            set { _MobileNumber = value; }
        }

        string _Gender;
        public string Gender
        {
            get { return _Gender; }
            set { _Gender = value; }
        }
    }
}
