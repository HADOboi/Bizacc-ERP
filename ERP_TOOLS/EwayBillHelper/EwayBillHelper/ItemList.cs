using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EwayBillHelper
{
    public class ItemList
    {
        public string productName { get; set; }
        public string productDesc { get; set; }
        public int hsnCode { get; set; }
        public string qtyUnit { get; set; }
        public decimal quantity { get; set; }
        public decimal taxableAmount { get; set; }
        public decimal sgstRate { get; set; }
        public decimal cgstRate { get; set; }
        public decimal igstRate { get; set; }
        public decimal cessRate { get; set; }
        public decimal cessNonAdvol { get; set; }
    }
}
