using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
    public class PaymentList
    {
        string _Mode;
        int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Mode
        {
            get { return _Mode; }
            set { _Mode = value; }
        }
        string _InstrumentNo;

        public string InstrumentNo
        {
            get { return _InstrumentNo; }
            set { _InstrumentNo = value; }
        }
        string _CardType;

        public string CardType
        {
            get { return _CardType; }
            set { _CardType = value; }
        }
        decimal? _Amount;

        public decimal? Amount
        {
            get { return _Amount; }
            set { _Amount = value; }
        }

       
    }
}
