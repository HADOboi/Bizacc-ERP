using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDTUpdate
{
    public class StockItem
    {
        public int id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal PurchaseRate { get; set; }
        public decimal SalesRate { get; set; }
        
        public string Unit { get; set; }
        public decimal Stock { get; set; }
    }
    public class InternationalBarcode
    { 
        public string Barcode { get; set; }
        public string Code { get; set; }
    }
    public class Depo
    {
        public int id { get; set; }
        public string Code { get; set; }
        public  string Name { get; set; }

    }
}
