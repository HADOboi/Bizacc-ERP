using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RMS
{
    public class RMSPayment
    {
        public int id { get; set; }
        public int LocationID { get; set; }
        public int LoginUserID { get; set; }
        public int FinancialPeriodID { get; set; }
        public int FK_KOTHDRID { get; set; }
        public bool? isCash { get; set; }
        public int InstrumentTypeID { get; set; }
        public string InstrumentNo { get; set; }
        public int? MVCardTypeID { get; set; }
        public decimal? Payment { get; set; }
        public int? FK_AccountID { get; set; }
        public decimal? TenderedAmount { get; set; }
    }
}
