using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.Common
{
    public class SerialList
    {
        public string ProductName { get; set; }
        public string SerialNumber { get; set; }
    }
    public class GridData
    {
        public int? SlNo { get; set; }
        public int? FK_ProductID { get; set; }
        public string ProductName { get; set; }
        public string SerialNumbers { get; set; }
        public int TransactionID { get; set; }
        public int TransactionDTLID { get; set; }
        
        public decimal? Qty { get; set; }
        public decimal? FQty { get; set; }
    }
    public class SerialNumberClass
    {
        public string SerialNumber1 { get; set; }
        public string SerialNumber2 { get; set; }
    }
   
}
