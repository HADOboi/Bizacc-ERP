using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACCFramework.UserControls
{
    public class AccountSearch
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        private string _code;

        public string Code
        {
            get { return _code; }
            set { _code = value; }
        }
        private string _Ledgercode;

        public string LedgerCode
        {
            get { return _Ledgercode; }
            set { _Ledgercode = value; }
        }

        private string _name;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        private string _mobilenumber;

        public string MobileNumber
        {
            get { return _mobilenumber; }
            set { _mobilenumber = value; }
        }
        private string _ContactPerson;

        public string ContactPerson
        {
            get { return _ContactPerson; }
            set { _ContactPerson = value; }
        }
        public string VATNo { get; set; }
    }
}
