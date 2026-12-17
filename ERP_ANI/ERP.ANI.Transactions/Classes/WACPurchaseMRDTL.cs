using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCORM;
namespace atACC.ANI.Transactions
{
    class WACPurchaseMRDTL
    {
        public IInventoryHDR phdr { get; set; }
        public IInventoryDTL pdtl { get; set; }
        public Product prd { get; set; }
        
    }
}
