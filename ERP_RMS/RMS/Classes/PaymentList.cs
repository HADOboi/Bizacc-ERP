using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RMS.Classes
{
    class PaymentList
    {
        
        int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        string _Mode;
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

        decimal? _Payment;
        public decimal? Payment
        {
            get { return _Payment; }
            set { _Payment = value; }
        }

        string _DeleteSign;
        public string DeleteSign
        {
            get { return _DeleteSign; }
            set { _DeleteSign = value; }
        }

    }
}
