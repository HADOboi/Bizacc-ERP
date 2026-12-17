using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EwayBillHelper
{
    public class OutputJsonClass
    {
        public BillList billLists { get; set; }
        public List<ItemList> itemList { get; set; }
    }
}
