using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACCFramework
{
  public  class LoyaltyCustomerSearch
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        private string _CustomerName;

        public string CustomerName
        {
            get { return _CustomerName; }
            set { _CustomerName = value; }
        }
        private string _MobileNumber;

        public string MobileNumber
        {
            get { return _MobileNumber; }
            set { _MobileNumber = value; }
        }

    }
}
