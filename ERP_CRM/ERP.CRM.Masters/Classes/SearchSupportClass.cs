using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.CRM.Masters.Classes
{
    public class SearchSupportClass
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

        string _Party;
        public string Party
        {
            get { return _Party; }
            set { _Party = value; }
        }

        int _TokenNumber;
        public int TokenNumber
        {
            get { return _TokenNumber; }
            set { _TokenNumber = value; }
        }

        string _SupportMode;
        public string SupportMode
        {
            get { return _SupportMode; }
            set { _SupportMode = value; }
        }

        string _TypeOfSupport;
        public string TypeOfSupport
        {
            get { return _TypeOfSupport; }
            set { _TypeOfSupport = value; }
        }

        string _Potential;
        public string Potential
        {
            get { return _Potential; }
            set { _Potential = value; }
        }

        string _Response;
        public string Response
        {
            get { return _Response; }
            set { _Response = value; }
        }
    }
}
