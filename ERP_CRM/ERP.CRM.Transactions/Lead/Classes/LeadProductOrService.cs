using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.CRM.Transactions
{
    public class LeadProductOrService
    {
        int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        int _LeadHDRID;
        public int LeadHDRID
        {
            get { return _LeadHDRID; }
            set { _LeadHDRID = value; }
        }

        int? _SlNo;
        public int? SlNo
        {
            get { return _SlNo; }
            set { _SlNo = value; }
        }

        int _ProductOrService;
        public int ProductOrService
        {
            get { return _ProductOrService; }
            set { _ProductOrService = value; }
        }

        String _Code;
        public String Code
        {
            get { return _Code; }
            set { _Code = value; }
        }

        String _Name;
        public String Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        int? _ProductID;
        public int? ProductID
        {
            get { return _ProductID; }
            set { _ProductID = value; }
        }

        int? _ServiceID;
        public int? ServiceID
        {
            get { return _ServiceID; }
            set { _ServiceID = value; }
        }

        decimal? _Qty;
        public decimal? Qty
        {
            get { return _Qty; }
            set { _Qty = value; }
        }

        String _ItemNote;
        public String ItemNote
        {
            get { return _ItemNote; }
            set { _ItemNote = value; }
        }
    }
}
