using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
    public class StockUpdationClass
    {
        public int id { get; set; }
        public int? FK_ProductID { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? BatchID { get; set; }
        public string BatchName { get; set; }
        public string UserType1 { get; set; }
        public string UserType2 { get; set; }
        public string UserType3 { get; set; }
        public string UserType4 { get; set; }
        public decimal? ActualStock { get; set; }
        public decimal? PhysicalStock { get; set; }
        public decimal? Difference { get; set; }
        public int? FK_StockUpdationHDRID { get; set; }
    }
}
