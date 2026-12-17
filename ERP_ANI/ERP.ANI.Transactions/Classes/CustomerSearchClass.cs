using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
    public  class CustomerSearchClass
    {
        int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        string _Name;

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }
        string _MobileNumber;

        public string MobileNumber
        {
            get { return _MobileNumber; }
            set { _MobileNumber = value; }
        }
        string _Address;

        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }
        string _CardNo;

        public string CardNo
        {
            get { return _CardNo; }
            set { _CardNo = value; }
        }
        int _CardID;
        public int CardID
        {
            get { return _CardID; }
            set { _CardID = value; }
        }
        
    }
}
