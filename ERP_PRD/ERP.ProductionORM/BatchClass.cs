using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ProductionORM
{
    public class BatchClass
    {
        public int id { get; set; }
        public string BatchName { get; set; }
        public string ManufDate { get; set; }
        public string ExpiryDate { get; set; }
        public string Stock { get; set; }
    }
}
