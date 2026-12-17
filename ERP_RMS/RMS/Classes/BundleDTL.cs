using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RMS
{
    public class BundleDTL
    {
        public int id { get; set; }
        public int slno { get; set; }
        public int iProductID { get; set; }
        public int UnitID { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }

    }
}
