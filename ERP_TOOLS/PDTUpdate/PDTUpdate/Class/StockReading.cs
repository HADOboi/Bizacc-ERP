using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDTUpdate
{
   public  class StockReading
    {
        public string Location { get; set; }
        public string ProductName { get; set; }
        public string Qty { get; set; }
        public string Unit { get; set; }
        public string UpdatedTime { get; set; }
        public string barcode { get; set; }
        public string id { get; set; }
        public string ProductID { get; set; }
        public int? FK_ExcessID { get; set; }
        public int? FK_ShortageID { get; set; }
        public decimal ActualStock { get; set; }
        public decimal dcmDifference { get; set; }
        public int? iDepoID { get; set; }
        public string Status { get; set; }
        public string Stock { get; set; }

    }
    public class StockReading2
    {
        public string Location { get; set; }
        public string ProductName { get; set; }
        public string Qty { get; set; }
        public string Unit { get; set; }
        public string UpdatedTime { get; set; }
        public string barcode { get; set; }
        public string id { get; set; }
        public string ProductID { get; set; }
        public string Status { get; set; }
        public string Stock { get; set; }


    }

}
