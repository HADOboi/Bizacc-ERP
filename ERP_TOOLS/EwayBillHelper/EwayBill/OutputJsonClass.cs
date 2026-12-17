using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EwayBill
{
    public class OutputJsonClass
    {
        public string version { get; set; }
        public List<BillList> billLists { get; set; }
        
    }
}
