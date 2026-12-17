using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCORM;

namespace atACC.ADM.Tools
{
    public class ApplyProductDiscount : ProductSlab
    {
        public int ProductID { get; set; }
        public int ProductSlabID { get; set; }
        public int SlabID { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public decimal? DiscountAmount { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
