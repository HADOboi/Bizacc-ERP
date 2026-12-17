using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.Common.Classes
{
    class PartySupplierSearchClass
    {
        int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        int _AccountID;
        public int AccountID
        {
            get { return _AccountID; }
            set { _AccountID = value; }
        }

        string _Code;
        public string Code
        {
            get { return _Code; }
            set { _Code = value; }
        }

        string _Name;
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        string _AccountDescription;
        public string AccountDescription
        {
            get { return _AccountDescription; }
            set { _AccountDescription = value; }
        }

        string _MobileNumber;
        public string MobileNumber
        {
            get { return _MobileNumber; }
            set { _MobileNumber = value; }
        }

        string _GroupUnder;
        public string GroupUnder
        {
            get { return _GroupUnder; }
            set { _GroupUnder = value; }
        }

        string _PartyGroup;
        public string PartyGroup
        {
            get { return _PartyGroup; }
            set { _PartyGroup = value; }
        }
    }
}
