using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RMS
{
    public class ProductionList
    {
        public int id { get; set; }
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string Unit { get; set; }
        public string dcmRate { get; set; }
        public string dcmQty { get; set; }
        public string dcmAmount { get; set; }

    }
}
